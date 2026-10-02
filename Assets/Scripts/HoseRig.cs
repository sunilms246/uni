using UnityEngine;
using UnityEngine.Rendering;

[AddComponentMenu("Training/Hose Rig")]
public class HoseRig : MonoBehaviour
{
    [Tooltip("Cylinder outlet the hose grows out of.")]
    public Transform start;

    [Tooltip("Torch / equipment inlet the hose plugs into.")]
    public Transform end;

    [Tooltip("How far the hose droops below the straight line between the two ends.")]
    [Min(0f)] public float slack = 0.35f;

    [Min(0.001f)] public float radius = 0.011f;

    [Range(2, 16)] public int controlPoints = 5;

    [Range(3, 16)] public int radialSegments = 8;

    [Range(1, 16)] public int samplesPerSegment = 5;

    [Header("Stability")]
    [Tooltip("How quickly the hose catches up to its endpoints (higher = tighter). This is a light " +
             "lag only, so the tube does not jitter with every frame of the torch bone's animation. " +
             "Keep it high enough that the hose stays visually attached while running.")]
    [Range(1f, 120f)] public float followSharpness = 50f;

    [Tooltip("Combined endpoint movement below this (metres) is ignored. Rebuilding for sub-" +
             "millimetre wobble is wasted work and reads as visible jitter.")]
    [Min(0f)] public float rebuildThreshold = 0.005f;

    [Tooltip("Caps how often the tube mesh is regenerated. 0 = rebuild every frame.")]
    [Min(0f)] public float maxRebuildsPerSecond = 30f;

    public Material material;

    MeshFilter _filter;
    MeshRenderer _renderer;
    Vector3[] _control = System.Array.Empty<Vector3>();
    Vector3 _lastStart;
    Vector3 _lastEnd;
    bool _hasLast;

    // Smoothed endpoints the mesh is actually built from. These lag the real anchors on purpose.
    Vector3 _smoothStart;
    Vector3 _smoothEnd;
    bool _smoothingReady;
    float _timeSinceRebuild;

    void Awake() => Setup();

    void OnEnable()
    {
        // The anchors may have moved while this was disabled (or the domain reloaded), so drop the
        // lag history and snap back before building.
        _smoothingReady = false;
        Rebuild();
    }

    /// <summary>
    /// Creates the MeshFilter/MeshRenderer if missing and builds the tube.
    /// Safe to call from an editor script so the hose is visible outside play mode.
    /// </summary>
    public void Setup()
    {
        _filter = GetComponent<MeshFilter>();
        if (_filter == null) _filter = gameObject.AddComponent<MeshFilter>();

        _renderer = GetComponent<MeshRenderer>();
        if (_renderer == null) _renderer = gameObject.AddComponent<MeshRenderer>();

        if (material != null)
        {
            _renderer.sharedMaterial = material;
            _renderer.shadowCastingMode = ShadowCastingMode.On;
        }

        Rebuild();
    }

    void LateUpdate()
    {
        if (start == null || end == null) return;

        if (!_smoothingReady)
        {
            Rebuild();
            return;
        }

        float dt = Time.deltaTime;

        // Follow the real anchors with a frame-rate independent lag. A hose has mass, so it should
        // trail the torch rather than being welded to it.
        float t = 1f - Mathf.Exp(-Mathf.Max(0.01f, followSharpness) * dt);
        _smoothStart = Vector3.Lerp(_smoothStart, start.position, t);
        _smoothEnd = Vector3.Lerp(_smoothEnd, end.position, t);

        // Rate cap, so a fast animation cannot force a mesh rebuild on every single frame.
        if (maxRebuildsPerSecond > 0f)
        {
            _timeSinceRebuild += dt;
            if (_timeSinceRebuild < 1f / maxRebuildsPerSecond) return;
        }

        // Ignore movement too small to see.
        if (_hasLast)
        {
            float drift = Vector3.Distance(_smoothStart, _lastStart)
                        + Vector3.Distance(_smoothEnd, _lastEnd);
            if (drift < rebuildThreshold) return;
        }

        Rebuild();
    }

    public void Rebuild()
    {
        if (start == null || end == null) return;
        if (_filter == null) _filter = GetComponent<MeshFilter>();

        if (!_smoothingReady)
        {
            _smoothStart = start.position;
            _smoothEnd = end.position;
            _smoothingReady = true;
        }

        _lastStart = _smoothStart;
        _lastEnd = _smoothEnd;
        _hasLast = true;
        _timeSinceRebuild = 0f;

        Vector3 a = _lastStart;
        Vector3 b = _lastEnd;
        float distance = Vector3.Distance(a, b);

        int n = Mathf.Max(2, controlPoints);
        if (_control.Length != n) _control = new Vector3[n];

        float droop = slack * Mathf.Clamp(distance / 0.8f, 0.25f, 1.6f);

        for (int i = 0; i < n; i++)
        {
            float t = i / (float)(n - 1);
            Vector3 p = Vector3.Lerp(a, b, t);
            p.y -= droop * Mathf.Sin(Mathf.PI * t);
            _control[i] = transform.InverseTransformPoint(p);
        }

        Vector3[] path = TubeMeshFactory.Resample(_control, samplesPerSegment);
        if (path.Length < 2) return;

        if (_filter.sharedMesh == null)
        {
            _filter.sharedMesh = TubeMeshFactory.Build(path, radius, radialSegments, name + "_Mesh");
        }
        else
        {
            TubeMeshFactory.WriteTo(_filter.sharedMesh, path, radius, radialSegments);
        }
    }

    void OnValidate()
    {
        radius = Mathf.Max(0.001f, radius);
        slack = Mathf.Max(0f, slack);
        controlPoints = Mathf.Clamp(controlPoints, 2, 16);
        radialSegments = Mathf.Clamp(radialSegments, 3, 16);
        samplesPerSegment = Mathf.Clamp(samplesPerSegment, 1, 16);
        followSharpness = Mathf.Max(0.01f, followSharpness);
        rebuildThreshold = Mathf.Max(0f, rebuildThreshold);
        maxRebuildsPerSecond = Mathf.Max(0f, maxRebuildsPerSecond);
    }
}
