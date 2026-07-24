using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// AdsManager — central ad controller for Jump Chain.
///
/// Architecture
/// ────────────
/// • Wraps the Google Mobile Ads (GMA) SDK behind an interface so the
///   rest of the codebase never imports GMA types directly.
/// • Compiles cleanly even when the GMA package is NOT installed —
///   stubs are used in that case (#if ADMOB).
/// • Add ADMOB to Scripting Define Symbols once the package is imported.
///
/// SDK import: Window > Package Manager > Add by git URL
///   https://github.com/googleads/googleads-mobile-unity.git?path=source/plugin/Assets/GoogleMobileAds#v9.x.x
/// </summary>
public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Events
    // ──────────────────────────────────────────────
    public static readonly UnityEvent<RewardedAdContext, int> OnRewardGranted
        = new UnityEvent<RewardedAdContext, int>();

    public static readonly UnityEvent OnInterstitialClosed  = new UnityEvent();
    public static readonly UnityEvent OnBannerLoaded        = new UnityEvent();

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [SerializeField] private AdsConfig _config;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private bool  _initialised       = false;
    private float _lastInterstitialTime = -9999f;
    private int   _levelsSinceLastAd = 0;
    private int   _continueCount     = 0;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        Initialise();
        GameManager.OnGameStateChanged.AddListener(OnGameStateChanged);
    }

    private void OnDestroy()
    {
        GameManager.OnGameStateChanged.RemoveListener(OnGameStateChanged);
    }

    // ──────────────────────────────────────────────
    //  Initialisation
    // ──────────────────────────────────────────────
    public void Initialise()
    {
#if ADMOB
        GoogleMobileAds.Api.MobileAds.Initialize(status =>
        {
            _initialised = true;
            Debug.Log("[Ads] GMA initialised.");
            LoadBanner();
            LoadInterstitial();
            LoadRewarded();
            LoadAppOpen();
        });
#else
        _initialised = true;
        Debug.Log("[Ads] GMA not imported — running in stub mode.");
#endif
        // Analytics
        AnalyticsManager.Instance?.LogEvent("ads_initialised");
    }

    // ──────────────────────────────────────────────
    //  Banner Ad
    // ──────────────────────────────────────────────
    public void ShowBanner()
    {
        if (!_initialised || !(_config?.ShowBannerOnMainMenu ?? true)) return;
#if ADMOB
        _bannerView?.Show();
#else
        Debug.Log("[Ads] ShowBanner (stub)");
#endif
    }

    public void HideBanner()
    {
#if ADMOB
        _bannerView?.Hide();
#else
        Debug.Log("[Ads] HideBanner (stub)");
#endif
    }

    // ──────────────────────────────────────────────
    //  Interstitial
    // ──────────────────────────────────────────────
    public void RegisterLevelComplete()
    {
        _levelsSinceLastAd++;
        int threshold = _config?.InterstitialEveryNLevels ?? 4;
        float cooldown = _config?.InterstitialCooldownSec ?? 180f;

        if (_levelsSinceLastAd >= threshold
            && Time.realtimeSinceStartup - _lastInterstitialTime >= cooldown)
        {
            ShowInterstitial();
        }
    }

    public void ShowInterstitial()
    {
        if (!_initialised) return;
        _levelsSinceLastAd    = 0;
        _lastInterstitialTime = Time.realtimeSinceStartup;

#if ADMOB
        if (_interstitialAd != null && _interstitialAd.CanShowAd())
        {
            _interstitialAd.Show();
        }
        else LoadInterstitial();
#else
        Debug.Log("[Ads] ShowInterstitial (stub)");
        StartCoroutine(StubInterstitial());
#endif
        AnalyticsManager.Instance?.LogEvent("ad_interstitial_shown");
    }

    private IEnumerator StubInterstitial()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        OnInterstitialClosed.Invoke();
    }

    // ──────────────────────────────────────────────
    //  Rewarded Ad
    // ──────────────────────────────────────────────
    public void ShowRewarded(RewardedAdContext context, Action onSuccess, Action onFail = null)
    {
        if (!_initialised) { onFail?.Invoke(); return; }

#if ADMOB
        if (_rewardedAd != null && _rewardedAd.CanShowAd())
        {
            _rewardedAd.Show(reward =>
            {
                GrantReward(context);
                onSuccess?.Invoke();
                LoadRewarded();
            });
        }
        else
        {
            onFail?.Invoke();
            LoadRewarded();
        }
#else
        Debug.Log($"[Ads] ShowRewarded({context}) (stub) — granting immediately.");
        GrantReward(context);
        onSuccess?.Invoke();
#endif
        AnalyticsManager.Instance?.LogEvent("ad_rewarded_shown",
            "context", context.ToString());
    }

    private void GrantReward(RewardedAdContext context)
    {
        int amount = 0;
        switch (context)
        {
            case RewardedAdContext.DoubleCoins:
                amount = GameManager.Instance?.CoinsThisRun ?? 0;
                PlayerProgressManager.Instance?.AddCoins(amount);
                AnalyticsManager.Instance?.LogEvent("ad_reward_double_coins");
                break;

            case RewardedAdContext.ContinueAfterDeath:
                _continueCount++;
                AnalyticsManager.Instance?.LogEvent("ad_reward_continue");
                break;

            case RewardedAdContext.ExtraSpin:
                LuckySpinManager.Instance?.AddBonusSpin(
                    _config?.RewardedExtraSpins ?? 1);
                AnalyticsManager.Instance?.LogEvent("ad_reward_extra_spin");
                break;

            case RewardedAdContext.ExtraCoins:
                amount = 50;
                PlayerProgressManager.Instance?.AddCoins(amount);
                AnalyticsManager.Instance?.LogEvent("ad_reward_extra_coins");
                break;
        }

        OnRewardGranted.Invoke(context, amount);
    }

    // ──────────────────────────────────────────────
    //  App Open Ad
    // ──────────────────────────────────────────────
    public void ShowAppOpen()
    {
        if (!(_config?.ShowAppOpenOnLaunch ?? true)) return;
#if ADMOB
        if (_appOpenAd != null && _appOpenAd.CanShowAd())
            _appOpenAd.Show();
#else
        Debug.Log("[Ads] ShowAppOpen (stub)");
#endif
        AnalyticsManager.Instance?.LogEvent("ad_app_open_shown");
    }

    // ──────────────────────────────────────────────
    //  Queries
    // ──────────────────────────────────────────────
    public bool CanContinueAfterDeath =>
        _continueCount < (_config?.RewardedContinueAllowedCount ?? 1);

    // ──────────────────────────────────────────────
    //  Game state listener
    // ──────────────────────────────────────────────
    private void OnGameStateChanged(GameManager.GameState state)
    {
        switch (state)
        {
            case GameManager.GameState.MainMenu:
                ShowBanner();
                break;
            case GameManager.GameState.Playing:
                HideBanner();
                break;
            case GameManager.GameState.LevelComplete:
                RegisterLevelComplete();
                break;
        }
    }

    // ──────────────────────────────────────────────
    //  GMA private ad object stubs (compiled away without ADMOB)
    // ──────────────────────────────────────────────
#if ADMOB
    private GoogleMobileAds.Api.BannerView       _bannerView;
    private GoogleMobileAds.Api.InterstitialAd   _interstitialAd;
    private GoogleMobileAds.Api.RewardedAd       _rewardedAd;
    private GoogleMobileAds.Api.AppOpenAd        _appOpenAd;

    private void LoadBanner()
    {
        var req = new GoogleMobileAds.Api.AdRequest();
        _bannerView = new GoogleMobileAds.Api.BannerView(
            _config.BannerId,
            GoogleMobileAds.Api.AdSize.Banner,
            GoogleMobileAds.Api.AdPosition.Bottom);
        _bannerView.OnBannerAdLoaded += () => OnBannerLoaded.Invoke();
        _bannerView.LoadAd(req);
    }

    private void LoadInterstitial()
    {
        var req = new GoogleMobileAds.Api.AdRequest();
        GoogleMobileAds.Api.InterstitialAd.Load(
            _config.InterstitialId, req,
            (ad, error) =>
            {
                if (error != null) { Debug.LogWarning("[Ads] Interstitial load error: " + error); return; }
                _interstitialAd = ad;
                _interstitialAd.OnAdFullScreenContentClosed += () =>
                {
                    OnInterstitialClosed.Invoke();
                    LoadInterstitial();
                };
            });
    }

    private void LoadRewarded()
    {
        var req = new GoogleMobileAds.Api.AdRequest();
        GoogleMobileAds.Api.RewardedAd.Load(
            _config.RewardedId, req,
            (ad, error) =>
            {
                if (error != null) { Debug.LogWarning("[Ads] Rewarded load error: " + error); return; }
                _rewardedAd = ad;
                _rewardedAd.OnAdFullScreenContentClosed += LoadRewarded;
            });
    }

    private void LoadAppOpen()
    {
        var req = new GoogleMobileAds.Api.AdRequest();
        GoogleMobileAds.Api.AppOpenAd.Load(
            _config.AppOpenId, req,
            (ad, error) =>
            {
                if (error != null) return;
                _appOpenAd = ad;
            });
    }
#else
    private void LoadBanner()      { }
    private void LoadInterstitial(){ }
    private void LoadRewarded()    { }
    private void LoadAppOpen()     { }
#endif
}

// ──────────────────────────────────────────────────────────────
//  Rewarded context enum
// ──────────────────────────────────────────────────────────────
public enum RewardedAdContext
{
    DoubleCoins,
    ContinueAfterDeath,
    ExtraSpin,
    ExtraCoins
}
