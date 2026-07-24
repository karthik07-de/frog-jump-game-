using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

/// <summary>
/// Async Scene Loader — wraps Unity's SceneManager with:
///  • Loading screen integration
///  • Minimum display time (avoids flash)
///  • Progress reporting
///  • Addressables fallback
///  • Additive / single mode
///  • Pre-warm coroutine (pre-loads next level in background)
///
/// Used by LevelManager instead of SceneManager.LoadSceneAsync directly.
/// Drop on PersistentManagers prefab.
/// </summary>
public class AsyncSceneLoader : MonoBehaviour
{
    public static AsyncSceneLoader Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Events
    // ──────────────────────────────────────────────
    public static readonly UnityEvent<float>  OnProgress  = new UnityEvent<float>();
    public static readonly UnityEvent<string> OnSceneReady = new UnityEvent<string>();

    // ──────────────────────────────────────────────
    //  Config
    // ──────────────────────────────────────────────
    [Header("Config")]
    [SerializeField] private float _minLoadTime      = 0.8f;
    [SerializeField] private bool  _useAddressables  = false;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private bool _isLoading = false;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ──────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────
    /// <summary>Load a scene with full loading screen flow.</summary>
    public void LoadScene(string sceneName, int worldIndex = 0, Action onComplete = null)
    {
        if (_isLoading)
        {
            Debug.LogWarning("[AsyncSceneLoader] Already loading a scene.");
            return;
        }
        StartCoroutine(LoadRoutine(sceneName, worldIndex, onComplete));
    }

    /// <summary>Pre-warm the next level in the background (additive, then unload).</summary>
    public void PreWarm(string sceneName)
    {
        StartCoroutine(PreWarmRoutine(sceneName));
    }

    // ──────────────────────────────────────────────
    //  Load routine
    // ──────────────────────────────────────────────
    private IEnumerator LoadRoutine(string sceneName, int worldIndex, Action onComplete)
    {
        _isLoading = true;
        CrashReporter.Instance?.Breadcrumb($"LOAD_SCENE:{sceneName}");

        // Show loading screen
        LoadingScreenUI.Instance?.Show(worldIndex);

        float startTime = Time.realtimeSinceStartup;

#if ADDRESSABLES
        if (_useAddressables)
        {
            bool done = false;
            AddressablesLoader.Instance?.LoadScene(sceneName,
                onLoaded: () => done = true,
                onProgress: p => LoadingScreenUI.Instance?.SetProgress(p));
            while (!done) yield return null;
        }
        else
        {
            yield return StartCoroutine(BuildSceneLoad(sceneName));
        }
#else
        yield return StartCoroutine(BuildSceneLoad(sceneName));
#endif

        // Enforce minimum display time
        float elapsed = Time.realtimeSinceStartup - startTime;
        if (elapsed < _minLoadTime)
            yield return new WaitForSecondsRealtime(_minLoadTime - elapsed);

        LoadingScreenUI.Instance?.SetProgress(1f);
        if (LoadingScreenUI.Instance != null)
            yield return LoadingScreenUI.Instance.WaitAndHide();

        _isLoading = false;
        OnSceneReady.Invoke(sceneName);
        onComplete?.Invoke();

        AnalyticsManager.Instance?.LogScreenView(sceneName);
    }

    private IEnumerator BuildSceneLoad(string sceneName)
    {
        var op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
        if (op == null) yield break;

        op.allowSceneActivation = false;

        while (op.progress < 0.9f)
        {
            float progress = Mathf.Clamp01(op.progress / 0.9f);
            LoadingScreenUI.Instance?.SetProgress(progress);
            OnProgress.Invoke(progress);
            yield return null;
        }

        LoadingScreenUI.Instance?.SetProgress(0.99f);
        op.allowSceneActivation = true;

        while (!op.isDone) yield return null;
    }

    // ──────────────────────────────────────────────
    //  Pre-warm routine
    // ──────────────────────────────────────────────
    private IEnumerator PreWarmRoutine(string sceneName)
    {
        // Load additively and immediately unload — warms shader cache
        var op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        if (op == null) yield break;
        op.allowSceneActivation = false;

        while (op.progress < 0.9f) yield return null;

        // Don't activate — just let it sit in memory for a beat then unload
        yield return new WaitForSecondsRealtime(0.5f);
        SceneManager.UnloadSceneAsync(sceneName);
    }

    public bool IsLoading => _isLoading;
}
