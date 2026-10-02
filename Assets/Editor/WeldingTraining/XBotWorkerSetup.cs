using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WeldingTraining.EditorTools
{
    public static class XBotWorkerSetup
    {
        const string Menu = "Tools/Welding Training/";
        const string RigName = "Worker_XBot";
        const string ModelName = "X Bot";
        const float TargetHeight = 1.8f;

        static readonly string[] PrimitiveBodyParts =
        {
            "Torso", "Head", "Arm_L", "Arm_R", "Glove_L", "Glove_R",
            "Leg_L", "Leg_R", "Boot_L", "Boot_R", "Apron"
        };

        [MenuItem(Menu + "Apply X Bot Worker (1)", false, 0)]
        public static void Apply()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded)
            {
                WeldingTrainingBuildLog.Record("ABORT: no valid scene open.");
                Debug.LogError("[XBot] No valid scene is open. Open SampleScene and try again.");
                return;
            }

            Transform worker = FindInScene(scene, "Worker");
            if (worker == null)
            {
                WeldingTrainingBuildLog.Record("ABORT: no GameObject named 'Worker' in scene.");
                Debug.LogError("[XBot] Could not find a GameObject named 'Worker' in the active scene.");
                return;
            }

            if (FindInScene(scene, RigName) != null)
            {
                // A previous build is still live in the in-memory scene (a domain reload does
                // not revert scene state). Tear it down instead of bailing out, so re-running
                // is always safe and self-healing.
                WeldingTrainingBuildLog.Record($"Existing '{RigName}' found - clearing previous build first.");
                ClearPreviousBuild(scene, worker);
            }

            string modelPath = FindModelPath();
            if (modelPath == null)
            {
                WeldingTrainingBuildLog.Record($"ABORT: '{ModelName}.fbx' not found under Assets/.");
                Debug.LogError($"[XBot] Could not find '{ModelName}.fbx' anywhere under Assets/.");
                return;
            }

            WeldingTrainingBuildLog.Record("Found model at " + modelPath);
            ConfigureImporter(modelPath);
            WeldingTrainingBuildLog.Record("Importer configured (Human / avatar / no materials).");

            GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (modelAsset == null)
            {
                WeldingTrainingBuildLog.Record($"Failed to load the model at '{modelPath}' as a GameObject.");
                Debug.LogError($"[XBot] Failed to load the model at '{modelPath}'.");
                return;
            }

            GameObject rig = null;
            try
            {
                rig = PrefabUtility.InstantiatePrefab(modelAsset) as GameObject;
            }
            catch (System.Exception ex)
            {
                WeldingTrainingBuildLog.Record("InstantiatePrefab threw: " + ex.Message);
            }

            if (rig == null)
            {
                // Fallback: plain Instantiate also works for model assets and does not
                // require a valid prefab link.
                rig = UnityEngine.Object.Instantiate(modelAsset);
                WeldingTrainingBuildLog.Record("InstantiatePrefab returned null; used Object.Instantiate fallback.");
            }

            if (rig == null)
            {
                WeldingTrainingBuildLog.Record("Both InstantiatePrefab and Object.Instantiate returned null.");
                Debug.LogError("[XBot] Could not instantiate the model at " + modelPath);
                return;
            }

            Undo.RegisterCreatedObjectUndo(rig, "Add X Bot rig");
            Undo.SetTransformParent(rig.transform, worker, "Parent X Bot to Worker");
            rig.name = RigName;
            rig.transform.localPosition = Vector3.zero;
            rig.transform.localRotation = Quaternion.identity;
            rig.transform.localScale = Vector3.one;

            NormalizeHeight(rig.transform);
            ApplyMaterials(rig);
            StripColliders(rig);
            AttachGear(worker, rig);

            foreach (string part in PrimitiveBodyParts)
            {
                Transform t = FindDirectChild(worker, part);
                if (t == null) continue;
                Undo.RecordObject(t.gameObject, "Hide primitive body part");
                t.gameObject.SetActive(false);
            }

            AssignHeadPivot(worker, rig);
            SetupLocomotion(rig);
            SetupFollowCamera(scene, worker);

            // Build (or rebuild) PlayerAnimator and bind it to the rig. Runs after SetupLocomotion
            // so the controller exists by the time the rig needs it.
            PlayerAnimatorBuilder.Build();
            PlayerAnimatorBuilder.ApplyToScene();

            EditorUtility.SetDirty(worker.gameObject);
            EditorSceneManager_MarkDirty();
            AssetDatabase.SaveAssets();

            Debug.Log($"[XBot] Done. '{RigName}' added under Worker at scale {rig.transform.localScale.y:0.###}.");
            Debug.Log("[XBot] Primitive body parts hidden. Torch is on the right hand, helmet on the head.");
            Debug.Log("[XBot] Nudge Torch/TorchNeck and WeldingHelmet local offsets if the gear sits off.");
        }

        static void EditorSceneManager_MarkDirty()
        {
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }

        static string FindModelPath()
        {
            string[] guids = AssetDatabase.FindAssets($"{ModelName} t:Model", new[] { "Assets" });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (System.IO.Path.GetFileNameWithoutExtension(path) == ModelName) return path;
            }

            return null;
        }

        static void ConfigureImporter(string path)
        {
            ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) return;

            importer.importAnimation = true;
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.importNormals = ModelImporterNormals.Import;
            importer.importTangents = ModelImporterTangents.CalculateMikk;
            importer.meshCompression = ModelImporterMeshCompression.Medium;
            importer.isReadable = false;
            importer.SaveAndReimport();
        }

        static void NormalizeHeight(Transform rig)
        {
            Bounds world = Encapsulate(rig.gameObject);
            if (world.size.y < 1e-4f) return;

            float s = TargetHeight / world.size.y;
            Vector3 localCenter = rig.InverseTransformPoint(world.center);
            float localMinY = localCenter.y - world.size.y * 0.5f;

            Undo.RecordObject(rig, "Normalize X Bot height");
            rig.localScale = Vector3.one * s;
            rig.localPosition = new Vector3(-localCenter.x * s, -localMinY * s, -localCenter.z * s);
        }

        static void ApplyMaterials(GameObject rig)
        {
            Material body = WeldingMatUtil.GetOrCreate(
                "M_CharacterBody", new Color(0.22f, 0.35f, 0.55f), 0f, 0.25f);
            Material head = WeldingMatUtil.GetOrCreate(
                "M_CharacterSkin", new Color(0.80f, 0.62f, 0.48f), 0f, 0.2f);

            var renderers = rig.GetComponentsInChildren<Renderer>(true);
            foreach (Renderer r in renderers)
            {
                bool isHead = IsUnder(r.transform, "Head");
                Undo.RecordObject(r, "Assign X Bot material");
                r.sharedMaterial = isHead ? head : body;
            }
        }

        static bool IsUnder(Transform t, string name)
        {
            for (Transform p = t; p != null; p = p.parent)
            {
                if (p.name == name || p.name.EndsWith(":" + name, System.StringComparison.Ordinal)) return true;
            }

            return false;
        }

        static void StripColliders(GameObject rig)
        {
            // Components on a prefab instance cannot be removed, so disable instead of destroy.
            var colliders = rig.GetComponentsInChildren<Collider>(true);
            foreach (Collider c in colliders)
            {
                Undo.RecordObject(c, "Disable X Bot collider");
                c.enabled = false;
            }
        }

        /// <summary>
        /// The X Bot FBX ships with no animation clips, so walking is driven procedurally until
        /// real Mixamo clips are imported. Attach the component and point it at the rig root.
        /// Once the Animator has clips, WorkerProceduralWalk stands down on its own.
        /// </summary>
        static void SetupLocomotion(GameObject rig)
        {
            var animator = rig.GetComponent<Animator>();
            if (animator != null)
            {
                // The CharacterController owns movement; root motion would double-apply it.
                if (animator.applyRootMotion)
                {
                    Undo.RecordObject(animator, "Disable root motion on X Bot");
                    animator.applyRootMotion = false;
                }

                // Never cull the pose, or the worker can freeze mid-stride off-screen and pop.
                if (animator.cullingMode != AnimatorCullingMode.AlwaysAnimate)
                {
                    Undo.RecordObject(animator, "Always animate X Bot");
                    animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                }
            }

            var walk = rig.GetComponent<WorkerProceduralWalk>();
            if (walk == null) walk = Undo.AddComponent<WorkerProceduralWalk>(rig);

            var so = new SerializedObject(walk);
            var prop = so.FindProperty("rigRoot");
            if (prop != null) prop.objectReferenceValue = rig.transform;
            so.ApplyModifiedProperties();

            WeldingTrainingBuildLog.Record("Procedural walk attached to the rig.");
        }

        /// <summary>
        /// The scene's Main Camera sits at the world origin as an independent root, so it
        /// would not follow the worker. Attach a follow rig and point it at the worker.
        /// </summary>
        static void SetupFollowCamera(Scene scene, Transform worker)
        {
            Transform cam = FindInScene(scene, "Main Camera");
            if (cam == null)
            {
                WeldingTrainingBuildLog.Record("No 'Main Camera' found; skipped follow camera.");
                return;
            }

            var follow = cam.gameObject.GetComponent<WorkerFollowCamera>();
            if (follow == null) follow = Undo.AddComponent<WorkerFollowCamera>(cam.gameObject);

            var so = new SerializedObject(follow);
            var prop = so.FindProperty("target");
            if (prop != null) prop.objectReferenceValue = worker;
            so.ApplyModifiedProperties();

            WeldingTrainingBuildLog.Record("Follow camera attached to 'Main Camera' -> Worker.");
        }

        static void ClearPreviousBuild(Scene scene, Transform worker)
        {
            // Pull the gear back to Worker first, otherwise it would be destroyed with the rig.
            foreach (string gear in new[] { "Torch", "TorchNeck", "WeldingHelmet" })
            {
                Transform g = FindInScene(scene, gear);
                if (g == null) continue;

                Undo.RecordObject(g, "Unparent " + gear);
                Undo.SetTransformParent(g, worker, "Unparent " + gear);
            }

            Transform stale = FindInScene(scene, RigName);
            if (stale != null) Undo.DestroyObjectImmediate(stale.gameObject);
        }

        static void AttachGear(Transform worker, GameObject rig)
        {
            Transform head = FindBone(rig, HumanBodyBones.Head, "mixamorig:Head", "Head");
            Transform rightHand = FindBone(rig, HumanBodyBones.RightHand, "mixamorig:RightHand", "RightHand");

            if (rightHand != null)
            {
                Attach(worker, "Torch", rightHand, new Vector3(0f, 0.02f, 0.10f), Quaternion.Euler(-20f, 0f, 0f));
                Attach(worker, "TorchNeck", rightHand, new Vector3(0f, -0.04f, 0.02f), Quaternion.Euler(-20f, 0f, 0f));
            }
            else
            {
                Debug.LogWarning("[XBot] Right hand bone not found; Torch left parented to Worker.");
            }

            if (head != null) Attach(worker, "WeldingHelmet", head, new Vector3(0f, 0.02f, 0.01f), Quaternion.identity);
            else Debug.LogWarning("[XBot] Head bone not found; WeldingHelmet left parented to Worker.");
        }

        static void Attach(Transform worker, string childName, Transform newParent, Vector3 localPos, Quaternion localRot)
        {
            // Look under Worker first, then anywhere in the scene: on a re-run the gear may
            // still be parented to a bone of a previous rig.
            Transform child = FindDirectChild(worker, childName)
                            ?? FindInScene(worker.gameObject.scene, childName);
            if (child == null) return;

            Undo.SetTransformParent(child, newParent, $"Attach {childName} to {newParent.name}");
            Undo.RecordObject(child, $"Pose {childName}");
            child.localPosition = localPos;
            child.localRotation = localRot;
        }

        static void AssignHeadPivot(Transform worker, GameObject rig)
        {
            var controller = worker.GetComponent<WorkerController>();
            if (controller == null) return;

            Transform head = FindBone(rig, HumanBodyBones.Head, "mixamorig:Head", "Head");
            if (head == null) return;

            var so = new SerializedObject(controller);
            SerializedProperty prop = so.FindProperty("headPivot");
            if (prop == null) return;

            so.Update();
            prop.objectReferenceValue = head;
            so.ApplyModifiedProperties();
        }

        static Transform FindBone(GameObject root, HumanBodyBones bone, params string[] names)
        {
            var animator = root.GetComponentInChildren<Animator>(true);
            if (animator != null && animator.avatar != null && animator.avatar.isValid)
            {
                Transform t = animator.GetBoneTransform(bone);
                if (t != null) return t;
            }

            foreach (string name in names)
            {
                Transform t = FindDeep(root.transform, name);
                if (t != null) return t;
            }

            return null;
        }

        static Bounds Encapsulate(GameObject root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0) return new Bounds(root.transform.position, Vector3.one);

            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            return b;
        }

        static Transform FindInScene(Scene scene, string name)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                Transform t = FindDeep(root.transform, name);
                if (t != null) return t;
            }

            return null;
        }

        static Transform FindDirectChild(Transform parent, string name)
        {
            for (int i = 0; i < parent.childCount; i++)
            {
                Transform c = parent.GetChild(i);
                if (c.name == name) return c;
            }

            return null;
        }

        static Transform FindDeep(Transform root, string name)
        {
            if (root.name == name || root.name.EndsWith(":" + name, System.StringComparison.Ordinal)) return root;

            for (int i = 0; i < root.childCount; i++)
            {
                Transform t = FindDeep(root.GetChild(i), name);
                if (t != null) return t;
            }

            return null;
        }
    }
}
