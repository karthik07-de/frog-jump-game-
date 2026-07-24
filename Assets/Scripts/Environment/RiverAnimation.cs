using UnityEngine;

/// <summary>
/// Animates a river/water surface by scrolling the URP Lit material's main texture
/// and a normal map, and pulsing the surface wave height via a shader property.
///
/// Works with any material that exposes _BaseMap and _BumpMap tiling/offset,
/// plus optional custom _WaveTime and _FlowSpeed properties.
/// </summary>
public class RiverAnimation : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Scroll")]
    [SerializeField] private Renderer _waterRenderer;
    [SerializeField] private Vector2  _flowDirection  = new Vector2(0f, 1f);
    [SerializeField] private float    _flowSpeed      = 0.4f;

    [Header("Foam")]
    [SerializeField] private float    _foamSpeed      = 0.15f;
    [SerializeField] private Vector2  _foamDirection  = new Vector2(0.1f, 0.8f);

    [Header("Wave")]
    [SerializeField] private float    _waveAmplitude  = 0.05f;
    [SerializeField] private float    _waveFrequency  = 1.2f;

    [Header("Ripple VFX")]
    [SerializeField] private float    _rippleInterval = 2.5f;

    // ──────────────────────────────────────────────
    //  Shader property IDs
    // ──────────────────────────────────────────────
    private static readonly int ID_BASE_OFFSET  = Shader.PropertyToID("_BaseMap_ST");
    private static readonly int ID_BUMP_OFFSET  = Shader.PropertyToID("_BumpMap_ST");
    private static readonly int ID_WAVE_TIME    = Shader.PropertyToID("_WaveTime");
    private static readonly int ID_FLOW_SPEED   = Shader.PropertyToID("_FlowSpeed");

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private MaterialPropertyBlock _mpb;
    private Vector2 _baseOffset = Vector2.zero;
    private Vector2 _bumpOffset = Vector2.zero;
    private float   _rippleTimer = 0f;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        _mpb = new MaterialPropertyBlock();
        if (_waterRenderer == null)
            _waterRenderer = GetComponent<Renderer>();
    }

    private void Update()
    {
        if (_waterRenderer == null) return;

        _baseOffset += _flowDirection * (_flowSpeed * Time.deltaTime);
        _bumpOffset += _foamDirection * (_foamSpeed * Time.deltaTime);

        // Wrap offsets to avoid float precision issues over long sessions
        _baseOffset.x = Mathf.Repeat(_baseOffset.x, 1f);
        _baseOffset.y = Mathf.Repeat(_baseOffset.y, 1f);
        _bumpOffset.x = Mathf.Repeat(_bumpOffset.x, 1f);
        _bumpOffset.y = Mathf.Repeat(_bumpOffset.y, 1f);

        _waterRenderer.GetPropertyBlock(_mpb);
        _mpb.SetVector(ID_BASE_OFFSET, new Vector4(1f, 1f, _baseOffset.x, _baseOffset.y));
        _mpb.SetVector(ID_BUMP_OFFSET, new Vector4(1f, 1f, _bumpOffset.x, _bumpOffset.y));
        _mpb.SetFloat(ID_WAVE_TIME,  Time.time * _waveFrequency);
        _mpb.SetFloat(ID_FLOW_SPEED, _flowSpeed);
        _waterRenderer.SetPropertyBlock(_mpb);

        // Periodic ripple VFX
        _rippleTimer -= Time.deltaTime;
        if (_rippleTimer <= 0f)
        {
            _rippleTimer = _rippleInterval + Random.Range(-0.5f, 0.5f);
            Vector3 randomPoint = transform.position
                + new Vector3(Random.Range(-2f, 2f), 0.05f, Random.Range(-2f, 2f));
            VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.WaterSplash, randomPoint);
        }
    }
}
