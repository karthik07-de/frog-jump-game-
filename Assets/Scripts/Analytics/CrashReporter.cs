using System;
using UnityEngine;

/// <summary>
/// Crash Reporter — wraps Firebase Crashlytics.
/// Records unhandled exceptions and custom non-fatal errors.
/// Compiles without Firebase (#if FIREBASE guard).
///
/// Also captures:
///  • Application.logMessageReceived errors/exceptions
///  • Low-memory warnings
///  • Custom breadcrumbs for gameplay flow debugging
/// </summary>
public class CrashReporter : MonoBehaviour
{
    public static CrashReporter Instance { get; private set; }

    [Header("Settings")]
    [SerializeField] private bool _enableInEditor    = false;
    [SerializeField] private bool _logBreadcrumbs    = true;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        Application.logMessageReceived += OnLogMessage;
        Application.lowMemory          += OnLowMemory;
    }

    private void OnDisable()
    {
        Application.logMessageReceived -= OnLogMessage;
        Application.lowMemory          -= OnLowMemory;
    }

    // ──────────────────────────────────────────────
    //  Firebase init
    // ──────────────────────────────────────────────
    private void Start()
    {
#if FIREBASE
        Firebase.Crashlytics.Crashlytics.ReportUncaughtExceptionsAsFatal = false;
        Debug.Log("[Crashlytics] Initialised.");
#endif
    }

    // ──────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────
    /// <summary>Log a custom key-value for crash context (e.g. level, skin).</summary>
    public void SetCustomKey(string key, string value)
    {
#if FIREBASE
        Firebase.Crashlytics.Crashlytics.SetCustomKey(key, value);
#endif
    }

    /// <summary>Log a non-fatal exception (e.g. caught save-load error).</summary>
    public void LogException(Exception e, string context = "")
    {
#if FIREBASE
        Firebase.Crashlytics.Crashlytics.LogException(e);
#endif
        Debug.LogError($"[CrashReporter] {context}: {e.Message}");
    }

    /// <summary>Log a breadcrumb for post-crash flow debugging.</summary>
    public void Breadcrumb(string message)
    {
        if (!_logBreadcrumbs) return;
#if FIREBASE
        Firebase.Crashlytics.Crashlytics.Log(message);
#endif
        if (_enableInEditor || !Application.isEditor)
            Debug.Log($"[Breadcrumb] {message}");
    }

    /// <summary>Associate the current Firebase user ID with crash reports.</summary>
    public void SetUserId(string userId)
    {
#if FIREBASE
        Firebase.Crashlytics.Crashlytics.SetUserId(userId);
#endif
    }

    // ──────────────────────────────────────────────
    //  Listeners
    // ──────────────────────────────────────────────
    private void OnLogMessage(string msg, string stackTrace, LogType type)
    {
        if (type != LogType.Exception && type != LogType.Error) return;

#if FIREBASE
        Firebase.Crashlytics.Crashlytics.Log($"[{type}] {msg}\n{stackTrace}");
#endif
    }

    private void OnLowMemory()
    {
        Breadcrumb("LOW_MEMORY_WARNING");
        AnalyticsManager.Instance?.LogEvent("low_memory_warning");
    }
}
