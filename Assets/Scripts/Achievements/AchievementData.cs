using UnityEngine;

/// <summary>
/// ScriptableObject for a single achievement definition.
/// Create via: Assets > Create > JumpChain > Achievement Data
/// </summary>
[CreateAssetMenu(menuName = "JumpChain/Achievement Data", fileName = "Achievement_")]
public class AchievementData : ScriptableObject
{
    // ──────────────────────────────────────────────
    //  Identity
    // ──────────────────────────────────────────────
    [Header("Identity")]
    public string  AchievementId;
    public string  DisplayName;
    [TextArea(2, 3)]
    public string  Description;
    public Sprite  Icon;

    // ──────────────────────────────────────────────
    //  Type & Progress
    // ──────────────────────────────────────────────
    [Header("Progress")]
    public AchievementType Type;
    public int    TargetValue   = 1;    // e.g. 100 for "Collect 100 coins"
    public bool   IsHidden      = false; // revealed only when unlocked

    // ──────────────────────────────────────────────
    //  Rewards
    // ──────────────────────────────────────────────
    [Header("Reward")]
    public CurrencyType RewardCurrency = CurrencyType.Coins;
    public int          RewardAmount   = 50;
    public ShopItemData BonusRewardItem;  // optional free item on claim

    // ──────────────────────────────────────────────
    //  Known IDs
    // ──────────────────────────────────────────────
    public static class IDs
    {
        public const string FirstJump          = "ach_first_jump";
        public const string Complete10Levels   = "ach_complete_10";
        public const string Complete50Levels   = "ach_complete_50";
        public const string Complete100Levels  = "ach_complete_100";
        public const string Collect100Coins    = "ach_coins_100";
        public const string Collect1000Coins   = "ach_coins_1000";
        public const string UnlockFirstSkin    = "ach_skin_1";
        public const string Unlock10Skins      = "ach_skin_10";
        public const string PerfectLevel       = "ach_perfect_level";
        public const string NoDeathRun         = "ach_no_death";
        public const string DailyLogin         = "ach_daily_login";
        public const string LuckySpinWinner    = "ach_lucky_spin";
        public const string CompleteWorld      = "ach_complete_world";
        public const string CompleteBoss       = "ach_complete_boss";
        public const string Combo100           = "ach_combo_100";
    }
}

public enum AchievementType
{
    CompleteLevel,
    CollectCoins,
    CollectGems,
    UnlockSkin,
    JumpCount,
    DailyLogin,
    SpinWheel,
    CompleteWorld,
    NoDeath,
    PerfectLevel,
    Generic
}
