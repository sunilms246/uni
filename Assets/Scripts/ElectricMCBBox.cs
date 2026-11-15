using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace WeldingTraining
{
    /// <summary>
    /// Controls an industrial wall-mounted MCB (Miniature Circuit Breaker) distribution board
    /// that experiences intermittent electrical faults, erratic spark bursts, flashing arc light,
    /// and directional 3D audio crackles and snaps audible throughout the room.
    /// 
    /// Now fully interactable:
    ///   - Approach and press 'E' to isolate power (trips main switch, cuts all sparks/hum, sets LED to green).
    ///   - Press 'E' again to reset MCB and re-energize the circuit.
    /// </summary>
    [SelectionBase]
    public class ElectricMCBBox : MonoBehaviour
    {
        [Header("Spark Timing (Seconds)")]
        [Tooltip("Minimum time between random spark discharge events.")]
        [SerializeField] float minInterval = 2.2f;

        [Tooltip("Maximum time between random spark discharge events.")]
        [SerializeField] float maxInterval = 5.8f;

        [Header("Spark Light")]
        [Tooltip("Point light representing the electrical arc flash.")]
        [SerializeField] Light sparkLight;
        [SerializeField] float maxLightIntensity = 6.5f;
        [SerializeField] Color sparkLightColor = new Color(0.65f, 0.88f, 1.0f);

        [Header("Particles")]
        [SerializeField] ParticleSystem sparkParticles;
        [SerializeField] ParticleSystem smokeParticles;

        [Header("Indicators")]
        [SerializeField] Renderer faultLed;
        [SerializeField] Color ledFaultColor = new Color(1.0f, 0.08f, 0.05f);

        [Header("Audio")]
        [SerializeField] AudioSource sparkAudio;
        [SerializeField] AudioSource ambientHumAudio;

        [Header("Shock Hazard")]
        [Tooltip("Distance at which getting too close during a spark warns the player.")]
        [SerializeField] float hazardRange = 1.1f;
        [SerializeField] string hazardWarning = "DANGER: High Voltage Electrical Arc! Keep clear.";

        [Header("Interaction")]
        [Tooltip("Proximity range to interact with the MCB isolation switch.")]
        [SerializeField] float interactionRange = 2.2f;
        [SerializeField] string isolatePrompt = "Press E to isolate power (trip main breaker)";
        [SerializeField] string resetPrompt = "Press E to reset MCB breaker (restore power)";

        // Runtime state
        float _nextSparkTimer;
        bool _isDischarging;
        bool _isIsolated;
        bool _hazardActive;
        bool _wasInInteractRange;
        Transform _mainIsoHandle;
        Transform _faultMcbToggle;
        AudioClip[] _sparkClips;
        AudioClip _mainsHumClip;
        AudioClip _switchTripClip;
        AudioClip _switchResetClip;
        Transform _playerCamera;
        Transform _worker;
        Coroutine _flickerRoutine;
        Material _faultLedMatInstance;
        static readonly Color LedSafeColor = new Color(0.12f, 0.95f, 0.25f);

        public bool IsIsolated => _isIsolated;
        public bool IsHazardActive => _hazardActive;
        public static ElectricMCBBox Instance { get; private set; }

        void Awake()
        {
            if (Instance == null) Instance = this;
            EnsureReferences();
            GenerateAudioClips();
            SetupAudioSources();
            ResetTimer();
        }

        void Start()
        {
            ResolvePlayer();

            if (ambientHumAudio != null && _mainsHumClip != null)
            {
                ambientHumAudio.clip = _mainsHumClip;
                ambientHumAudio.loop = true;
                ambientHumAudio.volume = 0.22f;
                // Starts quiet until Scenario 3 activates
                ambientHumAudio.Stop();
            }

            if (sparkLight != null)
            {
                sparkLight.enabled = false;
                sparkLight.intensity = 0f;
            }
        }

        /// <summary>
        /// Activates the electrical hazard (Scenario 3): sparks, hum, flashing arc.
        /// </summary>
        public void ActivateHazard()
        {
            _hazardActive = true;
            _isIsolated = false;

            if (ambientHumAudio != null && _mainsHumClip != null && !ambientHumAudio.isPlaying)
            {
                ambientHumAudio.Play();
            }

            ResetTimer();
            TriggerRandomSpark();
            Debug.Log("[ElectricMCBBox] Electrical Hazard Activated for Scenario 3!");
        }

        /// <summary>
        /// Resets the MCB box to dormant state.
        /// </summary>
        public void ResetDormant()
        {
            _hazardActive = false;
            _isIsolated = false;
            _isDischarging = false;
            StopAllCoroutines();

            if (ambientHumAudio != null && ambientHumAudio.isPlaying) ambientHumAudio.Stop();
            if (sparkParticles != null) { sparkParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); sparkParticles.Clear(true); }
            if (smokeParticles != null) smokeParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (sparkLight != null) { sparkLight.enabled = false; sparkLight.intensity = 0f; }

            if (_mainIsoHandle != null) _mainIsoHandle.localPosition = new Vector3(0f, 0.018f, 0.03f);
            if (_faultMcbToggle != null) _faultMcbToggle.localPosition = new Vector3(0f, 0.015f, 0.028f);

            ResetTimer();
        }

        void Update()
        {
            if (!Application.isPlaying) return;

            // Handle player proximity interaction (Press E to isolate / reset)
            HandleInteraction();

            // Pulse the fault indicator LED if energized, or hold steady green if isolated
            UpdateFaultLed();

            // Sparks ONLY occur if the hazard is actively enabled (Scenario 3) and not isolated
            if (!_hazardActive || _isIsolated) return;

            // Count down to next random electrical discharge
            _nextSparkTimer -= Time.deltaTime;
            if (_nextSparkTimer <= 0f && !_isDischarging)
            {
                TriggerRandomSpark();
                ResetTimer();
            }
        }

        void HandleInteraction()
        {
            ResolvePlayer();
            if (_worker == null) return;

            float dist = Vector3.Distance(_worker.position, transform.position);
            bool inRange = dist <= interactionRange;

            // Directional check: player looking generally towards the box
            if (inRange && _playerCamera != null)
            {
                Vector3 toBox = (transform.position - _playerCamera.position).normalized;
                float angle = Vector3.Angle(_playerCamera.forward, toBox);
                if (angle > 75f) inRange = false;
            }

            if (inRange)
            {
                string prompt = _isIsolated ? resetPrompt : isolatePrompt;
                if (!_wasInInteractRange)
                {
                    if (FireAlarmPromptUI.Instance != null)
                        FireAlarmPromptUI.Instance.ShowPrompt(prompt);
                    _wasInInteractRange = true;
                }
                else
                {
                    if (FireAlarmPromptUI.Instance != null)
                        FireAlarmPromptUI.Instance.ShowPrompt(prompt);
                }

                var kb = Keyboard.current;
                if (kb != null && kb.eKey.wasPressedThisFrame)
                {
                    ToggleIsolation();
                }
            }
            else
            {
                if (_wasInInteractRange)
                {
                    if (FireAlarmPromptUI.Instance != null)
                        FireAlarmPromptUI.Instance.HidePrompt();
                    _wasInInteractRange = false;
                }
            }
        }

        /// <summary>
        /// Toggles electrical power isolation: trips or resets the main MCB breaker.
        /// </summary>
        public void ToggleIsolation()
        {
            _isIsolated = !_isIsolated;

            if (_isIsolated)
            {
                // Isolate power
                _isDischarging = false;
                StopAllCoroutines();

                if (sparkParticles != null)
                {
                    sparkParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    sparkParticles.Clear(true);
                }
                if (smokeParticles != null)
                {
                    smokeParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    smokeParticles.Clear(true);
                }
                if (sparkLight != null)
                {
                    sparkLight.intensity = 0f;
                    sparkLight.enabled = false;
                }
                if (ambientHumAudio != null && ambientHumAudio.isPlaying)
                {
                    ambientHumAudio.Stop();
                }

                // Snap switch handles down to open/off position
                if (_mainIsoHandle != null)
                    _mainIsoHandle.localPosition = new Vector3(0f, -0.018f, 0.03f);
                if (_faultMcbToggle != null)
                    _faultMcbToggle.localPosition = new Vector3(0f, -0.015f, 0.028f);

                PlaySwitchSound(_switchTripClip);

                string msg = "Power isolated! Main MCB breaker tripped. Electrical hazard safe.";
                if (FireAlarmPromptUI.Instance != null)
                    FireAlarmPromptUI.Instance.ShowPrompt(resetPrompt);

                var voiceHud = VoiceHUDController.Instance ?? FindAnyObjectByType<VoiceHUDController>();
                if (voiceHud != null)
                {
                    voiceHud.ShowSystemSubtitle(msg);
                    voiceHud.SendToPython("{\"type\": \"speak\", \"text\": \"" + msg + "\"}");
                }

                Debug.Log("[ElectricMCBBox] Power isolated successfully. Breaker tripped.");

                // Notify Scenario Progression Manager
                if (ScenarioProgressionManager.Instance != null)
                {
                    ScenarioProgressionManager.Instance.OnElectricalHazardCompleted();
                }
            }
            else
            {
                // Reset MCB / restore power
                if (_mainIsoHandle != null)
                    _mainIsoHandle.localPosition = new Vector3(0f, 0.018f, 0.03f);
                if (_faultMcbToggle != null)
                    _faultMcbToggle.localPosition = new Vector3(0f, 0.015f, 0.028f);

                PlaySwitchSound(_switchResetClip);

                if (ambientHumAudio != null && _mainsHumClip != null)
                {
                    ambientHumAudio.Play();
                }

                ResetTimer();

                string msg = "MCB breaker reset. Electrical circuit re-energized.";
                if (FireAlarmPromptUI.Instance != null)
                    FireAlarmPromptUI.Instance.ShowPrompt(isolatePrompt);

                var voiceHud = VoiceHUDController.Instance ?? FindAnyObjectByType<VoiceHUDController>();
                if (voiceHud != null)
                {
                    voiceHud.ShowSystemSubtitle(msg);
                    voiceHud.SendToPython("{\"type\": \"speak\", \"text\": \"" + msg + "\"}");
                }

                Debug.Log("[ElectricMCBBox] MCB breaker reset. Power restored.");
            }
        }

        void PlaySwitchSound(AudioClip clip)
        {
            if (clip == null)
            {
                GenerateAudioClips();
                clip = _switchTripClip;
            }
            if (clip == null) return;
            if (sparkAudio != null)
            {
                sparkAudio.PlayOneShot(clip, 0.95f);
            }
            else
            {
                AudioSource.PlayClipAtPoint(clip, transform.position, 1.0f);
            }
        }

        void ResetTimer()
        {
            _nextSparkTimer = Random.Range(minInterval, maxInterval);
        }

        void UpdateFaultLed()
        {
            if (faultLed == null) return;

            if (_faultLedMatInstance == null && faultLed.sharedMaterial != null)
            {
                _faultLedMatInstance = faultLed.material;
            }

            if (_faultLedMatInstance != null)
            {
                if (_isIsolated)
                {
                    // Steady green safe light when power is isolated
                    _faultLedMatInstance.SetColor("_BaseColor", LedSafeColor);
                    if (_faultLedMatInstance.HasProperty("_EmissionColor"))
                    {
                        _faultLedMatInstance.SetColor("_EmissionColor", LedSafeColor * 1.8f);
                    }
                }
                else
                {
                    // Unsteady pulsing rhythm with occasional jitter
                    float pulse = 0.4f + Mathf.PingPong(Time.time * 2.8f, 0.6f);
                    if (Random.value < 0.03f) pulse *= 0.2f; // random flicker dip

                    Color emissive = ledFaultColor * (pulse * 2.5f);
                    _faultLedMatInstance.SetColor("_BaseColor", ledFaultColor);
                    if (_faultLedMatInstance.HasProperty("_EmissionColor"))
                    {
                        _faultLedMatInstance.SetColor("_EmissionColor", emissive);
                    }
                }
            }
        }

        /// <summary>
        /// Initiates a random electrical spark event (single snap, multi-arc burst, or heavy discharge).
        /// </summary>
        public void TriggerRandomSpark()
        {
            if (!gameObject.activeInHierarchy) return;

            int eventType = Random.Range(0, 3);
            StartCoroutine(SparkRoutine(eventType));
        }

        IEnumerator SparkRoutine(int eventType)
        {
            _isDischarging = true;

            switch (eventType)
            {
                case 0:
                    // Sharp sudden snap (quick single arc)
                    EmitSparkBurst(Random.Range(8, 14), 6.5f);
                    PlaySparkSound(0);
                    yield return FlashLight(0.06f, maxLightIntensity * 0.8f);
                    break;

                case 1:
                    // Multi-strike sputtering arc (2-3 rapid pops)
                    PlaySparkSound(1);
                    int pops = Random.Range(2, 4);
                    for (int i = 0; i < pops; i++)
                    {
                        EmitSparkBurst(Random.Range(10, 18), 7.5f);
                        yield return FlashLight(Random.Range(0.04f, 0.08f), maxLightIntensity);
                        yield return new WaitForSeconds(Random.Range(0.03f, 0.07f));
                    }
                    break;

                case 2:
                default:
                    // Heavy electrical discharge with smoke wisp
                    EmitSparkBurst(Random.Range(20, 35), 9.0f);
                    if (smokeParticles != null) smokeParticles.Emit(Random.Range(3, 6));
                    PlaySparkSound(2);
                    yield return FlashLight(0.14f, maxLightIntensity * 1.25f);
                    break;
            }

            CheckPlayerHazardDistance();

            _isDischarging = false;
        }

        void EmitSparkBurst(int count, float speed)
        {
            if (sparkParticles == null) return;
            sparkParticles.Emit(count);
        }

        void PlaySparkSound(int clipIndex)
        {
            if (sparkAudio == null) return;
            if (_sparkClips == null || _sparkClips.Length == 0 || _sparkClips[0] == null)
            {
                GenerateAudioClips();
            }

            int index = Mathf.Clamp(clipIndex, 0, _sparkClips.Length - 1);
            if (_sparkClips[index] != null)
            {
                sparkAudio.pitch = Random.Range(0.92f, 1.12f);
                sparkAudio.PlayOneShot(_sparkClips[index], Random.Range(0.85f, 1.0f));
            }
        }

        IEnumerator FlashLight(float duration, float targetIntensity)
        {
            if (sparkLight == null) yield break;

            sparkLight.enabled = true;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                // High-frequency stochastic flicker
                float flicker = Random.Range(0.6f, 1.3f);
                sparkLight.intensity = targetIntensity * flicker;
                yield return null;
            }

            sparkLight.intensity = 0f;
            sparkLight.enabled = false;
        }

        void CheckPlayerHazardDistance()
        {
            ResolvePlayer();
            if (_worker == null) return;

            float dist = Vector3.Distance(_worker.position, transform.position);
            if (dist <= hazardRange)
            {
                if (FireAlarmPromptUI.Instance != null)
                {
                    FireAlarmPromptUI.Instance.ShowPrompt(hazardWarning);
                    StartCoroutine(HideHazardWarningDelayed(2.5f));
                }
            }
        }

        IEnumerator HideHazardWarningDelayed(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (FireAlarmPromptUI.Instance != null && !_isDischarging)
            {
                FireAlarmPromptUI.Instance.HidePrompt();
            }
        }

        void ResolvePlayer()
        {
            if (_worker == null)
            {
                var w = GameObject.Find("Worker");
                if (w != null) _worker = w.transform;
            }

            if (_playerCamera == null && Camera.main != null)
            {
                _playerCamera = Camera.main.transform;
            }
        }

        void EnsureReferences()
        {
            if (sparkLight == null)
            {
                sparkLight = GetComponentInChildren<Light>();
                if (sparkLight == null)
                {
                    var lightGo = new GameObject("SparkLight");
                    lightGo.transform.SetParent(transform, false);
                    lightGo.transform.localPosition = new Vector3(0.06f, 0.12f, 0.08f);
                    sparkLight = lightGo.AddComponent<Light>();
                    sparkLight.type = LightType.Point;
                    sparkLight.color = sparkLightColor;
                    sparkLight.range = 4.8f;
                    sparkLight.intensity = 0f;
                    sparkLight.shadows = LightShadows.None;
                    sparkLight.enabled = false;
                }
            }

            if (sparkParticles == null)
            {
                var ps = transform.Find("FaultSparkPoint/SparkParticles");
                if (ps != null) sparkParticles = ps.GetComponent<ParticleSystem>();
            }

            if (smokeParticles == null)
            {
                var sm = transform.Find("FaultSparkPoint/SmokeParticles");
                if (sm != null) smokeParticles = sm.GetComponent<ParticleSystem>();
            }

            if (sparkAudio == null)
            {
                sparkAudio = GetComponent<AudioSource>();
                if (sparkAudio == null)
                    sparkAudio = gameObject.AddComponent<AudioSource>();
            }

            if (ambientHumAudio == null)
            {
                var humGo = transform.Find("MainsHumAudio");
                if (humGo != null) ambientHumAudio = humGo.GetComponent<AudioSource>();
                else
                {
                    var go = new GameObject("MainsHumAudio");
                    go.transform.SetParent(transform, false);
                    ambientHumAudio = go.AddComponent<AudioSource>();
                }
            }

            if (_mainIsoHandle == null)
            {
                _mainIsoHandle = transform.Find("Interior/Main_Isolator/ToggleHandle");
            }

            if (_faultMcbToggle == null)
            {
                _faultMcbToggle = transform.Find("Interior/MCB_Switch_5/Toggle");
            }
        }

        void SetupAudioSources()
        {
            if (sparkAudio != null)
            {
                sparkAudio.playOnAwake = false;
                sparkAudio.loop = false;
                sparkAudio.spatialBlend = 1.0f; // full 3D spatial audio
                sparkAudio.rolloffMode = AudioRolloffMode.Linear;
                sparkAudio.minDistance = 1.8f;
                sparkAudio.maxDistance = 20.0f;
                sparkAudio.dopplerLevel = 0f;
            }

            if (ambientHumAudio != null)
            {
                ambientHumAudio.playOnAwake = false;
                ambientHumAudio.loop = true;
                ambientHumAudio.spatialBlend = 1.0f;
                ambientHumAudio.rolloffMode = AudioRolloffMode.Linear;
                ambientHumAudio.minDistance = 0.8f;
                ambientHumAudio.maxDistance = 6.0f;
                ambientHumAudio.dopplerLevel = 0f;
            }
        }

        void GenerateAudioClips()
        {
            _sparkClips = new AudioClip[3];
            _sparkClips[0] = SynthesizeSparkSnapClip();
            _sparkClips[1] = SynthesizeSparkArcClip();
            _sparkClips[2] = SynthesizeHeavyZapClip();
            _mainsHumClip = SynthesizeMainsHumClip();
            _switchTripClip = SynthesizeSwitchClip(true);
            _switchResetClip = SynthesizeSwitchClip(false);
        }

        /// <summary>Crisp high-voltage impulse snap.</summary>
        AudioClip SynthesizeSparkSnapClip()
        {
            int sampleRate = 44100;
            float duration = 0.18f;
            int numSamples = (int)(sampleRate * duration);
            float[] samples = new float[numSamples];
            var rand = new System.Random(101);

            for (int i = 0; i < numSamples; i++)
            {
                float t = (float)i / sampleRate;
                float decay = Mathf.Exp(-t * 36f);
                float white = ((float)rand.NextDouble() * 2f - 1f);
                float crack = white * decay;
                float ring = Mathf.Sin(2f * Mathf.PI * 1800f * t) * Mathf.Exp(-t * 70f) * 0.45f;
                samples[i] = Mathf.Clamp(crack * 0.9f + ring, -1f, 1f);
            }

            var clip = AudioClip.Create("SparkSnap", numSamples, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        /// <summary>Sputtering electrical arc with 100Hz mains modulation.</summary>
        AudioClip SynthesizeSparkArcClip()
        {
            int sampleRate = 44100;
            float duration = 0.32f;
            int numSamples = (int)(sampleRate * duration);
            float[] samples = new float[numSamples];
            var rand = new System.Random(202);

            for (int i = 0; i < numSamples; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Sin(Mathf.Clamp01(t / duration) * Mathf.PI);
                float white = ((float)rand.NextDouble() * 2f - 1f);
                float buzz100 = Mathf.Sin(2f * Mathf.PI * 100f * t);
                float buzz200 = Mathf.Sin(2f * Mathf.PI * 250f * t) * 0.5f;

                // Erratic contact chatter
                float microZap = (rand.NextDouble() > 0.88) ? ((float)rand.NextDouble() * 1.4f) : 0f;
                float combined = (white * 0.6f + (buzz100 + buzz200) * 0.4f + microZap) * envelope;
                samples[i] = Mathf.Clamp(combined, -1f, 1f);
            }

            var clip = AudioClip.Create("SparkArc", numSamples, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        /// <summary>Loud, heavy explosive electrical pop / contact flash.</summary>
        AudioClip SynthesizeHeavyZapClip()
        {
            int sampleRate = 44100;
            float duration = 0.42f;
            int numSamples = (int)(sampleRate * duration);
            float[] samples = new float[numSamples];
            var rand = new System.Random(303);

            for (int i = 0; i < numSamples; i++)
            {
                float t = (float)i / sampleRate;
                float popDecay = Mathf.Exp(-t * 22f);
                float white = ((float)rand.NextDouble() * 2f - 1f);
                float lowBoom = Mathf.Sin(2f * Mathf.PI * 65f * t) * Mathf.Exp(-t * 12f) * 0.7f;
                float hiss = white * Mathf.Exp(-t * 18f) * 0.8f;

                float microCrackles = 0f;
                if (t > 0.05f && t < 0.28f && rand.NextDouble() > 0.90)
                {
                    microCrackles = ((float)rand.NextDouble() * 2f - 1f) * 0.5f;
                }

                samples[i] = Mathf.Clamp(popDecay * (lowBoom + hiss) + microCrackles, -1f, 1f);
            }

            var clip = AudioClip.Create("HeavyZap", numSamples, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        /// <summary>Low-frequency 50Hz electrical transformer mains hum.</summary>
        AudioClip SynthesizeMainsHumClip()
        {
            int sampleRate = 22050;
            float duration = 1.0f; // loopable
            int numSamples = (int)(sampleRate * duration);
            float[] samples = new float[numSamples];

            for (int i = 0; i < numSamples; i++)
            {
                float t = (float)i / sampleRate;
                // 50Hz fundamental + 100Hz second harmonic + 150Hz third harmonic
                float hum = Mathf.Sin(2f * Mathf.PI * 50f * t) * 0.55f
                          + Mathf.Sin(2f * Mathf.PI * 100f * t) * 0.30f
                          + Mathf.Sin(2f * Mathf.PI * 150f * t) * 0.15f;
                samples[i] = hum * 0.5f;
            }

            var clip = AudioClip.Create("MainsHumLoop", numSamples, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        /// <summary>Crisp mechanical breaker switch click / clack sound.</summary>
        AudioClip SynthesizeSwitchClip(bool trip)
        {
            int sampleRate = 44100;
            float duration = 0.16f;
            int numSamples = (int)(sampleRate * duration);
            float[] samples = new float[numSamples];
            var rand = new System.Random(trip ? 777 : 888);

            for (int i = 0; i < numSamples; i++)
            {
                float t = (float)i / sampleRate;
                float decay = Mathf.Exp(-t * 42f);
                float thud = Mathf.Sin(2f * Mathf.PI * (trip ? 110f : 160f) * t) * Mathf.Exp(-t * 26f) * 0.7f;
                float click = ((float)rand.NextDouble() * 2f - 1f) * decay * 0.65f;
                samples[i] = Mathf.Clamp(thud + click, -1f, 1f);
            }

            var clip = AudioClip.Create(trip ? "BreakerTrip" : "BreakerReset", numSamples, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        void OnDisable()
        {
            if (_wasInInteractRange && FireAlarmPromptUI.Instance != null)
            {
                FireAlarmPromptUI.Instance.HidePrompt();
                _wasInInteractRange = false;
            }
            if (sparkLight != null)
            {
                sparkLight.intensity = 0f;
                sparkLight.enabled = false;
            }
        }
    }
}
