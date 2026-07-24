using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>Game over screen shown when the frog falls.</summary>
public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject          _panel;
    [SerializeField] private TextMeshProUGUI     _coinEarnedText;
    [SerializeField] private Button              _retryButton;
    [SerializeField] private Button              _homeButton;
    [SerializeField] private Animator            _panelAnimator;

    private static readonly int TRIG_SHOW = Animator.StringToHash("Show");

    private void Start()
    {
        if (_panel) _panel.SetActive(false);
        _retryButton?.onClick.AddListener(OnRetry);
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
        if (state != GameManager.GameState.GameOver) return;

        if (_panel) _panel.SetActive(true);
        _panelAnimator?.SetTrigger(TRIG_SHOW);

        int coins = GameManager.Instance?.CoinsThisRun ?? 0;
        if (_coinEarnedText) _coinEarnedText.text = $"+{coins}";
    }

    private void OnRetry()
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
