using System.Collections;
using UnityEngine;
using UnityEngine.Profiling;

/// <summary>
/// Memory Manager — monitors heap usage and proactively frees resources
/// before the OS kills the app on low-memory mobile devices.
///
/// Strategy:
///  1. Poll Profiler.GetTotalAllocatedMemoryLong every N seconds.
///  2. If usage exceeds a threshold, fire a trim event.
///  3. All pooling systems listen to OnMemoryPressure and release
///     excess pooled objects back to GC.
///  4. On Application.lowMemory, force an aggressive trim + GC.Collect.
/// </summary>
public class MemoryManager : MonoBehaviour
{
    public static MemoryManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Events
    // ──────────────────────────────────────────────
    public static event System.Action<MemoryPressureLevel> OnMemoryPressure;

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Thresholds (MB)")]
    [SerializeField] private float _warningThresholdMB  = 200f;
    [SerializeField] private float _criticalThresholdMB = 280f;

    [Header("Polling")]
    [SerializeField] private float _pollIntervalSeconds = 10f;

    [Header("Debug")]
    [SerializeField] private bool  _logMemoryStats = false;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private MemoryPressureLevel _currentLevel = MemoryPressureLevel.Normal;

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
        Application.lowMemory += OnLowMemoryCallback;
        StartCoroutine(PollMemory());
    }

    private void OnDestroy()
    {
        Application.lowMemory -= OnLowMemoryCallback;
    }

    // ──────────────────────────────────────────────
    //  Polling
    // ──────────────────────────────────────────────
    private IEnumerator PollMemory()
    {
        while (true)
        {
            yield return new WaitForSeconds(_pollIntervalSeconds);
            CheckMemory();
        }
    }

    private void CheckMemory()
    {
        long totalBytes = Profiler.GetTotalAllocatedMemoryLong();
        float mb = totalBytes / (1024f * 1024f);

        MemoryPressureLevel newLevel;
        if      (mb >= _criticalThresholdMB) newLevel = MemoryPressureLevel.Critical;
        else if (mb >= _warningThresholdMB)  newLevel = MemoryPressureLevel.Warning;
        else                                 newLevel = MemoryPressureLevel.Normal;

        if (_logMemoryStats)
            Debug.Log($"[Memory] {mb:F1} MB allocated — Level: {newLevel}");

        if (newLevel != _currentLevel)
        {
            _currentLevel = newLevel;
            OnMemoryPressure?.Invoke(newLevel);

            if (newLevel >= MemoryPressureLevel.Warning)
                Trim(newLevel);
        }
    }

    // ──────────────────────────────────────────────
    //  Trim
    // ──────────────────────────────────────────────
    private void Trim(MemoryPressureLevel level)
    {
        if (level == MemoryPressureLevel.Critical)
        {
            Debug.LogWarning("[Memory] CRITICAL pressure — forcing GC collect.");
            Resources.UnloadUnusedAssets();
            System.GC.Collect();
            AddressablesLoader.Instance?.ReleaseAll();
        }
        else
        {
            Debug.Log("[Memory] Warning pressure — releasing unused assets.");
            Resources.UnloadUnusedAssets();
        }

        CrashReporter.Instance?.Breadcrumb($"MEMORY_TRIM_{level}");
        AnalyticsManager.Instance?.LogEvent("memory_trim", "level", level.ToString());
    }

    private void OnLowMemoryCallback()
    {
        Debug.LogWarning("[Memory] OS low-memory warning received!");
        _currentLevel = MemoryPressureLevel.Critical;
        OnMemoryPressure?.Invoke(MemoryPressureLevel.Critical);
        Trim(MemoryPressureLevel.Critical);
    }

    // ──────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────
    public float CurrentUsageMB
    {
        get
        {
            long bytes = Profiler.GetTotalAllocatedMemoryLong();
            return bytes / (1024f * 1024f);
        }
    }

    public MemoryPressureLevel CurrentLevel => _currentLevel;
}

public enum MemoryPressureLevel { Normal, Warning, Critical }
