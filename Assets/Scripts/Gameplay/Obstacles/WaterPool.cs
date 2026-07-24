using System.Collections;
using UnityEngine;

/// <summary>
/// Water pool obstacle — deadly on contact, shows splash VFX on entry.
/// Water surface animates with a wave shader-compatible sine displacement.
/// </summary>
public class WaterPool : ObstacleBase
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Water Surface")]
    [SerializeField] private Renderer _waterRenderer;
    [SerializeField] private float    _waveSpeed     = 0.8f;
    [SerializeField] private float    _waveScale     = 0.3f;

    [Header("Ripple VFX")]
    [SerializeField] private float    _rippleInterval = 1.5f;

    // ──────────────────────────────────────────────
    //  Shader property IDs
    // ──────────────────────────────────────────────
    private static readonly int WAVE_TIME   = Shader.PropertyToID("_WaveTime");
    private static readonly int WAVE_SCALE  = Shader.PropertyToID("_WaveScale");

    private MaterialPropertyBlock _mpb;
    private float _rippleTimer = 0f;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        _mpb = new MaterialPropertyBlock();
        GetComponent<Collider>().isTrigger = true;
    }

    private void Update()
    {
        // Animate water
        if (_waterRenderer != null)
        {
            _waterRenderer.GetPropertyBlock(_mpb);
            _mpb.SetFloat(WAVE_TIME,  Time.time * _waveSpeed);
            _mpb.SetFloat(WAVE_SCALE, _waveScale);
            _waterRenderer.SetPropertyBlock(_mpb);
        }

        // Periodic ambient ripple
        _rippleTimer -= Time.deltaTime;
        if (_rippleTimer <= 0f)
        {
            _rippleTimer = _rippleInterval;
            VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.WaterSplash,
                transform.position + Vector3.up * 0.05f);
        }
    }

    // ──────────────────────────────────────────────
    //  Override trigger (water uses trigger, not collision)
    // ──────────────────────────────────────────────
    private new void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || !_isDeadly) return;

        // Splash
        AudioManagerExtended.Instance?.PlayWaterSplash();
        VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.WaterSplash,
            other.ClosestPoint(transform.position));
        FindObjectOfType<CameraController>()?.Shake(0.3f, 12f, 0.25f);

        other.GetComponent<PlayerController>()?.Die();
    }
}
