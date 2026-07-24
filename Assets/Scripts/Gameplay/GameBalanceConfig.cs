using UnityEngine;

/// <summary>
/// ScriptableObject that centralises all balance values.
/// Designers tune ONE asset; no magic numbers scattered in code.
/// Create via: Assets > Create > JumpChain > Balance Config
/// </summary>
[CreateAssetMenu(menuName = "JumpChain/Balance Config", fileName = "GameBalanceConfig")]
public class GameBalanceConfig : ScriptableObject
{
    // ──────────────────────────────────────────────
    //  Singleton accessor (loaded from Resources)
    // ──────────────────────────────────────────────
    private static GameBalanceConfig _instance;
    public static GameBalanceConfig Instance
    {
        get
        {
            if (_instance == null)
                _instance = Resources.Load<GameBalanceConfig>("GameBalanceConfig");
            if (_instance == null)
            {
                Debug.LogWarning("[Balance] No GameBalanceConfig in Resources — using defaults.");
                _instance = CreateInstance<GameBalanceConfig>();
            }
            return _instance;
        }
    }

    // ──────────────────────────────────────────────
    //  Economy — Coins
    // ──────────────────────────────────────────────
    [Header("Coin Economy")]
    [Tooltip("Coins awarded per coin pickup")]
    public int   CoinPickupValue         = 1;
    [Tooltip("Base reward for completing a level (multiplied by level number)")]
    public int   LevelCompleteBaseReward = 10;
    [Tooltip("Per-coin bonus added to level reward")]
    public int   CoinBonusPerCollected   = 2;
    [Tooltip("Daily reward base (Day 1)")]
    public int   DailyRewardBase         = 50;
    [Tooltip("Coins per ad watch (ExtraCoins context)")]
    public int   AdRewardCoins           = 50;

    // ──────────────────────────────────────────────
    //  Economy — Gems
    // ──────────────────────────────────────────────
    [Header("Gem Economy")]
    public int   GemPickupValue          = 1;
    public int   DailyRewardBaseGems     = 3;

    // ──────────────────────────────────────────────
    //  Shop Prices  (reference table, matches ShopItemData)
    // ──────────────────────────────────────────────
    [Header("Shop Prices (reference)")]
    public int   PriceSkinCommon         = 100;
    public int   PriceSkinRare           = 300;
    public int   PriceSkinEpic           = 500;
    public int   PriceSkinLegendary      = 700;
    public int   PriceAccessoryCommon    = 80;
    public int   PriceAccessoryRare      = 200;
    public int   PriceWorldUnlock        = 600;   // World 2 base, +100 per world

    // ──────────────────────────────────────────────
    //  Mission Rewards
    // ──────────────────────────────────────────────
    [Header("Mission Rewards")]
    public int   DailyMissionRewardCoins  = 30;
    public int   WeeklyMissionRewardCoins = 100;
    public int   DailyMissionRewardGems   = 2;
    public int   WeeklyMissionRewardGems  = 8;

    // ──────────────────────────────────────────────
    //  Achievement Rewards
    // ──────────────────────────────────────────────
    [Header("Achievement Rewards")]
    public int   AchRewardSmall          = 50;
    public int   AchRewardMedium         = 150;
    public int   AchRewardLarge          = 500;

    // ──────────────────────────────────────────────
    //  Ads Frequency
    // ──────────────────────────────────────────────
    [Header("Ads Frequency")]
    [Min(1)]
    public int   InterstitialEveryNLevels = 4;
    [Min(60)]
    public float InterstitialCooldownSec  = 180f;

    // ──────────────────────────────────────────────
    //  Difficulty Progression
    // ──────────────────────────────────────────────
    [Header("Difficulty")]
    [Tooltip("Forward speed added per 10 levels")]
    public float SpeedIncrementPer10Levels = 0.3f;
    [Tooltip("Maximum forward speed cap")]
    public float MaxForwardSpeed           = 12f;
    [Tooltip("Obstacle density multiplier per world")]
    public float ObstacleDensityPerWorld   = 1.2f;

    // ──────────────────────────────────────────────
    //  Player Physics
    // ──────────────────────────────────────────────
    [Header("Player Physics")]
    public float ForwardSpeed              = 5f;
    public float JumpForce                 = 8f;
    public float HoldJumpBonus             = 4f;
    public float MaxHoldTime               = 0.4f;
    public float GravityScale              = 3f;
    public float LaneWidth                 = 2f;
    public float LaneChangeSpeed           = 10f;
    public float DoubleJumpForce           = 9f;

    // ──────────────────────────────────────────────
    //  Lives / Continue
    // ──────────────────────────────────────────────
    [Header("Lives")]
    public int   StartingLives             = 3;
    public int   ContinueCostCoins         = 0;    // 0 = watch ad only
    public int   MaxAdContinuesPerSession  = 1;

    // ──────────────────────────────────────────────
    //  Helper: difficulty-scaled speed
    // ──────────────────────────────────────────────
    public float GetSpeedForLevel(int levelNumber)
    {
        float bonus = (levelNumber / 10) * SpeedIncrementPer10Levels;
        return Mathf.Min(ForwardSpeed + bonus, MaxForwardSpeed);
    }

    public int GetWorldUnlockPrice(int worldIndex)
        => PriceWorldUnlock + worldIndex * 100;
}
