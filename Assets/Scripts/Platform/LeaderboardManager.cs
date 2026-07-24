using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Leaderboard Manager — submits scores to GPGS leaderboards and
/// hooks into game events to do so automatically at the right moments.
/// Also handles local high-score tracking for offline scenarios.
/// </summary>
public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Events
    // ──────────────────────────────────────────────
    public static readonly UnityEvent OnScoresSubmitted = new UnityEvent();

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [SerializeField] private PlayGamesConfig _config;

    // ──────────────────────────────────────────────
    //  Local high-scores (PlayerPrefs fallback)
    // ──────────────────────────────────────────────
    private const string KEY_HIGH_SCORE    = "LocalHighScore";
    private const string KEY_HIGH_COMBO    = "LocalHighCombo";
    private const string KEY_MOST_COINS    = "LocalMostCoins";

    public int LocalHighScore => PlayerPrefs.GetInt(KEY_HIGH_SCORE, 0);
    public int LocalHighCombo => PlayerPrefs.GetInt(KEY_HIGH_COMBO, 0);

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
        GameManager.OnGameStateChanged.AddListener(OnGameStateChanged);
        PlayGamesManager.OnSignInResult.AddListener(OnSignIn);
    }

    private void OnDestroy()
    {
        GameManager.OnGameStateChanged.RemoveListener(OnGameStateChanged);
    }

    // ──────────────────────────────────────────────
    //  Auto-submission on level complete
    // ──────────────────────────────────────────────
    private void OnGameStateChanged(GameManager.GameState state)
    {
        if (state != GameManager.GameState.LevelComplete) return;

        var gm   = GameManager.Instance;
        var save = SaveManager.Instance?.Current;
        if (gm == null || save == null) return;

        // Score = coins * 100 + levels * 1000
        int score = gm.CoinsThisRun * 100
                    + save.TotalLevelsComplete * 1000;

        TrySubmit(_config?.LB_HighScore,     score);
        TrySubmit(_config?.LB_MostCoins,     save.TotalCoinsCollected);
        TrySubmit(_config?.LB_MostLevels,    save.TotalLevelsComplete);
        TrySubmit(_config?.LB_MostGems,      GemManager.Instance?.TotalGems ?? 0);

        // Local high-score
        if (score > LocalHighScore)
        {
            PlayerPrefs.SetInt(KEY_HIGH_SCORE, score);
            PlayerPrefs.Save();
        }

        OnScoresSubmitted.Invoke();
    }

    private void OnSignIn(bool success)
    {
        if (!success) return;
        // On sign-in, push the locally accumulated scores
        SubmitAllLocalScores();
    }

    // ──────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────
    public void SubmitHighCombo(int combo)
    {
        if (combo > LocalHighCombo)
        {
            PlayerPrefs.SetInt(KEY_HIGH_COMBO, combo);
            PlayerPrefs.Save();
        }
        TrySubmit(_config?.LB_HighestCombo, combo);
    }

    public void ShowLeaderboard(string boardId = "")
        => PlayGamesManager.Instance?.ShowLeaderboardUI(boardId);

    public void ShowHighScoreBoard()
        => ShowLeaderboard(_config?.LB_HighScore);

    // ──────────────────────────────────────────────
    //  Helpers
    // ──────────────────────────────────────────────
    private void TrySubmit(string boardId, long score)
    {
        if (string.IsNullOrEmpty(boardId)) return;
        PlayGamesManager.Instance?.SubmitScore(boardId, score);
    }

    private void SubmitAllLocalScores()
    {
        var save = SaveManager.Instance?.Current;
        if (save == null) return;

        int localScore = PlayerPrefs.GetInt(KEY_HIGH_SCORE, 0);
        TrySubmit(_config?.LB_HighScore,  localScore);
        TrySubmit(_config?.LB_MostCoins,  save.TotalCoinsCollected);
        TrySubmit(_config?.LB_MostLevels, save.TotalLevelsComplete);
        TrySubmit(_config?.LB_MostGems,   GemManager.Instance?.TotalGems ?? 0);
    }
}
