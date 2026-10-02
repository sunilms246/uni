using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WeldingTraining.EditorTools
{
    /// <summary>
    /// Converts the welding worker from a third-person chase view to first person.
    ///
    /// The camera is parked on an empty pivot at eye height rather than on the animated
    /// <c>mixamorig:Head</c> bone. That is deliberate:
    ///   - the Animator drives the head bone every frame, so a camera parented to it would inherit
    ///     the clip's head sway and read as camera jitter;
    ///   - WorkerController writes its look pitch/yaw into <c>headPivot</c> every Update, so
    ///     pointing that field at the animated bone makes the two fight over the same transform.
    /// Pointing it at a dedicated empty gives clean mouse-look and leaves the bone to the Animator.
    ///
    /// The visible body is left in place; every material on the rig uses "Cull Back", so the camera
    /// sitting inside the head looks straight through the head geometry instead of into its interior.
    ///
    /// Menu: Tools/Welding Training/Apply First-Person Camera
    /// </summary>
    public static class FirstPersonCameraSetup
    {
        public const string Menu = "Tools/Welding Training/";

        const string WorkerName = "Worker";
        const string PivotName = "HeadPivot";
        const string CameraName = "Main Camera";

        /// <summary>Eye height above the worker origin. A 1.8 m character puts the eyes near here.</summary>
        const float EyeHeight = 1.66f;

        /// <summary>Small enough to avoid clipping the inside of the helmet, large enough to stay stable.</summary>
        const float NearClip = 0.02f;

        [MenuItem(Menu + "Apply First-Person Camera", false, 42)]
        public static void ApplyMenu()
        {
            Apply();
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("[FirstPerson] First-person camera applied.");
        }

        /// <summary>Idempotent. Safe to call when the worker or camera does not exist yet.</summary>
        public static void Apply()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded) return;

            Transform worker = FindDeep(scene, WorkerName);
            if (worker == null) return;

            Camera camera = Camera.main != null
                ? Camera.main
                : UnityEngine.Object.FindAnyObjectByType<Camera>();
            if (camera == null) return;

            Transform pivot = worker.Find(PivotName);
            if (pivot == null)
            {
                var go = new GameObject(PivotName);
                Undo.RegisterCreatedObjectUndo(go, "Create head pivot");
                Undo.SetTransformParent(go.transform, worker, "Parent head pivot");
                pivot = go.transform;
            }

            // Re-parent under Undo so the change is a single, reversible editor step.
            Undo.SetTransformParent(camera.transform, pivot, "Parent camera to head pivot");
            pivot.localPosition = new Vector3(0f, EyeHeight, 0f);
            pivot.localRotation = Quaternion.identity;
            camera.transform.localPosition = Vector3.zero;
            camera.transform.localRotation = Quaternion.identity;
            camera.nearClipPlane = NearClip;

            // The third-person rig drives the camera transform itself in LateUpdate; in first
            // person that would fight the pivot we just set up.
            foreach (var follow in camera.GetComponents<WorkerFollowCamera>())
                follow.enabled = false;

            PointControllerPivotAtPivot(worker, pivot);

            WeldingTrainingBuildLog.Record(
                $"First-person camera: '{camera.name}' parented to '{pivot.name}' at {EyeHeight:F2}m, " +
                $"nearClip={NearClip}, WorkerFollowCamera disabled.");
        }

        /// <summary>
        /// Points WorkerController.headPivot at the empty. The Mouse-look yaw/pitch is then applied
        /// to the pivot instead of to the Animator-driven head bone.
        /// </summary>
        static void PointControllerPivotAtPivot(Transform worker, Transform pivot)
        {
            WorkerController controller = worker.GetComponent<WorkerController>();
            if (controller == null) return;

            var field = typeof(WorkerController).GetField(
                "headPivot",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field == null) return;
            if (field.GetValue(controller) as Transform == pivot) return;

            Undo.RecordObject(controller, "Assign head pivot");
            field.SetValue(controller, pivot);
            EditorUtility.SetDirty(controller);
        }

        /// <summary>
        /// Restores the third-person chase camera: the camera goes back to the pivot, the follow rig
        /// is re-enabled, and WorkerController points at the animated head bone again.
        /// </summary>
        [MenuItem(Menu + "Restore Third-Person Camera", false, 43)]
        public static void RestoreThirdPerson()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded) return;

            Transform worker = FindDeep(scene, WorkerName);
            Camera camera = Camera.main != null
                ? Camera.main
                : UnityEngine.Object.FindAnyObjectByType<Camera>();
            if (worker == null || camera == null) return;

            Transform pivot = worker.Find(PivotName);
            if (pivot == null) return;

            Undo.SetTransformParent(camera.transform, pivot, "Restore camera parent");
            camera.transform.localPosition = new Vector3(0f, 0.84f, -3.22f);

            foreach (var follow in camera.GetComponents<WorkerFollowCamera>())
                follow.enabled = true;

            // Hand the look pivot back to the animated head bone the way the original build did.
            Transform headBone = worker.Find(RigName + "/mixamorig:Hips/mixamorig:Spine/mixamorig:Spine1/mixamorig:Spine2/mixamorig:Spine/mixamorig:Head");
            WorkerController controller = worker.GetComponent<WorkerController>();
            var field = typeof(WorkerController).GetField(
                "headPivot",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            if (controller != null && field != null && headBone != null)
            {
                Undo.RecordObject(controller, "Restore head pivot");
                field.SetValue(controller, headBone);
                EditorUtility.SetDirty(controller);
            }

            WeldingTrainingBuildLog.Record("Third-person camera restored.");
        }

        const string RigName = "Worker_XBot";

        static Transform FindDeep(Scene scene, string name)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                Transform found = FindDeep(root.transform, name);
                if (found != null) return found;
            }
            return null;
        }

        static Transform FindDeep(Transform root, string name)
        {
            if (root.name == name) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform found = FindDeep(root.GetChild(i), name);
                if (found != null) return found;
            }
            return null;
        }
    }
}