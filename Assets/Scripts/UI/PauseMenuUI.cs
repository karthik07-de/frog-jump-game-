using UnityEngine;
using UnityEngine.UI;

/// <summary>Pause menu panel wired to in-game pause button.</summary>
public class PauseMenuUI : MonoBehaviour
{
    [SerializeField] private Button _resumeButton;
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _homeButton;
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _sfxSlider;

    private void Start()
    {
        _resumeButton?.onClick.AddListener(OnResume);
        _restartButton?.onClick.AddListener(OnRestart);
        _settingsButton?.onClick.AddListener(OnSettings);
        _homeButton?.onClick.AddListener(OnHome);

        var progress = PlayerProgressManager.Instance;
        if (_musicSlider)
        {
            _musicSlider.value = progress?.MusicVolume ?? 0.7f;
            _musicSlider.onValueChanged.AddListener(v => progress?.SetMusicVolume(v));
        }
        if (_sfxSlider)
        {
            _sfxSlider.value = progress?.SfxVolume ?? 1f;
            _sfxSlider.onValueChanged.AddListener(v => progress?.SetSfxVolume(v));
        }
    }

    private void OnResume()
    {
        AudioManager.Instance?.PlayButtonClick();
        GameManager.Instance?.SetState(GameManager.GameState.Playing);
    }

    private void OnRestart()
    {
        AudioManager.Instance?.PlayButtonClick();
        LevelManager.Instance?.ReloadCurrentLevel();
    }

    private void OnSettings() => Debug.Log("Settings from pause – Phase 2");

    private void OnHome()
    {
        AudioManager.Instance?.PlayButtonClick();
        LevelManager.Instance?.LoadMainMenu();
    }
}
