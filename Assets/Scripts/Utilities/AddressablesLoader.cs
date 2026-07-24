using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Addressables Loader — wraps Unity Addressables behind a simple interface.
/// All asset loading in Jump Chain should go through this class.
///
/// Compiles without Addressables (#if ADDRESSABLES guard).
/// Add ADDRESSABLES to Scripting Define Symbols after installing the package:
///   Window > Package Manager > Addressables
///
/// Usage:
///   AddressablesLoader.Instance.LoadAsset<GameObject>("FrogPrefab", go => Instantiate(go));
///   AddressablesLoader.Instance.LoadScene("Gameplay", onLoaded: () => { ... });
/// </summary>
public class AddressablesLoader : MonoBehaviour
{
    public static AddressablesLoader Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Events
    // ──────────────────────────────────────────────
    public static readonly UnityEvent<float> OnLoadProgress = new UnityEvent<float>();

    // ──────────────────────────────────────────────
    //  Cache (prevents re-loading the same asset)
    // ──────────────────────────────────────────────
    private readonly Dictionary<string, UnityEngine.Object> _cache
        = new Dictionary<string, UnityEngine.Object>();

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
    //  Asset loading
    // ──────────────────────────────────────────────
    public void LoadAsset<T>(string address, Action<T> onLoaded) where T : UnityEngine.Object
    {
        if (_cache.TryGetValue(address, out var cached))
        {
            onLoaded?.Invoke(cached as T);
            return;
        }

        StartCoroutine(LoadRoutine<T>(address, onLoaded));
    }

    private IEnumerator LoadRoutine<T>(string address, Action<T> onLoaded) where T : UnityEngine.Object
    {
#if ADDRESSABLES
        var handle = UnityEngine.AddressableAssets.Addressables.LoadAssetAsync<T>(address);
        while (!handle.IsDone)
        {
            OnLoadProgress.Invoke(handle.PercentComplete);
            yield return null;
        }

        if (handle.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
        {
            _cache[address] = handle.Result;
            onLoaded?.Invoke(handle.Result);
        }
        else
        {
            Debug.LogError($"[Addressables] Failed to load '{address}': {handle.OperationException}");
        }
#else
        Debug.LogWarning($"[Addressables] Package not installed. Using Resources fallback for '{address}'.");
        var resource = Resources.Load<T>(address);
        if (resource != null)
        {
            _cache[address] = resource;
            onLoaded?.Invoke(resource);
        }
        else
        {
            Debug.LogError($"[Addressables] Resources fallback also failed for '{address}'.");
        }
        yield return null;
#endif
    }

    // ──────────────────────────────────────────────
    //  Scene loading
    // ──────────────────────────────────────────────
    public void LoadScene(string address, Action onLoaded = null,
                          Action<float> onProgress = null)
    {
        StartCoroutine(LoadSceneRoutine(address, onLoaded, onProgress));
    }

    private IEnumerator LoadSceneRoutine(string address, Action onLoaded, Action<float> onProgress)
    {
        LoadingScreenUI.Instance?.Show();

#if ADDRESSABLES
        var handle = UnityEngine.AddressableAssets.Addressables.LoadSceneAsync(address);
        while (!handle.IsDone)
        {
            float prog = handle.PercentComplete;
            onProgress?.Invoke(prog);
            LoadingScreenUI.Instance?.SetProgress(prog);
            yield return null;
        }

        if (handle.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
        {
            LoadingScreenUI.Instance?.SetProgress(1f);
            yield return LoadingScreenUI.Instance?.WaitAndHide();
            onLoaded?.Invoke();
        }
        else
        {
            Debug.LogError($"[Addressables] Scene load failed: '{address}'");
        }
#else
        var op = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(address);
        if (op != null)
        {
            while (!op.isDone)
            {
                float prog = op.progress;
                onProgress?.Invoke(prog);
                LoadingScreenUI.Instance?.SetProgress(prog);
                yield return null;
            }
        }
        yield return LoadingScreenUI.Instance?.WaitAndHide();
        onLoaded?.Invoke();
#endif
    }

    // ──────────────────────────────────────────────
    //  Release
    // ──────────────────────────────────────────────
    public void Release(string address)
    {
        _cache.Remove(address);
#if ADDRESSABLES
        UnityEngine.AddressableAssets.Addressables.Release(address);
#endif
    }

    public void ReleaseAll()
    {
        _cache.Clear();
    }
}
