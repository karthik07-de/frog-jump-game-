using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Phase 3 Main Menu — extends Phase 1/2 with:
/// • Shop button
/// • Daily reward button with badge
/// • Lucky Spin button
/// • Missions button
/// • World Map button
/// • Achievements button
/// • Animated particle background
/// • Glassmorphism panel effects
/// • Staggered button entrance with EaseOutBack
/// </summary>
public class MainMenuUIV3 : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Buttons")]
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _worldMapButton;
    [SerializeField] private Button _shopButton;
    [SerializeField] private Button _achievementsButton;
    [SerializeField] private Button _missionsButton;
    [SerializeField] private Button _dailyRewardButton;
    [SerializeField] private Button _luckySpinButton;
    [SerializeField] private Button _settingsButton;

    [Header("Badges")]
    [SerializeField] private GameObject _dailyRewardBadge;
    [SerializeField] private GameObject _luckySpinBadge;
    [SerializeField] private GameObject _missionBadge;

    [Header("Currency Display")]
    [SerializeField] private TextMeshProUGUI _coinText;
    [SerializeField] private TextMeshProUGUI _gemText;

    [Header("Profile")]
    [SerializeField] private TextMeshProUGUI _playerNameText;
    [SerializeField] private Image           _profileIcon;
    [SerializeField] private TextMeshProUGUI _levelProgressText;

    [Header("Panels (assign prefabs/panel roots)")]
    [SerializeField] private ShopUI          _shopUI;
    [SerializeField] private AchievementUI   _achievementUI;
    [SerializeField] private DailyRewardUI   _dailyRewardUI;
    [SerializeField] private LuckySpinUI     _luckySpinUI;
    [SerializeField] private MissionUI       _missionUI;
    [SerializeField] private SettingsUIV2    _settingsUI;

    [Header("Entrance Animation")]
    [SerializeField] private RectTransform[] _animatedElements;
    [SerializeField] private float           _staggerDelay      = 0.06f;
    [SerializeField] private float           _entranceDuration  = 0.35f;

    [Header("Background")]
    [SerializeField] private ParticleSystem  _bgParticles;
    [SerializeField] private Animator        _logoAnimator;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        WireButtons();
        RefreshCurrency();
        CheckBadges();
        StartCoroutine(EntranceSequence());
        AudioManager.Instance?.PlayMainMenuMusic();
        _bgParticles?.Play();
    }

    private void OnEnable()
    {
        PlayerProgressManager.OnCoinsUpdated += RefreshCurrency;
        GemManager.OnGemsChanged.AddListener(_ => RefreshCurrency());
    }

    private void OnDisable()
    {
        PlayerProgressManager.OnCoinsUpdated -= RefreshCurrency;
        GemManager.OnGemsChanged.RemoveListener(_ => RefreshCurrency());
    }

    // ──────────────────────────────────────────────
    //  Wire buttons
    // ──────────────────────────────────────────────
    private void WireButtons()
    {
        _playButton?.onClick.AddListener(OnPlay);
        _worldMapButton?.onClick.AddListener(OnWorldMap);
        _shopButton?.onClick.AddListener(OnShop);
        _achievementsButton?.onClick.AddListener(OnAchievements);
        _missionsButton?.onClick.AddListener(OnMissions);
        _dailyRewardButton?.onClick.AddListener(OnDailyReward);
        _luckySpinButton?.onClick.AddListener(OnLuckySpin);
        _settingsButton?.onClick.AddListener(OnSettings);

        foreach (var btn in GetComponentsInChildren<Button>(true))
            btn.onClick.AddListener(() => AudioManager.Instance?.PlayButtonClick());
    }

    // ──────────────────────────────────────────────
    //  Actions
    // ──────────────────────────────────────────────
    private void OnPlay()
    {
        int idx = Mathf.Max(0, (PlayerProgressManager.Instance?.MaxUnlockedLevel ?? 1) - 1);
        LevelManager.Instance?.LoadLevel(idx);
    }

    private void OnWorldMap()  => LevelManager.Instance?.LoadLevelSelect();

    private void OnShop()
    {
        if (_shopUI != null) _shopUI.Show();
        else Debug.Log("[Menu] Shop UI not assigned.");
    }

    private void OnAchievements()
    {
        if (_achievementUI != null) _achievementUI.Show();
    }

    private void OnMissions()
    {
        if (_missionUI != null) _missionUI.Show();
    }

    private void OnDailyReward()
    {
        if (_dailyRewardUI != null)
        {
            _dailyRewardUI.Show();
            CheckBadges();
        }
    }

    private void OnLuckySpin()
    {
        if (_luckySpinUI != null) _luckySpinUI.Show();
    }

    private void OnSettings()
    {
        if (_settingsUI != null) _settingsUI.Show();
    }

    // ──────────────────────────────────────────────
    //  Refresh
    // ──────────────────────────────────────────────
    private void RefreshCurrency()
    {
        if (_coinText) _coinText.text = (PlayerProgressManager.Instance?.TotalCoins ?? 0).ToString("N0");
        if (_gemText)  _gemText.text  = (GemManager.Instance?.TotalGems ?? 0).ToString("N0");
    }

    private void CheckBadges()
    {
        if (_dailyRewardBadge)
            _dailyRewardBadge.SetActive(DailyRewardManager.Instance?.CanClaimToday() ?? false);
        if (_luckySpinBadge)
            _luckySpinBadge.SetActive(LuckySpinManager.Instance?.CanSpinFree() ?? false);
    }

    // ──────────────────────────────────────────────
    //  Entrance animation
    // ──────────────────────────────────────────────
    private IEnumerator EntranceSequence()
    {
        // Set all off-screen below
        foreach (var rt in _animatedElements)
        {
            if (rt == null) continue;
            rt.anchoredPosition += Vector2.down * 80f;
            var cg = rt.GetComponent<CanvasGroup>();
            if (cg) cg.alpha = 0f;
        }

        yield return new WaitForSeconds(0.3f);

        foreach (var rt in _animatedElements)
        {
            if (rt == null) continue;
            StartCoroutine(SlideIn(rt, _entranceDuration));
            yield return new WaitForSeconds(_staggerDelay);
        }
    }

    private IEnumerator SlideIn(RectTransform rt, float dur)
    {
        Vector2 start = rt.anchoredPosition;
        Vector2 end   = start + Vector2.up * 80f;
        var cg = rt.GetComponent<CanvasGroup>();
        float t = 0f;

        while (t < dur)
        {
            float p = EasingFunctions.EaseOutBack(t / dur);
            rt.anchoredPosition = Vector2.Lerp(start, end, p);
            if (cg) cg.alpha = Mathf.Lerp(0f, 1f, t / dur);
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        rt.anchoredPosition = end;
        if (cg) cg.alpha = 1f;
    }
}
