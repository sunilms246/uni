using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace WeldingTraining
{
    public enum DrillState
    {
        Pending,
        InProgress,
        Completed
    }

    /// <summary>
    /// Coordinates the sequential progression of the three emergency safety training drills:
    ///   1. Fire Outbreak (Workbench fire -> extinguish with fire extinguisher)
    ///   2. Gas Leakage (Hose pops off -> shut off cylinder valves on bottle rack)
    ///   3. Electrical Hazard (Short circuit on MCB box -> trip main breaker to isolate power)
    /// 
    /// Enforces strictly ONE emergency at a time.
    /// Displays a top-left objective checklist with green tick marks upon completion.
    /// Drives spoken AI voice instructions and cinematic captions for each step.
    /// </summary>
    public class ScenarioProgressionManager : MonoBehaviour
    {
        [Header("Drill States")]
        public DrillState fireOutbreakState = DrillState.Pending;
        public DrillState gasLeakageState = DrillState.Pending;
        public DrillState electricalHazardState = DrillState.Pending;

        [Header("Timing")]
        [SerializeField] float initialDrillDelay = 2.0f;
        [SerializeField] float delayBetweenDrills = 4.0f;

        // UI References
        Canvas _hudCanvas;
        GameObject _objectivePanelGo;
        Text _headerText;
        Text _item1Text;
        Text _item2Text;
        Text _item3Text;
        Text _completionBannerText;

        Coroutine _progressionRoutine;
        bool _initialized;

        public static ScenarioProgressionManager Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void EnsureAutoRuntimeInstance()
        {
            if (FindFirstObjectByType<ScenarioProgressionManager>() == null)
            {
                var room = GameObject.Find("WeldingTrainingRoom");
                GameObject host = room != null ? room : new GameObject("ScenarioProgressionManager");
                host.AddComponent<ScenarioProgressionManager>();
                Debug.Log("[ScenarioProgressionManager] Auto-instantiated ScenarioProgressionManager on " + host.name);
            }
        }

        void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this)
            {
                Destroy(this);
                return;
            }
        }

        void Start()
        {
            EnsureObjectiveHUD();
            StartCoroutine(StartInitialDrillDelayed());
        }

        IEnumerator StartInitialDrillDelayed()
        {
            yield return new WaitForSeconds(initialDrillDelay);
            StartScenario1_FireOutbreak();
        }

        void Update()
        {
            if (!Application.isPlaying) return;

            // Hotkey 'R' to restart all scenarios from Scenario 1
            var kb = Keyboard.current;
            if (kb != null && kb.rKey.wasPressedThisFrame)
            {
                Debug.Log("[ScenarioProgressionManager] 'R' pressed: Restarting all emergency drills from Scenario 1.");
                ResetAllScenarios();
            }

            // Pulse active item indicator
            UpdatePulseEffect();
        }

        void UpdatePulseEffect()
        {
            // Subtle pulse for active item
            float pulse = 0.7f + Mathf.PingPong(Time.time * 2.2f, 0.3f);
            string pulseHex = ((int)(pulse * 255)).ToString("X2");

            UpdateObjectiveUI(pulseHex);
        }

        // =========================================================================
        //  SCENARIO 1: FIRE OUTBREAK
        // =========================================================================

        public void StartScenario1_FireOutbreak()
        {
            fireOutbreakState = DrillState.InProgress;
            gasLeakageState = DrillState.Pending;
            electricalHazardState = DrillState.Pending;

            UpdateObjectiveUI();

            // Ensure other hazards are dormant
            if (ElectricMCBBox.Instance != null)
            {
                // MCB box must not spark yet
            }

            // Trigger fire emergency
            var fireSys = FireEmergencySystem.Instance ?? FindAnyObjectByType<FireEmergencySystem>();
            if (fireSys != null)
            {
                fireSys.TriggerEmergency();
            }

            // Speak instructions
            string speech = "Safety Training Drill started! Scenario 1: Fire Outbreak at the workbench! Grab the fire extinguisher from the West wall! Remember PASS: Pull the pin, Aim at the base of the fire, Squeeze the lever, and Sweep side to side!";
            BroadcastVoiceAndCaption(speech);

            Debug.Log("[ScenarioProgressionManager] Scenario 1 (Fire Outbreak) ACTIVE.");
        }

        public void OnFireOutbreakCompleted()
        {
            if (fireOutbreakState != DrillState.InProgress) return;

            fireOutbreakState = DrillState.Completed;
            UpdateObjectiveUI();

            string speech = "Scenario 1 complete! Fire outbreak successfully extinguished. Stand by for Scenario 2.";
            BroadcastVoiceAndCaption(speech);

            Debug.Log("[ScenarioProgressionManager] Scenario 1 (Fire Outbreak) COMPLETED with green tick mark.");

            // Transition to Scenario 2
            if (_progressionRoutine != null) StopCoroutine(_progressionRoutine);
            _progressionRoutine = StartCoroutine(TransitionToScenario2());
        }

        IEnumerator TransitionToScenario2()
        {
            yield return new WaitForSeconds(delayBetweenDrills);
            StartScenario2_GasLeakage();
        }

        // =========================================================================
        //  SCENARIO 2: GAS LEAKAGE
        // =========================================================================

        public void StartScenario2_GasLeakage()
        {
            gasLeakageState = DrillState.InProgress;
            UpdateObjectiveUI();

            // Trigger gas leak
            var gasLeak = GasLeakScenario.Instance ?? FindAnyObjectByType<GasLeakScenario>();
            if (gasLeak != null)
            {
                gasLeak.TriggerGasLeak();
            }

            string speech = "Emergency Scenario 2: High pressure gas hose detached from the torch! Toxic fuel gas leak active! Move to the gas cylinder rack and press E to shut off the cylinder valves!";
            BroadcastVoiceAndCaption(speech);

            Debug.Log("[ScenarioProgressionManager] Scenario 2 (Gas Leakage) ACTIVE.");
        }

        public void OnGasLeakCompleted()
        {
            if (gasLeakageState != DrillState.InProgress) return;

            gasLeakageState = DrillState.Completed;
            UpdateObjectiveUI();

            string speech = "Scenario 2 complete! Gas cylinder valves closed and pressure safely discharged. Stand by for Scenario 3.";
            BroadcastVoiceAndCaption(speech);

            Debug.Log("[ScenarioProgressionManager] Scenario 2 (Gas Leakage) COMPLETED with green tick mark.");

            // Transition to Scenario 3
            if (_progressionRoutine != null) StopCoroutine(_progressionRoutine);
            _progressionRoutine = StartCoroutine(TransitionToScenario3());
        }

        IEnumerator TransitionToScenario3()
        {
            yield return new WaitForSeconds(delayBetweenDrills);
            StartScenario3_ElectricalHazard();
        }

        // =========================================================================
        //  SCENARIO 3: ELECTRICAL HAZARD
        // =========================================================================

        public void StartScenario3_ElectricalHazard()
        {
            electricalHazardState = DrillState.InProgress;
            UpdateObjectiveUI();

            // Activate MCB sparks and hum
            var mcb = ElectricMCBBox.Instance ?? FindAnyObjectByType<ElectricMCBBox>();
            if (mcb != null)
            {
                mcb.ActivateHazard();
            }

            string speech = "Emergency Scenario 3: High voltage electrical short circuit detected on the distribution board! Approach the MCB panel and press E to trip the main breaker and isolate power!";
            BroadcastVoiceAndCaption(speech);

            Debug.Log("[ScenarioProgressionManager] Scenario 3 (Electrical Hazard) ACTIVE.");
        }

        public void OnElectricalHazardCompleted()
        {
            if (electricalHazardState != DrillState.InProgress) return;

            electricalHazardState = DrillState.Completed;
            UpdateObjectiveUI();

            string speech = "Scenario 3 complete! Electrical power safely isolated. Congratulations, all emergency drills are complete!";
            BroadcastVoiceAndCaption(speech);

            Debug.Log("[ScenarioProgressionManager] Scenario 3 (Electrical Hazard) COMPLETED. All drills finished!");
        }

        // =========================================================================
        //  RESET
        // =========================================================================

        public void ResetAllScenarios()
        {
            if (_progressionRoutine != null) StopCoroutine(_progressionRoutine);

            // Reset fire
            var fireSys = FireEmergencySystem.Instance ?? FindAnyObjectByType<FireEmergencySystem>();
            if (fireSys != null) fireSys.ResetEmergency();

            // Reset extinguisher
            var ext = FindAnyObjectByType<FireExtinguisherInteraction>();
            if (ext != null && ext.IsHolding) ext.PutDown();

            // Reset gas leak
            var gasLeak = GasLeakScenario.Instance ?? FindAnyObjectByType<GasLeakScenario>();
            if (gasLeak != null) gasLeak.ResetScenario();

            // Reset MCB
            var mcb = ElectricMCBBox.Instance ?? FindAnyObjectByType<ElectricMCBBox>();
            if (mcb != null) mcb.ResetDormant();

            fireOutbreakState = DrillState.Pending;
            gasLeakageState = DrillState.Pending;
            electricalHazardState = DrillState.Pending;

            UpdateObjectiveUI();

            StartCoroutine(StartInitialDrillDelayed());
        }

        void BroadcastVoiceAndCaption(string message)
        {
            var voiceHud = VoiceHUDController.Instance ?? FindAnyObjectByType<VoiceHUDController>();
            if (voiceHud != null)
            {
                voiceHud.ShowSystemSubtitle(message);
                voiceHud.SendToPython("{\"type\": \"speak\", \"text\": \"" + message.Replace("\"", "\\\"") + "\"}");
            }
        }

        // =========================================================================
        //  TOP-LEFT OBJECTIVES HUD BUILDER
        // =========================================================================

        void EnsureObjectiveHUD()
        {
            var canvasGo = GameObject.Find("MovieSubtitleCanvas");
            if (canvasGo == null)
            {
                canvasGo = GameObject.Find("FireAlarmPromptCanvas");
            }

            if (canvasGo != null)
            {
                _hudCanvas = canvasGo.GetComponent<Canvas>();
            }

            if (_hudCanvas == null)
            {
                canvasGo = new GameObject("ScenarioObjectivesCanvas");
                _hudCanvas = canvasGo.AddComponent<Canvas>();
                _hudCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                _hudCanvas.sortingOrder = 95;

                var scaler = canvasGo.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                scaler.matchWidthOrHeight = 0.5f;

                canvasGo.AddComponent<GraphicRaycaster>();
            }

            // Remove any old panel with background images if present
            var oldPanel = GameObject.Find("TopLeftObjectivesPanel");
            if (oldPanel != null) Destroy(oldPanel);

            // Create Top-Left Objective Container - ZERO BOX, ZERO BACKGROUND FILL (Pure text only)
            _objectivePanelGo = new GameObject("TopLeftObjectivesPanel", typeof(RectTransform));
            _objectivePanelGo.transform.SetParent(_hudCanvas.transform, false);

            var panelRect = _objectivePanelGo.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0f, 1f);
            panelRect.anchorMax = new Vector2(0f, 1f);
            panelRect.pivot = new Vector2(0f, 1f);
            panelRect.anchoredPosition = new Vector2(35f, -25f);
            panelRect.sizeDelta = new Vector2(640f, 230f);

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            // 1. Header Title (Enlarged fontSize 22)
            var headerGo = CreateTextElement("Header", _objectivePanelGo.transform, font, 22, TextAnchor.MiddleLeft,
                new Vector2(0f, 0f), new Vector2(620f, 32f));
            _headerText = headerGo.GetComponent<Text>();
            _headerText.text = "<b><color=#00E5FF>SAFETY DRILL OBJECTIVES</color></b>  <size=16><color=#C5D3E0>[R to Reset]</color></size>";

            // 2. Item 1: Fire Outbreak (Enlarged fontSize 21)
            var item1Go = CreateTextElement("Item1_Fire", _objectivePanelGo.transform, font, 21, TextAnchor.MiddleLeft,
                new Vector2(0f, -40f), new Vector2(620f, 32f));
            _item1Text = item1Go.GetComponent<Text>();

            // 3. Item 2: Gas Leakage (Enlarged fontSize 21)
            var item2Go = CreateTextElement("Item2_Gas", _objectivePanelGo.transform, font, 21, TextAnchor.MiddleLeft,
                new Vector2(0f, -78f), new Vector2(620f, 32f));
            _item2Text = item2Go.GetComponent<Text>();

            // 4. Item 3: Electrical Hazard (Enlarged fontSize 21)
            var item3Go = CreateTextElement("Item3_Electric", _objectivePanelGo.transform, font, 21, TextAnchor.MiddleLeft,
                new Vector2(0f, -116f), new Vector2(620f, 32f));
            _item3Text = item3Go.GetComponent<Text>();

            // 5. Completion Banner / Progress Line (Enlarged fontSize 19)
            var bannerGo = CreateTextElement("CompletionBanner", _objectivePanelGo.transform, font, 19, TextAnchor.MiddleLeft,
                new Vector2(0f, -158f), new Vector2(620f, 30f));
            _completionBannerText = bannerGo.GetComponent<Text>();

            UpdateObjectiveUI();
        }

        GameObject CreateTextElement(string name, Transform parent, Font font, int fontSize, TextAnchor alignment,
            Vector2 anchoredPos, Vector2 sizeDelta)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(Outline), typeof(Shadow));
            go.transform.SetParent(parent, false);

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = sizeDelta;

            var txt = go.GetComponent<Text>();
            txt.font = font;
            txt.fontSize = fontSize;
            txt.supportRichText = true;
            txt.alignment = alignment;
            txt.color = Color.white;

            // Deep black outline for 100% legibility over any bright/dark background
            var outline = go.GetComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 1.0f);
            outline.effectDistance = new Vector2(2f, -2f);

            // Strong black shadow
            var shadow = go.GetComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.95f);
            shadow.effectDistance = new Vector2(2.5f, -2.5f);

            return go;
        }

        public void UpdateObjectiveUI(string pulseAlpha = "FF")
        {
            if (_item1Text == null || _item2Text == null || _item3Text == null) return;

            // Item 1: Fire Outbreak
            _item1Text.text = FormatItemText("1. Fire Outbreak", fireOutbreakState, "Extinguished with PASS", pulseAlpha);

            // Item 2: Gas Leakage
            _item2Text.text = FormatItemText("2. Gas Leakage", gasLeakageState, "Cylinder Valves Isolated", pulseAlpha);

            // Item 3: Electrical Hazard
            _item3Text.text = FormatItemText("3. Electrical Hazard", electricalHazardState, "Main MCB Breaker Tripped", pulseAlpha);

            // Completion Banner
            if (_completionBannerText != null)
            {
                int completedCount = 0;
                if (fireOutbreakState == DrillState.Completed) completedCount++;
                if (gasLeakageState == DrillState.Completed) completedCount++;
                if (electricalHazardState == DrillState.Completed) completedCount++;

                if (completedCount == 3)
                {
                    _completionBannerText.text = "<color=#00FF66><b>★ ALL 3 SAFETY DRILLS COMPLETED! ★</b></color>";
                }
                else
                {
                    _completionBannerText.text = $"<color=#E0E8F0>Progress: <b><color=#00E5FF>{completedCount} / 3</color> Completed</b></color>";
                }
            }
        }

        string FormatItemText(string title, DrillState state, string successLabel, string pulseAlpha = "FF")
        {
            switch (state)
            {
                case DrillState.Completed:
                    return $"<color=#00FF66><b>✔</b></color>  <color=#00FF66><b>{title}</b></color> <color=#99FF66><size=15><b>[COMPLETED]</b></size></color>";

                case DrillState.InProgress:
                    return $"<color=#FFD700{pulseAlpha}><b>▶</b></color>  <color=#FFFF00><b>{title}</b></color> <color=#FFEB3B><size=15><b>[IN PROGRESS]</b></size></color>";

                case DrillState.Pending:
                default:
                    return $"<color=#B0BEC5>○</color>  <color=#CFD8DC><b>{title}</b></color> <color=#90A4AE><size=15>[PENDING]</size></color>";
            }
        }
    }
}
