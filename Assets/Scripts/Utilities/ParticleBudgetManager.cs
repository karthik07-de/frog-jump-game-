using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Particle Budget Manager — limits simultaneous active particle systems
/// based on the current graphics tier to maintain 60 FPS on low-end devices.
///
/// Priority system:
///   1  = Gameplay-critical (coin sparkle, jump dust)    — never culled
///   2  = Medium importance (fire, laser sparks)         — culled on Low tier
///   3  = Decorative        (ambient pollen, wind puffs) — culled on Med + Low
///
/// Register every particle system through this manager, or call
/// ParticleBudgetManager.Instance.Play() instead of ps.Play() directly.
/// </summary>
public class ParticleBudgetManager : MonoBehaviour
{
    public static ParticleBudgetManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Budgets per Tier")]
    [SerializeField] private int _budgetHigh   = 32;
    [SerializeField] private int _budgetMedium = 20;
    [SerializeField] private int _budgetLow    = 10;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private int _currentBudget;
    private readonly List<ActiveParticle> _active = new List<ActiveParticle>();

    private struct ActiveParticle
    {
        public ParticleSystem PS;
        public int            Priority;
    }

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        _currentBudget = _budgetHigh;
    }

    private void Start()
    {
        MemoryManager.OnMemoryPressure += OnMemoryPressure;
    }

    private void OnDestroy()
    {
        MemoryManager.OnMemoryPressure -= OnMemoryPressure;
    }

    private void Update()
    {
        // Remove completed systems from tracking
        _active.RemoveAll(ap => ap.PS == null || !ap.PS.isPlaying);
    }

    // ──────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────
    /// <summary>
    /// Play a particle system respecting the current budget.
    /// Priority 1 = critical, 3 = decorative.
    /// Returns true if the system was played.
    /// </summary>
    public bool Play(ParticleSystem ps, int priority = 1)
    {
        if (ps == null) return false;

        // Always allow priority 1
        if (priority > 1 && _active.Count >= _currentBudget)
        {
            // Try to cull a lower-priority active system
            bool culled = TryCullLowerPriority(priority);
            if (!culled) return false;
        }

        ps.Play();
        _active.Add(new ActiveParticle { PS = ps, Priority = priority });
        return true;
    }

    /// <summary>Set quality tier (called from MobilePerformanceManagerExtension).</summary>
    public void SetTier(int tier)
    {
        _currentBudget = tier switch
        {
            0 => _budgetLow,
            1 => _budgetMedium,
            _ => _budgetHigh
        };

        // Stop all priority-3 (decorative) systems if going to medium/low
        if (tier < 2)
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (_active[i].Priority >= 3 && _active[i].PS != null)
                {
                    _active[i].PS.Stop();
                    _active.RemoveAt(i);
                }
            }
        }
    }

    // ──────────────────────────────────────────────
    //  Culling
    // ──────────────────────────────────────────────
    private bool TryCullLowerPriority(int requestedPriority)
    {
        // Find lowest-priority active system with lower priority than request
        int worstIdx = -1;
        int worstPri = int.MinValue;

        for (int i = 0; i < _active.Count; i++)
        {
            if (_active[i].Priority > requestedPriority && _active[i].Priority > worstPri)
            {
                worstPri = _active[i].Priority;
                worstIdx = i;
            }
        }

        if (worstIdx < 0) return false;

        _active[worstIdx].PS?.Stop();
        _active.RemoveAt(worstIdx);
        return true;
    }

    private void OnMemoryPressure(MemoryPressureLevel level)
    {
        if (level >= MemoryPressureLevel.Warning)
            SetTier(level == MemoryPressureLevel.Critical ? 0 : 1);
        else
            SetTier(2);
    }
}
