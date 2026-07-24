using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Player Profile panel.
/// Displays: name, avatar, level/XP bar, coins, gems, achievements,
/// world progress, play statistics, and GPGS sign-in status.
/// </summary>
public class PlayerProfileUI : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Panel")]
    [SerializeField] private CanvasGroup        _rootGroup;
    [SerializeField] private Button             _closeButton;

    [Header("Identity")]
    [SerializeField] private TextMeshProUGUI    _playerNameText;
    [SerializeField] private Image              _avatarImage;
    [SerializeField] private Sprite             _defaultAvatar;
    [SerializeField] private TextMeshProUGUI    _playerIdText;

    [Header("XP / Level")]
    [SerializeField] private TextMeshProUGUI    _playerLevelText;
    [SerializeField] private Slider             _xpBar;
    [SerializeField] private TextMeshProUGUI    _xpText;

    [Header("Currency")]
    [SerializeField] private TextMeshProUGUI    _coinsText;
    [SerializeField] private TextMeshProUGUI    _gemsText;

    [Header("Statistics")]
    [SerializeField] private TextMeshProUGUI    _levelsCompleteText;
    [SerializeField] private TextMeshProUGUI    _totalJumpsText;
    [SerializeField] private TextMeshProUGUI    _totalDeathsText;
    [SerializeField] private TextMeshProUGUI    _totalCoinsText;
    [SerializeField] private TextMeshProUGUI    _achievementsText;
    [SerializeField] private TextMeshProUGUI    _worldsUnlockedText;

    [Header("GPGS")]
    [SerializeField] private Button             _signInButton;
    [SerializeField] private Button             _signOutButton;
    [SerializeField] private TextMeshProUGUI    _gpgsStatusText;
    [SerializeField] private Button             _leaderboardButton;
    [SerializeField] private Button             _achievementsButton;

    // ──────────────────────────────────────────────
    //  Constants
    // ──────────────────────────────────────────────
    private const int XP_PER_LEVEL = 500;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        _closeButton?.onClick.AddListener(Hide);
        _signInButton?.onClick.AddListener(OnSignIn);
        _signOutButton?.onClick.AddListener(OnSignOut);
        _leaderboardButton?.onClick.AddListener(() => LeaderboardManager.Instance?.ShowHighScoreBoard());
        _achievementsButton?.onClick.AddListener(() => PlayGamesManager.Instance?.ShowAchievementsUI());

        PlayGamesManager.OnSignInResult.AddListener(OnSignInResult);
        Hide(instant: true);
    }

    private void OnDestroy()
    {
        PlayGamesManager.OnSignInResult.RemoveListener(OnSignInResult);
    }

    // ──────────────────────────────────────────────
    //  Show / Hide
    // ──────────────────────────────────────────────
    public void Show()
    {
        gameObject.SetActive(true);
        Populate();
        StartCoroutine(FadeGroup(_rootGroup, 0f, 1f, 0.25f));
        AnalyticsManager.Instance?.LogScreenView("PlayerProfile");
    }

    public void Hide(bool instant = false)
    {
        if (instant) { if (_rootGroup) _rootGroup.alpha = 0f; gameObject.SetActive(false); return; }
        StartCoroutine(FadeAndHide());
    }

    private void Hide() => Hide(false);
    private IEnumerator FadeAndHide()
    {
        yield return StartCoroutine(FadeGroup(_rootGroup, 1f, 0f, 0.2f));
        gameObject.SetActive(false);
    }

    // ──────────────────────────────────────────────
    //  Data population
    // ──────────────────────────────────────────────
    private void Populate()
    {
        var save = SaveManager.Instance?.Current;
        var gpgs = PlayGamesManager.Instance;

        // Name
        string name = gpgs?.IsSignedIn == true ? gpgs.LocalPlayerName : "Player";
        if (_playerNameText) _playerNameText.text = name;
        if (_avatarImage)    _avatarImage.sprite  = _defaultAvatar;

        // XP = TotalLevelsComplete * 100 + TotalCoinsCollected / 10
        int totalXp    = (save?.TotalLevelsComplete ?? 0) * 100
                       + (save?.TotalCoinsCollected ?? 0) / 10;
        int playerLevel= totalXp / XP_PER_LEVEL + 1;
        int xpInLevel  = totalXp % XP_PER_LEVEL;

        if (_playerLevelText) _playerLevelText.text = $"Level {playerLevel}";
        if (_xpBar)           _xpBar.value          = (float)xpInLevel / XP_PER_LEVEL;
        if (_xpText)          _xpText.text          = $"{xpInLevel} / {XP_PER_LEVEL} XP";

        // Currency
        if (_coinsText) _coinsText.text = (PlayerProgressManager.Instance?.TotalCoins ?? 0).ToString("N0");
        if (_gemsText)  _gemsText.text  = (GemManager.Instance?.TotalGems ?? 0).ToString("N0");

        // Stats
        if (_levelsCompleteText)  _levelsCompleteText.text  = $"{save?.TotalLevelsComplete ?? 0}";
        if (_totalJumpsText)      _totalJumpsText.text      = $"{save?.TotalJumps ?? 0}";
        if (_totalDeathsText)     _totalDeathsText.text     = $"{save?.TotalDeaths ?? 0}";
        if (_totalCoinsText)      _totalCoinsText.text      = $"{save?.TotalCoinsCollected ?? 0}";

        int achCount = save?.AchievementClaimed?.Count(x => x) ?? 0;
        if (_achievementsText) _achievementsText.text = $"{achCount}";

        int worldCount = save?.UnlockedWorldIds?.Count ?? 0;
        if (_worldsUnlockedText) _worldsUnlockedText.text = $"{worldCount} / 10";

        // GPGS status
        RefreshGPGSStatus();
    }

    private void RefreshGPGSStatus()
    {
        bool signed = PlayGamesManager.Instance?.IsSignedIn ?? false;
        if (_gpgsStatusText)    _gpgsStatusText.text = signed ? "✓ Signed In" : "Not Signed In";
        if (_signInButton)      _signInButton.gameObject.SetActive(!signed);
        if (_signOutButton)     _signOutButton.gameObject.SetActive(signed);
        if (_leaderboardButton) _leaderboardButton.interactable = signed;
        if (_achievementsButton)_achievementsButton.interactable = signed;
    }

    // ──────────────────────────────────────────────
    //  GPGS
    // ──────────────────────────────────────────────
    private void OnSignIn()
    {
        AudioManager.Instance?.PlayButtonClick();
        PlayGamesManager.Instance?.SignInInteractive();
    }

    private void OnSignOut()
    {
        AudioManager.Instance?.PlayButtonClick();
        PlayGamesManager.Instance?.SignOut();
        RefreshGPGSStatus();
    }

    private void OnSignInResult(bool success)
    {
        RefreshGPGSStatus();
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
