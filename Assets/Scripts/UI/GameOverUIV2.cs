using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Phase 4 Game Over screen.
/// • Animated panel slide-in
/// • Coins/gems earned this run
/// • Best score comparison
/// • Retry / Home / Watch-Ad-Continue buttons
/// • Interstitial ad trigger (after cooldown)
/// • Analytics event
/// </summary>
public class GameOverUIV2 : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Panel")]
    [SerializeField] private CanvasGroup        _rootGroup;
    [SerializeField] private RectTransform      _panelRect;

    [Header("Stats")]
    [SerializeField] private TextMeshProUGUI    _levelText;
    [SerializeField] private TextMeshProUGUI    _coinsText;
    [SerializeField] private TextMeshProUGUI    _gemsText;
    [SerializeField] private TextMeshProUGUI    _bestScoreText;
    [SerializeField] private TextMeshProUGUI    _newBestBadge;

    [Header("Buttons")]
    [SerializeField] private Button             _retryButton;
    [SerializeField] private Button             _homeButton;
    [SerializeField] private RewardedAdButton   _continueAdButton;

    [Header("FX")]
    [SerializeField] private ParticleSystem     _failurePS;
    [SerializeField] private float              _slideInDuration  = 0.45f;
    [SerializeField] private float              _showDelay        = 1.2f;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        _retryButton?.onClick.AddListener(OnRetry);
        _homeButton?.onClick.AddListener(OnHome);

        if (_continueAdButton != null)
            _continueAdButton.OnSuccess = OnContinueGranted;

        if (_rootGroup) { _rootGroup.alpha = 0f; _rootGroup.blocksRaycasts = false; }
        GameManager.OnGameStateChanged.AddListener(OnStateChanged);
    }

    private void OnDestroy()
    {
        GameManager.OnGameStateChanged.RemoveListener(OnStateChanged);
    }

    // ──────────────────────────────────────────────
    //  Trigger
    // ──────────────────────────────────────────────
    private void OnStateChanged(GameManager.GameState state)
    {
        if (state == GameManager.GameState.GameOver)
            StartCoroutine(ShowSequence());
    }

    private IEnumerator ShowSequence()
    {
        yield return new WaitForSecondsRealtime(_showDelay);

        _failurePS?.Play();
        PopulateStats();

        // Slide in from below
        if (_panelRect)
        {
            Vector2 startPos = _panelRect.anchoredPosition + Vector2.down * 300f;
            Vector2 endPos   = _panelRect.anchoredPosition;
            float elapsed    = 0f;

            if (_rootGroup)
            {
                _rootGroup.alpha = 1f;
                _rootGroup.blocksRaycasts = true;
            }

            while (elapsed < _slideInDuration)
            {
                float t = EasingFunctions.EaseOutBack(elapsed / _slideInDuration);
                _panelRect.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            _panelRect.anchoredPosition = endPos;
        }
        else if (_rootGroup)
        {
            _rootGroup.alpha = 1f;
            _rootGroup.blocksRaycasts = true;
        }

        // Show interstitial after short delay
        yield return new WaitForSecondsRealtime(0.5f);
        AdsManager.Instance?.RegisterLevelComplete(); // uses fail count toward threshold too
    }

    // ──────────────────────────────────────────────
    //  Data
    // ──────────────────────────────────────────────
    private void PopulateStats()
    {
        var gm    = GameManager.Instance;
        var level = LevelManager.Instance?.CurrentLevel;
        var save  = SaveManager.Instance?.Current;

        if (_levelText)
            _levelText.text = $"Level {level?.LevelNumber ?? 1}";

        int coins = gm?.CoinsThisRun ?? 0;
        int gems  = GemManager.Instance?.SessionGems ?? 0;

        if (_coinsText) _coinsText.text = $"+{coins} 🪙";
        if (_gemsText)  _gemsText.text  = gems > 0 ? $"+{gems} 💎" : "";

        // Local high-score comparison
        int score    = coins * 100 + (save?.TotalLevelsComplete ?? 0) * 1000;
        int best     = LeaderboardManager.Instance?.LocalHighScore ?? 0;
        bool newBest = score > best;

        if (_bestScoreText) _bestScoreText.text = $"Best: {Mathf.Max(score, best):N0}";
        if (_newBestBadge)  _newBestBadge.gameObject.SetActive(newBest);

        // Continue button — only show if continues available
        bool canContinue = ContinueAfterDeathSystem.Instance != null;
        if (_continueAdButton)
            _continueAdButton.gameObject.SetActive(canContinue);

        // Update stats
        if (save != null)
        {
            save.TotalDeaths++;
            SaveManager.Instance?.Save();
        }

        AnalyticsManager.Instance?.LogLevelFail(level?.LevelNumber ?? 0, "death");
    }

    // ──────────────────────────────────────────────
    //  Buttons
    // ──────────────────────────────────────────────
    private void OnRetry()
    {
        AudioManager.Instance?.PlayButtonClick();
        Time.timeScale = 1f;
        LevelManager.Instance?.ReloadCurrentLevel();
    }

    private void OnHome()
    {
        AudioManager.Instance?.PlayButtonClick();
        Time.timeScale = 1f;
        LevelManager.Instance?.LoadMainMenu();
    }

    private void OnContinueGranted()
    {
        // ContinueAfterDeathSystem handles revival — just hide this panel
        if (_rootGroup)
        {
            _rootGroup.alpha = 0f;
            _rootGroup.blocksRaycasts = false;
        }
        AnalyticsManager.Instance?.LogAdWatched("continue_after_death");
    }
}
