using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Mission Manager — handles daily and weekly missions.
/// Generates fresh missions each day/week, tracks progress,
/// grants rewards on completion.
/// </summary>
public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Events
    // ──────────────────────────────────────────────
    public static readonly UnityEvent<string>   OnMissionComplete = new UnityEvent<string>();
    public static readonly UnityEvent<string>   OnMissionClaimed  = new UnityEvent<string>();

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [SerializeField] private MissionData[] _missionPool;  // all possible missions
    [SerializeField] private int _dailyMissionCount  = 3;
    [SerializeField] private int _weeklyMissionCount = 2;

    // ──────────────────────────────────────────────
    //  Cache  (refreshed per-session from save)
    // ──────────────────────────────────────────────
    private List<MissionData> _activeDailyMissions   = new List<MissionData>();
    private List<MissionData> _activeWeeklyMissions  = new List<MissionData>();
    private readonly Dictionary<string, MissionData> _dict = new Dictionary<string, MissionData>();

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        foreach (var m in _missionPool)
            if (m != null) _dict[m.MissionId] = m;
    }

    private void Start()
    {
        RefreshMissions();
        HookGameEvents();
    }

    // ──────────────────────────────────────────────
    //  Refresh  (called at session start)
    // ──────────────────────────────────────────────
    public void RefreshMissions()
    {
        _activeDailyMissions  = Pick(MissionCycle.Daily,  _dailyMissionCount);
        _activeWeeklyMissions = Pick(MissionCycle.Weekly, _weeklyMissionCount);
    }

    private List<MissionData> Pick(MissionCycle cycle, int count)
    {
        var pool = new List<MissionData>();
        foreach (var m in _missionPool)
            if (m != null && m.Cycle == cycle) pool.Add(m);

        var result = new List<MissionData>();
        var shuffled = new List<MissionData>(pool);
        for (int i = shuffled.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
        }

        for (int i = 0; i < Mathf.Min(count, shuffled.Count); i++)
            result.Add(shuffled[i]);

        return result;
    }

    // ──────────────────────────────────────────────
    //  Hooks into game events
    // ──────────────────────────────────────────────
    private void HookGameEvents()
    {
        GameManager.OnGameStateChanged.AddListener(state =>
        {
            if (state == GameManager.GameState.LevelComplete)
                IncrementAll(MissionType.FinishLevels, 1);
        });

        GameManager.OnCoinsChanged.AddListener(coins =>
        {
            // Track session coins towards mission
            IncrementAll(MissionType.CollectCoins, 1);
        });

        GameManager.OnJumpsChanged.AddListener(jumps =>
        {
            IncrementAll(MissionType.JumpTimes, 1);
        });
    }

    public void IncrementAll(MissionType type, int amount)
    {
        foreach (var m in _activeDailyMissions)
            if (m.Type == type) Increment(m.MissionId, amount);

        foreach (var m in _activeWeeklyMissions)
            if (m.Type == type) Increment(m.MissionId, amount);
    }

    // ──────────────────────────────────────────────
    //  Progress
    // ──────────────────────────────────────────────
    public void Increment(string missionId, int amount = 1)
    {
        var save = SaveManager.Instance?.Current;
        if (save == null) return;

        int idx = save.MissionIds.IndexOf(missionId);
        if (idx < 0)
        {
            idx = save.MissionIds.Count;
            save.MissionIds.Add(missionId);
            save.MissionProgress.Add(0);
            save.MissionClaimed.Add(false);
        }

        if (!_dict.TryGetValue(missionId, out var m)) return;
        bool wasDone = save.MissionProgress[idx] >= m.TargetValue;
        save.MissionProgress[idx] = Mathf.Min(save.MissionProgress[idx] + amount, m.TargetValue);

        if (!wasDone && save.MissionProgress[idx] >= m.TargetValue)
            OnMissionComplete.Invoke(missionId);
    }

    public int  GetProgress(string id)
    {
        var save = SaveManager.Instance?.Current;
        if (save == null) return 0;
        int idx = save.MissionIds.IndexOf(id);
        return idx >= 0 ? save.MissionProgress[idx] : 0;
    }

    public bool IsComplete(string id)
    {
        if (!_dict.TryGetValue(id, out var m)) return false;
        return GetProgress(id) >= m.TargetValue;
    }

    public bool IsClaimed(string id)
    {
        var save = SaveManager.Instance?.Current;
        if (save == null) return false;
        int idx = save.MissionIds.IndexOf(id);
        return idx >= 0 && save.MissionClaimed[idx];
    }

    public bool TryClaim(string id)
    {
        if (!IsComplete(id) || IsClaimed(id)) return false;
        if (!_dict.TryGetValue(id, out var m)) return false;

        var save = SaveManager.Instance.Current;
        int idx = save.MissionIds.IndexOf(id);
        if (idx >= 0) save.MissionClaimed[idx] = true;

        switch (m.RewardCurrency)
        {
            case CurrencyType.Coins: PlayerProgressManager.Instance?.AddCoins(m.RewardAmount); break;
            case CurrencyType.Gems:  GemManager.Instance?.AddGem(m.RewardAmount); break;
        }

        SaveManager.Instance.Save();
        OnMissionClaimed.Invoke(id);
        return true;
    }

    // ──────────────────────────────────────────────
    //  Getters
    // ──────────────────────────────────────────────
    public IReadOnlyList<MissionData> DailyMissions  => _activeDailyMissions;
    public IReadOnlyList<MissionData> WeeklyMissions => _activeWeeklyMissions;
}
