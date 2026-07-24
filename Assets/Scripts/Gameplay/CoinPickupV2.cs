using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Phase 2 coin pickup. Adds glow, sparkle emission, +1 floating text,
/// and a smooth collect arc animation.
/// Works with CoinManager pooling via the OnReturnToPool event.
/// </summary>
public class CoinPickupV2 : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Pool callback
    // ──────────────────────────────────────────────
    public event Action<CoinPickupV2> OnReturnToPool;

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Visuals")]
    [SerializeField] private Renderer  _coinRenderer;
    [SerializeField] private Light     _glowLight;
    [SerializeField] private float     _glowPulseSpeed    = 2f;
    [SerializeField] private float     _glowMinIntensity  = 0.3f;
    [SerializeField] private float     _glowMaxIntensity  = 0.8f;

    [Header("Float & Rotate")]
    [SerializeField] private float     _rotateSpeed       = 150f;
    [SerializeField] private float     _floatAmplitude    = 0.18f;
    [SerializeField] private float     _floatFrequency    = 1.4f;

    [Header("Collect")]
    [SerializeField] private float     _collectDuration   = 0.35f;
    [SerializeField] private GameObject _floatTextPrefab;  // "+1" world-space text prefab

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private int      _value         = 1;
    private Vector3  _originPos;
    private bool     _collected     = false;
    private Collider _col;
    private float    _timeOffset;

    // Material property block for glow without extra draw calls
    private MaterialPropertyBlock _mpb;
    private static readonly int EMISSION_COLOR = Shader.PropertyToID("_EmissionColor");

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        _col = GetComponent<Collider>();
        _mpb = new MaterialPropertyBlock();
    }

    // Called by CoinManager when spawned from pool
    public void Initialize(int value)
    {
        _value      = value;
        _collected  = false;
        _originPos  = transform.position;
        _timeOffset = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
        if (_col)  _col.enabled  = true;
        if (_coinRenderer) _coinRenderer.enabled = true;
    }

    // ──────────────────────────────────────────────
    //  Update — float, rotate, glow pulse
    // ──────────────────────────────────────────────
    private void Update()
    {
        if (_collected) return;

        // Rotate
        transform.Rotate(Vector3.up, _rotateSpeed * Time.deltaTime, Space.World);

        // Float
        float y = _originPos.y + Mathf.Sin((Time.time + _timeOffset)
                  * _floatFrequency * Mathf.PI * 2f) * _floatAmplitude;
        transform.position = new Vector3(transform.position.x, y, transform.position.z);

        // Glow pulse
        if (_glowLight != null)
        {
            _glowLight.intensity = Mathf.Lerp(_glowMinIntensity, _glowMaxIntensity,
                (Mathf.Sin(Time.time * _glowPulseSpeed) + 1f) * 0.5f);
        }

        // Emission pulse
        if (_coinRenderer != null)
        {
            _coinRenderer.GetPropertyBlock(_mpb);
            float t = (Mathf.Sin(Time.time * _glowPulseSpeed + _timeOffset) + 1f) * 0.5f;
            Color emission = Color.Lerp(new Color(0.6f, 0.5f, 0f), new Color(1f, 0.85f, 0f), t);
            _mpb.SetColor(EMISSION_COLOR, emission);
            _coinRenderer.SetPropertyBlock(_mpb);
        }
    }

    // ──────────────────────────────────────────────
    //  Trigger
    // ──────────────────────────────────────────────
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        Collect();
    }

    // ──────────────────────────────────────────────
    //  Collect
    // ──────────────────────────────────────────────
    public void Collect()
    {
        if (_collected) return;
        _collected = true;
        if (_col) _col.enabled = false;

        // Notify managers
        GameManager.Instance?.AddCoin(_value);
        AudioManager.Instance?.PlayCoin();
        VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.CoinFloatText,
            transform.position + Vector3.up * 0.5f);
        VFXManager.Instance?.Play(VFXManager.VFXType.CoinSparkle, transform.position);

        // Spawn +1 floating text
        if (_floatTextPrefab != null)
        {
            var txt = Instantiate(_floatTextPrefab, transform.position + Vector3.up, Quaternion.identity);
            Destroy(txt, 1.2f);
        }

        StartCoroutine(CollectAnimation());
    }

    private IEnumerator CollectAnimation()
    {
        float elapsed     = 0f;
        Vector3 startPos  = transform.position;
        Vector3 endPos    = startPos + new Vector3(0f, 2f, -1f); // arc toward camera
        Vector3 startScale = transform.localScale;

        // Hide glow
        if (_glowLight) _glowLight.enabled = false;

        while (elapsed < _collectDuration)
        {
            float p = elapsed / _collectDuration;
            float ease = EasingFunctions.EaseOutCubic(p);

            transform.position   = Vector3.Lerp(startPos, endPos, ease);
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, ease);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Return to pool
        transform.localScale = startScale;
        OnReturnToPool?.Invoke(this);
    }
}
