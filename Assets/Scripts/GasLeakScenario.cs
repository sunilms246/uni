using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace WeldingTraining
{
    /// <summary>
    /// Implements the Emergency Gas Leakage Scenario:
    ///   - While working with the torch, a fuel gas hose randomly pops/comes off the torch handle.
    ///   - The detached hose drops towards the floor and violently sprays a high-velocity,
    ///     dense white pressurized gas plume with loud 3D hissing sound.
    ///   - Safety AI immediately alerts the trainee with voice and cinematic subtitles.
    ///   - Trainee must approach the gas cylinder rack and press 'E' to shut off the cylinder valves.
    ///   - Can also be tested or toggled at any time by pressing 'G'.
    /// </summary>
    public class GasLeakScenario : MonoBehaviour
    {
        [Header("Timing")]
        [Tooltip("Minimum torch work duration before a random hose detachment occurs.")]
        [SerializeField] float minWorkDuration = 12f;

        [Tooltip("Maximum torch work duration before a random hose detachment occurs.")]
        [SerializeField] float maxWorkDuration = 24f;

        [Header("Target Hose")]
        [Tooltip("The hose that pops off. Defaults to GasBottle_Acetylene_Hose.")]
        [SerializeField] string targetHoseName = "GasBottle_Acetylene_Hose";

        [Header("Interaction")]
        [SerializeField] float rackInteractRange = 2.4f;
        [SerializeField] string rackPrompt = "Press E to shut off cylinder valves & isolate gas leak";
        [SerializeField] string isolatedPrompt = "Gas valves closed: Leak isolated. Press G to reset drill.";

        [Header("Audio")]
        [SerializeField] float gasHissVolume = 0.85f;

        // Runtime state
        HoseRig _hoseRig;
        Transform _originalHoseInlet;
        GameObject _detachedHoseNozzle;
        ParticleSystem _gasSprayParticles;
        AudioSource _gasHissAudio;
        Transform _worker;
        Transform _playerCamera;
        Transform _gasRack;
        Transform _bottleHandwheel;
        TorchPickup _torchPickup;

        float _workTimer;
        float _leakTriggerDelay;
        bool _isLeakActive;
        bool _isValvesShutOff;
        bool _wasInRackRange;
        bool _initialized;

        public bool IsLeakActive => _isLeakActive;
        public bool IsValvesShutOff => _isValvesShutOff;

        public static GasLeakScenario Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void EnsureAutoRuntimeInstance()
        {
            if (FindFirstObjectByType<GasLeakScenario>() == null)
            {
                var room = GameObject.Find("WeldingTrainingRoom");
                GameObject host = room != null ? room : new GameObject("GasLeak_Manager");
                host.AddComponent<GasLeakScenario>();
                Debug.Log("[GasLeakScenario] Auto-instantiated GasLeakScenario on " + host.name);
            }
        }

        void Awake()
        {
            if (Instance == null) Instance = this;
            ResetTimer();
        }

        void Start()
        {
            InitializeScenario();
        }

        void ResetTimer()
        {
            _leakTriggerDelay = UnityEngine.Random.Range(minWorkDuration, maxWorkDuration);
            _workTimer = 0f;
        }

        void InitializeScenario()
        {
            if (_initialized) return;

            ResolveReferences();
            EnsureDetachedNozzleAndEffects();
            _initialized = true;
        }

        void ResolveReferences()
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

            if (_torchPickup == null && _worker != null)
            {
                _torchPickup = _worker.GetComponent<TorchPickup>();
            }

            if (_gasRack == null)
            {
                var rack = GameObject.Find("GasBottleRack");
                if (rack != null) _gasRack = rack.transform;
                else
                {
                    var bottle = GameObject.Find("GasBottle_Acetylene");
                    if (bottle != null) _gasRack = bottle.transform;
                }
            }

            if (_bottleHandwheel == null)
            {
                var bottle = GameObject.Find("GasBottle_Acetylene");
                if (bottle != null)
                {
                    var hw = bottle.transform.Find("Handwheel");
                    if (hw != null) _bottleHandwheel = hw;
                }
            }

            if (_hoseRig == null)
            {
                var hoseGo = GameObject.Find(targetHoseName);
                if (hoseGo != null)
                {
                    _hoseRig = hoseGo.GetComponent<HoseRig>();
                    if (_hoseRig != null && _hoseRig.end != null)
                    {
                        _originalHoseInlet = _hoseRig.end;
                    }
                }
            }
        }

        void EnsureDetachedNozzleAndEffects()
        {
            if (_detachedHoseNozzle == null)
            {
                var existing = GameObject.Find("DetachedHoseNozzle");
                if (existing != null) _detachedHoseNozzle = existing;
                else
                {
                    _detachedHoseNozzle = new GameObject("DetachedHoseNozzle");
                    _detachedHoseNozzle.transform.SetParent(transform, true);

                    // Add visible metal brass hose fitting tip
                    var fitting = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    fitting.name = "HoseBrassFitting";
                    fitting.transform.SetParent(_detachedHoseNozzle.transform, false);
                    fitting.transform.localScale = new Vector3(0.024f, 0.035f, 0.024f);
                    fitting.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

                    var fittingCol = fitting.GetComponent<Collider>();
                    if (fittingCol != null) Destroy(fittingCol);

                    var mr = fitting.GetComponent<MeshRenderer>();
                    if (mr != null)
                    {
                        mr.material.color = new Color(0.85f, 0.65f, 0.22f);
                    }
                }
            }

            // Create white pressurized gas particle system
            if (_gasSprayParticles == null)
            {
                _gasSprayParticles = _detachedHoseNozzle.GetComponentInChildren<ParticleSystem>();
                if (_gasSprayParticles == null)
                {
                    var psGo = new GameObject("WhitePressurizedGasJet");
                    psGo.transform.SetParent(_detachedHoseNozzle.transform, false);
                    psGo.transform.localPosition = new Vector3(0f, 0f, 0.04f);
                    psGo.transform.localRotation = Quaternion.identity;
                    _gasSprayParticles = psGo.AddComponent<ParticleSystem>();
                }

                ConfigureWhiteGasParticles(_gasSprayParticles);
            }

            // Create high-pressure gas hiss audio
            if (_gasHissAudio == null)
            {
                _gasHissAudio = _detachedHoseNozzle.GetComponent<AudioSource>();
                if (_gasHissAudio == null)
                    _gasHissAudio = _detachedHoseNozzle.AddComponent<AudioSource>();

                ConfigureHissAudio(_gasHissAudio);
            }

            _detachedHoseNozzle.SetActive(false);
        }

        void ConfigureWhiteGasParticles(ParticleSystem ps)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = 1.0f;
            main.loop = true;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.65f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(9.5f, 14.0f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.42f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 250;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 140f;

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 9.0f;
            shape.radius = 0.015f;
            shape.rotation = Vector3.zero;

            // Pure dense white vapor mist
            var color = ps.colorOverLifetime;
            color.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0.98f, 0.99f, 1.0f), 0f),
                    new GradientColorKey(new Color(0.92f, 0.95f, 0.98f), 1f)
                },
                new[]
                {
                    new GradientAlphaKey(0.92f, 0f),
                    new GradientAlphaKey(0.75f, 0.35f),
                    new GradientAlphaKey(0f, 1f)
                });
            color.color = new ParticleSystem.MinMaxGradient(grad);

            var size = ps.sizeOverLifetime;
            size.enabled = true;
            var curve = new AnimationCurve();
            curve.AddKey(0f, 0.2f);
            curve.AddKey(0.4f, 0.8f);
            curve.AddKey(1f, 1.35f);
            size.size = new ParticleSystem.MinMaxCurve(1f, curve);

            var vel = ps.limitVelocityOverLifetime;
            vel.enabled = true;
            vel.dampen = 0.3f;
            vel.limit = 4.5f;

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            if (renderer != null)
            {
                renderer.renderMode = ParticleSystemRenderMode.Billboard;
                renderer.alignment = ParticleSystemRenderSpace.View;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;

                var smokeMat = Resources.Load<Material>("Smoke_Particles");
                if (smokeMat == null)
                {
                    var existingSmoke = GameObject.Find("SmokeEffect");
                    if (existingSmoke != null)
                    {
                        var smRenderer = existingSmoke.GetComponent<ParticleSystemRenderer>();
                        if (smRenderer != null && smRenderer.sharedMaterial != null)
                            renderer.sharedMaterial = smRenderer.sharedMaterial;
                    }
                }
                else
                {
                    renderer.sharedMaterial = smokeMat;
                }
            }
        }

        void ConfigureHissAudio(AudioSource audio)
        {
            audio.playOnAwake = false;
            audio.loop = true;
            audio.spatialBlend = 1.0f; // full 3D spatial sound
            audio.volume = gasHissVolume;
            audio.rolloffMode = AudioRolloffMode.Linear;
            audio.minDistance = 1.2f;
            audio.maxDistance = 16f;
            audio.clip = GenerateHighPressureHissClip();
        }

        AudioClip GenerateHighPressureHissClip()
        {
            int sampleRate = 44100;
            float duration = 1.0f;
            int numSamples = (int)(sampleRate * duration);
            float[] samples = new float[numSamples];
            var rand = new System.Random(4567);

            float prev = 0f;
            for (int i = 0; i < numSamples; i++)
            {
                float t = (float)i / sampleRate;
                float white = ((float)rand.NextDouble() * 2f - 1f);
                // Band-limited high frequency air shear hiss
                prev = prev * 0.35f + white * 0.65f;
                float highAir = Mathf.Sin(2f * Mathf.PI * 3200f * t) * ((float)rand.NextDouble() * 0.25f);
                samples[i] = Mathf.Clamp(prev * 0.7f + highAir, -1f, 1f);
            }

            var clip = AudioClip.Create("PressurizedGasJetHiss", numSamples, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        void Update()
        {
            if (!Application.isPlaying) return;

            // Hotkey 'G' for instant testing or resetting
            var kb = Keyboard.current;
            if (kb != null && kb.gKey.wasPressedThisFrame)
            {
                if (!_isLeakActive && !_isValvesShutOff)
                {
                    TriggerGasLeak();
                }
                else
                {
                    ResetScenario();
                }
            }

            // Note: Gas leak is sequentially driven by ScenarioProgressionManager for Scenario 2.
            // This ensures only one emergency situation happens at a time.

            // While leak is active, handle player approaching cylinder rack to isolate valves
            if (_isLeakActive)
            {
                HandleRackInteraction();
            }
        }

        void HandleRackInteraction()
        {
            if (_gasRack == null) ResolveReferences();
            if (_worker == null || _gasRack == null) return;

            float dist = Vector3.Distance(_worker.position, _gasRack.position);
            bool inRange = dist <= rackInteractRange;

            if (inRange)
            {
                if (!_wasInRackRange)
                {
                    if (FireAlarmPromptUI.Instance != null)
                        FireAlarmPromptUI.Instance.ShowPrompt(rackPrompt);
                    _wasInRackRange = true;
                }

                var kb = Keyboard.current;
                if (kb != null && kb.eKey.wasPressedThisFrame)
                {
                    ShutOffGasValves();
                }
            }
            else
            {
                if (_wasInRackRange)
                {
                    if (FireAlarmPromptUI.Instance != null)
                        FireAlarmPromptUI.Instance.HidePrompt();
                    _wasInRackRange = false;
                }
            }
        }

        /// <summary>
        /// Initiates the emergency gas hose detachment and white pressurized gas plume.
        /// </summary>
        public void TriggerGasLeak()
        {
            if (_isLeakActive) return;
            InitializeScenario();

            _isLeakActive = true;
            _isValvesShutOff = false;

            ResolveReferences();

            // Position detached hose nozzle near the player/torch dropping to floor
            if (_detachedHoseNozzle != null)
            {
                _detachedHoseNozzle.SetActive(true);

                Vector3 dropPos;
                if (_worker != null)
                {
                    dropPos = _worker.position + _worker.forward * 0.55f;
                }
                else
                {
                    dropPos = new Vector3(0.5f, 0.05f, 0f);
                }

                float floorY = 0f;
                var floor = GameObject.Find("Floor");
                if (floor != null)
                {
                    var col = floor.GetComponent<Collider>();
                    if (col != null) floorY = col.bounds.max.y;
                }

                dropPos.y = floorY + 0.05f;
                _detachedHoseNozzle.transform.position = dropPos;
                // Jet sprays at an upward 25 degree angle pointing outward
                _detachedHoseNozzle.transform.rotation = Quaternion.Euler(-25f, _worker != null ? _worker.eulerAngles.y + 40f : 45f, 0f);

                // Wire HoseRig to the detached nozzle
                if (_hoseRig != null)
                {
                    if (_originalHoseInlet == null) _originalHoseInlet = _hoseRig.end;
                    _hoseRig.end = _detachedHoseNozzle.transform;
                    _hoseRig.Rebuild();
                }

                // Start white pressurized gas jet particles
                if (_gasSprayParticles != null)
                {
                    _gasSprayParticles.Clear(true);
                    _gasSprayParticles.Play();
                }

                // Start loud gas hiss audio
                if (_gasHissAudio != null)
                {
                    _gasHissAudio.Play();
                }
            }

            // Voice AI emergency speech & movie subtitle guidance
            string warning = "DANGER: High-pressure gas hose detached from the torch! Toxic and flammable fuel gas leak active! Evacuate hot work zone and shut off the cylinder valves on the bottle rack immediately!";
            var voiceHud = VoiceHUDController.Instance ?? FindAnyObjectByType<VoiceHUDController>();
            if (voiceHud != null)
            {
                voiceHud.ShowSystemSubtitle(warning);
                voiceHud.SendToPython("{\"type\": \"speak\", \"text\": \"" + warning + "\"}");
            }

            if (FireAlarmPromptUI.Instance != null)
            {
                FireAlarmPromptUI.Instance.ShowPrompt("DANGER: High-Pressure Gas Leak! Run to Cylinder Rack and Press E");
            }

            Debug.Log("[GasLeakScenario] Gas hose detached! White pressurized gas spraying, hissing active.");
        }

        /// <summary>
        /// Trainee action: safely closes cylinder handwheels to isolate the leak.
        /// </summary>
        public void ShutOffGasValves()
        {
            if (!_isLeakActive) return;

            _isLeakActive = false;
            _isValvesShutOff = true;

            // Animate handwheel closure
            if (_bottleHandwheel != null)
            {
                _bottleHandwheel.localRotation = Quaternion.Euler(0f, 90f, 0f);
            }

            // Stop pressurized gas spray
            if (_gasSprayParticles != null)
            {
                _gasSprayParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }

            // Fade out hiss audio
            if (_gasHissAudio != null && _gasHissAudio.isPlaying)
            {
                _gasHissAudio.Stop();
            }

            if (_wasInRackRange && FireAlarmPromptUI.Instance != null)
            {
                FireAlarmPromptUI.Instance.ShowPrompt(isolatedPrompt);
            }

            // Voice AI confirmation
            string confirm = "Gas cylinder valves successfully closed. Pressure isolated and leak neutralized. Area is secured.";
            var voiceHud = VoiceHUDController.Instance ?? FindAnyObjectByType<VoiceHUDController>();
            if (voiceHud != null)
            {
                voiceHud.ShowSystemSubtitle(confirm);
                voiceHud.SendToPython("{\"type\": \"speak\", \"text\": \"" + confirm + "\"}");
            }

            Debug.Log("[GasLeakScenario] Cylinder valves closed. Gas leak isolated.");

            // Notify Scenario Progression Manager
            if (ScenarioProgressionManager.Instance != null)
            {
                ScenarioProgressionManager.Instance.OnGasLeakCompleted();
            }
        }

        /// <summary>
        /// Resets the gas leak scenario, re-attaches hose back to torch inlet.
        /// </summary>
        public void ResetScenario()
        {
            _isLeakActive = false;
            _isValvesShutOff = false;
            _wasInRackRange = false;
            ResetTimer();

            if (_gasSprayParticles != null)
            {
                _gasSprayParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }

            if (_gasHissAudio != null && _gasHissAudio.isPlaying)
            {
                _gasHissAudio.Stop();
            }

            if (_detachedHoseNozzle != null)
            {
                _detachedHoseNozzle.SetActive(false);
            }

            // Restore handwheel rotation
            if (_bottleHandwheel != null)
            {
                _bottleHandwheel.localRotation = Quaternion.identity;
            }

            // Reattach hose back to torch inlet
            if (_hoseRig != null)
            {
                if (_originalHoseInlet == null)
                {
                    var inlet = GameObject.Find("Torch_Hose_Inlet");
                    if (inlet != null) _originalHoseInlet = inlet.transform;
                }

                if (_originalHoseInlet != null)
                {
                    _hoseRig.end = _originalHoseInlet;
                    _hoseRig.Rebuild();
                }
            }

            if (FireAlarmPromptUI.Instance != null)
            {
                FireAlarmPromptUI.Instance.HidePrompt();
            }

            Debug.Log("[GasLeakScenario] Scenario reset. Hose reattached to torch.");
        }

        void OnDisable()
        {
            if (_isLeakActive)
            {
                ResetScenario();
            }
        }
    }
}
