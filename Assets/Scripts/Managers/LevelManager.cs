using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Manages level loading, transitions, and current-level metadata.
/// </summary>
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Scene Names")]
    [SerializeField] private string _splashScene       = "SplashScreen";
    [SerializeField] private string _mainMenuScene     = "MainMenu";
    [SerializeField] private string _levelSelectScene  = "LevelSelection";
    [SerializeField] private string _gameplayScene     = "Gameplay";
    [SerializeField] private string _settingsScene     = "Settings";
    [SerializeField] private string _loadingScene      = "Loading";

    [Header("Level Data")]
    [SerializeField] private List<LevelData> _levels;   // Assign via Inspector / Resources

    [Header("Transition")]
    [SerializeField] private float _transitionDuration = 0.5f;

    // ──────────────────────────────────────────────
    //  Runtime
    // ──────────────────────────────────────────────
    public int   CurrentLevelIndex { get; private set; } = 0;
    public LevelData CurrentLevel  => (_levels != null && CurrentLevelIndex < _levels.Count)
                                      ? _levels[CurrentLevelIndex] : null;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Auto-load levels from Resources if not assigned
        if (_levels == null || _levels.Count == 0)
            LoadLevelsFromResources();
    }

    private void LoadLevelsFromResources()
    {
        var loaded = Resources.LoadAll<LevelData>("LevelData");
        _levels = new List<LevelData>(loaded);
        _levels.Sort((a, b) => a.LevelNumber.CompareTo(b.LevelNumber));
    }

    // ──────────────────────────────────────────────
    //  Navigation
    // ──────────────────────────────────────────────
    public void LoadMainMenu()
    {
        GameManager.Instance?.SetState(GameManager.GameState.MainMenu);
        StartCoroutine(LoadSceneWithTransition(_mainMenuScene));
    }

    public void LoadLevelSelect()
    {
        StartCoroutine(LoadSceneWithTransition(_levelSelectScene));
    }

    public void LoadLevel(int levelIndex)
    {
        CurrentLevelIndex = Mathf.Clamp(levelIndex, 0, Mathf.Max(0, _levels.Count - 1));
        GameManager.Instance?.ResetSession();
        GameManager.Instance?.SetState(GameManager.GameState.Playing);
        StartCoroutine(LoadSceneWithTransition(_gameplayScene));
    }

    public void ReloadCurrentLevel() => LoadLevel(CurrentLevelIndex);

    public void LoadNextLevel()
    {
        int next = CurrentLevelIndex + 1;
        if (next < _levels.Count)
        {
            PlayerProgressManager.Instance?.UnlockNextLevel(CurrentLevelIndex + 1); // 1-based
            LoadLevel(next);
        }
        else
        {
            LoadMainMenu();
        }
    }

    public void LoadSettings()
    {
        StartCoroutine(LoadSceneWithTransition(_settingsScene, additive: true));
    }

    // ──────────────────────────────────────────────
    //  Scene Transition with Loading Screen
    // ──────────────────────────────────────────────
    private IEnumerator LoadSceneWithTransition(string sceneName, bool additive = false)
    {
        // Optional: trigger UI fade-out here via event
        UITransitionManager.Instance?.FadeOut(_transitionDuration);
        yield return new WaitForSecondsRealtime(_transitionDuration);

        var op = SceneManager.LoadSceneAsync(sceneName,
            additive ? LoadSceneMode.Additive : LoadSceneMode.Single);

        while (op != null && !op.isDone)
            yield return null;

        UITransitionManager.Instance?.FadeIn(_transitionDuration);
    }

    // ──────────────────────────────────────────────
    //  Getters
    // ──────────────────────────────────────────────
    public int TotalLevels => _levels?.Count ?? 0;

    public LevelData GetLevel(int index)
    {
        if (_levels == null || index < 0 || index >= _levels.Count) return null;
        return _levels[index];
    }
}
