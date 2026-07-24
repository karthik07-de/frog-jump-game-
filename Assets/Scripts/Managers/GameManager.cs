using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Central game manager. Handles game state, scoring, and coordinates all other managers.
/// Singleton – one instance persists across scenes.
/// </summary>
public class GameManager : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Singleton
    // ──────────────────────────────────────────────
    public static GameManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Game States
    // ──────────────────────────────────────────────
    public enum GameState { MainMenu, Loading, Playing, Paused, LevelComplete, GameOver }

    [Header("State")]
    [SerializeField] private GameState _currentState = GameState.MainMenu;
    public GameState CurrentState => _currentState;

    // ──────────────────────────────────────────────
    //  Events
    // ──────────────────────────────────────────────
    public static readonly UnityEvent<GameState> OnGameStateChanged  = new UnityEvent<GameState>();
    public static readonly UnityEvent<int>       OnCoinsChanged       = new UnityEvent<int>();
    public static readonly UnityEvent<int>       OnJumpsChanged       = new UnityEvent<int>();
    public static readonly UnityEvent<float>     OnProgressChanged    = new UnityEvent<float>();

    // ──────────────────────────────────────────────
    //  Session Data
    // ──────────────────────────────────────────────
    [Header("Session")]
    [SerializeField] private int _coinsThisRun  = 0;
    [SerializeField] private int _jumpsThisRun  = 0;
    [SerializeField] private float _runProgress = 0f;

    public int   CoinsThisRun  => _coinsThisRun;
    public int   JumpsThisRun  => _jumpsThisRun;
    public float RunProgress   => _runProgress;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ──────────────────────────────────────────────
    //  State Machine
    // ──────────────────────────────────────────────
    public void SetState(GameState newState)
    {
        if (_currentState == newState) return;
        _currentState = newState;
        OnGameStateChanged.Invoke(newState);

        switch (newState)
        {
            case GameState.Playing:
                Time.timeScale = 1f;
                break;
            case GameState.Paused:
                Time.timeScale = 0f;
                break;
            case GameState.LevelComplete:
            case GameState.GameOver:
                Time.timeScale = 0f;
                break;
        }
    }

    // ──────────────────────────────────────────────
    //  Coin API
    // ──────────────────────────────────────────────
    public void AddCoin(int amount = 1)
    {
        _coinsThisRun += amount;
        OnCoinsChanged.Invoke(_coinsThisRun);
        // Also persist to player wallet
        PlayerProgressManager.Instance?.AddCoins(amount);
    }

    // ──────────────────────────────────────────────
    //  Jump API
    // ──────────────────────────────────────────────
    public void RegisterJump()
    {
        _jumpsThisRun++;
        OnJumpsChanged.Invoke(_jumpsThisRun);
    }

    // ──────────────────────────────────────────────
    //  Progress API (0–1)
    // ──────────────────────────────────────────────
    public void SetProgress(float value)
    {
        _runProgress = Mathf.Clamp01(value);
        OnProgressChanged.Invoke(_runProgress);
    }

    // ──────────────────────────────────────────────
    //  Session Reset
    // ──────────────────────────────────────────────
    public void ResetSession()
    {
        _coinsThisRun = 0;
        _jumpsThisRun = 0;
        _runProgress  = 0f;
        OnCoinsChanged.Invoke(0);
        OnJumpsChanged.Invoke(0);
        OnProgressChanged.Invoke(0f);
    }

    // ──────────────────────────────────────────────
    //  Convenience helpers
    // ──────────────────────────────────────────────
    public bool IsPlaying  => _currentState == GameState.Playing;
    public bool IsPaused   => _currentState == GameState.Paused;
}
