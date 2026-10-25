using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using WeldingTraining;

public class FireAlarmPromptSetup
{
    [MenuItem("Tools/Setup Fire Alarm Prompt")]
    public static void Setup()
    {
        var canvasGO = GameObject.Find("FireAlarmPromptCanvas");
        if (canvasGO == null)
        {
            canvasGO = new GameObject("FireAlarmPromptCanvas");
            var room = GameObject.Find("WeldingTrainingRoom");
            if (room != null) canvasGO.transform.SetParent(room.transform);
        }

        Canvas canvas = canvasGO.GetComponent<Canvas>();
        if (canvas == null) canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        GraphicRaycaster gr = canvasGO.GetComponent<GraphicRaycaster>();
        if (gr == null) canvasGO.AddComponent<GraphicRaycaster>();

        GameObject textGO = GameObject.Find("FireAlarmPromptCanvas/PromptText");
        if (textGO == null)
        {
            textGO = new GameObject("PromptText");
            textGO.transform.SetParent(canvasGO.transform);
        }

        Text txt = textGO.GetComponent<Text>();
        if (txt == null) txt = textGO.AddComponent<Text>();
        txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        txt.fontSize = 32;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.text = "Press F to stop fire alarm";

        RectTransform rt = txt.rectTransform;
        rt.anchorMin = new Vector2(0.5f, 0.2f);
        rt.anchorMax = new Vector2(0.5f, 0.2f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(400, 60);

        txt.gameObject.SetActive(false);

        FireAlarmPromptUI ui = canvasGO.GetComponent<FireAlarmPromptUI>();
        if (ui == null) ui = canvasGO.AddComponent<FireAlarmPromptUI>();

        var field = typeof(FireAlarmPromptUI).GetField("promptText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (field != null) field.SetValue(ui, txt);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        Debug.Log("[Setup] Fire alarm prompt UI created");
    }
}
