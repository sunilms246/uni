using UnityEngine;
using UnityEngine.Events;

namespace WeldingTraining
{
    /// <summary>
    /// Starts the fire emergency scenario when the worker stays near the welding bench for a
    /// sustained dwell time.
    ///
    /// The rule this encodes is "linger too long at the hot work area and you start a fire",
    /// so it is deliberately NOT a single frame test:
    ///   - the worker must be inside the radius every frame; stepping outside resets the timer
    ///     to zero, so pacing back and forth never accumulates;
    ///   - the dwell is measured against the closest point on the bench collider rather than the
    ///     bench pivot, so standing at either end of a 3 m bench counts the same;
    ///   - it fires once and then stays latched.
    ///
    /// Re-arming is automatic and needs no bookkeeping from outside: if the system is not active
    /// the timer is considered disarmed, so calling FireEmergencySystem.ResetEmergency() is enough
    /// to make the trigger live again. Call Rearm() to clear it without touching the system.
    /// </summary>
    [AddComponentMenu("Training/Fire Proximity Trigger")]
    public class FireProximityTrigger : MonoBehaviour
    {
        [Header("Who is being watched")]
        [Tooltip("The worker. Auto-resolved from WorkerController when left empty.")]
        [SerializeField] Transform worker;

        [Header("What counts as the hot work area")]
        [Tooltip("The welding bench. Distance is measured to its closest point, not its pivot.")]
        [SerializeField] Collider bench;

        [Tooltip("Horizontal distance that still counts as 'at the bench'. Ignored if zero.")]
        [SerializeField] float radius = 2.5f;

        [Header("Dwell")]
        [Tooltip("Seconds the worker must stay inside the radius before the fire starts.")]
        [SerializeField] float dwellSeconds = 5f;

        [Header("System")]
        [Tooltip("The fire emergency system this drives. Auto-resolved when left empty.")]
        [SerializeField] FireEmergencySystem system;

        [Tooltip("Invoked once, at the moment the fire is triggered.")]
        [SerializeField] UnityEvent onIgnition = new UnityEvent();

        float _dwell;
bool _fired;

        // Tracks the system's state so the trigger can re-arm on the active -> inactive edge.
        // Without this the latch has to be cleared every frame while the fire burns, which makes
        // HasFired useless to a HUD that wants to show "ignited" for the rest of the drill.
        bool _wasActive;

        /// <summary>How much of the required dwell has elapsed, 0 to 1. Handy for a HUD bar.</summary>
        public float DwellProgress => dwellSeconds <= 0f ? 1f : Mathf.Clamp01(_dwell / dwellSeconds);

        /// <summary>True once the ignition has fired and before the system is reset.</summary>
        public bool HasFired => _fired;

        /// <summary>The system this trigger drives, for UI that wants to read IsActive.</summary>
        public FireEmergencySystem System => system;

        public UnityEvent OnIgnition => onIgnition;

        void Awake()
        {
            Resolve();
        }

        /// <summary>
        /// Fills in any reference the user left blank. Safe to call repeatedly and safe to call
        /// in the editor, which is how the scene builder wires this component.
        /// </summary>
        public void Resolve()
        {
            if (system == null)
                system = FireEmergencySystem.Instance != null
                    ? FireEmergencySystem.Instance
                    : FindAnyObjectByType<FireEmergencySystem>();

            if (worker == null)
            {
                var controller = FindAnyObjectByType<WorkerController>();
                if (controller != null) worker = controller.transform;
            }

            if (bench == null)
            {
                var top = GameObject.Find("WeldingTrainingRoom/WeldBench_Top");
                if (top != null) bench = top.GetComponent<Collider>();
            }
        }

        void OnEnable()
        {
            _dwell = 0f;
            _fired = false;
            _wasActive = false;
        }

        void Update()
        {
            // Resolve lazily too: a scene that builds objects in any order can still hand us a
            // live system on the first Update even if Awake ran too early.
            if (system == null) Resolve();
            if (system == null || worker == null || bench == null) return;

            // While the scenario is already running this trigger is disarmed. The latch is
            // deliberately left set so HasFired stays meaningful; it is cleared on the
            // active -> inactive edge below, which is what makes ResetEmergency() re-arm.
            if (system.IsActive)
            {
                _wasActive = true;
                _dwell = dwellSeconds;
                return;
            }

            // Re-arm once the system has been reset.
            if (_wasActive)
            {
                _wasActive = false;
                _fired = false;
                _dwell = 0f;
            }

            if (_fired) return;

            if (!WithinRange())
            {
                _dwell = 0f;
                return;
            }

            _dwell += Time.deltaTime;

            if (_dwell < dwellSeconds) return;

            _fired = true;
            system.TriggerEmergency();
            onIgnition.Invoke();
        }

        /// <summary>Clears the latched ignition state so the next dwell can fire again.</summary>
        public void Rearm()
        {
            _dwell = 0f;
            _fired = false;
            _wasActive = false;
        }

        /// <summary>
        /// True while the worker is inside the trigger radius. Uses ClosestPoint so the whole
        /// bench, not just its pivot, is a valid spot to stand.
        /// </summary>
        public bool WithinRange()
        {
            if (worker == null || bench == null) return false;
            if (radius <= 0f) return true;

            Vector3 closest = bench.ClosestPoint(worker.position);

            // Dwell on the floor footprint only. Including height would let a worker on the
            // mezzanine count as standing at the bench.
            Vector3 a = worker.position;
            Vector3 b = closest;
            a.y = 0f;
            b.y = 0f;

            return (a - b).sqrMagnitude <= radius * radius;
        }

#if UNITY_EDITOR
        void OnDrawGizmosSelected()
        {
            if (bench == null) return;

            // Ring on the floor at the bench's footprint, not a sphere around the collider.
            Bounds b = bench.bounds;
            Vector3 c = b.center;
            c.y = 0.02f;

            // ClosestPoint measures against the box, so draw the box's XZ outline.
            Gizmos.color = new Color(1f, 0.35f, 0.1f, 0.9f);
            Gizmos.DrawWireCube(c, new Vector3(b.size.x, 0.01f, b.size.z));

            Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.55f);
            float r = radius <= 0f ? 0.1f : radius;
            Gizmos.DrawWireSphere(c, r);
        }
#endif
    }
}