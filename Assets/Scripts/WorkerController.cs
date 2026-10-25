using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[AddComponentMenu("Training/Worker Controller")]
public class WorkerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float walkSpeed = 2.4f;
    [SerializeField] float runSpeed = 4.6f;
    [SerializeField] float acceleration = 16f;
    [SerializeField] float gravity = -18f;
    [SerializeField] float jumpHeight = 1.1f;

    [Header("Look")]
    [SerializeField] Transform headPivot;
    [SerializeField] float mouseSensitivity = 2.2f;
    [SerializeField] float gamepadSensitivity = 140f;
    [SerializeField] float minPitch = -75f;
    [SerializeField] float maxPitch = 75f;
    [Tooltip("How far the head can yaw before the body starts turning to follow.")]
    [SerializeField] float maxHeadYaw = 35f;
    [Tooltip("How quickly the body catches up to the look direction.")]
    [SerializeField] float bodyTurnSpeed = 12f;

    [Header("Options")]
    [SerializeField] bool lockCursor = true;
    [SerializeField] bool faceMoveDirection;

    [Header("Animation")]
    [Tooltip("Drives the Animator 'Speed' parameter. Auto-found in children when left empty.")]
    [SerializeField] Animator animator;
    [Tooltip("Float parameter on the Animator that receives the horizontal speed in m/s.")]
    [SerializeField] string speedParameter = "Speed";
    [SerializeField] float speedDampTime = 0.1f;

    CharacterController _controller;
    Vector3 _horizontal;
    Vector3 _vertical;
    float _yaw;
    float _pitch;
    int _speedHash;
    bool _speedHashValid;

    public bool InputEnabled { get; set; } = true;
    public Vector3 HorizontalVelocity => _horizontal;
    public bool IsGrounded => _controller != null && _controller.isGrounded;

    /// <summary>Body yaw in degrees, for camera rigs that follow the worker.</summary>
    public float BodyYaw => transform.eulerAngles.y;

    /// <summary>Head pitch in degrees, clamped to minPitch/maxPitch.</summary>
    public float HeadPitch => _pitch;

    public float WalkSpeed => walkSpeed;
    public float RunSpeed => runSpeed;

void Awake()
    {
        _controller = GetComponent<CharacterController>();
        if (headPivot == null) headPivot = transform.Find("HeadPivot");
        _yaw = transform.eulerAngles.y;
        CacheAnimator();
        ApplyCursorState();
    }

    /// <summary>
    /// Resolves the Animator that should receive the speed parameter and checks that it actually
    /// declares it, so a missing parameter logs once instead of every frame.
    /// </summary>
    void CacheAnimator()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();

        _speedHashValid = false;
        if (animator == null) return;

        _speedHash = Animator.StringToHash(speedParameter);

        // The parameter only exists once an AnimatorController is assigned, so re-check on enable.
        if (animator.runtimeAnimatorController == null) return;

        foreach (AnimatorControllerParameter p in animator.parameters)
        {
            if (p.nameHash == _speedHash && p.type == AnimatorControllerParameterType.Float)
            {
                _speedHashValid = true;
                return;
            }
        }

        Debug.LogWarning($"[WorkerController] Animator '{animator.name}' has no float parameter '{speedParameter}'.", this);
    }

    void OnEnable()
    {
        ApplyCursorState();
        CacheAnimator();
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if (!InputEnabled) return;
        ReadLook();
        ReadMove();
        ReadVertical();
        _controller.Move((_horizontal + _vertical) * Time.deltaTime);
        PushSpeedToAnimator();
    }

    /// <summary>
    /// Feeds the animator the magnitude of horizontal movement so the Speed parameter can drive
    /// the Idle/Walk/Run transitions.
    /// </summary>
    void PushSpeedToAnimator()
    {
        if (!_speedHashValid || animator == null) return;
        animator.SetFloat(_speedHash, _horizontal.magnitude, speedDampTime, Time.deltaTime);
    }

    void ApplyCursorState()
    {
        if (!lockCursor) return;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void ReadLook()
    {
        Vector2 look = Vector2.zero;

        if (Mouse.current != null) look += Mouse.current.delta.ReadValue() * mouseSensitivity;
        if (Gamepad.current != null) look += Gamepad.current.rightStick.ReadValue() * (gamepadSensitivity * Time.deltaTime);

        if (look.sqrMagnitude > 1e-6f)
        {
            _yaw += look.x;
            _pitch = Mathf.Clamp(_pitch - look.y, minPitch, maxPitch);
        }

        // If the worker is moving and auto-facing is on, steer the body toward the
        // direction of travel; otherwise the body simply follows the look yaw.
        if (faceMoveDirection && _horizontal.sqrMagnitude > 0.04f)
        {
            float desired = Mathf.Atan2(_horizontal.x, _horizontal.z) * Mathf.Rad2Deg;
            _yaw = Mathf.LerpAngle(_yaw, desired, rotationLerp);
        }

        // Body turns to follow the look direction, but only once the head has hit its
        // yaw limit. This lets the worker glance around without spinning the whole body.
        float bodyYaw = _yaw;
        float headYaw = 0f;
        float delta = Mathf.DeltaAngle(bodyYaw, Mathf.Repeat(_yaw, 360f));

        if (Mathf.Abs(delta) > maxHeadYaw)
        {
            headYaw = Mathf.Clamp(delta, -maxHeadYaw, maxHeadYaw);
            bodyYaw = _yaw - headYaw;
        }
        else
        {
            bodyYaw = _yaw;
        }

        bodyYaw = Mathf.LerpAngle(transform.eulerAngles.y, bodyYaw, ExpSmoothing(bodyTurnSpeed));
        transform.rotation = Quaternion.Euler(0f, bodyYaw, 0f);

        if (headPivot != null) headPivot.localRotation = Quaternion.Euler(_pitch, headYaw, 0f);
    }

    /// <summary>Frame-rate independent smoothing factor for a given rate (higher = snappier).</summary>
    static float ExpSmoothing(float rate) => 1f - Mathf.Exp(-rate * Time.deltaTime);

    float rotationLerp => 1f - Mathf.Exp(-12f * Time.deltaTime);

    void ReadMove()
    {
        Vector2 input = Vector2.zero;
        bool run = false;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) input.y += 1f;
            if (Keyboard.current.sKey.isPressed) input.y -= 1f;
            if (Keyboard.current.dKey.isPressed) input.x += 1f;
            if (Keyboard.current.aKey.isPressed) input.x -= 1f;
            run = Keyboard.current.leftShiftKey.isPressed;
        }

        if (Gamepad.current != null)
        {
            Vector2 stick = Gamepad.current.leftStick.ReadValue();
            if (stick.sqrMagnitude > 0.04f) input += stick;
            run |= Gamepad.current.leftStickButton.isPressed;
        }

        input = Vector2.ClampMagnitude(input, 1f);

        Vector3 wish = transform.right * input.x + transform.forward * input.y;
        float speed = run ? runSpeed : walkSpeed;
        _horizontal = Vector3.MoveTowards(_horizontal, wish * speed, acceleration * Time.deltaTime);

        if (_horizontal.sqrMagnitude < 1e-4f) _horizontal = Vector3.zero;
    }

    void ReadVertical()
    {
        if (_controller.isGrounded)
        {
            if (_vertical.y < 0f) _vertical.y = -2f;

            bool jump = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
            if (!jump && Gamepad.current != null) jump = Gamepad.current.buttonSouth.wasPressedThisFrame;

            if (jump) _vertical.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        else
        {
            _vertical.y += gravity * Time.deltaTime;
        }
    }

    public void Teleport(Vector3 position)
    {
        _controller.enabled = false;
        transform.position = position;
        _horizontal = Vector3.zero;
        _vertical = Vector3.zero;
        _controller.enabled = true;
    }

    void OnValidate()
    {
        walkSpeed = Mathf.Max(0f, walkSpeed);
        runSpeed = Mathf.Max(walkSpeed, runSpeed);
        acceleration = Mathf.Max(0.1f, acceleration);
        mouseSensitivity = Mathf.Max(0f, mouseSensitivity);
    }
}