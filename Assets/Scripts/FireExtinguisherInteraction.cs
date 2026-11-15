using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace WeldingTraining
{
    /// <summary>
    /// Handles picking up, holding, spraying, and extinguishing fires with the FireExtinguisher.
    ///
    /// Interactions:
    ///   - Approach extinguisher: Displays on-screen prompt ("Press E to pick up Fire Extinguisher").
    ///   - Press E (or F): Picks up and attaches extinguisher to player's viewmodel/hands.
    ///   - Hold Left Click (or Space): Sprays extinguishing chemical foam / CO2 with particle & audio effects.
    ///   - Aim at fire while spraying: Gradually suppresses and extinguishes the fire scenario.
    ///   - Press E (or F) while holding: Returns extinguisher to wall bracket or sets it down cleanly.
    /// </summary>
    public class FireExtinguisherInteraction : MonoBehaviour
    {
        [Header("Interaction Ranges")]
        [Tooltip("Distance from worker to extinguisher to allow pickup.")]
        [SerializeField] float pickupRange = 2.5f;

        [Header("Prompts")]
        [SerializeField] string pickupPrompt = "Press E to pick up Fire Extinguisher";
        [SerializeField] string heldPrompt = "Hold Left Click to spray | Press E to put down";
        [SerializeField] string extinguishedPrompt = "Fire Extinguished!";

        [Header("Held Viewmodel Offsets (relative to Camera/HeadPivot)")]
        [SerializeField] Vector3 heldLocalPosition = new Vector3(0.24f, -0.32f, 0.52f);
        [SerializeField] Vector3 heldLocalRotation = new Vector3(12f, -20f, 6f);

        [Header("Extinguish Settings")]
        [Tooltip("Seconds of continuous spray on fire required to put it out completely.")]
        [SerializeField] float extinguishDuration = 1.6f;

        [Tooltip("Maximum effective spray distance to reach the fire.")]
        [SerializeField] float maxExtinguishDistance = 10f;

        [Tooltip("Maximum angle off-center to consider aiming directly at the fire.")]
        [SerializeField] float maxExtinguishAngle = 55f;

        [Header("Effects")]
        [SerializeField] ParticleSystem sprayParticles;
        [SerializeField] AudioSource sprayAudio;

        // Runtime state
        bool _isHolding;
        bool _wasInRange;
        bool _isSpraying;
        float _extinguishProgress;
        float _successMessageTimer;
        bool _wasFireActive;

        // Saved resting state on wall
        Vector3 _homePosition;
        Quaternion _homeRotation;
        Transform _homeParent;
        Vector3 _homeScale;

        // Cached references
        Transform _worker;
        Transform _headPivot;
        Camera _playerCamera;
        Collider _collider;
        FireEmergencySystem _fireSystem;
        GameObject _fireEffect;
        GameObject _smokeEffect;
        Light _fireLight;
        float _fireLightOriginalIntensity;
        Vector3 _fireEffectOriginalScale = Vector3.one;
        Vector3 _smokeEffectOriginalScale = Vector3.one;

        public bool IsHolding => _isHolding;
        public bool IsSpraying => _isSpraying;
        public float ExtinguishProgress => _extinguishProgress;

        void Awake()
        {
            RemoveAttachedLabels();
            _homePosition = transform.position;
            _homeRotation = transform.rotation;
            _homeParent = transform.parent;
            _homeScale = transform.localScale;

            _collider = GetComponent<Collider>();
            if (_collider == null)
                _collider = GetComponentInChildren<Collider>();

            ResolveReferences();
            EnsureSprayEffects();
        }

        void Start()
        {
            RemoveAttachedLabels();
            ResolveReferences();
        }

        void RemoveAttachedLabels()
        {
            string[] labelNames = { "LabelTitle", "LabelType", "LabelPass0", "LabelPass1", "LabelPass2", "LabelPass3", "LabelFooter", "LabelPlate" };
            foreach (var n in labelNames)
            {
                var child = transform.Find(n);
                if (child != null)
                {
                    Destroy(child.gameObject);
                }
            }
            var textMeshes = GetComponentsInChildren<TextMesh>(true);
            foreach (var tm in textMeshes)
            {
                Destroy(tm.gameObject);
            }
        }

        void ResolveReferences()
        {
            if (_worker == null)
            {
                var workerGo = GameObject.Find("Worker");
                if (workerGo != null) _worker = workerGo.transform;
            }

            if (_headPivot == null && _worker != null)
            {
                _headPivot = _worker.Find("HeadPivot");
            }

            if (_playerCamera == null)
            {
                _playerCamera = Camera.main != null ? Camera.main : FindAnyObjectByType<Camera>();
            }

            if (_fireSystem == null)
            {
                _fireSystem = FindAnyObjectByType<FireEmergencySystem>();
            }

            if (_fireSystem != null && _fireEffect == null)
            {
                CacheFireReferences();
            }
        }

        void CacheFireReferences()
        {
            var fireEmergency = GameObject.Find("FireEmergency");
            if (fireEmergency != null)
            {
                var fe = fireEmergency.transform.Find("FireEffect");
                if (fe != null)
                {
                    _fireEffect = fe.gameObject;
                    _fireEffectOriginalScale = Vector3.one;
                }

                var se = fireEmergency.transform.Find("SmokeEffect");
                if (se != null)
                {
                    _smokeEffect = se.gameObject;
                    _smokeEffectOriginalScale = Vector3.one;
                }

                var fl = fireEmergency.GetComponentInChildren<Light>();
                if (fl != null)
                {
                    _fireLight = fl;
                    if (_fireLightOriginalIntensity <= 0f)
                        _fireLightOriginalIntensity = fl.intensity > 0f ? fl.intensity : 3.2f;
                }
            }
        }

        void Update()
        {
            if (!Application.isPlaying) return;

            ResolveReferences();

            if (_fireSystem != null)
            {
                if (_fireSystem.IsActive && !_wasFireActive)
                {
                    // Brand new fire ignited: reset all suppression state
                    _extinguishProgress = 0f;
                    if (_fireEffect != null) _fireEffect.transform.localScale = Vector3.one;
                    if (_smokeEffect != null) _smokeEffect.transform.localScale = Vector3.one;
                    if (_fireLight != null) _fireLight.intensity = _fireLightOriginalIntensity;
                }
                _wasFireActive = _fireSystem.IsActive;

                if (!_fireSystem.IsActive)
                {
                    _extinguishProgress = 0f;
                }
            }

            if (_worker == null) return;

            // Handle success message timeout
            if (_successMessageTimer > 0f)
            {
                _successMessageTimer -= Time.deltaTime;
                if (_successMessageTimer <= 0f && !_isHolding)
                {
                    if (FireAlarmPromptUI.Instance != null)
                        FireAlarmPromptUI.Instance.HidePrompt();
                }
            }

            if (!_isHolding)
            {
                HandleProximityAndPickup();
            }
            else
            {
                HandleHeldUsage();
            }
        }

        void HandleProximityAndPickup()
        {
            float dist = Vector3.Distance(_worker.position, transform.position);
            bool inRange = dist <= pickupRange;

            if (inRange && !_wasInRange)
            {
                if (FireAlarmPromptUI.Instance != null && _successMessageTimer <= 0f)
                    FireAlarmPromptUI.Instance.ShowPrompt(pickupPrompt);
                _wasInRange = true;
            }
            else if (!inRange && _wasInRange)
            {
                if (FireAlarmPromptUI.Instance != null && _successMessageTimer <= 0f)
                    FireAlarmPromptUI.Instance.HidePrompt();
                _wasInRange = false;
            }

            // Keyboard input check - strictly 'E' key for extinguisher so 'F' stays dedicated to Torch
            var kb = Keyboard.current;
            bool pickKeyPressed = kb != null && kb.eKey.wasPressedThisFrame;

            if (inRange && pickKeyPressed)
            {
                Pickup();
            }
        }

        public void Pickup()
        {
            if (_isHolding) return;

            ResolveReferences();

            // Auto drop torch if player is currently holding it
            var torchPickup = _worker != null ? _worker.GetComponent<TorchPickup>() : null;
            if (torchPickup != null && torchPickup.IsHolding)
            {
                torchPickup.DropTorch();
            }

            Transform attachTarget = _headPivot != null ? _headPivot : (_playerCamera != null ? _playerCamera.transform : _worker);
            if (attachTarget == null) return;

            _isHolding = true;
            _wasInRange = false;
            _extinguishProgress = 0f;

            // Attach to viewmodel/head pivot
            transform.SetParent(attachTarget, false);
            transform.localPosition = heldLocalPosition;
            transform.localRotation = Quaternion.Euler(heldLocalRotation);
            transform.localScale = _homeScale;

            // Disable collider so player doesn't get pushed by own held object
            if (_collider != null)
                _collider.enabled = false;

            // Orient spray particles forward along look direction
            if (sprayParticles != null)
            {
                sprayParticles.transform.localRotation = Quaternion.identity;
            }

            if (FireAlarmPromptUI.Instance != null)
                FireAlarmPromptUI.Instance.ShowPrompt(heldPrompt);

            // Voice assistance guidance when picked up during an active fire
            if (_fireSystem != null && _fireSystem.IsActive)
            {
                var voiceHud = VoiceHUDController.Instance ?? FindAnyObjectByType<VoiceHUDController>();
                if (voiceHud != null)
                {
                    string msg = "Extinguisher armed! Approach the fire, aim nozzle at the base of the flames, and hold Left Click to sweep!";
                    voiceHud.ShowSystemSubtitle(msg);
                    voiceHud.SendToPython("{\"type\": \"speak\", \"text\": \"" + msg + "\"}");
                }
            }

            Debug.Log("[FireExtinguisher] Picked up extinguisher.");
        }

        void HandleHeldUsage()
        {
            // Check for put-down / drop - strictly 'E' key for extinguisher
            var kb = Keyboard.current;
            bool dropKeyPressed = kb != null && kb.eKey.wasPressedThisFrame;

            if (dropKeyPressed)
            {
                PutDown();
                return;
            }

            // Check for spray input (Left Click or Space)
            var mouse = Mouse.current;
            bool sprayTriggered = (mouse != null && mouse.leftButton.isPressed) ||
                                  (kb != null && kb.spaceKey.isPressed);

            if (sprayTriggered)
            {
                if (!_isSpraying) StartSpraying();
                UpdateSpraying();
            }
            else
            {
                if (_isSpraying) StopSpraying();
                UpdateFireRecovery();
            }

            // Keep held prompt displayed while holding
            if (FireAlarmPromptUI.Instance != null && _successMessageTimer <= 0f)
            {
                FireAlarmPromptUI.Instance.ShowPrompt(heldPrompt);
            }
        }

        void StartSpraying()
        {
            _isSpraying = true;

            if (sprayParticles != null && !sprayParticles.isPlaying)
            {
                sprayParticles.Play();
            }

            if (sprayAudio != null && !sprayAudio.isPlaying)
            {
                sprayAudio.Play();
            }
        }

        void StopSpraying()
        {
            _isSpraying = false;

            if (sprayParticles != null && sprayParticles.isPlaying)
            {
                sprayParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }

            if (sprayAudio != null && sprayAudio.isPlaying)
            {
                sprayAudio.Stop();
            }
        }

        void UpdateSpraying()
        {
            if (_fireSystem == null || !_fireSystem.IsActive) return;

            Transform fireAnchor = GetFireAnchor();
            if (fireAnchor == null) return;

            Vector3 aimOrigin = _playerCamera != null ? _playerCamera.transform.position : transform.position;
            Vector3 aimDir = _playerCamera != null ? _playerCamera.transform.forward : transform.forward;
            Vector3 toFire = fireAnchor.position - aimOrigin;
            float distToFire = toFire.magnitude;
            float angleToFire = Vector3.Angle(aimDir, toFire);

            // Is the player aiming within range and cone angle of the fire?
            bool aimingAtFire = distToFire <= Mathf.Max(12f, maxExtinguishDistance) && angleToFire <= Mathf.Max(65f, maxExtinguishAngle);

            if (aimingAtFire)
            {
                _extinguishProgress += Time.deltaTime / Mathf.Max(0.5f, extinguishDuration);

                // Dynamically suppress fire effects (shrink size and light)
                ApplyFireSuppression();

                if (_extinguishProgress >= 0.88f)
                {
                    CompleteExtinguish();
                }
            }
        }

        void UpdateFireRecovery()
        {
            // If fire is still active and player stopped spraying halfway, fire slowly regains strength
            if (_fireSystem != null && _fireSystem.IsActive && _extinguishProgress > 0f)
            {
                _extinguishProgress = Mathf.Max(0f, _extinguishProgress - Time.deltaTime * 0.35f);
                ApplyFireSuppression();
            }
        }

        void ApplyFireSuppression()
        {
            float remaining = Mathf.Clamp01(1f - _extinguishProgress);

            if (_fireEffect != null)
            {
                _fireEffect.transform.localScale = Vector3.one * Mathf.Max(0.05f, remaining);
            }

            if (_smokeEffect != null)
            {
                _smokeEffect.transform.localScale = Vector3.one * Mathf.Max(0.05f, remaining);
            }

            if (_fireLight != null)
            {
                _fireLight.intensity = _fireLightOriginalIntensity * remaining;
            }
        }

        void CompleteExtinguish()
        {
            _extinguishProgress = 0f;
            StopSpraying();

            // Restore scale baseline so future fire triggers start at full scale
            if (_fireEffect != null)
            {
                _fireEffect.transform.localScale = Vector3.one;
            }
            if (_smokeEffect != null)
            {
                _smokeEffect.transform.localScale = Vector3.one;
            }

            if (_fireSystem == null)
            {
                _fireSystem = FindAnyObjectByType<FireEmergencySystem>();
            }

            if (_fireSystem != null)
            {
                _fireSystem.ResetEmergency();
            }

            // Explicitly force all fire & smoke particle systems in FireEmergency to stop and clear immediately
            var fireEmergency = GameObject.Find("FireEmergency");
            if (fireEmergency != null)
            {
                foreach (var ps in fireEmergency.GetComponentsInChildren<ParticleSystem>(true))
                {
                    ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    ps.Clear(true);
                }
                var feChild = fireEmergency.transform.Find("FireEffect");
                if (feChild != null) feChild.gameObject.SetActive(false);
                var seChild = fireEmergency.transform.Find("SmokeEffect");
                if (seChild != null) seChild.gameObject.SetActive(false);
            }

            // Explicitly ensure emergency red light beacon and its lens emission are completely turned off
            var redLight = GameObject.Find("EmergencyRedLight");
            if (redLight != null)
            {
                var l = redLight.GetComponent<Light>();
                if (l != null) l.enabled = false;

                var lens = redLight.transform.Find("Lens");
                if (lens != null)
                {
                    var mr = lens.GetComponent<MeshRenderer>();
                    if (mr != null && mr.material != null)
                    {
                        mr.material.DisableKeyword("_EMISSION");
                        if (mr.material.HasProperty("_EmissionColor"))
                            mr.material.SetColor("_EmissionColor", Color.black);
                    }
                }
            }

            // Explicitly stop emergency alarm sound
            var btn = GameObject.Find("EmergencyButton");
            if (btn != null)
            {
                var a = btn.GetComponent<AudioSource>();
                if (a != null && a.isPlaying) a.Stop();
            }

            _successMessageTimer = 3.5f;
            if (FireAlarmPromptUI.Instance != null)
            {
                FireAlarmPromptUI.Instance.ShowPrompt(extinguishedPrompt);
            }

            var voiceHudComplete = VoiceHUDController.Instance ?? FindAnyObjectByType<VoiceHUDController>();
            if (voiceHudComplete != null)
            {
                string msg = "Fire completely extinguished! Well done. Inspect the area for secondary hazards and maintain safety protocol.";
                voiceHudComplete.ShowSystemSubtitle(msg);
                voiceHudComplete.SendToPython("{\"type\": \"speak\", \"text\": \"" + msg + "\"}");
            }

            Debug.Log("[FireExtinguisher] Fire completely extinguished: flames, smoke, red beacon, and alarm silenced.");

            // Notify Scenario Progression Manager
            if (ScenarioProgressionManager.Instance != null)
            {
                ScenarioProgressionManager.Instance.OnFireOutbreakCompleted();
            }
        }

        public void PutDown()
        {
            if (!_isHolding) return;

            StopSpraying();
            _isHolding = false;

            // Check if player is near original wall mount position
            float distToHome = _worker != null ? Vector3.Distance(_worker.position, _homePosition) : float.MaxValue;
            if (distToHome < 3.2f)
            {
                // Return neatly to wall bracket
                transform.SetParent(_homeParent);
                transform.position = _homePosition;
                transform.rotation = _homeRotation;
                transform.localScale = _homeScale;
            }
            else
            {
                // Place upright on floor or nearest table in front of player
                PlaceInFrontOfPlayer();
            }

            // Restore collider
            if (_collider != null)
                _collider.enabled = true;

            if (FireAlarmPromptUI.Instance != null && _successMessageTimer <= 0f)
                FireAlarmPromptUI.Instance.HidePrompt();

            Debug.Log("[FireExtinguisher] Put down extinguisher.");
        }

        void PlaceInFrontOfPlayer()
        {
            transform.SetParent(null);
            Vector3 dropPos = _worker.position + _worker.forward * 0.85f;
            float floorY = 0f;

            var floor = GameObject.Find("Floor");
            if (floor != null)
            {
                var col = floor.GetComponent<Collider>();
                if (col != null) floorY = col.bounds.max.y;
            }

            // Keep upright, sitting on base ring
            transform.rotation = Quaternion.Euler(0f, _worker.eulerAngles.y, 0f);
            transform.position = new Vector3(dropPos.x, floorY + 0.28f, dropPos.z);
            transform.localScale = _homeScale;
        }

        Transform GetFireAnchor()
        {
            var fa = GameObject.Find("FireAnchor");
            if (fa != null) return fa.transform;

            var fe = GameObject.Find("FireEmergency");
            if (fe != null) return fe.transform;

            return null;
        }

        void EnsureSprayEffects()
        {
            // 1. Particle System
            if (sprayParticles == null)
            {
                Transform existingSpray = transform.Find("SprayOrigin");
                if (existingSpray == null)
                {
                    var sprayGo = new GameObject("SprayOrigin");
                    sprayGo.transform.SetParent(transform, false);
                    sprayGo.transform.localPosition = new Vector3(0.08f, 0.15f, 0.25f);
                    sprayGo.transform.localRotation = Quaternion.identity;
                    existingSpray = sprayGo.transform;
                }

                sprayParticles = existingSpray.GetComponent<ParticleSystem>();
                if (sprayParticles == null)
                {
                    sprayParticles = existingSpray.gameObject.AddComponent<ParticleSystem>();
                }

                ConfigureSprayParticleSystem(sprayParticles);
            }

            // 2. Audio Source
            if (sprayAudio == null)
            {
                sprayAudio = sprayParticles != null ? sprayParticles.GetComponent<AudioSource>() : GetComponent<AudioSource>();
                if (sprayAudio == null)
                {
                    sprayAudio = (sprayParticles != null ? sprayParticles.gameObject : gameObject).AddComponent<AudioSource>();
                }

                ConfigureSprayAudio(sprayAudio);
            }
        }

        void ConfigureSprayParticleSystem(ParticleSystem ps)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = 1f;
            main.loop = true;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.75f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(8f, 13f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.42f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 120;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 80f;

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 8.5f;
            shape.radius = 0.02f;
            shape.rotation = Vector3.zero;

            var color = ps.colorOverLifetime;
            color.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0.98f, 0.98f, 0.98f), 0f),
                    new GradientColorKey(new Color(0.92f, 0.94f, 0.96f), 1f)
                },
                new[]
                {
                    new GradientAlphaKey(0.85f, 0f),
                    new GradientAlphaKey(0.6f, 0.4f),
                    new GradientAlphaKey(0f, 1f)
                });
            color.color = new ParticleSystem.MinMaxGradient(grad);

            var size = ps.sizeOverLifetime;
            size.enabled = true;
            var curve = new AnimationCurve();
            curve.AddKey(0f, 0.25f);
            curve.AddKey(0.5f, 0.75f);
            curve.AddKey(1f, 1.25f);
            size.size = new ParticleSystem.MinMaxCurve(1f, curve);

            var vel = ps.limitVelocityOverLifetime;
            vel.enabled = true;
            vel.dampen = 0.25f;
            vel.limit = 4f;

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            if (renderer != null)
            {
                renderer.renderMode = ParticleSystemRenderMode.Billboard;
                renderer.alignment = ParticleSystemRenderSpace.View;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;

                // Use smoke particles material if present
                var smokeMat = Resources.Load<Material>("Smoke_Particles");
                if (smokeMat == null)
                {
                    // Fall back to existing material from scene particle systems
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

        void ConfigureSprayAudio(AudioSource audio)
        {
            audio.playOnAwake = false;
            audio.loop = true;
            audio.spatialBlend = 0.35f;
            audio.volume = 0.65f;
            audio.rolloffMode = AudioRolloffMode.Linear;
            audio.minDistance = 1f;
            audio.maxDistance = 15f;

            if (audio.clip == null)
            {
                // Procedurally synthesize a smooth pressurised hiss / gas discharge sound
                audio.clip = GenerateExtinguisherHissClip();
            }
        }

        AudioClip GenerateExtinguisherHissClip()
        {
            int sampleRate = 22050;
            float duration = 1.0f;
            int numSamples = (int)(sampleRate * duration);
            float[] samples = new float[numSamples];
            System.Random rand = new System.Random(1337);

            // Generate band-limited white noise hiss
            float prev = 0f;
            for (int i = 0; i < numSamples; i++)
            {
                float white = ((float)rand.NextDouble() * 2f - 1f);
                // Low-pass filter smoothing for gas hiss sound
                prev = prev * 0.45f + white * 0.55f;
                samples[i] = prev * 0.4f;
            }

            var clip = AudioClip.Create("ExtinguisherSprayHiss", numSamples, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        void OnDisable()
        {
            StopSpraying();
            if (_isHolding)
            {
                PutDown();
            }
        }
    }
}
