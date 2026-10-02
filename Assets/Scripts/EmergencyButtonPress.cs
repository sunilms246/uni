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

        [Tooltip("Radius used by the editor-only click test. Ignored in a build.")]
        [SerializeField] float editorClickRadius = 0.12f;

        Collider _collider;
        bool _hovered;

        public UnityEvent OnPressed => onPressed;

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
        /// Public so any input source can press the button. Re-entrant calls are ignored by
        /// FireEmergencySystem while the emergency is already active.
        /// </summary>
        public void Press()
        {
            if (system == null) system = FindInParents();
            if (system == null) return;

            system.TriggerEmergency();
            onPressed.Invoke();
        }

        FireEmergencySystem FindInParents()
        {
            // The builder parents the button under the system, but tolerate a flat hierarchy.
            var s = GetComponentInParent<FireEmergencySystem>();
            if (s != null) return s;

            return FindObjectOfType<FireEmergencySystem>();
        }

#if UNITY_EDITOR
        void Update()
        {
            // Editor-only convenience: click the button in the Game view to test the scenario
            // without a headset. Stripped from player builds.
            if (!Application.isPlaying) return;

            HandleHover();

            if (_hovered && UnityEngine.InputSystem.Mouse.current != null
                && UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame)
            {
                Press();
            }
        }

        void HandleHover()
        {
            if (UnityEngine.InputSystem.Mouse.current == null) return;

            Ray ray = UnityEngine.Camera.main != null
                ? UnityEngine.Camera.main.ScreenPointToRay(UnityEngine.InputSystem.Mouse.current.position.ReadValue())
                : new Ray(Vector3.zero, Vector3.forward);

            _hovered = Physics.SphereCast(
                ray,
                editorClickRadius,
                out RaycastHit hit,
                3f,
                ~0,
                QueryTriggerInteraction.Collide)
                && hit.collider.transform.IsChildOf(transform);
        }
#endif
    }
}
