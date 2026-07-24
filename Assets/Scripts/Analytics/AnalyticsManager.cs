using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Analytics Manager — wraps Firebase Analytics behind a clean interface.
/// All game systems call AnalyticsManager.Instance.LogEvent(…) and never
/// import Firebase types directly.
///
/// Compiles without Firebase installed (#if FIREBASE guards all SDK calls).
/// Add FIREBASE to Scripting Define Symbols after importing the package.
///
/// Firebase package:
///   Window > Package Manager > Add from git URL
///   https://firebase.google.com/docs/unity/setup
/// </summary>
public class AnalyticsManager : MonoBehaviour
{
    public static AnalyticsManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Configuration
    // ──────────────────────────────────────────────
    [Header("Settings")]
    [SerializeField] private bool _enableInEditor  = true;
    [SerializeField] private bool _verboseLogging  = false;

    // Session tracking
    private float   _sessionStart;
    private int     _levelsThisSession;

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
        _sessionStart = Time.realtimeSinceStartup;
        InitFirebase();
        LogEvent("session_start");

        // Hook game events
        GameManager.OnGameStateChanged.AddListener(OnGameStateChanged);
        GameManager.OnCoinsChanged.AddListener(coins =>
            LogEvent("coins_changed", "session_coins", coins.ToString()));
    }

    private void OnDestroy()
    {
        GameManager.OnGameStateChanged.RemoveListener(OnGameStateChanged);
        float duration = Time.realtimeSinceStartup - _sessionStart;
        LogEvent("session_end", "duration_seconds", Mathf.RoundToInt(duration).ToString());
    }

    // ──────────────────────────────────────────────
    //  Firebase init
    // ──────────────────────────────────────────────
    private void InitFirebase()
    {
#if FIREBASE
        Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            if (task.Result == Firebase.DependencyStatus.Available)
            {
                Firebase.Analytics.FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                Debug.Log("[Analytics] Firebase initialised.");
            }
            else
                Debug.LogError("[Analytics] Firebase init failed: " + task.Result);
        });
#else
        if (_verboseLogging) Debug.Log("[Analytics] Firebase not installed — stub mode.");
#endif
    }

    // ──────────────────────────────────────────────
    //  Core logging API
    // ──────────────────────────────────────────────
    /// <summary>Log an event with optional key-value pairs (max 25 params per Firebase docs).</summary>
    public void LogEvent(string eventName, params string[] kvPairs)
    {
        if (!ShouldLog()) return;

        if (_verboseLogging)
        {
            string pairs = kvPairs != null && kvPairs.Length > 0
                ? " | " + string.Join(", ", kvPairs) : "";
            Debug.Log($"[Analytics] {eventName}{pairs}");
        }

#if FIREBASE
        if (kvPairs == null || kvPairs.Length == 0)
        {
            Firebase.Analytics.FirebaseAnalytics.LogEvent(eventName);
            return;
        }

        var parameters = new List<Firebase.Analytics.Parameter>();
        for (int i = 0; i + 1 < kvPairs.Length; i += 2)
            parameters.Add(new Firebase.Analytics.Parameter(kvPairs[i], kvPairs[i + 1]));

        Firebase.Analytics.FirebaseAnalytics.LogEvent(eventName, parameters.ToArray());
#endif
    }

    /// <summary>Log an event with a single integer value (cleaner for counters).</summary>
    public void LogEvent(string eventName, string paramKey, int value)
        => LogEvent(eventName, paramKey, value.ToString());

    // ──────────────────────────────────────────────
    //  Standard game events (typed wrappers)
    // ──────────────────────────────────────────────
    public void LogLevelStart(int level, string worldId)
        => LogEvent("level_start", "level", level.ToString(), "world", worldId);

    public void LogLevelComplete(int level, int coins, int jumps, float time, int stars)
        => LogEvent("level_complete",
               "level", level.ToString(),
               "coins", coins.ToString(),
               "jumps", jumps.ToString(),
               "time",  Mathf.RoundToInt(time).ToString(),
               "stars", stars.ToString());

    public void LogLevelFail(int level, string cause)
        => LogEvent("level_fail", "level", level.ToString(), "cause", cause);

    public void LogPurchase(string itemId, string currency, int price)
        => LogEvent("purchase", "item", itemId, "currency", currency, "price", price.ToString());

    public void LogAdWatched(string context) => LogEvent("ad_watched", "context", context);
    public void LogDailyLogin(int streak)    => LogEvent("daily_login", "streak", streak.ToString());
    public void LogSpinResult(string result) => LogEvent("spin_result", "reward", result);

    public void LogScreenView(string screenName)
    {
#if FIREBASE
        Firebase.Analytics.FirebaseAnalytics.LogEvent(
            Firebase.Analytics.FirebaseAnalytics.EventScreenView,
            new Firebase.Analytics.Parameter(
                Firebase.Analytics.FirebaseAnalytics.ParameterScreenName, screenName));
#else
        if (_verboseLogging) Debug.Log($"[Analytics] Screen: {screenName}");
#endif
    }

    // ──────────────────────────────────────────────
    //  Game state hook
    // ──────────────────────────────────────────────
    private void OnGameStateChanged(GameManager.GameState state)
    {
        var lm = LevelManager.Instance;
        switch (state)
        {
            case GameManager.GameState.Playing:
                LogLevelStart(lm?.CurrentLevel?.LevelNumber ?? 0,
                              lm?.CurrentLevel?.SceneName  ?? "unknown");
                _levelsThisSession++;
                break;

            case GameManager.GameState.LevelComplete:
                var gm = GameManager.Instance;
                LogLevelComplete(
                    lm?.CurrentLevel?.LevelNumber ?? 0,
                    gm?.CoinsThisRun  ?? 0,
                    gm?.JumpsThisRun  ?? 0,
                    Time.realtimeSinceStartup - _sessionStart,
                    lm?.CurrentLevel?.GetStars(gm?.CoinsThisRun ?? 0) ?? 0);
                break;

            case GameManager.GameState.GameOver:
                LogLevelFail(lm?.CurrentLevel?.LevelNumber ?? 0, "death");
                break;
        }
    }

    // ──────────────────────────────────────────────
    //  Helper
    // ──────────────────────────────────────────────
    private bool ShouldLog()
    {
#if UNITY_EDITOR
        return _enableInEditor;
#else
        return true;
#endif
    }
}
