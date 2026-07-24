using UnityEngine;

/// <summary>
/// ScriptableObject holding all GPGS achievement and leaderboard IDs.
/// Create via: Assets > Create > JumpChain > Platform > Play Games Config
/// IDs come from the Google Play Console → Play Games Services section.
/// </summary>
[CreateAssetMenu(menuName = "JumpChain/Platform/Play Games Config",
                 fileName = "PlayGamesConfig")]
public class PlayGamesConfig : ScriptableObject
{
    // ──────────────────────────────────────────────
    //  Achievement IDs
    //  (replace with your Play Console IDs)
    // ──────────────────────────────────────────────
    [Header("Achievement IDs (from Play Console)")]
    public string Ach_FirstJump         = "CgkI_____________AIQAQ";
    public string Ach_Complete10Levels  = "CgkI_____________AIQBA";
    public string Ach_Complete50Levels  = "CgkI_____________AIQCA";
    public string Ach_Complete100Levels = "CgkI_____________AIQDA";
    public string Ach_Collect100Coins   = "CgkI_____________AIQEA";
    public string Ach_Collect1000Coins  = "CgkI_____________AIQFA";
    public string Ach_UnlockFirstSkin   = "CgkI_____________AIQGA";
    public string Ach_Unlock10Skins     = "CgkI_____________AIQHA";
    public string Ach_PerfectLevel      = "CgkI_____________AIQIA";
    public string Ach_NoDeathRun        = "CgkI_____________AIQJA";
    public string Ach_DailyLogin        = "CgkI_____________AIQKA";
    public string Ach_LuckySpinWinner   = "CgkI_____________AIQLA";
    public string Ach_CompleteWorld     = "CgkI_____________AIQMA";
    public string Ach_CompleteBoss      = "CgkI_____________AIQNA";
    public string Ach_Combo100          = "CgkI_____________AIQOA";

    // ──────────────────────────────────────────────
    //  Leaderboard IDs
    // ──────────────────────────────────────────────
    [Header("Leaderboard IDs (from Play Console)")]
    public string LB_HighScore          = "CgkI_____________AIRAP";
    public string LB_MostCoins          = "CgkI_____________AIRBQ";
    public string LB_MostGems           = "CgkI_____________AIRCR";
    public string LB_MostLevels         = "CgkI_____________AIRDS";
    public string LB_HighestCombo       = "CgkI_____________AIRET";
    public string LB_FastestCompletion  = "CgkI_____________AIRFU";
}
