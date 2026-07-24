using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Achievement Manager — tracks all player achievements, fires events,
/// grants rewards, and persists progress through SaveManager.
/// </summary>
public class AchievementManager : MonoBehaviour
{
    public static AchievementManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Events
    // ──────────────────────────────────────────────
    public static readonly UnityEvent<AchievementData> OnAchievementUnlocked = new UnityEvent<AchievementData>();
    public static readonly UnityEvent<AchievementData> OnAchievementClaimed  = new UnityEvent<AchievementData>();

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [SerializeField] private AchievementData[] _allAchievements;

    // ──────────────────────────────────────────────
    //  Cache
    // ──────────────────────────────────────────────
    private readonly Dictionary<string, AchievementData> _dict = new Dictionary<string, AchievementData>();

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        foreach (var a in _allAchievements)
            if (a != null) _dict[a.AchievementId] = a;
    }

    private void Start()
    {
        // Hook into game events
        GameManager.OnGameStateChanged.AddListener(OnGameStateChanged);
        GameManager.OnJumpsChanged.AddListener(OnJumpsChanged);
        GameManager.OnCoinsChanged.AddListener(OnCoinsChanged);
    }

    // ──────────────────────────────────────────────
    //  Progress tracking hooks
    // ──────────────────────────────────────────────
    private void OnGameStateChanged(GameManager.GameState state)
    {
        if (state == GameManager.GameState.LevelComplete)
        {
            IncrementProgress(AchievementData.IDs.Complete10Levels);
            IncrementProgress(AchievementData.IDs.Complete50Levels);
            IncrementProgress(AchievementData.IDs.Complete100Levels);
            IncrementProgress(AchievementData.IDs.CompleteWorld);

            // Check no-death
            if (GameManager.Instance?.CoinsThisRun > 0)
                IncrementProgress(AchievementData.IDs.NoDeathRun);

            // Save after level
            SaveManager.Instance?.Save();
        }
    }

    private void OnJumpsChanged(int jumps)
    {
        if (jumps == 1)
            IncrementProgress(AchievementData.IDs.FirstJump, 1);
    }

    private void OnCoinsChanged(int coins)
    {
        var save = SaveManager.Instance?.Current;
        if (save == null) return;
        SetProgress(AchievementData.IDs.Collect100Coins,  save.TotalCoinsCollected);
        SetProgress(AchievementData.IDs.Collect1000Coins, save.TotalCoinsCollected);
    }

    public void OnItemGranted(string itemId)
    {
        // Count owned skins
        int skinCount = 0;
        foreach (var id in (SaveManager.Instance?.Current?.OwnedItemIds ?? new List<string>()))
            if (id.StartsWith("skin_")) skinCount++;

        if (skinCount >= 1)  IncrementProgress(AchievementData.IDs.UnlockFirstSkin, 999);
        if (skinCount >= 10) IncrementProgress(AchievementData.IDs.Unlock10Skins,   999);
    }

    public void OnLuckySpinWin() => IncrementProgress(AchievementData.IDs.LuckySpinWinner, 999);
    public void OnDailyLogin()   => IncrementProgress(AchievementData.IDs.DailyLogin, 999);

    // ──────────────────────────────────────────────
    //  Core progress API
    // ──────────────────────────────────────────────
    public void IncrementProgress(string id, int amount = 1)
    {
        int current = GetProgress(id);
        SetProgress(id, current + amount);
    }

    public void SetProgress(string id, int value)
    {
        if (!_dict.TryGetValue(id, out var ach)) return;
        var save = SaveManager.Instance?.Current;
        if (save == null) return;

        int idx = save.AchievementIds.IndexOf(id);
        if (idx < 0)
        {
            idx = save.AchievementIds.Count;
            save.AchievementIds.Add(id);
            save.AchievementProgress.Add(0);
            save.AchievementClaimed.Add(false);
        }

        int clamped = Mathf.Min(value, ach.TargetValue);
        bool wasComplete = save.AchievementProgress[idx] >= ach.TargetValue;
        save.AchievementProgress[idx] = clamped;

        if (!wasComplete && clamped >= ach.TargetValue)
            OnAchievementUnlocked.Invoke(ach);
    }

    // ──────────────────────────────────────────────
    //  Queries
    // ──────────────────────────────────────────────
    public int GetProgress(string id)
    {
        var save = SaveManager.Instance?.Current;
        if (save == null) return 0;
        int idx = save.AchievementIds.IndexOf(id);
        return idx >= 0 ? save.AchievementProgress[idx] : 0;
    }

    public bool IsComplete(string id)
    {
        if (!_dict.TryGetValue(id, out var ach)) return false;
        return GetProgress(id) >= ach.TargetValue;
    }

    public bool IsClaimed(string id)
    {
        var save = SaveManager.Instance?.Current;
        if (save == null) return false;
        int idx = save.AchievementIds.IndexOf(id);
        return idx >= 0 && save.AchievementClaimed[idx];
    }

    // ──────────────────────────────────────────────
    //  Claim reward
    // ──────────────────────────────────────────────
    public bool TryClaim(string id)
    {
        if (!IsComplete(id) || IsClaimed(id)) return false;
        if (!_dict.TryGetValue(id, out var ach)) return false;

        var save = SaveManager.Instance.Current;
        int idx  = save.AchievementIds.IndexOf(id);
        if (idx >= 0) save.AchievementClaimed[idx] = true;

        // Grant reward
        switch (ach.RewardCurrency)
        {
            case CurrencyType.Coins:
                PlayerProgressManager.Instance?.AddCoins(ach.RewardAmount);
                break;
            case CurrencyType.Gems:
                GemManager.Instance?.AddGem(ach.RewardAmount);
                break;
        }

        if (ach.BonusRewardItem != null)
            ShopManager.Instance?.TryPurchase(ach.BonusRewardItem.ItemId);

        SaveManager.Instance?.Save();
        OnAchievementClaimed.Invoke(ach);
        return true;
    }

    public AchievementData[] AllAchievements => _allAchievements;
}
