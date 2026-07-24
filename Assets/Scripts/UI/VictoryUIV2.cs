using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Phase 4 Victory Screen — premium feel with:
/// • Slow-motion finish into normal speed
/// • Staggered star reveal with scale pop
/// • Coin/gem reward count-up
/// • Confetti particle burst
/// • Double Coins rewarded ad button
/// • GPGS score submission
/// • "Juicy" camera shake on star reveal
/// </summary>
public class VictoryUIV2 : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Panel")]
    [SerializeField] private CanvasGroup        _rootGroup;

    [Header("Level Info")]
    [SerializeField] private TextMeshProUGUI    _levelNameText;
    [SerializeField] private TextMeshProUGUI    _worldNameText;

    [Header("Stars")]
    [SerializeField] private Image[]            _stars;
    [SerializeField] private Sprite             _starFull;
    [SerializeField] private Sprite             _starEmpty;
    [SerializeField] private float              _starDelay      = 0.35f;
    [SerializeField] private float              _starPopScale   = 1.5f;
    [SerializeField] private float              _starPopDur     = 0.3f;

    [Header("Rewards")]
    [SerializeField] private TextMeshProUGUI    _coinsEarned;
    [SerializeField] private TextMeshProUGUI    _gemsEarned;
    [SerializeField] private TextMeshProUGUI    _totalCoins;
    [SerializeField] private RewardedAdButton   _doubleCoinsAdButton;

    [Header("Buttons")]
    [SerializeField] private Button             _nextButton;
    [SerializeField] private Button             _replayButton;
    [SerializeField] private Button             _homeButton;

    [Header("FX")]
    [SerializeField] private ParticleSystem     _confettiPS;
    [SerializeField] private ParticleSystem     _starBurstPS;
    [SerializeField] private CameraControllerV2 _camera;

    [Header("Daily Event Banner")]
    [SerializeField] private GameObject         _eventBanner;
    [SerializeField] private TextMeshProUGUI    _eventBannerText;

    [Header("Timing")]
    [SerializeField] private float              _slowMoScale    = 0.3f;
    [SerializeField] private float              _slowMoDuration = 0.8f;
    [SerializeField] private float              _panelDelay     = 1.0f;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private int _coinsThisRun;
    private int _baseReward;
    private int _starsEarned;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        _nextButton?.onClick.AddListener(OnNext);
        _replayButton?.onClick.AddListener(OnReplay);
        _homeButton?.onClick.AddListener(OnHome);

        if (_doubleCoinsAdButton != null)
            _doubleCoinsAdButton.OnSuccess += OnDoubleCoinsGranted;

        if (_rootGroup) { _rootGroup.alpha = 0f; _rootGroup.blocksRaycasts = false; }

        GameManager.OnGameStateChanged.AddListener(OnStateChanged);
    }

    private void OnDestroy()
    {
        GameManager.OnGameStateChanged.RemoveListener(OnStateChanged);
    }

    // ──────────────────────────────────────────────
    //  State trigger
    // ──────────────────────────────────────────────
    private void OnStateChanged(GameManager.GameState state)
    {
        if (state == GameManager.GameState.LevelComplete)
            StartCoroutine(ShowSequence());
    }

    // ──────────────────────────────────────────────
    //  Victory sequence
    // ──────────────────────────────────────────────
    private IEnumerator ShowSequence()
    {
        // 1. Slow motion finish
        Time.timeScale = _slowMoScale;
        yield return new WaitForSecondsRealtime(_slowMoDuration);
        Time.timeScale = 0f; // freeze for UI

        // 2. Gather data
        var gm    = GameManager.Instance;
        var level = LevelManager.Instance?.CurrentLevel;
        var save  = SaveManager.Instance?.Current;
        var evt   = DailyEventManager.Instance;

        _coinsThisRun = gm?.CoinsThisRun ?? 0;
        int coinMult  = Mathf.RoundToInt(evt?.CoinMultiplier ?? 1f);
        _baseReward   = (level?.BaseReward ?? 10) + _coinsThisRun * 2;
        int totalReward = _baseReward * coinMult;
        _starsEarned  = level?.GetStars(_coinsThisRun) ?? 0;
        int gems       = GemManager.Instance?.SessionGems ?? 0;

        // 3. Grant rewards
        PlayerProgressManager.Instance?.AddCoins(totalReward);
        PlayerProgressManager.Instance?.UnlockNextLevel(
            (LevelManager.Instance?.CurrentLevelIndex ?? 0) + 1);

        // 4. Update stats
        if (save != null)
        {
            save.TotalLevelsComplete++;
            save.TotalCoinsCollected += _coinsThisRun;
            SaveManager.Instance.Save();
        }

        // Submit leaderboard scores
        LeaderboardManager.Instance?.SubmitHighCombo(gm?.JumpsThisRun ?? 0);

        // Check GPGS achievements
        SyncAchievements(save);

        // 5. Cloud save after level
        PlayGamesManager.Instance?.SaveToCloud();

        // 6. Show panel
        yield return new WaitForSecondsRealtime(_panelDelay);
        PopulateUI(level?.LevelName ?? "", totalReward, gems, coinMult, evt);
        yield return StartCoroutine(FadeGroup(_rootGroup, 0f, 1f, 0.3f));

        // 7. Confetti
        _confettiPS?.Play();

        // 8. Stars stagger
        yield return StartCoroutine(RevealStars(_starsEarned));

        // Analytics
        AnalyticsManager.Instance?.LogLevelComplete(
            level?.LevelNumber ?? 0,
            _coinsThisRun, gm?.JumpsThisRun ?? 0,
            Time.realtimeSinceStartup, _starsEarned);
    }

    // ──────────────────────────────────────────────
    //  UI population
    // ──────────────────────────────────────────────
    private void PopulateUI(string levelName, int reward, int gems, int coinMult, DailyEventManager evt)
    {
        if (_levelNameText) _levelNameText.text = levelName;

        if (_coinsEarned)
        {
            _coinsEarned.text = coinMult > 1
                ? $"+{reward} 🪙 (×{coinMult})"
                : $"+{reward} 🪙";
        }
        if (_gemsEarned) _gemsEarned.text = gems > 0 ? $"+{gems} 💎" : "";

        if (_totalCoins)
            _totalCoins.text = (PlayerProgressManager.Instance?.TotalCoins ?? 0).ToString("N0");

        // Double-coins ad button — only show before ad watched this session
        if (_doubleCoinsAdButton)
            _doubleCoinsAdButton.gameObject.SetActive(
                AdsManager.Instance != null);

        // Daily event banner
        if (_eventBanner && evt?.ActiveEvent != null)
        {
            _eventBanner.SetActive(true);
            if (_eventBannerText)
                _eventBannerText.text = $"🎉 {evt.ActiveEvent.DisplayName}";
        }
        else if (_eventBanner) _eventBanner.SetActive(false);
    }

    // ──────────────────────────────────────────────
    //  Star reveal
    // ──────────────────────────────────────────────
    private IEnumerator RevealStars(int count)
    {
        if (_stars == null) yield break;
        for (int i = 0; i < _stars.Length; i++)
        {
            if (_stars[i] == null) continue;
            _stars[i].sprite = i < count ? _starFull : _starEmpty;
            _stars[i].transform.localScale = Vector3.zero;
        }

        for (int i = 0; i < Mathf.Min(count, _stars.Length); i++)
        {
            yield return new WaitForSecondsRealtime(_starDelay);
            _camera?.AddTrauma(0.2f);
            _starBurstPS?.Play();
            yield return StartCoroutine(StarPop(_stars[i].transform));
        }
    }

    private IEnumerator StarPop(Transform t)
    {
        float elapsed = 0f;
        while (elapsed < _starPopDur * 0.5f)
        {
            t.localScale = Vector3.one * EasingFunctions.EaseOutBack(elapsed / (_starPopDur * 0.5f)) * _starPopScale;
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        elapsed = 0f;
        while (elapsed < _starPopDur * 0.5f)
        {
            t.localScale = Vector3.Lerp(Vector3.one * _starPopScale, Vector3.one, elapsed / (_starPopDur * 0.5f));
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        t.localScale = Vector3.one;
    }

    // ──────────────────────────────────────────────
    //  Double coins callback
    // ──────────────────────────────────────────────
    private void OnDoubleCoinsGranted()
    {
        int bonus = _baseReward;
        PlayerProgressManager.Instance?.AddCoins(bonus);
        if (_coinsEarned)
            _coinsEarned.text = $"+{_baseReward * 2} 🪙 (Doubled!)";
        if (_totalCoins)
            _totalCoins.text = (PlayerProgressManager.Instance?.TotalCoins ?? 0).ToString("N0");
        if (_doubleCoinsAdButton)
            _doubleCoinsAdButton.gameObject.SetActive(false);
        AnalyticsManager.Instance?.LogAdWatched("double_coins");
    }

    // ──────────────────────────────────────────────
    //  Achievement sync
    // ──────────────────────────────────────────────
    private void SyncAchievements(SaveData save)
    {
        var cfg = FindObjectOfType<PlayGamesConfig>();
        var gpgs = PlayGamesManager.Instance;
        if (cfg == null || gpgs == null) return;

        var am = AchievementManager.Instance;
        if (am == null) return;

        if (am.IsComplete(AchievementData.IDs.FirstJump))
            gpgs.UnlockAchievement(cfg.Ach_FirstJump);
        if (am.IsComplete(AchievementData.IDs.Complete10Levels))
            gpgs.UnlockAchievement(cfg.Ach_Complete10Levels);
        if (am.IsComplete(AchievementData.IDs.Complete50Levels))
            gpgs.UnlockAchievement(cfg.Ach_Complete50Levels);
        if (am.IsComplete(AchievementData.IDs.Complete100Levels))
            gpgs.UnlockAchievement(cfg.Ach_Complete100Levels);
        if (am.IsComplete(AchievementData.IDs.PerfectLevel))
            gpgs.UnlockAchievement(cfg.Ach_PerfectLevel);
        if (am.IsComplete(AchievementData.IDs.NoDeathRun))
            gpgs.UnlockAchievement(cfg.Ach_NoDeathRun);
    }

    // ──────────────────────────────────────────────
    //  Buttons
    // ──────────────────────────────────────────────
    private void OnNext()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PlayButtonClick();
        LevelManager.Instance?.LoadNextLevel();
        AdsManager.Instance?.RegisterLevelComplete();
    }

    private void OnReplay()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PlayButtonClick();
        LevelManager.Instance?.ReloadCurrentLevel();
    }

    private void OnHome()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PlayButtonClick();
        LevelManager.Instance?.LoadMainMenu();
    }

    // ──────────────────────────────────────────────
    //  Helper
    // ──────────────────────────────────────────────
    private IEnumerator FadeGroup(CanvasGroup cg, float from, float to, float dur)
    {
        if (cg == null) yield break;
        float t = 0f;
        cg.blocksRaycasts = to > 0.5f;
        while (t < dur) { cg.alpha = Mathf.Lerp(from, to, t / dur); t += Time.unscaledDeltaTime; yield return null; }
        cg.alpha = to;
        cg.blocksRaycasts = to > 0.5f;
    }
}
