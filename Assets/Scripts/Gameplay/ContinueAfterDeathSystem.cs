using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Continue-after-death system.
/// When the player dies a countdown panel appears.
/// Player can watch a rewarded ad to revive.
/// Limited to MaxAdContinuesPerSession (from GameBalanceConfig).
/// </summary>
public class ContinueAfterDeathSystem : MonoBehaviour
{
    public static ContinueAfterDeathSystem Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("UI")]
    [SerializeField] private CanvasGroup        _panel;
    [SerializeField] private TextMeshProUGUI    _countdownText;
    [SerializeField] private TextMeshProUGUI    _continuesLeftText;
    [SerializeField] private RewardedAdButton   _watchAdButton;
    [SerializeField] private Button             _skipButton;

    [Header("Countdown")]
    [SerializeField] private float              _countdownSeconds = 5f;
    [SerializeField] private Image              _countdownFill;   // circular progress

    [Header("Revival")]
    [SerializeField] private Transform          _reviveSpawnPoint;
    [SerializeField] private ParticleSystem     _reviveVFX;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private int       _continuesUsed      = 0;
    private Coroutine _countdownCoroutine;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        HidePanel();
    }

    private void Start()
    {
        _skipButton?.onClick.AddListener(OnSkip);

        if (_watchAdButton != null)
        {
            _watchAdButton.OnSuccess = OnReviveGranted;
            _watchAdButton.OnFail    = () => Debug.Log("[Continue] Ad failed — panel stays open.");
        }

        GameManager.OnGameStateChanged.AddListener(OnGameStateChanged);
    }

    private void OnDestroy()
    {
        GameManager.OnGameStateChanged.RemoveListener(OnGameStateChanged);
    }

    // ──────────────────────────────────────────────
    //  Game state hook
    // ──────────────────────────────────────────────
    private void OnGameStateChanged(GameManager.GameState state)
    {
        if (state != GameManager.GameState.GameOver) return;

        int maxContinues = GameBalanceConfig.Instance?.MaxAdContinuesPerSession ?? 1;
        bool canContinue = _continuesUsed < maxContinues
                           && (AdsManager.Instance?.CanContinueAfterDeath ?? true);

        if (canContinue)
        {
            // Intercept the GameOver state — show continue panel first
            Time.timeScale = 0f;
            ShowPanel();
        }
        // If can't continue, let GameOverUI handle it normally
    }

    // ──────────────────────────────────────────────
    //  Show / Hide
    // ──────────────────────────────────────────────
    private void ShowPanel()
    {
        if (_panel)
        {
            _panel.alpha          = 1f;
            _panel.interactable   = true;
            _panel.blocksRaycasts = true;
            _panel.gameObject.SetActive(true);
        }

        int maxContinues = GameBalanceConfig.Instance?.MaxAdContinuesPerSession ?? 1;
        int left = maxContinues - _continuesUsed;
        if (_continuesLeftText) _continuesLeftText.text = $"Continues left: {left}";

        if (_countdownCoroutine != null) StopCoroutine(_countdownCoroutine);
        _countdownCoroutine = StartCoroutine(CountdownRoutine());
    }

    private void HidePanel()
    {
        if (_panel)
        {
            _panel.alpha          = 0f;
            _panel.interactable   = false;
            _panel.blocksRaycasts = false;
        }
    }

    // ──────────────────────────────────────────────
    //  Countdown
    // ──────────────────────────────────────────────
    private IEnumerator CountdownRoutine()
    {
        float remaining = _countdownSeconds;

        while (remaining > 0f)
        {
            remaining -= Time.unscaledDeltaTime;
            float t = remaining / _countdownSeconds;

            if (_countdownText)
                _countdownText.text = Mathf.CeilToInt(remaining).ToString();

            if (_countdownFill)
                _countdownFill.fillAmount = t;

            yield return null;
        }

        // Time ran out — dismiss and let GameOver proceed
        OnSkip();
    }

    // ──────────────────────────────────────────────
    //  Actions
    // ──────────────────────────────────────────────
    private void OnReviveGranted()
    {
        _continuesUsed++;
        if (_countdownCoroutine != null) StopCoroutine(_countdownCoroutine);
        HidePanel();

        StartCoroutine(RevivePlayer());
        AnalyticsManager.Instance?.LogEvent("player_continued", "times", _continuesUsed.ToString());
    }

    private void OnSkip()
    {
        if (_countdownCoroutine != null) StopCoroutine(_countdownCoroutine);
        HidePanel();
        // Let GameOverUI show (GameManager state is already GameOver)
    }

    // ──────────────────────────────────────────────
    //  Revival
    // ──────────────────────────────────────────────
    private IEnumerator RevivePlayer()
    {
        // Brief flash
        yield return new WaitForSecondsRealtime(0.1f);

        // Find player and reset
        var player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            Vector3 safePos = _reviveSpawnPoint != null
                ? _reviveSpawnPoint.position
                : player.transform.position + Vector3.up * 2f;

            player.transform.position = safePos;

            // Reset isDead via reflection-free approach — player re-enables itself
            // We switch state back to Playing which PlayerController reads
            GameManager.Instance?.SetState(GameManager.GameState.Playing);
        }

        _reviveVFX?.Play();
        Time.timeScale = 1f;
        AudioManager.Instance?.PlayVictory();
    }

    // ──────────────────────────────────────────────
    //  Session reset
    // ──────────────────────────────────────────────
    public void ResetSession() => _continuesUsed = 0;
}
