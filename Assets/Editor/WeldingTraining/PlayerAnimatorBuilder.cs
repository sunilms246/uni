using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WeldingTraining.EditorTools
{
    /// <summary>
    /// Builds and repairs <c>Assets/Animations/PlayerAnimator.controller</c> and keeps it bound
    /// to the worker rig.
    ///
    /// The controller is generated from code rather than hand-authored so it can be rebuilt
    /// after a domain reload or when new Mixamo clips are dropped into
    /// <c>Assets/Characters/Animations/</c>. States whose clip has not been downloaded yet are
    /// still created, but left without a motion, so the parameter/transition graph is always
    /// complete and inspectable.
    ///
    /// Menu: Tools/Welding Training/Build Player Animator
    /// </summary>
    public static class PlayerAnimatorBuilder
    {
        public const string Menu = "Tools/Welding Training/";

        const string AnimFolder = "Assets/Animations";
        const string ControllerPath = AnimFolder + "/PlayerAnimator.controller";
        const string ClipFolder = "Assets/Characters/Animations";

        const string RigName = "Worker_XBot";
        const string SpeedParameter = "Speed";

        // Blend/transition tuning. Speeds are in metres/second and match WorkerController's
        // walkSpeed/runSpeed defaults (2.4 walk, 4.6 run).
        const float IdleToWalk = 0.1f;
        const float WalkToRun = 3.5f;
        const float TransitionDuration = 0.12f;

        static readonly string[] IdleKeywords = { "idle", "breathing" };
        static readonly string[] WalkKeywords = { "walking", "walk" };
        static readonly string[] RunKeywords = { "run" };

        [MenuItem(Menu + "Build Player Animator", false, 40)]
        public static void BuildMenu()
        {
            Build();
            ApplyToScene();
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("[Animator] PlayerAnimator rebuilt. Missing clips are listed in the build log.");
        }

        /// <summary>Creates (or recreates) the controller asset. Returns null when it cannot be written.</summary>
        public static AnimatorController Build()
        {
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "Animations"));

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
                WeldingTrainingBuildLog.Record("Created " + ControllerPath);
            }

            // Rebuild from a clean slate so re-running is idempotent.
            controller.layers = new[] { new AnimatorControllerLayer { name = "Locomotion", defaultWeight = 1f, stateMachine = new AnimatorStateMachine { name = "Locomotion", hideFlags = HideFlags.HideInHierarchy } } };
            controller.parameters = new[] { new AnimatorControllerParameter { name = SpeedParameter, type = AnimatorControllerParameterType.Float, defaultFloat = 0f } };

            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            AssetDatabase.AddObjectToAsset(machine, controller);

            AnimationClip idleClip = FindClip(IdleKeywords);
            AnimationClip walkClip = FindClip(WalkKeywords);
            AnimationClip runClip = FindClip(RunKeywords);

            AnimatorState idle = AddState(machine, "Idle", idleClip);
            AnimatorState walk = AddState(machine, "Walk", walkClip);
            AnimatorState run = AddState(machine, "Run", runClip);

            // Idle is the entry point so the character is never left with no active state.
            machine.defaultState = idle;

            // Idle <-> Walk
            AddTransition(idle, walk, IdleToWalk, AnimatorConditionMode.Greater);
            AddTransition(walk, idle, IdleToWalk, AnimatorConditionMode.Less);

            // Walk <-> Run
            AddTransition(walk, run, WalkToRun, AnimatorConditionMode.Greater);
            AddTransition(run, walk, WalkToRun, AnimatorConditionMode.Less);

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();

            WeldingTrainingBuildLog.Record(
                $"PlayerAnimator states: Idle={(idleClip != null ? idleClip.name : "NO CLIP")}, " +
                $"Walk={(walkClip != null ? walkClip.name : "NO CLIP")}, " +
                $"Run={(runClip != null ? runClip.name : "NO CLIP")}");

            if (idleClip == null) WeldingTrainingBuildLog.Record("MISSING: Idle animation. Download from Mixamo and put the FBX in " + ClipFolder);
            if (walkClip == null) WeldingTrainingBuildLog.Record("MISSING: Walking animation (in-place). Download from Mixamo and put the FBX in " + ClipFolder);
            if (runClip == null) WeldingTrainingBuildLog.Record("MISSING: Running animation (in-place). Download from Mixamo and put the FBX in " + ClipFolder);

            return controller;
        }

        /// <summary>
        /// Binds the controller to the rig's Animator and turns root motion off.
        /// Safe to call when the rig does not exist yet.
        /// </summary>
        public static void ApplyToScene()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded) return;

            Transform rig = null;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                rig = FindDeep(root.transform, RigName);
                if (rig != null) break;
            }

            if (rig == null) return;

            Animator animator = rig.GetComponent<Animator>();
            if (animator == null) return;

            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null) return;

            Undo.RecordObject(animator, "Assign Player Animator");
            animator.runtimeAnimatorController = controller;

            // The CharacterController owns movement, so root motion would double-move the worker.
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            EditorUtility.SetDirty(animator);
            WeldingTrainingBuildLog.Record("PlayerAnimator assigned to '" + RigName + "', applyRootMotion=false.");
        }

        static AnimatorState AddState(AnimatorStateMachine machine, string name, AnimationClip clip)
        {
            AnimatorState state = machine.AddState(name);
            state.writeDefaultValues = true;
            state.speed = 1f;
            if (clip != null) state.motion = clip;
            return state;
        }

        static void AddTransition(AnimatorState from, AnimatorState to, float threshold, AnimatorConditionMode mode)
        {
            if (from == null || to == null) return;

            AnimatorStateTransition t = from.AddTransition(to);
            t.hasExitTime = false;
            t.hasFixedDuration = true;
            t.duration = TransitionDuration;
            t.exitTime = 0f;
            t.canTransitionToSelf = false;
            t.AddCondition(mode, threshold, SpeedParameter);
        }

        /// <summary>
        /// Finds the animation clip that best matches the given keywords inside ClipFolder.
        /// Matches on either the clip name or the name of the FBX that contains it, so a dedicated
        /// "Walking.fbx" and a single multi-clip "Animations.fbx" both work.
        /// Returns null when nothing matching has been downloaded yet.
        /// </summary>
        static AnimationClip FindClip(string[] keywords)
        {
            if (!AssetDatabase.IsValidFolder(ClipFolder)) return null;

            string[] guids = AssetDatabase.FindAssets("t:AnimationClip", new[] { ClipFolder });
            AnimationClip best = null;

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string fileName = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
                bool fileMatch = keywords.Any(k => fileName.Contains(k));

                // Enumerate every clip in the file: the asset order is not guaranteed and
                // LoadAssetAtPath<AnimationClip> can hand back Unity's "__preview__" stub.
                foreach (UnityEngine.Object obj in AssetDatabase.LoadAllAssetsAtPath(path))
                {
                    var clip = obj as AnimationClip;
                    if (clip == null) continue;

                    if (clip.legacy) continue;
                    if (clip.name.StartsWith("__preview__")) continue;

                    // Mixamo character FBX files ship a 1-frame bind-pose clip. Any real
                    // locomotion cycle is comfortably longer than this.
                    if (clip.length < 0.2f) continue;

                    string clipName = clip.name.ToLowerInvariant();
                    bool clipMatch = keywords.Any(k => clipName.Contains(k));

                    if (clipMatch) return clip;
                    if (!fileMatch) continue;

                    if (best == null || clip.length > best.length) best = clip;
                }
            }

            return best;
        }

        static Transform FindDeep(Transform root, string name)
        {
            if (root.name == name) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform t = FindDeep(root.GetChild(i), name);
                if (t != null) return t;
            }
            return null;
        }
    }
}
