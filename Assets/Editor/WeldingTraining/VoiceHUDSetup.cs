using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WeldingTraining.EditorTools
{
    public static class VoiceHUDSetup
    {
        [MenuItem("Tools/Welding Training/Setup Voice HUD", false, 35)]
        public static void Build()
        {
            var controller = Object.FindAnyObjectByType<VoiceHUDController>();
            if (controller == null)
            {
                var canvas = GameObject.Find("FireAlarmPromptCanvas");
                GameObject targetGo;
                if (canvas != null)
                {
                    targetGo = canvas;
                }
                else
                {
                    targetGo = new GameObject("VoiceHUD_Manager");
                    Undo.RegisterCreatedObjectUndo(targetGo, "Create Voice HUD Manager");
                }

                controller = Undo.AddComponent<VoiceHUDController>(targetGo);
                Debug.Log($"[VoiceHUDSetup] Attached VoiceHUDController to '{targetGo.name}'.");
            }
            else
            {
                Debug.Log($"[VoiceHUDSetup] VoiceHUDController already exists on '{controller.gameObject.name}'.");
            }
        }
    }
}
