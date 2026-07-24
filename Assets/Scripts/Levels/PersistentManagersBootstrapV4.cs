using UnityEngine;

/// <summary>
/// Phase 4 Persistent Managers Bootstrap.
/// Placed on the same GameObject as PersistentManagersBootstrap (Phase 1).
/// Adds all Phase 4 managers that need to live across scenes.
///
/// Execution order: runs AFTER the Phase 1 bootstrap because it is
/// a separate component with a later script execution order.
/// Set Script Execution Order: PersistentManagersBootstrap = -100,
///                              PersistentManagersBootstrapV4 = -90.
/// </summary>
public class PersistentManagersBootstrapV4 : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector — prefab references (optional)
    // ──────────────────────────────────────────────
    [Header("Phase 4 Manager Prefabs (assign or leave blank for auto-create)")]
    [SerializeField] private GameObject _adsManagerPrefab;
    [SerializeField] private GameObject _analyticsManagerPrefab;
    [SerializeField] private GameObject _crashReporterPrefab;
    [SerializeField] private GameObject _playGamesManagerPrefab;
    [SerializeField] private GameObject _leaderboardManagerPrefab;
    [SerializeField] private GameObject _notificationManagerPrefab;
    [SerializeField] private GameObject _dailyEventManagerPrefab;
    [SerializeField] private GameObject _juiceManagerPrefab;
    [SerializeField] private GameObject _memoryManagerPrefab;
    [SerializeField] private GameObject _particleBudgetManagerPrefab;
    [SerializeField] private GameObject _asyncSceneLoaderPrefab;
    [SerializeField] private GameObject _physicsOptimizerPrefab;
    [SerializeField] private GameObject _continueSystemPrefab;
    [SerializeField] private GameObject _loadingScreenPrefab;
    [SerializeField] private GameObject _saveSecureExtPrefab;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private static bool _v4Initialized = false;

    private void Awake()
    {
        if (_v4Initialized) return;
        _v4Initialized = true;

        EnsureManager<AdsManager>          (_adsManagerPrefab,         "AdsManager");
        EnsureManager<AnalyticsManager>    (_analyticsManagerPrefab,   "AnalyticsManager");
        EnsureManager<CrashReporter>       (_crashReporterPrefab,      "CrashReporter");
        EnsureManager<PlayGamesManager>    (_playGamesManagerPrefab,   "PlayGamesManager");
        EnsureManager<LeaderboardManager>  (_leaderboardManagerPrefab, "LeaderboardManager");
        EnsureManager<NotificationManager> (_notificationManagerPrefab,"NotificationManager");
        EnsureManager<DailyEventManager>   (_dailyEventManagerPrefab,  "DailyEventManager");
        EnsureManager<GameJuiceManager>    (_juiceManagerPrefab,       "GameJuiceManager");
        EnsureManager<MemoryManager>       (_memoryManagerPrefab,      "MemoryManager");
        EnsureManager<ParticleBudgetManager>(_particleBudgetManagerPrefab,"ParticleBudgetManager");
        EnsureManager<AsyncSceneLoader>    (_asyncSceneLoaderPrefab,   "AsyncSceneLoader");
        EnsureManager<PhysicsOptimizer>    (_physicsOptimizerPrefab,   "PhysicsOptimizer");
        EnsureManager<SaveManagerSecureExtension>(_saveSecureExtPrefab,"SaveManagerSecure");

        Debug.Log("[Bootstrap V4] All Phase 4 managers initialised.");
    }

    // ──────────────────────────────────────────────
    //  Helper — instantiate from prefab or create bare GO
    // ──────────────────────────────────────────────
    private static T EnsureManager<T>(GameObject prefab, string fallbackName)
        where T : MonoBehaviour
    {
        // Already exists?
        var existing = FindObjectOfType<T>();
        if (existing != null) return existing;

        GameObject go;
        if (prefab != null)
        {
            go = Instantiate(prefab);
        }
        else
        {
            go = new GameObject(fallbackName);
            go.AddComponent<T>();
        }

        DontDestroyOnLoad(go);
        return go.GetComponent<T>();
    }
}
