using System.IO;
using UnityEditor;
using UnityEngine;

namespace WeldingTraining.EditorTools
{
    /// <summary>
    /// Configures every animation FBX dropped into <c>Assets/Characters/Animations/</c> so it
    /// retargets onto the Mixamo worker Avatar and loops correctly.
    ///
    /// The user only has to download the clips from Mixamo and copy the FBX files into that
    /// folder; import settings are handled here on the next asset refresh:
    ///   - Rig          : Humanoid, Avatar copied from "X Bot.fbx"
    ///   - Loop         : On for all three clips
    ///   - Root motion  : left in the clip but ignored (Animator.applyRootMotion = false), so the
    ///                    CharacterController stays the single source of movement
    ///
    /// Menu: Tools/Welding Training/Configure Animation FBX (Re-import)
    /// </summary>
    public static class MixamoAnimationImporter
    {
        const string Menu = "Tools/Welding Training/";
        const string ClipFolder = "Assets/Characters/Animations";
        const string SourceAvatarPath = "Assets/Characters/X Bot.fbx";

        [MenuItem(Menu + "Configure Animation FBX (Re-import)", false, 41)]
        public static void ConfigureMenu()
        {
            int count = ConfigureAll();
            Debug.Log($"[MixamoAnim] Configured {count} animation FBX file(s) in {ClipFolder}.");
        }

        /// <summary>Configures every animation FBX in the clip folder. Returns how many were touched.</summary>
        public static int ConfigureAll()
        {
            if (!AssetDatabase.IsValidFolder(ClipFolder)) return 0;

            Avatar avatar = LoadSourceAvatar();
            if (avatar == null)
            {
                WeldingTrainingBuildLog.Record("Animation import skipped: source avatar not found at " + SourceAvatarPath);
                return 0;
            }

            string[] guids = AssetDatabase.FindAssets("t:Model", new[] { ClipFolder });
            int touched = 0;

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetImporter.GetAtPath(path) is ModelImporter importer && Configure(importer, avatar))
                {
                    touched++;
                }
            }

            if (touched > 0)
            {
                AssetDatabase.SaveAssets();
                PlayerAnimatorBuilder.Build();
                PlayerAnimatorBuilder.ApplyToScene();
            }

            return touched;
        }

        /// <summary>Applies the import settings to a single FBX. Returns true if anything changed.</summary>
        static bool Configure(ModelImporter importer, Avatar avatar)
        {
            bool dirty = false;

            if (importer.animationType != ModelImporterAnimationType.Human)
            {
                importer.animationType = ModelImporterAnimationType.Human;
                dirty = true;
            }

            // Retarget onto the character's own Avatar rather than creating a new one, so bone
            // mapping stays consistent between the model and every animation.
            if (importer.avatarSetup != ModelImporterAvatarSetup.CopyFromOther || importer.sourceAvatar != avatar)
            {
                importer.avatarSetup = ModelImporterAvatarSetup.CopyFromOther;
                importer.sourceAvatar = avatar;
                dirty = true;
            }

            importer.importAnimation = true;

            ModelImporterClipAnimation[] defaults = importer.defaultClipAnimations;
            if (defaults.Length > 0)
            {
                var clips = new ModelImporterClipAnimation[defaults.Length];

                // Mixamo names the clip inside every "without skin" download "mixamo.com", which is
                // useless in the Animator window. A single-clip FBX is renamed after its file so the
                // clip is identifiable (and so PlayerAnimatorBuilder can match it by name).
                bool singleClip = defaults.Length == 1;
                string desiredName = Path.GetFileNameWithoutExtension(importer.assetPath);

                for (int i = 0; i < defaults.Length; i++)
                {
                    clips[i] = defaults[i];

                    if (singleClip && !string.IsNullOrEmpty(desiredName) && clips[i].name != desiredName)
                    {
                        clips[i].name = desiredName;
                        dirty = true;
                    }

                    // Idle/Walk/Run are all cycle animations, so all three loop.
                    if (!clips[i].loopTime)
                    {
                        clips[i].loopTime = true;
                        dirty = true;
                    }

                    // In-place clips: leave "Bake Into Pose" off for the root channels. The root
                    // data stays in the clip but Animator.applyRootMotion = false discards it,
                    // which is what lets the CharacterController drive the position.
                    if (clips[i].lockRootRotation || clips[i].lockRootHeightY || clips[i].lockRootPositionXZ)
                    {
                        clips[i].lockRootRotation = false;
                        clips[i].lockRootHeightY = false;
                        clips[i].lockRootPositionXZ = false;
                        dirty = true;
                    }
                }

                importer.clipAnimations = clips;
            }

            if (dirty)
            {
                importer.SaveAndReimport();
                WeldingTrainingBuildLog.Record("Configured animation FBX: " + importer.assetPath);
            }

            return dirty;
        }

        static Avatar LoadSourceAvatar()
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(SourceAvatarPath);
            if (model == null) return null;

            // The Avatar is a sub-asset of the FBX, not a component on the prefab.
            foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(SourceAvatarPath))
            {
                if (o is Avatar a && a.isValid) return a;
            }

            var animator = model.GetComponentInChildren<Animator>(true);
            return animator != null ? animator.avatar : null;
        }
    }
}
