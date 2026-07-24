using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// In-game HUD: level number, coin counter, progress bar, jump counter,
/// pause button, restart button.
/// </summary>
public class GameplayHUD : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Labels")]
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _coinText;
    [SerializeField] private TextMeshProUGUI _jumpText;

    [Header("Progress")]
    [SerializeField] private Slider _progressBar;

    [Header("Buttons")]
    [SerializeField] private Button _pauseButton;
    [SerializeField] private Button _restartButton;

    [Header("Panels")]
    [SerializeField] private GameObject _pausePanel;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        _pauseButton?.onClick.AddListener(OnPause);
        _restartButton?.onClick.AddListener(OnRestart);

        // Set level label
        var level = LevelManager.Instance?.CurrentLevel;
        if (_levelText) _levelText.text = $"Level {level?.LevelNumber ?? 1}";

        RefreshCoins(0);
        RefreshJumps(0);
        RefreshProgress(0f);

        if (_pausePanel) _pausePanel.SetActive(false);
    }

    private void OnEnable()
    {
        GameManager.OnCoinsChanged.AddListener(RefreshCoins);
        GameManager.OnJumpsChanged.AddListener(RefreshJumps);
        GameManager.OnProgressChanged.AddListener(RefreshProgress);
        GameManager.OnGameStateChanged.AddListener(OnStateChanged);
    }

    private void OnDisable()
    {
        GameManager.OnCoinsChanged.RemoveListener(RefreshCoins);
        GameManager.OnJumpsChanged.RemoveListener(RefreshJumps);
        GameManager.OnProgressChanged.RemoveListener(RefreshProgress);
        GameManager.OnGameStateChanged.RemoveListener(OnStateChanged);
    }

    // ──────────────────────────────────────────────
    //  Refresh
    // ──────────────────────────────────────────────
    private void RefreshCoins(int v)
    {
        if (_coinText) _coinText.text = v.ToString();
    }

    private void RefreshJumps(int v)
    {
        if (_jumpText) _jumpText.text = $"Jumps: {v}";
    }

    private void RefreshProgress(float v)
    {
        if (_progressBar) _progressBar.value = v;
    }

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private void OnStateChanged(GameManager.GameState state)
    {
        bool paused = state == GameManager.GameState.Paused;
        if (_pausePanel) _pausePanel.SetActive(paused);
    }

    // ──────────────────────────────────────────────
    //  Buttons
    // ──────────────────────────────────────────────
    private void OnPause()
    {
        AudioManager.Instance?.PlayButtonClick();
        bool isPaused = GameManager.Instance?.IsPaused ?? false;
        GameManager.Instance?.SetState(
            isPaused ? GameManager.GameState.Playing : GameManager.GameState.Paused);
    }

    private void OnRestart()
    {
        AudioManager.Instance?.PlayButtonClick();
        GameManager.Instance?.SetState(GameManager.GameState.Playing);
        LevelManager.Instance?.ReloadCurrentLevel();
    }
}
