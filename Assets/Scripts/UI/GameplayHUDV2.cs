using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Phase 2 HUD — replaces GameplayHUD with gem counter, animated progress bar,
/// animated coin counter, smooth button transitions, and state-driven visibility.
/// All UI panels animate in/out using CanvasGroup alpha + scale tweens.
/// </summary>
public class GameplayHUDV2 : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Score Bar")]
    [SerializeField] private TextMeshProUGUI _levelLabel;
    [SerializeField] private TextMeshProUGUI _coinLabel;
    [SerializeField] private TextMeshProUGUI _gemLabel;
    [SerializeField] private TextMeshProUGUI _jumpLabel;

    [Header("Progress")]
    [SerializeField] private Slider    _progressBar;
    [SerializeField] private Image     _progressFill;
    [SerializeField] private Gradient  _progressGradient;

    [Header("Buttons")]
    [SerializeField] private Button    _pauseButton;
    [SerializeField] private Button    _restartButton;

    [Header("Panels")]
    [SerializeField] private CanvasGroup _hudGroup;       // main HUD
    [SerializeField] private CanvasGroup _pausePanel;
    [SerializeField] private CanvasGroup _gameOverPanel;
    [SerializeField] private CanvasGroup _victoryPanel;

    [Header("Pause Panel Buttons")]
    [SerializeField] private Button    _resumeButton;
    [SerializeField] private Button    _pauseRestartButton;
    [SerializeField] private Button    _pauseHomeButton;
    [SerializeField] private Slider    _pauseMusicSlider;
    [SerializeField] private Slider    _pauseSfxSlider;

    [Header("Game Over Panel")]
    [SerializeField] private TextMeshProUGUI _gameOverCoinText;
    [SerializeField] private TextMeshProUGUI _gameOverGemText;
    [SerializeField] private Button          _retryButton;
    [SerializeField] private Button          _goHomeButton;

    [Header("Victory Panel")]
    [SerializeField] private TextMeshProUGUI _victoryLevelText;
    [SerializeField] private TextMeshProUGUI _victoryRewardText;
    [SerializeField] private Image[]         _victoryStars;
    [SerializeField] private Sprite          _starFull;
    [SerializeField] private Sprite          _starEmpty;
    [SerializeField] private Button          _nextLevelButton;
    [SerializeField] private Button          _victoryHomeButton;
    [SerializeField] private Button          _victoryReplayButton;

    [Header("Anim")]
    [SerializeField] private float _panelFadeDuration  = 0.35f;
    [SerializeField] private float _coinPopScale       = 1.25f;
    [SerializeField] private float _coinPopDuration    = 0.12f;
    [SerializeField] private float _countUpSpeed       = 8f;

    // ──────────────────────────────────────────────
    //  Runtime
    // ──────────────────────────────────────────────
    private int       _displayedCoins = 0;
    private int       _displayedGems  = 0;
    private Coroutine _coinCountCo;
    private Coroutine _gemCountCo;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        WireButtons();
        InitPanels();
        RefreshLevelLabel();
    }

    private void OnEnable()
    {
        GameManager.OnGameStateChanged.AddListener(OnStateChanged);
        GameManager.OnCoinsChanged.AddListener(OnCoinsChanged);
        GameManager.OnJumpsChanged.AddListener(OnJumpsChanged);
        GameManager.OnProgressChanged.AddListener(OnProgressChanged);
        GemManager.OnSessionGemsChanged.AddListener(OnGemsChanged);
    }

    private void OnDisable()
    {
        GameManager.OnGameStateChanged.RemoveListener(OnStateChanged);
        GameManager.OnCoinsChanged.RemoveListener(OnCoinsChanged);
        GameManager.OnJumpsChanged.RemoveListener(OnJumpsChanged);
        GameManager.OnProgressChanged.RemoveListener(OnProgressChanged);
        GemManager.OnSessionGemsChanged.RemoveListener(OnGemsChanged);
    }

    // ──────────────────────────────────────────────
    //  Setup
    // ──────────────────────────────────────────────
    private void WireButtons()
    {
        _pauseButton?.onClick.AddListener(OnPause);
        _restartButton?.onClick.AddListener(OnRestart);
        _resumeButton?.onClick.AddListener(OnResume);
        _pauseRestartButton?.onClick.AddListener(OnRestart);
        _pauseHomeButton?.onClick.AddListener(OnHome);
        _retryButton?.onClick.AddListener(OnRestart);
        _goHomeButton?.onClick.AddListener(OnHome);
        _nextLevelButton?.onClick.AddListener(OnNextLevel);
        _victoryHomeButton?.onClick.AddListener(OnHome);
        _victoryReplayButton?.onClick.AddListener(OnRestart);

        // Volume sliders
        var prog = PlayerProgressManager.Instance;
        if (_pauseMusicSlider && prog != null)
        {
            _pauseMusicSlider.value = prog.MusicVolume;
            _pauseMusicSlider.onValueChanged.AddListener(prog.SetMusicVolume);
        }
        if (_pauseSfxSlider && prog != null)
        {
            _pauseSfxSlider.value = prog.SfxVolume;
            _pauseSfxSlider.onValueChanged.AddListener(prog.SetSfxVolume);
        }

        // Click sound on all buttons
        foreach (var btn in GetComponentsInChildren<Button>(true))
            btn.onClick.AddListener(() => AudioManager.Instance?.PlayButtonClick());
    }

    private void InitPanels()
    {
        SetPanelVisible(_pausePanel,   false, instant: true);
        SetPanelVisible(_gameOverPanel, false, instant: true);
        SetPanelVisible(_victoryPanel,  false, instant: true);
        if (_hudGroup) { _hudGroup.alpha = 1f; _hudGroup.blocksRaycasts = true; }
    }

    private void RefreshLevelLabel()
    {
        var level = LevelManager.Instance?.CurrentLevel;
        if (_levelLabel)
            _levelLabel.text = level != null ? $"Level {level.LevelNumber}" : "Level 1";
    }

    // ──────────────────────────────────────────────
    //  Event handlers
    // ──────────────────────────────────────────────
    private void OnStateChanged(GameManager.GameState state)
    {
        switch (state)
        {
            case GameManager.GameState.Paused:
                SetPanelVisible(_pausePanel, true);
                break;

            case GameManager.GameState.Playing:
                SetPanelVisible(_pausePanel,    false);
                SetPanelVisible(_gameOverPanel, false);
                SetPanelVisible(_victoryPanel,  false);
                break;

            case GameManager.GameState.GameOver:
                PopulateGameOver();
                SetPanelVisible(_gameOverPanel, true);
                break;

            case GameManager.GameState.LevelComplete:
                PopulateVictory();
                SetPanelVisible(_victoryPanel, true);
                break;
        }
    }

    private void OnCoinsChanged(int v)
    {
        if (_coinCountCo != null) StopCoroutine(_coinCountCo);
        _coinCountCo = StartCoroutine(CountUp(
            _displayedCoins, v, val =>
            {
                _displayedCoins = val;
                if (_coinLabel) _coinLabel.text = val.ToString();
            }));
        StartCoroutine(Pop(_coinLabel?.rectTransform));
    }

    private void OnGemsChanged(int v)
    {
        if (_gemCountCo != null) StopCoroutine(_gemCountCo);
        _gemCountCo = StartCoroutine(CountUp(
            _displayedGems, v, val =>
            {
                _displayedGems = val;
                if (_gemLabel) _gemLabel.text = val.ToString();
            }));
        StartCoroutine(Pop(_gemLabel?.rectTransform));
    }

    private void OnJumpsChanged(int v)
    {
        if (_jumpLabel) _jumpLabel.text = $"Jumps: {v}";
    }

    private void OnProgressChanged(float v)
    {
        if (_progressBar) _progressBar.value = v;
        if (_progressFill && _progressGradient != null)
            _progressFill.color = _progressGradient.Evaluate(v);
    }

    // ──────────────────────────────────────────────
    //  Populate panels
    // ──────────────────────────────────────────────
    private void PopulateGameOver()
    {
        int coins = GameManager.Instance?.CoinsThisRun ?? 0;
        int gems  = GemManager.Instance?.SessionGems   ?? 0;
        if (_gameOverCoinText) _gameOverCoinText.text = $"+{coins} 🪙";
        if (_gameOverGemText)  _gameOverGemText.text  = $"+{gems} 💎";
    }

    private void PopulateVictory()
    {
        var level  = LevelManager.Instance?.CurrentLevel;
        int coins  = GameManager.Instance?.CoinsThisRun ?? 0;
        int gems   = GemManager.Instance?.SessionGems   ?? 0;
        int reward = (level?.BaseReward ?? 10) + coins * 2;
        int stars  = level?.GetStars(coins) ?? 0;

        if (_victoryLevelText)  _victoryLevelText.text  = level?.LevelName ?? "";
        if (_victoryRewardText) _victoryRewardText.text = $"+{reward} 🪙  +{gems} 💎";

        // Award
        PlayerProgressManager.Instance?.AddCoins(reward);
        PlayerProgressManager.Instance?.UnlockNextLevel(
            (LevelManager.Instance?.CurrentLevelIndex ?? 0) + 1);

        // Stars
        for (int i = 0; i < _victoryStars?.Length; i++)
        {
            if (_victoryStars[i] != null)
                _victoryStars[i].sprite = i < stars ? _starFull : _starEmpty;
        }

        // Star pop-in stagger
        StartCoroutine(StaggerStarPop());
    }

    private IEnumerator StaggerStarPop()
    {
        if (_victoryStars == null) yield break;
        foreach (var star in _victoryStars)
        {
            if (star == null) continue;
            yield return new WaitForSecondsRealtime(0.25f);
            StartCoroutine(PopScale(star.rectTransform, 0f, 1.3f, 1f, 0.3f));
        }
    }

    // ──────────────────────────────────────────────
    //  Button actions
    // ──────────────────────────────────────────────
    private void OnPause()
    {
        bool isPaused = GameManager.Instance?.IsPaused ?? false;
        GameManager.Instance?.SetState(
            isPaused ? GameManager.GameState.Playing : GameManager.GameState.Paused);
    }

    private void OnResume()
    {
        GameManager.Instance?.SetState(GameManager.GameState.Playing);
    }

    private void OnRestart()
    {
        Time.timeScale = 1f;
        LevelManager.Instance?.ReloadCurrentLevel();
    }

    private void OnHome()
    {
        Time.timeScale = 1f;
        LevelManager.Instance?.LoadMainMenu();
    }

    private void OnNextLevel()
    {
        Time.timeScale = 1f;
        LevelManager.Instance?.LoadNextLevel();
    }

    // ──────────────────────────────────────────────
    //  Panel animation helpers
    // ──────────────────────────────────────────────
    private void SetPanelVisible(CanvasGroup panel, bool visible, bool instant = false)
    {
        if (panel == null) return;
        if (_panelFadeCo.TryGetValue(panel, out var co) && co != null)
            StopCoroutine(co);
        if (instant)
        {
            panel.alpha          = visible ? 1f : 0f;
            panel.interactable   = visible;
            panel.blocksRaycasts = visible;
        }
        else
        {
            var routine = StartCoroutine(FadePanel(panel, visible));
            _panelFadeCo[panel] = routine;
        }
    }

    private readonly System.Collections.Generic.Dictionary<CanvasGroup, Coroutine>
        _panelFadeCo = new System.Collections.Generic.Dictionary<CanvasGroup, Coroutine>();

    private IEnumerator FadePanel(CanvasGroup panel, bool fadeIn)
    {
        float start  = panel.alpha;
        float target = fadeIn ? 1f : 0f;
        float elapsed = 0f;

        if (fadeIn)
        {
            panel.interactable   = true;
            panel.blocksRaycasts = true;
            // Scale from 0.85 to 1 while fading in
            panel.transform.localScale = Vector3.one * 0.85f;
        }

        while (elapsed < _panelFadeDuration)
        {
            float t = elapsed / _panelFadeDuration;
            panel.alpha = Mathf.Lerp(start, target, EasingFunctions.EaseOutCubic(t));
            if (fadeIn)
                panel.transform.localScale = Vector3.Lerp(
                    Vector3.one * 0.85f, Vector3.one, EasingFunctions.EaseOutBack(t));
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        panel.alpha = target;
        if (!fadeIn) { panel.interactable = false; panel.blocksRaycasts = false; }
        panel.transform.localScale = Vector3.one;
    }

    // ──────────────────────────────────────────────
    //  Generic count-up coroutine
    // ──────────────────────────────────────────────
    private IEnumerator CountUp(int from, int to, System.Action<int> setter)
    {
        int current = from;
        while (current != to)
        {
            int step = Mathf.Max(1,
                Mathf.CeilToInt(Mathf.Abs(to - current) * Time.deltaTime * _countUpSpeed));
            current += current < to ? step : -step;
            current  = to > from
                ? Mathf.Min(current, to)
                : Mathf.Max(current, to);
            setter(current);
            yield return null;
        }
        setter(to);
    }

    // ──────────────────────────────────────────────
    //  Pop animations
    // ──────────────────────────────────────────────
    private IEnumerator Pop(RectTransform rt)
    {
        if (rt == null) yield break;
        float elapsed = 0f;
        while (elapsed < _coinPopDuration)
        {
            float s = Mathf.Lerp(1f, _coinPopScale,
                Mathf.Sin(elapsed / _coinPopDuration * Mathf.PI));
            rt.localScale = Vector3.one * s;
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        rt.localScale = Vector3.one;
    }

    private IEnumerator PopScale(RectTransform rt, float from, float peak, float to, float dur)
    {
        if (rt == null) yield break;
        float elapsed = 0f;
        while (elapsed < dur * 0.4f)
        {
            rt.localScale = Vector3.one * Mathf.Lerp(from, peak, elapsed / (dur * 0.4f));
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        elapsed = 0f;
        while (elapsed < dur * 0.6f)
        {
            rt.localScale = Vector3.one * Mathf.Lerp(peak, to, elapsed / (dur * 0.6f));
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        rt.localScale = Vector3.one * to;
    }
}
