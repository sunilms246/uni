using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace WeldingTraining
{
    /// <summary>
    /// Movie-style Subtitle HUD for AI Voice Integration.
    /// 
    /// Design:
    ///   - Pure text movie captions (NO boxes, NO borders, NO opaque panels).
    ///   - Centered near bottom of screen like cinematic subtitles.
    ///   - Distinct rich colors with heavy black outline for 100% legibility on any background.
    ///     • Player: Crisp Cyan (<color=#00E5FF><b>You:</b></color> "...")
    ///     • Safety AI: Vibrant Gold (<color=#FFD700><b>Safety AI:</b></color> ...)
    ///   - Minimal, borderless top-right mic status indicator.
    ///   - Hotkey 'V' to toggle mic mute / push-to-talk.
    /// </summary>
    public class VoiceHUDController : MonoBehaviour
    {
        [Header("Network Configuration")]
        [SerializeField] int listenPort = 5006;
        [SerializeField] int sendPort = 5005;
        [SerializeField] string pythonHost = "127.0.0.1";

        [Header("Subtitle Timers")]
        [SerializeField] float playerCaptionDuration = 5.0f;
        [SerializeField] float systemCaptionDuration = 7.5f;

        // UI References
        Canvas _hudCanvas;
        Text _statusText;
        Text _playerSubtitleText;
        Text _systemSubtitleText;

        // Display timers
        float _playerTimer;
        float _systemTimer;

        // Network State
        UdpClient _udpClient;
        Thread _receiveThread;
        volatile bool _isRunning;
        readonly ConcurrentQueue<string> _packetQueue = new ConcurrentQueue<string>();

        // Voice state
        string _currentVoiceState = "listening"; // listening, processing, speaking, muted
        bool _isMuted = false;

        public static VoiceHUDController Instance { get; private set; }

        void Awake()
        {
            if (Instance == null) Instance = this;
            CleanOldUI();
            EnsureMovieSubtitleHUD();
        }

        void Start()
        {
            StartNetworkListener();
            SendToPython("{\"type\": \"ping\"}");
        }

        void Update()
        {
            // Process incoming voice packets on Unity main thread
            while (_packetQueue.TryDequeue(out string json))
            {
                HandleIncomingPacket(json);
            }

            // Keyboard shortcut 'V' to toggle Mute / Voice
            var kb = Keyboard.current;
            if (kb != null && kb.vKey.wasPressedThisFrame)
            {
                ToggleMute();
            }

            // Countdown subtitle visibility
            if (_playerTimer > 0f)
            {
                _playerTimer -= Time.deltaTime;
                if (_playerTimer <= 0f && _playerSubtitleText != null)
                {
                    _playerSubtitleText.text = "";
                }
            }

            if (_systemTimer > 0f)
            {
                _systemTimer -= Time.deltaTime;
                if (_systemTimer <= 0f && _systemSubtitleText != null)
                {
                    _systemSubtitleText.text = "";
                }
            }

            UpdateStatusText();
        }

        void OnDestroy()
        {
            _isRunning = false;
            try { _udpClient?.Close(); } catch { }
            try { _receiveThread?.Abort(); } catch { }
        }

        // =========================================================================
        //  CLEANUP OLD BOXES
        // =========================================================================

        void CleanOldUI()
        {
            // Remove previous box-type containers if they exist
            string[] oldNames = { "VoiceStatusBar", "PlayerCaptionCard", "SystemCaptionCard", "VoiceSafetyHUD_Canvas" };
            foreach (var name in oldNames)
            {
                var oldObj = GameObject.Find(name);
                if (oldObj != null)
                {
                    DestroyImmediate(oldObj);
                }
            }
        }

        // =========================================================================
        //  NETWORK (UDP CLIENT)
        // =========================================================================

        void StartNetworkListener()
        {
            try
            {
                _udpClient = new UdpClient(listenPort);
                _isRunning = true;
                _receiveThread = new Thread(ReceiveThreadLoop) { IsBackground = true };
                _receiveThread.Start();
                Debug.Log($"[VoiceHUD] Listening for AI Voice Bridge on UDP port {listenPort}");
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[VoiceHUD] Failed to bind UDP port {listenPort}: {ex.Message}");
            }
        }

        void ReceiveThreadLoop()
        {
            IPEndPoint remoteEp = new IPEndPoint(IPAddress.Any, 0);
            while (_isRunning)
            {
                try
                {
                    byte[] data = _udpClient.Receive(ref remoteEp);
                    if (data != null && data.Length > 0)
                    {
                        string json = Encoding.UTF8.GetString(data);
                        _packetQueue.Enqueue(json);
                    }
                }
                catch (SocketException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[VoiceHUD] UDP error: {ex.Message}");
                }
            }
        }

        public void SendToPython(string json)
        {
            try
            {
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                using (var sender = new UdpClient())
                {
                    sender.Send(bytes, bytes.Length, pythonHost, sendPort);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[VoiceHUD] Error sending to python: {e.Message}");
            }
        }

        // =========================================================================
        //  PACKET HANDLER
        // =========================================================================

        [Serializable]
        class VoicePacket
        {
            public string type;
            public string sender;
            public string text;
            public string state;
        }

        void HandleIncomingPacket(string json)
        {
            try
            {
                VoicePacket packet = JsonUtility.FromJson<VoicePacket>(json);
                if (packet == null || string.IsNullOrEmpty(packet.type)) return;

                switch (packet.type)
                {
                    case "player_caption":
                        ShowPlayerSubtitle(packet.text);
                        break;

                    case "system_caption":
                        ShowSystemSubtitle(packet.text);
                        break;

                    case "status":
                        if (!string.IsNullOrEmpty(packet.state))
                        {
                            _currentVoiceState = packet.state;
                            _isMuted = (_currentVoiceState == "muted");
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[VoiceHUD] Failed parsing packet: {ex.Message}");
            }
        }

        // =========================================================================
        //  SUBTITLE DISPLAY (Movie Caption Style)
        // =========================================================================

        public void ShowPlayerSubtitle(string text)
        {
            if (_playerSubtitleText == null || string.IsNullOrWhiteSpace(text)) return;

            // Movie caption style: Cyan speaker tag, crisp white quoted text
            _playerSubtitleText.text = $"<color=#00E5FF><b>You:</b></color> \"{text.Trim()}\"";
            _playerTimer = playerCaptionDuration;
        }

        public void ShowSystemSubtitle(string text)
        {
            if (_systemSubtitleText == null || string.IsNullOrWhiteSpace(text)) return;

            // Movie caption style: Safety Gold speaker tag, clean bright guidance text
            _systemSubtitleText.text = $"<color=#FFD700><b>Safety AI:</b></color> {text.Trim()}";
            _systemTimer = systemCaptionDuration;
        }

        public void ToggleMute()
        {
            _isMuted = !_isMuted;
            _currentVoiceState = _isMuted ? "muted" : "listening";
            SendToPython("{\"type\": \"toggle_mute\"}");
        }

        void UpdateStatusText()
        {
            if (_statusText == null) return;

            switch (_currentVoiceState)
            {
                case "speaking":
                    _statusText.text = "<color=#33B5FF>●</color> <b>AI SPEAKING</b>  <color=#DDDDDD><size=17>[V to Mute]</size></color>";
                    break;

                case "processing":
                    _statusText.text = "<color=#FFCC00>●</color> <b>PROCESSING...</b>";
                    break;

                case "muted":
                    _statusText.text = "<color=#FF3B30>●</color> <b>MIC MUTED</b>  <color=#FFAAAA><size=17>[V to Talk]</size></color>";
                    break;

                case "listening":
                default:
                    float pulse = 0.6f + Mathf.PingPong(Time.time * 2f, 0.4f);
                    string alphaHex = ((int)(pulse * 255)).ToString("X2");
                    _statusText.text = $"<color=#00FF66{alphaHex}>●</color> <b>MIC ACTIVE</b>  <color=#DDDDDD><size=17>[V to Mute]</size></color>";
                    break;
            }
        }

        // =========================================================================
        //  DYNAMIC MOVIE CAPTION BUILDER (No boxes, No borders)
        // =========================================================================

        void EnsureMovieSubtitleHUD()
        {
            var canvasGo = GameObject.Find("MovieSubtitleCanvas");
            if (canvasGo == null)
            {
                canvasGo = new GameObject("MovieSubtitleCanvas");
                _hudCanvas = canvasGo.AddComponent<Canvas>();
                _hudCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                _hudCanvas.sortingOrder = 100;

                var scaler = canvasGo.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                scaler.matchWidthOrHeight = 0.5f;

                canvasGo.AddComponent<GraphicRaycaster>();
            }
            else
            {
                _hudCanvas = canvasGo.GetComponent<Canvas>();
            }

            Transform root = _hudCanvas.transform;

            // 1. TOP-RIGHT: Borderless Minimal Status Text (Enlarged, pure text, high contrast)
            var statusGo = new GameObject("VoiceStatusText", typeof(RectTransform), typeof(Text), typeof(Outline), typeof(Shadow));
            statusGo.transform.SetParent(root, false);
            var statusRect = statusGo.GetComponent<RectTransform>();
            statusRect.anchorMin = new Vector2(1f, 1f);
            statusRect.anchorMax = new Vector2(1f, 1f);
            statusRect.pivot = new Vector2(1f, 1f);
            statusRect.anchoredPosition = new Vector2(-35f, -25f);
            statusRect.sizeDelta = new Vector2(450f, 48f);

            _statusText = statusGo.GetComponent<Text>();
            _statusText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _statusText.fontSize = 22;
            _statusText.supportRichText = true;
            _statusText.alignment = TextAnchor.MiddleRight;
            _statusText.color = Color.white;

            var sOutline = statusGo.GetComponent<Outline>();
            sOutline.effectColor = new Color(0f, 0f, 0f, 1.0f);
            sOutline.effectDistance = new Vector2(2f, -2f);

            var sShadow = statusGo.GetComponent<Shadow>();
            sShadow.effectColor = new Color(0f, 0f, 0f, 0.9f);
            sShadow.effectDistance = new Vector2(2.5f, -2.5f);

            // 2. BOTTOM-CENTER: Subtitle Container (Transparent layout, ZERO background image/box)
            var subContainerGo = new GameObject("SubtitleContainer", typeof(RectTransform));
            subContainerGo.transform.SetParent(root, false);
            var containerRect = subContainerGo.GetComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.08f, 0.04f);
            containerRect.anchorMax = new Vector2(0.92f, 0.22f);
            containerRect.pivot = new Vector2(0.5f, 0f);
            containerRect.offsetMin = Vector2.zero;
            containerRect.offsetMax = Vector2.zero;

            // 3. Player Subtitle Line (Movie style, top line of subtitle area)
            var playerGo = new GameObject("PlayerSubtitleText", typeof(RectTransform), typeof(Text), typeof(Outline), typeof(Shadow));
            playerGo.transform.SetParent(subContainerGo.transform, false);
            var pRect = playerGo.GetComponent<RectTransform>();
            pRect.anchorMin = new Vector2(0f, 0.52f);
            pRect.anchorMax = new Vector2(1f, 1f);
            pRect.offsetMin = Vector2.zero;
            pRect.offsetMax = Vector2.zero;

            _playerSubtitleText = playerGo.GetComponent<Text>();
            _playerSubtitleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _playerSubtitleText.fontSize = 28;
            _playerSubtitleText.fontStyle = FontStyle.Bold;
            _playerSubtitleText.supportRichText = true;
            _playerSubtitleText.alignment = TextAnchor.LowerCenter;
            _playerSubtitleText.color = Color.white;
            _playerSubtitleText.text = "";

            var pOutline = playerGo.GetComponent<Outline>();
            pOutline.effectColor = new Color(0f, 0f, 0f, 0.98f);
            pOutline.effectDistance = new Vector2(2.5f, -2.5f);

            var pShadow = playerGo.GetComponent<Shadow>();
            pShadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            pShadow.effectDistance = new Vector2(3f, -3f);

            // 4. Safety AI Subtitle Line (Movie style, lower line of subtitle area)
            var sysGo = new GameObject("SystemSubtitleText", typeof(RectTransform), typeof(Text), typeof(Outline), typeof(Shadow));
            sysGo.transform.SetParent(subContainerGo.transform, false);
            var sysRect = sysGo.GetComponent<RectTransform>();
            sysRect.anchorMin = new Vector2(0f, 0f);
            sysRect.anchorMax = new Vector2(1f, 0.50f);
            sysRect.offsetMin = Vector2.zero;
            sysRect.offsetMax = Vector2.zero;

            _systemSubtitleText = sysGo.GetComponent<Text>();
            _systemSubtitleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _systemSubtitleText.fontSize = 30;
            _systemSubtitleText.fontStyle = FontStyle.Bold;
            _systemSubtitleText.supportRichText = true;
            _systemSubtitleText.alignment = TextAnchor.MiddleCenter;
            _systemSubtitleText.color = new Color(1f, 0.96f, 0.85f);
            _systemSubtitleText.text = "";

            var sysOutline = sysGo.GetComponent<Outline>();
            sysOutline.effectColor = new Color(0f, 0f, 0f, 0.98f);
            sysOutline.effectDistance = new Vector2(2.5f, -2.5f);

            var sysShadow = sysGo.GetComponent<Shadow>();
            sysShadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            sysShadow.effectDistance = new Vector2(3f, -3f);
        }
    }
}
