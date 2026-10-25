using UnityEngine;
using UnityEngine.UI;

namespace WeldingTraining
{
    public class FireAlarmPromptUI : MonoBehaviour
    {
        [SerializeField] Text promptText;
        [SerializeField] string defaultPromptMessage = "Press F to stop fire alarm";
        
        public static FireAlarmPromptUI Instance { get; private set; }
        
        void Awake()
        {
            Instance = this;
            if (promptText == null)
                promptText = GetComponentInChildren<Text>(true); // include inactive
            HidePrompt();
        }
        
        public void ShowPrompt(string message = null)
        {
            if (promptText != null)
            {
                promptText.text = message ?? defaultPromptMessage;
                promptText.gameObject.SetActive(true);
                UnityEngine.Debug.Log($"FireAlarmPromptUI.ShowPrompt: '{promptText.text}' active={promptText.gameObject.activeSelf}");
            }
            else
            {
                UnityEngine.Debug.LogWarning("FireAlarmPromptUI.ShowPrompt: promptText is null!");
            }
        }
        
        public void HidePrompt()
        {
            if (promptText != null)
                promptText.gameObject.SetActive(false);
        }
    }
}
