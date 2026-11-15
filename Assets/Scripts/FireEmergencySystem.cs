using System.Collections;
using UnityEngine;

namespace WeldingTraining
{
    /// <summary>
    /// Drives the fire emergency scenario: fire + smoke particles, the flickering orange fire
    /// light, the flashing red emergency beacon, the alarm audio and the button's pressed state.
    ///
    /// Nothing here touches the gas cylinders or any other environment object. The fire is a
    /// purely visual simulation layer, so the cylinders are never destroyed, moved or modified.
    ///
    /// Two entry points:
    ///   TriggerEmergency() - public so any VR interaction event can call it.
    ///   ResetEmergency()   - public so a training supervisor or test harness can clear it.
    /// </summary>
    public class FireEmergencySystem : MonoBehaviour
    {
        [Header("Fire effects")]
        [Tooltip("Root of the flame particle effect. Disabled in the normal state.")]
        [SerializeField] GameObject fireEffect;

        [Tooltip("Root of the smoke particle effect. Disabled in the normal state.")]
        [SerializeField] GameObject smokeEffect;

        [Header("Lights")]
        [Tooltip("Warm orange light that flickers with the fire. Off when there is no fire.")]
        [SerializeField] Light fireLight;

        [Tooltip("Red emergency beacon. Flashes while the emergency is active.")]
        [SerializeField] Light emergencyRedLight;

        [Tooltip("Emissive lens/mesh on the red beacon, pulsed together with the red light.")]
        [SerializeField] Renderer emergencyRedLens;

        [Header("Button")]
        [Tooltip("The pressable button object. Its visual state is swapped on press.")]
        [SerializeField] GameObject emergencyButton;

        [Tooltip("Child of the button that moves in when pressed.")]
        [SerializeField] Transform buttonCap;

        [Tooltip("Local Y offset the cap travels by when pressed.")]
        [SerializeField] float buttonPressDepth = 0.012f;

        [Header("Audio")]
        [Tooltip("Optional. Leave empty if no alarm clip exists yet; the scenario still works.")]
        [SerializeField] AudioSource emergencyAlarm;

        [Header("Flash timing")]
        [Tooltip("Full on + off cycles per second. 1.0 = one flash per second.")]
        [Range(0.1f, 5f)] [SerializeField] float flashesPerSecond = 1f;

        [Tooltip("Fraction of each cycle the beacon is lit. Lower = snappier flash.")]
        [Range(0.05f, 0.95f)] [SerializeField] float flashDutyCycle = 0.45f;

        [Header("Fire flicker")]
        [Range(0f, 1f)] [SerializeField] float flickerAmount = 0.18f;
        [Range(1f, 60f)] [SerializeField] float flickerSpeed = 11f;

        [Header("Authored light intensities")]
        [Tooltip("Fallback if the FireLight component's own intensity reads 0. Must match the " +
                 "value authored on the Light, otherwise the flicker has nothing to modulate.")]
        [SerializeField] float defaultFireLightIntensity = 3.2f;

        [Tooltip("Fallback if the beacon Light component's own intensity reads 0.")]
        [SerializeField] float defaultRedLightIntensity = 4.5f;

        [Header("State")]
        [Tooltip("Start with the emergency already active. Leave off for normal training start.")]
        [SerializeField] bool startActive = false;

        // Non-serialized: keeps the configured values so we can restore them on reset.
        Color _lensNormalColor = Color.white;
        bool _lensColorCaptured;

        Coroutine _flashRoutine;

        /// <summary>True while the fire scenario is running.</summary>
        public bool IsActive { get; private set; }

        /// <summary>Convenience for other systems: a button or VR interactor can query this.</summary>
        public static FireEmergencySystem Instance { get; private set; }

        void Awake()
        {
            Instance = this;
            CaptureLensColor();

            // These baselines live in plain private fields, which are not serialized, so they
            // come back as 0 after a domain reload. Fall back to the authored light intensity
            // (the Light component itself is serialized) so the flicker and the beacon pulse
            // have a real value to work from at runtime.
            //
            // The component intensity can ALSO be 0 legitimately: SetRedBeaconOff() writes
            // redBaseIntensity back onto the Light, so if that baseline was ever captured as 0
            // the light gets baked to 0 and stays dark forever. Guard both levels: fall back to
            // the serialized default rather than propagating a zero.
            if (fireLight != null && fireLightBaseIntensity <= 0f)
                fireLightBaseIntensity = fireLight.intensity > 0f
                    ? fireLight.intensity
                    : defaultFireLightIntensity;

            if (emergencyRedLight != null && redBaseIntensity <= 0f)
                redBaseIntensity = emergencyRedLight.intensity > 0f
                    ? emergencyRedLight.intensity
                    : defaultRedLightIntensity;

            // Write the resolved baseline back onto the component. If the Light was left at 0
            // (by an earlier run or a hand edit), restoring it here means the authored value
            // survives an editor save instead of being persisted as 0.
            if (fireLight != null && fireLight.intensity <= 0f && fireLightBaseIntensity > 0f)
                fireLight.intensity = fireLightBaseIntensity;

            if (emergencyRedLight != null && emergencyRedLight.intensity <= 0f && redBaseIntensity > 0f)
                emergencyRedLight.intensity = redBaseIntensity;
        }

        void OnEnable()
        {
            // buttonRestY is also a non-serialized field. Derive it from the cap's current
            // authored pose if the builder did not get a chance to capture it.
            if (buttonCap != null && Mathf.Approximately(buttonRestY, 0f))
                buttonRestY = buttonCap.localPosition.y;

            // Force the correct visual state on enable, so a disabled/re-enabled object or a
            // scene reload can never leave the beacon stuck on.
            ApplyVisualState(startActive);
        }

        void Start()
        {
            // Awake already applied startActive; nothing else to do.
        }

        void Update()
        {
            if (!IsActive || fireLight == null) return;

            // Cheap per-frame flicker: two out-of-phase sines so it never looks like a loop.
            float t = Time.time * flickerSpeed;
            float n = Mathf.PerlinNoise(t, 0f) * 0.6f + Mathf.Sin(t * 1.7f) * 0.4f;
            float scale = 1f + (n - 0.5f) * 2f * flickerAmount;

            fireLight.intensity = fireLightBaseIntensity * scale;
        }

        /// <summary>
        /// Activates a particle effect and makes sure it actually starts emitting.
        /// playOnAwake is off, so SetActive alone is not enough.
        /// </summary>
        static void PlayEffect(GameObject go)
        {
            if (go == null) return;

            if (go.transform.parent != null && !go.transform.parent.gameObject.activeSelf)
                go.transform.parent.gameObject.SetActive(true);

            go.transform.localScale = Vector3.one;
            go.SetActive(true);

            foreach (var ps in go.GetComponentsInChildren<ParticleSystem>(true))
            {
                var em = ps.emission;
                em.enabled = true;
                // Clear any leftovers so a re-trigger never inherits stale particles.
                ps.Clear(true);
                ps.Play(true);
            }
        }

        /// <summary>Deactivates a particle effect and clears its particles.</summary>
        static void StopEffect(GameObject go)
        {
            if (go == null) return;

            foreach (var ps in go.GetComponentsInChildren<ParticleSystem>(true))
                ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            go.SetActive(false);
        }

        // ------------------------------------------------------------------ public API

        /// <summary>
        /// Starts the emergency: fire, smoke, fire light, flashing red beacon, alarm and the
        /// button's pressed state. Safe to call repeatedly - extra calls are ignored while
        /// the scenario is already running.
        /// </summary>
        public void TriggerEmergency()
        {
            if (IsActive) return;
            IsActive = true;

            if (fireEffect != null)
            {
                if (fireEffect.transform.parent != null)
                    fireEffect.transform.parent.gameObject.SetActive(true);
                fireEffect.transform.localScale = Vector3.one;
            }
            if (smokeEffect != null)
            {
                smokeEffect.transform.localScale = Vector3.one;
            }

            PlayEffect(fireEffect);
            PlayEffect(smokeEffect);

            if (fireLight != null)
            {
                fireLight.enabled = true;
                fireLight.intensity = fireLightBaseIntensity > 0f ? fireLightBaseIntensity : defaultFireLightIntensity;
            }

            SetButtonPressed(true);

            if (emergencyAlarm != null)
            {
                emergencyAlarm.loop = true;
                emergencyAlarm.Play();
            }

            // Voice AI emergency speech & movie subtitle guidance
            var voiceHud = VoiceHUDController.Instance ?? FindAnyObjectByType<VoiceHUDController>();
            if (voiceHud != null)
            {
                string guidance = "Fire outbreak at the welding bench! Retrieve the fire extinguisher from the wall! Remember the PASS protocol: Pull the pin, Aim at the base of the fire, Squeeze the lever, and Sweep side-to-side!";
                voiceHud.ShowSystemSubtitle(guidance);
                voiceHud.SendToPython("{\"type\": \"speak\", \"text\": \"" + guidance + "\"}");
            }

            if (_flashRoutine != null) StopCoroutine(_flashRoutine);
            _flashRoutine = StartCoroutine(FlashBeaconRoutine());
        }

        /// <summary>
        /// Clears the scenario: fire, smoke and fire light off, beacon stops flashing and goes
        /// dark, alarm stops, button returns to its normal state.
        /// </summary>
        public void ResetEmergency()
        {
            IsActive = false;

            if (_flashRoutine != null)
            {
                StopCoroutine(_flashRoutine);
                _flashRoutine = null;
            }

            StopEffect(fireEffect);
            StopEffect(smokeEffect);

            if (fireLight != null)
            {
                fireLight.enabled = false;
                fireLight.intensity = fireLightBaseIntensity;
            }

            SetRedBeaconOff();
            SetButtonPressed(false);

            if (emergencyAlarm != null) emergencyAlarm.Stop();
        }

        /// <summary>Convenience toggle used by the test key and the editor menu.</summary>
        public void ToggleEmergency()
        {
            if (IsActive) ResetEmergency();
            else TriggerEmergency();
        }

        // ------------------------------------------------------------------ internals

        float fireLightBaseIntensity { get; set; }

        /// <summary>
        /// Called by the editor builder after wiring the lights, so the flicker has a baseline
        /// to modulate instead of compounding every frame.
        /// </summary>
        public void CaptureLightBaselines()
        {
            if (fireLight != null)
                fireLightBaseIntensity = fireLight.intensity > 0f
                    ? fireLight.intensity
                    : defaultFireLightIntensity;
        }

        void CaptureLensColor()
        {
            if (emergencyRedLens == null || _lensColorCaptured) return;

            // The material is shared, so read the instance we own, not the asset.
            if (emergencyRedLens.sharedMaterial != null)
            {
                if (emergencyRedLens.sharedMaterial.HasProperty("_BaseColor"))
                    _lensNormalColor = emergencyRedLens.sharedMaterial.GetColor("_BaseColor");
                else if (emergencyRedLens.sharedMaterial.HasProperty("_Color"))
                    _lensNormalColor = emergencyRedLens.sharedMaterial.GetColor("_Color");
            }

            _lensColorCaptured = true;
        }

        void ApplyVisualState(bool active)
        {
            IsActive = active;

            if (active) { PlayEffect(fireEffect); PlayEffect(smokeEffect); }
            else { StopEffect(fireEffect); StopEffect(smokeEffect); }

            if (fireLight != null)
            {
                fireLight.enabled = active;
                fireLight.intensity = fireLightBaseIntensity;
            }

            SetButtonPressed(active);

            if (active)
            {
                if (emergencyAlarm != null)
                {
                    emergencyAlarm.loop = true;
                    emergencyAlarm.Play();
                }

                if (_flashRoutine != null) StopCoroutine(_flashRoutine);
                _flashRoutine = StartCoroutine(FlashBeaconRoutine());
            }
            else
            {
                if (_flashRoutine != null)
                {
                    StopCoroutine(_flashRoutine);
                    _flashRoutine = null;
                }

                SetRedBeaconOff();
                if (emergencyAlarm != null) emergencyAlarm.Stop();
            }
        }

        void SetButtonPressed(bool pressed)
        {
            if (buttonCap == null) return;

            // Travel is always measured from the rest pose captured at build time, so repeated
            // presses can never accumulate an offset.
            Vector3 p = buttonCap.localPosition;
            p.y = pressed ? buttonRestY - buttonPressDepth : buttonRestY;
            buttonCap.localPosition = p;
        }

        float buttonRestY;

        /// <summary>Editor builder calls this so button travel is measured from the authored pose.</summary>
        public void CaptureButtonRest()
        {
            if (buttonCap == null) return;
            buttonRestY = buttonCap.localPosition.y;
        }

        void SetRedBeaconOff()
        {
            if (emergencyRedLight != null)
            {
                emergencyRedLight.enabled = false;
                emergencyRedLight.intensity = 0f;
            }

            SetLensColor(false);
        }

        float redBaseIntensity;

        public void CaptureRedBase()
        {
            if (emergencyRedLight != null)
                redBaseIntensity = emergencyRedLight.intensity > 0f
                    ? emergencyRedLight.intensity
                    : defaultRedLightIntensity;
        }

        void SetLensColor(bool lit)
        {
            if (emergencyRedLens == null) return;
            if (!_lensColorCaptured) CaptureLensColor();

            // .material instantiates per-renderer, so this affects only the beacon lens.
            var mat = emergencyRedLens.material;
            if (mat == null) return;

            // Enable/disable the keyword BEFORE writing the value: with _EMISSION off, URP's Lit
            // shader ignores and can reset _EmissionColor, so the glow would never appear.
            if (lit) mat.EnableKeyword("_EMISSION");
            else mat.DisableKeyword("_EMISSION");

            if (mat.HasProperty("_EmissionColor"))
                mat.SetColor("_EmissionColor", lit ? lensLitColor * 3f : Color.black);

            Color c = lit ? lensLitColor : _lensNormalColor;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", c);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", c);
        }

        static readonly Color lensLitColor = new Color(1f, 0.12f, 0.08f);

        /// <summary>
        /// One flash per flashesPerSecond cycles. Uses a timer so there is no per-frame cost
        /// when the scenario is idle.
        /// </summary>
        IEnumerator FlashBeaconRoutine()
        {
            float period = 1f / Mathf.Max(0.01f, flashesPerSecond);

            while (true)
            {
                SetBeacon(true);
                yield return new WaitForSeconds(period * flashDutyCycle);

                SetBeacon(false);
                yield return new WaitForSeconds(period * (1f - flashDutyCycle));
            }
        }

        void SetBeacon(bool lit)
        {
            if (emergencyRedLight != null)
            {
                emergencyRedLight.enabled = lit;
                emergencyRedLight.intensity = redBaseIntensity;
            }

            SetLensColor(lit);
        }
    }
}
