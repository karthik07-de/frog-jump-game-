using UnityEngine;

/// <summary>
/// ScriptableObject holding all ad unit IDs and frequency rules.
/// Create via: Assets > Create > JumpChain > Ads > Ads Config
/// Switch between test and production IDs via the IsTestMode flag.
/// </summary>
[CreateAssetMenu(menuName = "JumpChain/Ads/Ads Config", fileName = "AdsConfig")]
public class AdsConfig : ScriptableObject
{
    // ──────────────────────────────────────────────
    //  Environment
    // ──────────────────────────────────────────────
    [Header("Environment")]
    public bool IsTestMode = true;   // ALWAYS true until store submission

    // ──────────────────────────────────────────────
    //  Android Ad Unit IDs
    // ──────────────────────────────────────────────
    [Header("Android IDs")]
    public string Android_AppId              = "ca-app-pub-3940256099942544~3347511713";
    public string Android_BannerAdUnit       = "ca-app-pub-3940256099942544/6300978111";
    public string Android_InterstitialAdUnit = "ca-app-pub-3940256099942544/1033173712";
    public string Android_RewardedAdUnit     = "ca-app-pub-3940256099942544/5224354917";
    public string Android_AppOpenAdUnit      = "ca-app-pub-3940256099942544/9257395921";

    // ──────────────────────────────────────────────
    //  iOS Ad Unit IDs
    // ──────────────────────────────────────────────
    [Header("iOS IDs")]
    public string iOS_AppId              = "ca-app-pub-3940256099942544~1458002511";
    public string iOS_BannerAdUnit       = "ca-app-pub-3940256099942544/2934735716";
    public string iOS_InterstitialAdUnit = "ca-app-pub-3940256099942544/4411468910";
    public string iOS_RewardedAdUnit     = "ca-app-pub-3940256099942544/1712485313";
    public string iOS_AppOpenAdUnit      = "ca-app-pub-3940256099942544/5575463023";

    // ──────────────────────────────────────────────
    //  Frequency Rules
    // ──────────────────────────────────────────────
    [Header("Frequency")]
    [Tooltip("Interstitial shown every N completed levels")]
    public int   InterstitialEveryNLevels = 4;
    [Tooltip("Minimum seconds between interstitials")]
    public float InterstitialCooldownSec  = 180f;
    [Tooltip("Banner shown on Main Menu only")]
    public bool  ShowBannerOnMainMenu     = true;
    [Tooltip("App Open Ad shown on cold launch only")]
    public bool  ShowAppOpenOnLaunch      = true;

    // ──────────────────────────────────────────────
    //  Rewarded Ad Contexts
    // ──────────────────────────────────────────────
    [Header("Rewarded Contexts")]
    public int RewardedDoubleCoinsMultiplier = 2;
    public int RewardedExtraSpins            = 1;
    public int RewardedContinueAllowedCount  = 1;  // per session

    // ──────────────────────────────────────────────
    //  Runtime helpers
    // ──────────────────────────────────────────────
    public string BannerId       => Application.platform == RuntimePlatform.IPhonePlayer
                                    ? iOS_BannerAdUnit        : Android_BannerAdUnit;
    public string InterstitialId => Application.platform == RuntimePlatform.IPhonePlayer
                                    ? iOS_InterstitialAdUnit  : Android_InterstitialAdUnit;
    public string RewardedId     => Application.platform == RuntimePlatform.IPhonePlayer
                                    ? iOS_RewardedAdUnit      : Android_RewardedAdUnit;
    public string AppOpenId      => Application.platform == RuntimePlatform.IPhonePlayer
                                    ? iOS_AppOpenAdUnit       : Android_AppOpenAdUnit;
}
