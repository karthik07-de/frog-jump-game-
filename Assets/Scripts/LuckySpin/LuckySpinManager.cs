using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Lucky Spin manager.
/// • One free spin per day
/// • Extra spins can be granted (e.g., from rewarded ads)
/// • Weighted reward table with configurable prizes
/// • Fires events for UI animation sync
/// </summary>
public class LuckySpinManager : MonoBehaviour
{
    public static LuckySpinManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Events
    // ──────────────────────────────────────────────
    public static readonly UnityEvent<SpinReward>   OnSpinResult   = new UnityEvent<SpinReward>();
    public static readonly UnityEvent<int>          OnSpinsChanged = new UnityEvent<int>();

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [SerializeField] private SpinReward[] _rewards;   // 8–12 segments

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
    //  Queries
    // ──────────────────────────────────────────────
    public bool CanSpinFree()
    {
        var save = SaveManager.Instance?.Current;
        if (save == null) return true;
        if (string.IsNullOrEmpty(save.LastSpinDate)) return true;
        if (!DateTime.TryParse(save.LastSpinDate, out DateTime last)) return true;
        return DateTime.Now.Date > last.Date;
    }

    public int BonusSpins => SaveManager.Instance?.Current?.BonusSpins ?? 0;

    public bool CanSpin() => CanSpinFree() || BonusSpins > 0;

    public TimeSpan TimeUntilFreeSpin()
    {
        var save = SaveManager.Instance?.Current;
        if (save == null) return TimeSpan.Zero;
        if (string.IsNullOrEmpty(save.LastSpinDate)) return TimeSpan.Zero;
        if (!DateTime.TryParse(save.LastSpinDate, out DateTime last)) return TimeSpan.Zero;
        var next = last.Date.AddDays(1);
        var diff = next - DateTime.Now;
        return diff > TimeSpan.Zero ? diff : TimeSpan.Zero;
    }

    // ──────────────────────────────────────────────
    //  Spin
    // ──────────────────────────────────────────────
    /// <summary>
    /// Returns the segment index that was landed on, or -1 if spin not allowed.
    /// The caller (LuckySpinUI) animates to this segment then calls GrantReward.
    /// </summary>
    public int BeginSpin()
    {
        if (!CanSpin()) return -1;

        var save = SaveManager.Instance?.Current;
        if (save == null) return -1;

        if (CanSpinFree())
        {
            save.LastSpinDate = DateTime.Now.ToString("O");
        }
        else
        {
            save.BonusSpins = Mathf.Max(0, save.BonusSpins - 1);
            OnSpinsChanged.Invoke(save.BonusSpins);
        }

        save.SpinsTotal++;
        SaveManager.Instance.Save();

        return PickSegment();
    }

    public void GrantReward(int segmentIndex)
    {
        if (segmentIndex < 0 || segmentIndex >= _rewards.Length) return;
        var reward = _rewards[segmentIndex];

        if (reward.Coins > 0)  PlayerProgressManager.Instance?.AddCoins(reward.Coins);
        if (reward.Gems  > 0)  GemManager.Instance?.AddGem(reward.Gems);
        if (!string.IsNullOrEmpty(reward.ItemId))
            ShopManager.Instance?.TryPurchase(reward.ItemId);
        if (reward.BonusSpins > 0)
        {
            var s = SaveManager.Instance?.Current;
            if (s != null)
            {
                s.BonusSpins += reward.BonusSpins;
                SaveManager.Instance.Save();
                OnSpinsChanged.Invoke(s.BonusSpins);
            }
        }

        AchievementManager.Instance?.OnLuckySpinWin();
        OnSpinResult.Invoke(reward);
    }

    public void AddBonusSpin(int amount = 1)
    {
        var save = SaveManager.Instance?.Current;
        if (save == null) return;
        save.BonusSpins += amount;
        SaveManager.Instance.Save();
        OnSpinsChanged.Invoke(save.BonusSpins);
    }

    // ──────────────────────────────────────────────
    //  Weighted selection
    // ──────────────────────────────────────────────
    private int PickSegment()
    {
        float total = 0f;
        foreach (var r in _rewards) total += r.Weight;

        float roll = UnityEngine.Random.Range(0f, total);
        float cumulative = 0f;
        for (int i = 0; i < _rewards.Length; i++)
        {
            cumulative += _rewards[i].Weight;
            if (roll <= cumulative) return i;
        }
        return _rewards.Length - 1;
    }

    public SpinReward GetReward(int index)
        => (index >= 0 && index < _rewards.Length) ? _rewards[index] : null;

    public SpinReward[] AllRewards => _rewards;

    // ──────────────────────────────────────────────
    //  Default reward table
    // ──────────────────────────────────────────────
    private void GenerateDefaultRewards()
    {
        _rewards = new SpinReward[]
        {
            new SpinReward { Label="50 Coins",    Coins=50,   Weight=30f, Color=new Color(1f,0.85f,0.2f) },
            new SpinReward { Label="Gems x3",     Gems=3,     Weight=25f, Color=new Color(0.3f,0.6f,1f) },
            new SpinReward { Label="100 Coins",   Coins=100,  Weight=20f, Color=new Color(1f,0.7f,0.1f) },
            new SpinReward { Label="Mystery Box", IsMystery=true, Weight=8f, Color=new Color(0.7f,0.3f,1f) },
            new SpinReward { Label="200 Coins",   Coins=200,  Weight=8f,  Color=new Color(1f,0.5f,0f) },
            new SpinReward { Label="Gems x10",    Gems=10,    Weight=4f,  Color=new Color(0.2f,0.8f,1f) },
            new SpinReward { Label="Extra Spin",  BonusSpins=1, Weight=3f, Color=new Color(0.5f,1f,0.5f) },
            new SpinReward { Label="Legendary Skin!", ItemId=SkinData.IDs.Space, Weight=1f,
                             Color=new Color(1f,0.3f,0.3f), IsLegendary=true },
            new SpinReward { Label="Double Coins",Coins=50,   Weight=20f, Color=new Color(1f,0.9f,0.3f), IsDoubleCoins=true },
            new SpinReward { Label="Gems x5",     Gems=5,     Weight=15f, Color=new Color(0.4f,0.7f,1f) },
        };
    }
}

// ──────────────────────────────────────────────────────────────
//  Spin Reward data
// ──────────────────────────────────────────────────────────────
[Serializable]
public class SpinReward
{
    public string  Label;
    public int     Coins;
    public int     Gems;
    public string  ItemId;       // optional shop item
    public int     BonusSpins;
    public float   Weight       = 10f;
    public Color   Color        = Color.white;
    public Sprite  Icon;
    public bool    IsLegendary;
    public bool    IsMystery;
    public bool    IsDoubleCoins;
}
