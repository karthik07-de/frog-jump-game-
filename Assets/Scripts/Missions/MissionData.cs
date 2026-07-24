using UnityEngine;

/// <summary>
/// ScriptableObject for a daily / weekly mission definition.
/// Create via: Assets > Create > JumpChain > Mission Data
/// </summary>
[CreateAssetMenu(menuName = "JumpChain/Mission Data", fileName = "Mission_")]
public class MissionData : ScriptableObject
{
    // ──────────────────────────────────────────────
    //  Identity
    // ──────────────────────────────────────────────
    [Header("Identity")]
    public string  MissionId;
    public string  DisplayName;
    [TextArea(2, 3)]
    public string  Description;
    public Sprite  Icon;

    // ──────────────────────────────────────────────
    //  Type & Target
    // ──────────────────────────────────────────────
    [Header("Progress")]
    public MissionType Type;
    public int         TargetValue = 1;
    public MissionCycle Cycle      = MissionCycle.Daily;

    // ──────────────────────────────────────────────
    //  Reward
    // ──────────────────────────────────────────────
    [Header("Reward")]
    public CurrencyType RewardCurrency = CurrencyType.Coins;
    public int          RewardAmount   = 30;
}

public enum MissionType
{
    CollectCoins,
    FinishLevels,
    JumpTimes,
    UnlockSkin,
    CompleteWithoutDying,
    CollectGems,
    UseSpring,
    DestroyObstacles
}

public enum MissionCycle { Daily, Weekly }
