using System.Collections;
using UnityEngine;

/// <summary>
/// Controls Unity's built-in scene fog dynamically.
/// Supports gradual density changes (e.g., entering a misty forest section)
/// and reactive fog puffs when the player lands or triggers an event.
/// </summary>
public class FogController : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Default Fog")]
    [SerializeField] private bool  _enableFog          = true;
    [SerializeField] private Color _fogColor           = new Color(0.7f, 0.85f, 0.7f);
    [SerializeField] private FogMode _fogMode          = FogMode.ExponentialSquared;
    [SerializeField] private float _fogDensity         = 0.02f;
    [SerializeField] private float _fogStartDistance   = 30f;
    [SerializeField] private float _fogEndDistance     = 100f;

    [Header("Drift")]
    [SerializeField] private float _driftAmplitude     = 0.004f;  // density pulse amount
    [SerializeField] private float _driftFrequency     = 0.08f;

    [Header("Dynamic Zones")]
    [SerializeField] private float _transitionDuration = 2f;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private float _targetDensity;
    private Coroutine _transitionCo;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void OnEnable()
    {
        RenderSettings.fog              = _enableFog;
        RenderSettings.fogColor         = _fogColor;
        RenderSettings.fogMode          = _fogMode;
        RenderSettings.fogDensity       = _fogDensity;
        RenderSettings.fogStartDistance = _fogStartDistance;
        RenderSettings.fogEndDistance   = _fogEndDistance;
        _targetDensity                  = _fogDensity;
    }

    private void Update()
    {
        if (!_enableFog) return;

        // Living fog drift
        float drift = Mathf.Sin(Time.time * _driftFrequency * Mathf.PI * 2f)
                      * _driftAmplitude;
        RenderSettings.fogDensity = _targetDensity + drift;
    }

    // ──────────────────────────────────────────────
    //  Public API — zone-based density transitions
    // ──────────────────────────────────────────────
    public void SetFogDensity(float density, float duration = -1f)
    {
        _targetDensity = density;
        if (_transitionCo != null) StopCoroutine(_transitionCo);
        _transitionCo = StartCoroutine(TransitionFog(density,
            duration > 0f ? duration : _transitionDuration));
    }

    public void SetFogColor(Color color, float duration = -1f)
    {
        StartCoroutine(TransitionColor(color,
            duration > 0f ? duration : _transitionDuration));
    }

    private IEnumerator TransitionFog(float target, float duration)
    {
        float start   = RenderSettings.fogDensity;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            RenderSettings.fogDensity = Mathf.Lerp(start, target, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        RenderSettings.fogDensity = target;
    }

    private IEnumerator TransitionColor(Color target, float duration)
    {
        Color start   = RenderSettings.fogColor;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            RenderSettings.fogColor = Color.Lerp(start, target, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        RenderSettings.fogColor = target;
    }
}
