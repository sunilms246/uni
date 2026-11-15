using UnityEditor;
using UnityEngine;

namespace WeldingTraining.EditorTools
{
    public static class GasLeakSetup
    {
        [MenuItem("Tools/Welding Training/Setup Gas Leak Scenario", false, 36)]
        public static void Build()
        {
            var scenario = Object.FindAnyObjectByType<GasLeakScenario>();
            if (scenario == null)
            {
                var room = GameObject.Find("WeldingTrainingRoom");
                GameObject targetGo = room != null ? room : GameObject.Find("GasBottleRack");
                if (targetGo == null)
                {
                    targetGo = new GameObject("GasLeak_Manager");
                    Undo.RegisterCreatedObjectUndo(targetGo, "Create Gas Leak Manager");
                }

                scenario = Undo.AddComponent<GasLeakScenario>(targetGo);
                Debug.Log($"[GasLeakSetup] Attached GasLeakScenario to '{targetGo.name}'.");
            }
            else
            {
                Debug.Log($"[GasLeakSetup] GasLeakScenario already exists on '{scenario.gameObject.name}'.");
            }
        }
    }
}
