using UnityEngine;

[AddComponentMenu("Training/Worker Procedural Walk")]
public class WorkerProceduralWalk : MonoBehaviour
{
    [Header("Rig")]
    [Tooltip("The rig root (Worker_XBot). Bone references are resolved from here.")]
    [SerializeField] Transform rigRoot;

    [Header("Cadence")]
    [Tooltip("Metres of travel per full two-step cycle. Derives the stride frequency from actual speed, which keeps the feet from slipping.")]
    [SerializeField] float strideCycleLength = 1.9f;
    [SerializeField] float maxStrideFrequency = 2.6f;

    [Header("Legs")]
    [SerializeField] float upperLegSwing = 34f;
    [SerializeField] float lowerLegBend = 46f;
    [SerializeField] float footLift = 16f;

    [Header("Arms")]
    [SerializeField] float armSwing = 22f;
    [SerializeField] float shoulderCounterSwing = 8f;

    [Header("Body")]
    [SerializeField] float hipBobHeight = 0.045f;
    [SerializeField] float hipBobFrequency = 2f;
    [SerializeField] float hipSwayDegrees = 3.5f;
    [SerializeField] float leanIntoSpeed = 7f;

    [Header("Blending")]
    [SerializeField] float blendSpeed = 9f;

    [Header("Fallback")]
    [Tooltip("The procedural walk is only a stand-in for missing animation clips. It switches " +
             "itself off automatically as soon as the Animator has a controller with real motion.")]
    [SerializeField] bool runWhenNoAnimationClips = true;

    // Bone references
    Transform _hips, _spine, _head;
    Transform _leftUpperLeg, _leftLowerLeg, _leftFoot;
    Transform _rightUpperLeg, _rightLowerLeg, _rightFoot;
    Transform _leftArm, _rightArm;
    Transform _leftShoulder, _rightShoulder;

    // Rest pose captured on Awake so the walk is always relative to the imported pose.
    Quaternion _restHips, _restSpine, _restHead;
    Quaternion _restLeftUpper, _restLeftLower, _restLeftFoot;
    Quaternion _restRightUpper, _restRightLower, _restRightFoot;
    Quaternion _restLeftArm, _restRightArm;
    Quaternion _restLeftShoulder, _restRightShoulder;
    Vector3 _restHipsLocalPosition;

    Animator _animator;
    WorkerController _controller;
    float _phase;
    float _blend;

    public bool Enabled { get; set; } = true;

    void Awake()
    {
        _controller = GetComponentInParent<WorkerController>();
        _animator = GetComponentInChildren<Animator>();
        if (rigRoot == null) rigRoot = transform;

        // A real AnimatorController owns the bones; writing local rotations here as well would
        // fight it every frame, so stand down and let the animator drive.
        if (runWhenNoAnimationClips && HasAnimatorMotion())
        {
            Enabled = false;
            return;
        }

        ResolveBones();
        CaptureRestPose();
    }

    /// <summary>True when the Animator is running a controller that actually contains animation clips.</summary>
    bool HasAnimatorMotion()
    {
        if (_animator == null || _animator.runtimeAnimatorController == null) return false;
        return _animator.runtimeAnimatorController.animationClips.Length > 0;
    }

    void ResolveBones()
    {
        _hips = FindBone("Hips");
        _spine = FindBone("Spine");
        _head = FindBone("Head");
        _leftShoulder = FindBone("LeftShoulder");
        _rightShoulder = FindBone("RightShoulder");
        _leftArm = FindBone("LeftArm");
        _rightArm = FindBone("RightArm");
        _leftUpperLeg = FindBone("LeftUpLeg");
        _leftLowerLeg = FindBone("LeftLeg");
        _leftFoot = FindBone("LeftFoot");
        _rightUpperLeg = FindBone("RightUpLeg");
        _rightLowerLeg = FindBone("RightLeg");
        _rightFoot = FindBone("RightFoot");

        if (_hips == null)
        {
            Debug.LogWarning("[Walk] Could not find a Hips bone. Walk animation disabled.", this);
            Enabled = false;
        }
    }

    /// <summary>
    /// Mixamo rigs use "mixamorig:Name"; a re-exported rig may use the bare name or a
    /// Humanoid-mapped name. Try all of them so the script survives a re-export.
    /// </summary>
    Transform FindBone(string name)
    {
        string[] candidates =
        {
            "mixamorig:" + name,
            name,
            MapHumanName(name)
        };

        foreach (string candidate in candidates)
        {
            if (string.IsNullOrEmpty(candidate)) continue;

            var found = rigRoot.GetComponentsInChildren<Transform>(true);
            foreach (Transform t in found)
            {
                if (t.name == candidate) return t;
            }
        }

        return null;
    }

    /// <summary>Maps a Mixamo bone name to the Humanoid name Unity uses after retargeting.</summary>
    static string MapHumanName(string mixamoName)
    {
        switch (mixamoName)
        {
            case "LeftUpLeg": return "LeftUpperLeg";
            case "RightUpLeg": return "RightUpperLeg";
            case "LeftLeg": return "LeftLowerLeg";
            case "RightLeg": return "RightLowerLeg";
            case "LeftArm": return "LeftUpperArm";
            case "RightArm": return "RightUpperArm";
            default: return null;
        }
    }

    void CaptureRestPose()
    {
        if (_hips != null) { _restHips = _hips.localRotation; _restHipsLocalPosition = _hips.localPosition; }
        if (_spine != null) _restSpine = _spine.localRotation;
        if (_head != null) _restHead = _head.localRotation;
        if (_leftShoulder != null) _restLeftShoulder = _leftShoulder.localRotation;
        if (_rightShoulder != null) _restRightShoulder = _rightShoulder.localRotation;
        if (_leftArm != null) _restLeftArm = _leftArm.localRotation;
        if (_rightArm != null) _restRightArm = _rightArm.localRotation;
        if (_leftUpperLeg != null) _restLeftUpper = _leftUpperLeg.localRotation;
        if (_leftLowerLeg != null) _restLeftLower = _leftLowerLeg.localRotation;
        if (_leftFoot != null) _restLeftFoot = _leftFoot.localRotation;
        if (_rightUpperLeg != null) _restRightUpper = _rightUpperLeg.localRotation;
        if (_rightLowerLeg != null) _restRightLower = _rightLowerLeg.localRotation;
        if (_rightFoot != null) _restRightFoot = _rightFoot.localRotation;
    }

    void LateUpdate()
    {
        if (!Enabled) return;

        float dt = Time.deltaTime;
        float speed = _controller != null ? _controller.HorizontalVelocity.magnitude : 0f;
        float runSpeed = Mathf.Max(0.01f, _controller != null ? _controller.RunSpeed : 4.6f);

        // Blend toward the walk pose in proportion to how fast we are travelling.
        float target = Mathf.Clamp01(speed / runSpeed);
        _blend = Mathf.MoveTowards(_blend, target, blendSpeed * dt);

        if (_blend < 0.001f)
        {
            ApplyIdle();
            _phase = 0f;
            return;
        }

        // Drive the stride phase from distance travelled rather than a fixed rate, so the
        // feet stay planted instead of sliding at low or high speeds.
        float frequency = Mathf.Min(maxStrideFrequency, speed / Mathf.Max(0.05f, strideCycleLength));
        _phase += frequency * dt * Mathf.PI * 2f;

        if (_phase > Mathf.PI * 2000f) _phase -= Mathf.PI * 2000f;

        float swing = Mathf.Sin(_phase);
        float swingB = Mathf.Sin(_phase + Mathf.PI);
        float bob = Mathf.Sin(_phase * hipBobFrequency);

        ApplyLeg(_leftUpperLeg, _leftLowerLeg, _leftFoot, swing);
        ApplyLeg(_rightUpperLeg, _rightLowerLeg, _rightFoot, swingB);

        ApplyArm(_leftArm, swingB);
        ApplyArm(_rightArm, swing);

        if (_hips != null)
        {
            _hips.localRotation = _restHips * Quaternion.Euler(0f, 0f, bob * hipSwayDegrees * _blend);
            Vector3 pos = _restHipsLocalPosition;
            pos.y += Mathf.Abs(bob) * hipBobHeight * _blend;
            _hips.localPosition = pos;
        }

        if (_spine != null)
        {
            float lean = leanIntoSpeed * target;
            _spine.localRotation = _restSpine * Quaternion.Euler(lean, 0f, 0f);
        }

        if (_leftShoulder != null) _leftShoulder.localRotation = _restLeftShoulder * Quaternion.Euler(0f, 0f, swing * shoulderCounterSwing * _blend);
        if (_rightShoulder != null) _rightShoulder.localRotation = _restRightShoulder * Quaternion.Euler(0f, 0f, swingB * shoulderCounterSwing * _blend);
    }

    void ApplyLeg(Transform upper, Transform lower, Transform foot, float swing)
    {
        if (upper != null) upper.localRotation = _restLeftUpper * Quaternion.Euler(swing * upperLegSwing * _blend, 0f, 0f);

        // Knees only bend backwards, so drive them from one half of the cycle.
        if (lower != null)
        {
            float bend = Mathf.Max(0f, -swing) * lowerLegBend * _blend;
            Quaternion rest = upper == _leftUpperLeg ? _restLeftLower : _restRightLower;
            lower.localRotation = rest * Quaternion.Euler(bend, 0f, 0f);
        }

        if (foot != null)
        {
            Quaternion rest = upper == _leftUpperLeg ? _restLeftFoot : _restRightFoot;
            foot.localRotation = rest * Quaternion.Euler(Mathf.Max(0f, -swing) * footLift * _blend, 0f, 0f);
        }
    }

    void ApplyArm(Transform arm, float swing)
    {
        if (arm == null) return;

        Quaternion rest = arm == _leftArm ? _restLeftArm : _restRightArm;
        arm.localRotation = rest * Quaternion.Euler(swing * armSwing * _blend, 0f, 0f);
    }

    void ApplyIdle()
    {
        // Return every driven bone to its imported rest pose when standing still.
        if (_hips != null) { _hips.localRotation = _restHips; _hips.localPosition = _restHipsLocalPosition; }
        if (_spine != null) _spine.localRotation = _restSpine;
        if (_leftArm != null) _leftArm.localRotation = _restLeftArm;
        if (_rightArm != null) _rightArm.localRotation = _restRightArm;
        if (_leftShoulder != null) _leftShoulder.localRotation = _restLeftShoulder;
        if (_rightShoulder != null) _rightShoulder.localRotation = _restRightShoulder;
        if (_leftUpperLeg != null) _leftUpperLeg.localRotation = _restLeftUpper;
        if (_rightUpperLeg != null) _rightUpperLeg.localRotation = _restRightUpper;
        if (_leftLowerLeg != null) _leftLowerLeg.localRotation = _restLeftLower;
        if (_rightLowerLeg != null) _rightLowerLeg.localRotation = _restRightLower;
        if (_leftFoot != null) _leftFoot.localRotation = _restLeftFoot;
        if (_rightFoot != null) _rightFoot.localRotation = _restRightFoot;
    }

    void OnValidate()
    {
        strideCycleLength = Mathf.Max(0.1f, strideCycleLength);
        maxStrideFrequency = Mathf.Max(0.1f, maxStrideFrequency);
        blendSpeed = Mathf.Max(0.1f, blendSpeed);
    }
}
