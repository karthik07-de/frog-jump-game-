using UnityEngine;

/// <summary>
/// Animates volumetric sun ray shafts by scaling and fading a set of
/// quad/plane children over time. Works without post-processing —
/// uses additive-blended transparent mesh planes.
/// </summary>
public class SunRayEffect : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Rays")]
    [SerializeField] private Renderer[] _rayPlanes;

    [Header("Animation")]
    [SerializeField] private float _pulseSpeed   = 0.5f;
    [SerializeField] private float _minAlpha     = 0.05f;
    [SerializeField] private float _maxAlpha     = 0.25f;
    [SerializeField] private float _scaleVariance= 0.08f;

    [Header("Rotation")]
    [SerializeField] private float _rotateSpeed  = 2f;   // slow rotate around Y

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private MaterialPropertyBlock _mpb;
    private float[]               _offsets;
    private static readonly int   COLOR_ID = Shader.PropertyToID("_BaseColor");

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        _mpb     = new MaterialPropertyBlock();
        _offsets = new float[_rayPlanes?.Length ?? 0];
        for (int i = 0; i < _offsets.Length; i++)
            _offsets[i] = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        // Slow rotation of the whole group
        transform.Rotate(Vector3.up, _rotateSpeed * Time.deltaTime, Space.World);

        if (_rayPlanes == null) return;

        for (int i = 0; i < _rayPlanes.Length; i++)
        {
            if (_rayPlanes[i] == null) continue;

            float alpha = Mathf.Lerp(_minAlpha, _maxAlpha,
                (Mathf.Sin(Time.time * _pulseSpeed + _offsets[i]) + 1f) * 0.5f);

            _rayPlanes[i].GetPropertyBlock(_mpb);
            var c = _mpb.GetColor(COLOR_ID);
            c.a  = alpha;
            _mpb.SetColor(COLOR_ID, c);
            _rayPlanes[i].SetPropertyBlock(_mpb);

            // Slight scale pulse
            float s = 1f + Mathf.Sin(Time.time * _pulseSpeed * 1.3f + _offsets[i])
                           * _scaleVariance;
            _rayPlanes[i].transform.localScale = new Vector3(s, 1f, 1f);
        }
    }
}
