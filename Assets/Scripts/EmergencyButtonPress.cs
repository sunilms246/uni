using UnityEngine;
using UnityEngine.Events;

namespace WeldingTraining
{
    /// <summary>
    /// Marks an object as pressable and routes the press into the fire emergency system.
    ///
    /// This deliberately does NOT depend on a specific VR interaction package, so it works
    /// whether or not XR Interaction Toolkit is installed. It exposes:
    ///   - a public Press() method for a VR interactor / XR Interaction Toolkit event to call
    ///   - a UnityEvent so any existing interaction system can be wired from the Inspector
    ///   - an optional editor-only click raycast for testing the scene without a headset
    ///
    /// To hook up XR Interaction Toolkit later, add an XR Interaction Toolkit "Interactable"
    /// component to the same GameObject and wire its "Interactable" UnityEvent to Press().
    /// No second input system is created.
    /// </summary>
    public class EmergencyButtonPress : MonoBehaviour
    {
        [Tooltip("System this button triggers. Defaults to the one found on the parent.")]
        [SerializeField] FireEmergencySystem system;

        [Tooltip("Invoked on press. Wire XR Interaction Toolkit or another system here if used.")]
        [SerializeField] UnityEvent onPressed = new UnityEvent();

        [Tooltip("Radius used by the click test.")]
        [SerializeField] float editorClickRadius = 0.12f;

        [Header("Player interaction (build)")]
        [Tooltip("How close the player may stand to press the button, in metres.")]
        [SerializeField] float pressRange = 3f;

        [Tooltip("Ignored when false: require an unobstructed line from the player to the " +
                 "button, so a wall between them does not count as a press.")]
        [SerializeField] bool requireLineOfSight = true;

        Collider _collider;
        bool _hovered;

        public UnityEvent OnPressed => onPressed;

        /// <summary>True while the player is close enough and aiming at the button.</summary>
        public bool CanBePressed { get; private set; }

        void Awake()
        {
            if (system == null) system = FindInParents();

            // The builder puts a trigger sphere on the pressable Cap. Fall back to this object
            // only if the scene was set up by hand without one.
            _collider = GetComponent<Collider>();
            if (_collider == null) _collider = GetComponentInChildren<Collider>();
            if (_collider == null)
            {
                _collider = gameObject.AddComponent<SphereCollider>();
                _collider.isTrigger = true;
            }
        }

        /// <summary>
        /// Public so any input source can press the button. This is a TOGGLE:
        /// pressing while the emergency is running stops the blinking beacon and silences the
        /// alarm, which is the behaviour the training room needs — a one-way press left the
        /// player with no way to acknowledge or silence a drill they had just triggered.
        /// </summary>
        public void Press()
        {
            if (system == null) system = FindInParents();
            if (system == null) return;

            if (system.IsActive) system.ResetEmergency();
            else system.TriggerEmergency();

            onPressed.Invoke();
        }

        FireEmergencySystem FindInParents()
        {
            // The builder parents the button under the system, but tolerate a flat hierarchy.
            var s = GetComponentInParent<FireEmergencySystem>();
            if (s != null) return s;

            return FindAnyObjectByType<FireEmergencySystem>();
        }

/// <summary>
        /// Player interaction. This runs in builds as well as the editor: the earlier version was
        /// wrapped in UNITY_EDITOR, which meant a shipped player had no way to reach the button at
        /// all. The editor-only click raycast below is kept as an extra authoring convenience.
        ///
        /// Camera resolution deliberately does NOT use Camera.main. This project's camera is
        /// tagged "Player" (see FirstPersonCameraSetup), so Camera.main resolves to null and the
        /// aim test would silently fail every frame. Fall back through active cameras instead.
        /// </summary>
        void Update()
        {
            if (!Application.isPlaying) return;

            Camera cam = ResolveCamera();
            if (cam == null) return;

            // Editor convenience: a click in the Game view presses the button directly. Stripped
            // from player builds by the #if guard below.
#if UNITY_EDITOR
            HandleEditorClick(cam);
#endif

            bool aimed = IsAimedAt(cam);
            CanBePressed = aimed && InPressRange(cam);

            if (aimed && InteractPressedThisFrame()) Press();
        }

        /// <summary>
        /// The camera the player is actually looking through. Camera.main is tried first (it is
        /// the convention and works if the tag is ever fixed), then any enabled camera that renders
        /// to the screen, so a mis-tagged camera cannot silently break interaction.
        /// </summary>
        static Camera ResolveCamera()
        {
            if (Camera.main != null) return Camera.main;

            var all = FindObjectsByType<Camera>();
            foreach (Camera c in all)
            {
                if (!c.enabled || !c.gameObject.activeInHierarchy) continue;
                if (c.targetTexture != null) continue;      // ignore scene-view / preview cameras
                if (c.cameraType != CameraType.Game) continue;
                return c;
            }

            return null;
        }

        /// <summary>True when the player's view ray passes close to the button's press target.</summary>
        bool IsAimedAt(Camera cam)
        {
            if (!_hasPointer) return false;

            Ray ray = cam.ScreenPointToRay(ReadPointerPosition());
            float dist = Mathf.Max(3f, pressRange + 2f);

            if (!Physics.SphereCast(ray, editorClickRadius, out RaycastHit hit, dist, ~0,
                    QueryTriggerInteraction.Collide))
                return false;

            // The sphere hit something, but it may be a wall in front of the button.
            if (!hit.collider.transform.IsChildOf(transform)) return false;

            if (requireLineOfSight && !ClearLineToButton(ray, hit.distance)) return false;

            return true;
        }

        /// <summary>
        /// True when nothing solid sits between the player's eye and the button. Uses
        /// QueryTriggerInteraction.Ignore so the button's own trigger sphere cannot report
        /// itself as an obstruction.
        /// </summary>
        bool ClearLineToButton(Ray ray, float hitDistance)
        {
            Vector3 eye = ray.origin;
            Vector3 target = transform.position;

            // Stop just short of the surface we just hit, which is the button itself.
            Vector3 dir = (target - eye).normalized;
            float len = Mathf.Max(0f, Vector3.Distance(eye, target) - 0.05f);

            if (len <= 0.01f) return true;

            return !Physics.Raycast(eye, dir, out _, len, ~0, QueryTriggerInteraction.Ignore);
        }

        /// <summary>Distance gate, so the button cannot be pressed from across the room.</summary>
        bool InPressRange(Camera cam)
        {
            if (pressRange <= 0f) return true;
            return Vector3.Distance(cam.transform.position, transform.position) <= pressRange;
        }

        /// <summary>
        /// Reads the "interact" action from whichever input devices are present. Handheld VR
        /// controllers are checked first; mouse left-click is the desktop fallback. Uses the Input
        /// System directly so no second input backend is introduced.
        /// </summary>
        bool InteractPressedThisFrame()
        {
            // VR controllers: grip or trigger on either hand. XRController.leftHand / rightHand
            // are static properties, so read them directly; both are null when no XR device is
            // connected and the desktop fallbacks below take over.
            var left = UnityEngine.InputSystem.XR.XRController.leftHand;
            var right = UnityEngine.InputSystem.XR.XRController.rightHand;

            if (left != null && PressedAny(left))
                return true;
            if (right != null && PressedAny(right))
                return true;

            // Desktop fallback. Gated on CanBePressed so a stray click elsewhere in the room
            // does not trigger the button.
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse != null && CanBePressed && mouse.leftButton.wasPressedThisFrame)
                return true;

            // Keyboard fallback, so the button is reachable without a mouse.
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && CanBePressed && kb.eKey.wasPressedThisFrame)
                return true;

            return false;
        }

        /// <summary>True if any of the controller's "use me" controls went down this frame.</summary>
        static bool PressedAny(UnityEngine.InputSystem.InputDevice device)
        {
            var c = device as UnityEngine.InputSystem.XR.XRController;
            if (c == null) return false;

            bool down = false;

            var grip = c.GetChildControl<UnityEngine.InputSystem.Controls.ButtonControl>("gripPressed");
            if (grip != null && grip.wasPressedThisFrame) down = true;

            var trigger = c.GetChildControl<UnityEngine.InputSystem.Controls.ButtonControl>("triggerPressed");
            if (trigger != null && trigger.wasPressedThisFrame) down = true;

            var primary = c.GetChildControl<UnityEngine.InputSystem.Controls.ButtonControl>("primaryButton");
            if (primary != null && primary.wasPressedThisFrame) down = true;

            return down;
        }

        static Vector2 _pointer;
        static bool _hasPointer;

        /// <summary>Mouse position when a mouse exists, otherwise the active pointer's position.</summary>
        static Vector2 ReadPointerPosition()
        {
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse != null)
            {
                _pointer = mouse.position.ReadValue();
                _hasPointer = true;
                return _pointer;
            }

            var pen = UnityEngine.InputSystem.Pen.current;
            if (pen != null)
            {
                _pointer = pen.position.ReadValue();
                _hasPointer = true;
                return _pointer;
            }

            _hasPointer = false;
            return _pointer;
        }

#if UNITY_EDITOR
        /// <summary>
        /// Authoring convenience: clicking the button in the Game view presses it, without needing
        /// to be inside pressRange. Stripped from player builds.
        /// </summary>
        void HandleEditorClick(Camera cam)
        {
            if (!_hasPointer) return;

            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;

            Ray ray = cam.ScreenPointToRay(ReadPointerPosition());
            if (Physics.SphereCast(ray, editorClickRadius, out RaycastHit hit, 100f, ~0,
                    QueryTriggerInteraction.Collide)
                && hit.collider.transform.IsChildOf(transform))
            {
                Press();
            }
        }
#endif
    }
}
