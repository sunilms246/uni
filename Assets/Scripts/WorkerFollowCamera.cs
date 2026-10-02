using UnityEngine;

[AddComponentMenu("Training/Worker Follow Camera")]
public class WorkerFollowCamera : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] Transform target;
    [SerializeField] Vector3 targetOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Framing")]
    [SerializeField] float distance = 3.4f;
    [SerializeField] float minPitch = -20f;
    [SerializeField] float maxPitch = 65f;
    [SerializeField] float followSharpness = 14f;
    [SerializeField] float rotateSharpness = 18f;

    [Header("Collision")]
    [SerializeField] float collisionRadius = 0.25f;
    [SerializeField] float collisionPadding = 0.12f;

    /// <summary>Set false to let the worker turn the camera body (auto-face) instead.</summary>
    public bool OrbitWithLookYaw { get; set; } = true;

    /// <summary>Extra yaw applied on top of the worker's body yaw.</summary>
    public float YawOffset { get; set; }

    /// <summary>Extra pitch applied on top of the worker's head pitch.</summary>
    public float PitchOffset { get; set; }

    WorkerController _controller;
    float _yaw;
    float _pitch;
    Vector3 _positionVelocity;
    int _mask;

    void Awake()
    {
        _controller = target != null
            ? target.GetComponent<WorkerController>()
            : FindAnyObjectByType<WorkerController>();
        if (target == null && _controller != null) target = _controller.transform;
        _mask = ~0;
    }

    void Start()
    {
        if (target == null)
        {
            Debug.LogWarning("[FollowCam] No target assigned; camera disabled.", this);
            enabled = false;
            return;
        }

        _yaw = InitialYaw();
        _pitch = InitialPitch();
        SnapToTarget();
    }

    float InitialYaw() => target.eulerAngles.y;

    float InitialPitch()
    {
        // Start slightly above horizontal so the first frame frames the body, not the floor.
        return 12f;
    }

    void LateUpdate()
    {
        if (target == null) return;

        float dt = Time.deltaTime;

        if (_controller != null)
        {
            _pitch = Mathf.Clamp(_controller.HeadPitch + PitchOffset, minPitch, maxPitch);
            _yaw = OrbitWithLookYaw ? _controller.BodyYaw + YawOffset : target.eulerAngles.y + YawOffset;
        }

        Vector3 pivot = target.position + targetOffset;
        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);

        Vector3 desired = pivot - rotation * Vector3.forward * distance;

        // Pull in if something is between the pivot and the camera so the view is not blocked.
        float castDistance = Vector3.Distance(pivot, desired);
        if (castDistance > 0.001f)
        {
            Vector3 dir = (desired - pivot) / castDistance;
            if (Physics.SphereCast(pivot, collisionRadius, dir, out RaycastHit hit, castDistance, _mask, QueryTriggerInteraction.Ignore))
            {
                desired = pivot + dir * Mathf.Max(0.05f, hit.distance - collisionPadding);
            }
        }

        transform.position = Vector3.SmoothDamp(
            transform.position, desired, ref _positionVelocity, 1f / Mathf.Max(0.01f, followSharpness), dt);

        transform.rotation = Quaternion.Slerp(
            transform.rotation, rotation, 1f - Mathf.Exp(-rotateSharpness * dt));
    }

    public void SnapToTarget()
    {
        if (target == null) return;

        Vector3 pivot = target.position + targetOffset;
        transform.position = pivot - Quaternion.Euler(_pitch, _yaw, 0f) * Vector3.forward * distance;
        transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
    }
}
