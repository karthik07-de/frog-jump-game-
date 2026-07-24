using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Blue crystal gem — premium collectible.
/// Managed by GemManager pool (same pattern as CoinPickupV2).
/// Features: continuous rotation, layered glow, sparkle emission, collect burst.
/// </summary>
public class GemPickup : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Pool callback
    // ──────────────────────────────────────────────
    public event Action<GemPickup> OnReturnToPool;

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Visuals")]
    [SerializeField] private Renderer  _gemRenderer;
    [SerializeField] private Light     _glowLight;
    [SerializeField] private float     _glowBaseIntensity  = 1.2f;
    [SerializeField] private float     _glowPulseAmp       = 0.4f;
    [SerializeField] private float     _glowPulseSpeed     = 1.8f;
    [SerializeField] private Color     _gemColor           = new Color(0.2f, 0.5f, 1f);
    [SerializeField] private Color     _gemEmissionColor   = new Color(0f, 0.8f, 2f);

    [Header("Float & Rotate")]
    [SerializeField] private float     _rotateSpeed        = 80f;
    [SerializeField] private float     _floatAmplitude     = 0.22f;
    [SerializeField] private float     _floatFrequency     = 1.1f;

    [Header("Collect")]
    [SerializeField] private float     _collectDuration    = 0.4f;
    [SerializeField] private GameObject _floatTextPrefab;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private bool     _collected  = false;
    private Vector3  _originPos;
    private Collider _col;
    private float    _timeOffset;

    private MaterialPropertyBlock _mpb;
    private static readonly int EMISSION_COLOR = Shader.PropertyToID("_EmissionColor");
    private static readonly int BASE_COLOR     = Shader.PropertyToID("_BaseColor");

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        _col = GetComponent<Collider>();
        _mpb = new MaterialPropertyBlock();
        SetupVisuals();
    }

    private void SetupVisuals()
    {
        if (_gemRenderer != null)
        {
            _gemRenderer.GetPropertyBlock(_mpb);
            _mpb.SetColor(BASE_COLOR,     _gemColor);
            _mpb.SetColor(EMISSION_COLOR, _gemEmissionColor);
            _gemRenderer.SetPropertyBlock(_mpb);
        }
        if (_glowLight != null)
            _glowLight.color = _gemColor;
    }

    public void Initialize()
    {
        _collected  = false;
        _originPos  = transform.position;
        _timeOffset = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
        if (_col)         _col.enabled         = true;
        if (_gemRenderer) _gemRenderer.enabled  = true;
        if (_glowLight)   _glowLight.enabled    = true;
    }

    // ──────────────────────────────────────────────
    //  Update
    // ──────────────────────────────────────────────
    private void Update()
    {
        if (_collected) return;

        // Multi-axis slow rotation for crystal look
        transform.Rotate(Vector3.up,      _rotateSpeed * 0.7f * Time.deltaTime, Space.World);
        transform.Rotate(Vector3.forward, _rotateSpeed * 0.3f * Time.deltaTime, Space.World);

        // Float
        float y = _originPos.y + Mathf.Sin((Time.time + _timeOffset)
                  * _floatFrequency * Mathf.PI * 2f) * _floatAmplitude;
        transform.position = new Vector3(transform.position.x, y, transform.position.z);

        // Glow pulse
        if (_glowLight != null)
        {
            _glowLight.intensity = _glowBaseIntensity
                + Mathf.Sin(Time.time * _glowPulseSpeed + _timeOffset) * _glowPulseAmp;
        }

        // Emission pulse
        if (_gemRenderer != null)
        {
            _gemRenderer.GetPropertyBlock(_mpb);
            float t = (Mathf.Sin(Time.time * _glowPulseSpeed * 0.8f + _timeOffset) + 1f) * 0.5f;
            _mpb.SetColor(EMISSION_COLOR, _gemEmissionColor * Mathf.Lerp(0.8f, 2f, t));
            _gemRenderer.SetPropertyBlock(_mpb);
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

        GemManager.Instance?.AddGem(1);
        AudioManagerExtended.Instance?.PlayGemCollect();
        VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.GemSparkle,
            transform.position, Quaternion.identity);

        // Floating text
        if (_floatTextPrefab != null)
        {
            var txt = Instantiate(_floatTextPrefab, transform.position + Vector3.up, Quaternion.identity);
            Destroy(txt, 1.2f);
        }

        StartCoroutine(CollectAnimation());
    }

    private IEnumerator CollectAnimation()
    {
        float    elapsed    = 0f;
        Vector3  startPos   = transform.position;
        Vector3  startScale = transform.localScale;
        if (_glowLight) _glowLight.enabled = false;

        while (elapsed < _collectDuration)
        {
            float p    = elapsed / _collectDuration;
            float ease = EasingFunctions.EaseOutBack(p);

            transform.position   = Vector3.Lerp(startPos, startPos + Vector3.up * 2.5f, p);
            float s = Mathf.Lerp(1f, 1.4f, Mathf.Sin(p * Mathf.PI)); // swell then shrink
            s = Mathf.Lerp(s, 0f, p);
            transform.localScale = startScale * s;

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localScale = startScale;
        OnReturnToPool?.Invoke(this);
    }
}
