using UnityEditor;
using UnityEngine;

namespace WeldingTraining.EditorTools
{
    public static class ScenarioProgressionSetup
    {
        [MenuItem("Tools/Welding Training/Setup Scenario Progression Manager", false, 37)]
        public static void Build()
        {
            var manager = Object.FindAnyObjectByType<ScenarioProgressionManager>();
            if (manager == null)
            {
                var room = GameObject.Find("WeldingTrainingRoom");
                GameObject targetGo = room != null ? room : new GameObject("ScenarioProgressionManager");
                Undo.RegisterCreatedObjectUndo(targetGo, "Create Scenario Progression Manager");
                manager = Undo.AddComponent<ScenarioProgressionManager>(targetGo);
                Debug.Log($"[ScenarioProgressionSetup] Attached ScenarioProgressionManager to '{targetGo.name}'.");
            }
            else
            {
                Debug.Log($"[ScenarioProgressionSetup] ScenarioProgressionManager already exists on '{manager.gameObject.name}'.");
            }
        }

        [MenuItem("Tools/Welding Training/Reset All Drills (Start Scenario 1)", false, 50)]
        public static void ResetAllDrills()
        {
            if (!EditorApplication.isPlaying)
            {
                Debug.LogWarning("[ScenarioProgressionSetup] Enter Play mode to run or reset the drills.");
                return;
            }

            if (ScenarioProgressionManager.Instance != null)
            {
                ScenarioProgressionManager.Instance.ResetAllScenarios();
                Debug.Log("[ScenarioProgressionSetup] All scenarios reset to Scenario 1.");
            }
        }
    }
}
