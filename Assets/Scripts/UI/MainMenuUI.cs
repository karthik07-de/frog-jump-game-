using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Main menu controller. Wires up all menu buttons and displays player wallet.
/// </summary>
public class MainMenuUI : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Buttons")]
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _levelsButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _achievementsButton;
    [SerializeField] private Button _shopButton;
    [SerializeField] private Button _dailyRewardButton;

    [Header("Display")]
    [SerializeField] private TextMeshProUGUI _coinText;
    [SerializeField] private TextMeshProUGUI _playerNameText;
    [SerializeField] private Image           _profileIcon;
    [SerializeField] private GameObject      _dailyRewardBadge;

    [Header("Animation")]
    [SerializeField] private Animator _logoAnimator;
    [SerializeField] private float    _buttonAppearDelay = 0.1f;
    [SerializeField] private Button[] _animatedButtons;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        WireButtons();
        RefreshUI();
        CheckDailyReward();
        StartCoroutine(AnimateButtonsIn());

        AudioManager.Instance?.PlayMainMenuMusic();
    }

    private void OnEnable()
    {
        PlayerProgressManager.OnCoinsUpdated += RefreshCoinDisplay;
    }

    private void OnDisable()
    {
        PlayerProgressManager.OnCoinsUpdated -= RefreshCoinDisplay;
    }

    // ──────────────────────────────────────────────
    //  Button wiring
    // ──────────────────────────────────────────────
    private void WireButtons()
    {
        _playButton?.onClick.AddListener(OnPlay);
        _levelsButton?.onClick.AddListener(OnLevels);
        _settingsButton?.onClick.AddListener(OnSettings);
        _achievementsButton?.onClick.AddListener(OnAchievements);
        _shopButton?.onClick.AddListener(OnShop);
        _dailyRewardButton?.onClick.AddListener(OnDailyReward);

        // Click sound on all buttons
        foreach (var btn in GetComponentsInChildren<Button>())
            btn.onClick.AddListener(() => AudioManager.Instance?.PlayButtonClick());
    }

    // ──────────────────────────────────────────────
    //  Actions
    // ──────────────────────────────────────────────
    private void OnPlay()
    {
        // Play the first unlocked incomplete level
        int level = (PlayerProgressManager.Instance?.MaxUnlockedLevel ?? 1) - 1;
        LevelManager.Instance?.LoadLevel(level);
    }

    private void OnLevels()    => LevelManager.Instance?.LoadLevelSelect();
    private void OnSettings()  => LevelManager.Instance?.LoadSettings();
    private void OnAchievements() => Debug.Log("Achievements panel – Phase 2");
    private void OnShop()         => Debug.Log("Shop – Phase 2");

    private void OnDailyReward()
    {
        var progress = PlayerProgressManager.Instance;
        if (progress != null && progress.CanClaimDailyReward())
        {
            progress.ClaimDailyReward(50);
            RefreshUI();
            CheckDailyReward();
            // Show reward popup
            DailyRewardPopup.Instance?.Show(50);
        }
    }

    // ──────────────────────────────────────────────
    //  UI Refresh
    // ──────────────────────────────────────────────
    private void RefreshUI()
    {
        RefreshCoinDisplay();
        if (_playerNameText) _playerNameText.text = "Player";
    }

    private void RefreshCoinDisplay()
    {
        int coins = PlayerProgressManager.Instance?.TotalCoins ?? 0;
        if (_coinText) _coinText.text = coins.ToString("N0");
    }

    private void CheckDailyReward()
    {
        bool canClaim = PlayerProgressManager.Instance?.CanClaimDailyReward() ?? false;
        if (_dailyRewardBadge) _dailyRewardBadge.SetActive(canClaim);
    }

    // ──────────────────────────────────────────────
    //  Button Enter Animation (staggered pop-in)
    // ──────────────────────────────────────────────
    private IEnumerator AnimateButtonsIn()
    {
        foreach (var btn in _animatedButtons)
        {
            if (btn == null) continue;
            btn.transform.localScale = Vector3.zero;
        }

        yield return new WaitForSeconds(0.3f);

        foreach (var btn in _animatedButtons)
        {
            if (btn == null) continue;
            StartCoroutine(PopIn(btn.transform));
            yield return new WaitForSeconds(_buttonAppearDelay);
        }
    }

    private IEnumerator PopIn(Transform t)
    {
        float dur = 0.25f;
        float elapsed = 0f;
        while (elapsed < dur)
        {
            float p = elapsed / dur;
            float s = Mathf.LerpUnclamped(0f, 1f,
                EasingFunctions.EaseOutBack(p));
            t.localScale = Vector3.one * s;
            elapsed += Time.deltaTime;
            yield return null;
        }
        t.localScale = Vector3.one;
    }
}
