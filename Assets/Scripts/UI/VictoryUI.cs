using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>Victory / level-complete screen with star rating and rewards.</summary>
public class VictoryUI : MonoBehaviour
{
    [SerializeField] private GameObject      _panel;
    [SerializeField] private TextMeshProUGUI _levelNameText;
    [SerializeField] private TextMeshProUGUI _coinRewardText;
    [SerializeField] private Image[]         _stars;          // 3 star images
    [SerializeField] private Sprite          _starFilled;
    [SerializeField] private Sprite          _starEmpty;
    [SerializeField] private Button          _nextButton;
    [SerializeField] private Button          _replayButton;
    [SerializeField] private Button          _homeButton;
    [SerializeField] private Animator        _panelAnimator;

    private static readonly int TRIG_SHOW = Animator.StringToHash("Show");

    private void Start()
    {
        if (_panel) _panel.SetActive(false);
        _nextButton?.onClick.AddListener(OnNext);
        _replayButton?.onClick.AddListener(OnReplay);
        _homeButton?.onClick.AddListener(OnHome);
    }

    private void OnEnable()
    {
        GameManager.OnGameStateChanged.AddListener(OnStateChanged);
    }

    private void OnDisable()
    {
        GameManager.OnGameStateChanged.RemoveListener(OnStateChanged);
    }

    private void OnStateChanged(GameManager.GameState state)
    {
        if (state != GameManager.GameState.LevelComplete) return;

        if (_panel) _panel.SetActive(true);
        _panelAnimator?.SetTrigger(TRIG_SHOW);

        var level  = LevelManager.Instance?.CurrentLevel;
        int coins  = GameManager.Instance?.CoinsThisRun ?? 0;
        int reward = (level?.BaseReward ?? 10) + coins * 2;
        int stars  = level?.GetStars(coins) ?? 0;

        if (_levelNameText)  _levelNameText.text  = level?.LevelName ?? "";
        if (_coinRewardText) _coinRewardText.text  = $"+{reward}";

        // Award bonus coins
        PlayerProgressManager.Instance?.AddCoins(reward);

        // Unlock next level
        PlayerProgressManager.Instance?.UnlockNextLevel(
            LevelManager.Instance?.CurrentLevelIndex + 1 ?? 1);

        // Stars
        for (int i = 0; i < _stars.Length; i++)
        {
            if (_stars[i] != null)
                _stars[i].sprite = i < stars ? _starFilled : _starEmpty;
        }
    }

    private void OnNext()
    {
        AudioManager.Instance?.PlayButtonClick();
        LevelManager.Instance?.LoadNextLevel();
    }

    private void OnReplay()
    {
        AudioManager.Instance?.PlayButtonClick();
        LevelManager.Instance?.ReloadCurrentLevel();
    }

    private void OnHome()
    {
        AudioManager.Instance?.PlayButtonClick();
        LevelManager.Instance?.LoadMainMenu();
    }
}
