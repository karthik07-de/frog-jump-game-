using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 30-day reward calendar manager.
/// • Tracks streak and current day
/// • Resets at start of new month
/// • Fires events for UI
/// • Rewards: coins, gems, items, mystery box
/// </summary>
public class DailyRewardManager : MonoBehaviour
{
    public static DailyRewardManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Events
    // ──────────────────────────────────────────────
    public static readonly UnityEvent<int, DailyRewardEntry> OnRewardClaimed
        = new UnityEvent<int, DailyRewardEntry>();

    // ──────────────────────────────────────────────
    //  Inspector — reward table
    // ──────────────────────────────────────────────
    [SerializeField] private DailyRewardEntry[] _rewards;   // 30 entries

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (_rewards == null || _rewards.Length == 0)
            GenerateDefaultRewards();
    }

    // ──────────────────────────────────────────────
    //  Query
    // ──────────────────────────────────────────────
    public bool CanClaimToday()
    {
        var save = SaveManager.Instance?.Current;
        if (save == null) return false;

        if (string.IsNullOrEmpty(save.LastDailyRewardDate)) return true;

        if (!DateTime.TryParse(save.LastDailyRewardDate, out DateTime last)) return true;

        return DateTime.Now.Date > last.Date;
    }

    public int CurrentDay => Mathf.Clamp(SaveManager.Instance?.Current?.CurrentDailyRewardDay ?? 0, 0, 29);

    public TimeSpan TimeUntilNextClaim()
    {
        var save = SaveManager.Instance?.Current;
        if (save == null) return TimeSpan.Zero;
        if (string.IsNullOrEmpty(save.LastDailyRewardDate)) return TimeSpan.Zero;
        if (!DateTime.TryParse(save.LastDailyRewardDate, out DateTime last)) return TimeSpan.Zero;

        DateTime next = last.Date.AddDays(1);
        TimeSpan diff = next - DateTime.Now;
        return diff > TimeSpan.Zero ? diff : TimeSpan.Zero;
    }

    public DailyRewardEntry GetRewardForDay(int day)
    {
        if (_rewards == null || day < 0 || day >= _rewards.Length) return null;
        return _rewards[day];
    }

    // ──────────────────────────────────────────────
    //  Claim
    // ──────────────────────────────────────────────
    public bool TryClaim()
    {
        if (!CanClaimToday()) return false;

        var save = SaveManager.Instance?.Current;
        if (save == null) return false;

        // Check if month rolled over → reset streak
        if (!string.IsNullOrEmpty(save.LastDailyRewardDate))
        {
            if (DateTime.TryParse(save.LastDailyRewardDate, out DateTime last))
            {
                if (DateTime.Now.Month != last.Month || DateTime.Now.Year != last.Year)
                {
                    save.CurrentDailyRewardDay = 0;
                    save.DailyRewardStreak     = 0;
                }
            }
        }

        int day = save.CurrentDailyRewardDay % 30;
        var reward = GetRewardForDay(day);
        if (reward != null) GrantReward(reward);

        save.LastDailyRewardDate   = DateTime.Now.ToString("O");
        save.CurrentDailyRewardDay = (day + 1) % 30;
        save.DailyRewardStreak++;

        SaveManager.Instance.Save();
        OnRewardClaimed.Invoke(day, reward);
        AchievementManager.Instance?.OnDailyLogin();

        return true;
    }

    private void GrantReward(DailyRewardEntry reward)
    {
        if (reward.Coins > 0)  PlayerProgressManager.Instance?.AddCoins(reward.Coins);
        if (reward.Gems  > 0)  GemManager.Instance?.AddGem(reward.Gems);
        if (!string.IsNullOrEmpty(reward.ItemId))
            ShopManager.Instance?.TryPurchase(reward.ItemId);
    }

    // ──────────────────────────────────────────────
    //  Default 30-day table
    // ──────────────────────────────────────────────
    private void GenerateDefaultRewards()
    {
        _rewards = new DailyRewardEntry[30];
        // Week 1
        _rewards[0]  = new DailyRewardEntry { Day=1,  Coins=50,   Label="50 Coins" };
        _rewards[1]  = new DailyRewardEntry { Day=2,  Coins=75,   Label="75 Coins" };
        _rewards[2]  = new DailyRewardEntry { Day=3,  Gems=3,     Label="3 Gems" };
        _rewards[3]  = new DailyRewardEntry { Day=4,  Coins=100,  Label="100 Coins" };
        _rewards[4]  = new DailyRewardEntry { Day=5,  Gems=5,     Label="5 Gems" };
        _rewards[5]  = new DailyRewardEntry { Day=6,  Coins=150,  Label="150 Coins" };
        _rewards[6]  = new DailyRewardEntry { Day=7,  Gems=10,    Label="10 Gems!", IsMystery=false };
        // Week 2
        _rewards[7]  = new DailyRewardEntry { Day=8,  Coins=100 };
        _rewards[8]  = new DailyRewardEntry { Day=9,  Coins=150 };
        _rewards[9]  = new DailyRewardEntry { Day=10, Gems=8 };
        _rewards[10] = new DailyRewardEntry { Day=11, Coins=200 };
        _rewards[11] = new DailyRewardEntry { Day=12, Gems=12 };
        _rewards[12] = new DailyRewardEntry { Day=13, Coins=250 };
        _rewards[13] = new DailyRewardEntry { Day=14, Gems=15, Label="2-Week Bonus!", IsMystery=false };
        // Week 3
        _rewards[14] = new DailyRewardEntry { Day=15, Coins=200 };
        _rewards[15] = new DailyRewardEntry { Day=16, Gems=10 };
        _rewards[16] = new DailyRewardEntry { Day=17, Coins=300 };
        _rewards[17] = new DailyRewardEntry { Day=18, Gems=15 };
        _rewards[18] = new DailyRewardEntry { Day=19, Coins=350, IsMystery=true };
        _rewards[19] = new DailyRewardEntry { Day=20, Gems=20 };
        _rewards[20] = new DailyRewardEntry { Day=21, Coins=400, ItemId=SkinData.IDs.Golden, Label="Golden Frog!" };
        // Week 4
        _rewards[21] = new DailyRewardEntry { Day=22, Coins=250 };
        _rewards[22] = new DailyRewardEntry { Day=23, Gems=15 };
        _rewards[23] = new DailyRewardEntry { Day=24, Coins=300, IsMystery=true };
        _rewards[24] = new DailyRewardEntry { Day=25, Gems=25 };
        _rewards[25] = new DailyRewardEntry { Day=26, Coins=500 };
        _rewards[26] = new DailyRewardEntry { Day=27, Gems=20 };
        _rewards[27] = new DailyRewardEntry { Day=28, IsMystery=true, Label="Mystery Box!" };
        _rewards[28] = new DailyRewardEntry { Day=29, Gems=30, Coins=300 };
        // Day 30 legendary
        _rewards[29] = new DailyRewardEntry
        {
            Day=30, Gems=50, Coins=1000,
            ItemId=SkinData.IDs.Crystal,
            Label="LEGENDARY REWARD!",
            IsLegendary=true
        };
    }
}

// ──────────────────────────────────────────────────────────────
//  Reward entry data class
// ──────────────────────────────────────────────────────────────
[Serializable]
public class DailyRewardEntry
{
    public int    Day;
    public int    Coins;
    public int    Gems;
    public string ItemId;       // optional shop item
    public string Label;
    public Sprite Icon;
    public bool   IsMystery;
    public bool   IsLegendary;
}
