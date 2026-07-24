using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Game Juice Manager — centralises all "game feel" effects:
///  • Screen shake (delegates to CameraControllerV2)
///  • Time-scale punch (brief slow-mo then snap back)
///  • Screen flash (full-screen white/colour overlay)
///  • Chromatic aberration pulse (URP Volume)
///  • Vignette pulse (URP Volume)
///  • Hit-stop (tiny freeze on impact)
///
/// All effects are non-blocking coroutines — safe to fire-and-forget.
/// Place on PersistentManagers prefab alongside CameraControllerV2.
/// </summary>
public class GameJuiceManager : MonoBehaviour
{
    public static GameJuiceManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Post Processing Volume")]
    [SerializeField] private Volume _globalVolume;   // assign the URP global volume

    [Header("Screen Flash")]
    [SerializeField] private UnityEngine.UI.Image _flashImage;   // full-screen UI image
    [SerializeField] private Color _hitFlashColor    = new Color(1f, 0.2f, 0.2f, 0.4f);
    [SerializeField] private Color _collectFlashColor = new Color(1f, 0.95f, 0.3f, 0.25f);
    [SerializeField] private Color _victoryFlashColor = new Color(1f, 1f, 1f, 0.5f);

    [Header("Hit Stop")]
    [SerializeField] private float _hitStopDuration = 0.06f;

    // ──────────────────────────────────────────────
    //  Post FX component refs (cached)
    // ──────────────────────────────────────────────
    private ChromaticAberration _chromAb;
    private Vignette            _vignette;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        CacheVolumeComponents();
        if (_flashImage)
        {
            _flashImage.color             = Color.clear;
            _flashImage.raycastTarget     = false;
        }

        // Hook game events
        GameManager.OnGameStateChanged.AddListener(OnGameState);
    }

    private void OnDestroy()
    {
        GameManager.OnGameStateChanged.RemoveListener(OnGameState);
    }

    private void CacheVolumeComponents()
    {
        if (_globalVolume == null) return;
        _globalVolume.profile.TryGet(out _chromAb);
        _globalVolume.profile.TryGet(out _vignette);
    }

    // ──────────────────────────────────────────────
    //  Game state hooks
    // ──────────────────────────────────────────────
    private void OnGameState(GameManager.GameState state)
    {
        switch (state)
        {
            case GameManager.GameState.GameOver:
                ScreenFlash(_hitFlashColor, 0.15f);
                Shake(0.6f, 0.35f);
                HitStop(_hitStopDuration * 3f);
                ChromaticPulse(0.8f, 0.4f);
                break;

            case GameManager.GameState.LevelComplete:
                ScreenFlash(_victoryFlashColor, 0.2f);
                Shake(0.25f, 0.2f);
                VignettePulse(0f, 0.25f);
                break;
        }
    }

    // ──────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────

    /// <summary>Camera trauma shake.</summary>
    public void Shake(float trauma = 0.3f, float duration = 0.3f)
    {
        var cam = FindObjectOfType<CameraControllerV2>();
        cam?.AddTrauma(trauma);
        // Duration handled by CameraControllerV2 decay
    }

    /// <summary>Screen colour flash.</summary>
    public void ScreenFlash(Color color, float duration = 0.15f)
    {
        if (_flashImage == null) return;
        StopAllFlashCoroutines();
        StartCoroutine(FlashRoutine(color, duration));
    }

    public void HitFlash()    => ScreenFlash(_hitFlashColor,    0.1f);
    public void CollectFlash()=> ScreenFlash(_collectFlashColor, 0.08f);
    public void VictoryFlash()=> ScreenFlash(_victoryFlashColor, 0.2f);

    /// <summary>Brief time-scale freeze (hit stop).</summary>
    public void HitStop(float duration = 0.06f)
    {
        StartCoroutine(HitStopRoutine(duration));
    }

    /// <summary>Chromatic aberration spike then fade.</summary>
    public void ChromaticPulse(float intensity = 0.5f, float duration = 0.3f)
    {
        if (_chromAb == null) return;
        StartCoroutine(ChromaticRoutine(intensity, duration));
    }

    /// <summary>Vignette intensity pulse.</summary>
    public void VignettePulse(float targetIntensity = 0.5f, float duration = 0.3f)
    {
        if (_vignette == null) return;
        StartCoroutine(VignetteRoutine(targetIntensity, duration));
    }

    /// <summary>Time-scale slow-motion punch (e.g. on landing).</summary>
    public void SlowMoPunch(float slowScale = 0.3f, float duration = 0.12f)
    {
        StartCoroutine(SlowMoRoutine(slowScale, duration));
    }

    // ──────────────────────────────────────────────
    //  Coroutines
    // ──────────────────────────────────────────────
    private Coroutine _flashRoutine;

    private void StopAllFlashCoroutines()
    {
        if (_flashRoutine != null) StopCoroutine(_flashRoutine);
    }

    private IEnumerator FlashRoutine(Color color, float duration)
    {
        if (_flashImage == null) yield break;
        _flashImage.color = color;
        float half = duration * 0.5f;
        float t = 0f;

        // Hold
        while (t < half) { t += Time.unscaledDeltaTime; yield return null; }

        // Fade out
        t = 0f;
        while (t < half)
        {
            float a = Mathf.Lerp(color.a, 0f, t / half);
            _flashImage.color = new Color(color.r, color.g, color.b, a);
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        _flashImage.color = Color.clear;
    }

    private IEnumerator HitStopRoutine(float duration)
    {
        float prev = Time.timeScale;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = prev;
    }

    private IEnumerator ChromaticRoutine(float peak, float duration)
    {
        float t = 0f;
        float half = duration * 0.5f;

        // Ramp up
        while (t < half)
        {
            _chromAb.intensity.Override(Mathf.Lerp(0f, peak, t / half));
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        // Ramp down
        t = 0f;
        while (t < half)
        {
            _chromAb.intensity.Override(Mathf.Lerp(peak, 0f, t / half));
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        _chromAb.intensity.Override(0f);
    }

    private IEnumerator VignetteRoutine(float target, float duration)
    {
        float start = _vignette.intensity.value;
        float t = 0f;
        float half = duration * 0.5f;

        while (t < half)
        {
            _vignette.intensity.Override(Mathf.Lerp(start, target, t / half));
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        t = 0f;
        while (t < half)
        {
            _vignette.intensity.Override(Mathf.Lerp(target, start, t / half));
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        _vignette.intensity.Override(start);
    }

    private IEnumerator SlowMoRoutine(float slowScale, float duration)
    {
        Time.timeScale = slowScale;
        yield return new WaitForSecondsRealtime(duration);
        // Snap back
        float elapsed = 0f;
        float restore = 0.1f;
        while (elapsed < restore)
        {
            Time.timeScale = Mathf.Lerp(slowScale, 1f, elapsed / restore);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        Time.timeScale = 1f;
    }
}
