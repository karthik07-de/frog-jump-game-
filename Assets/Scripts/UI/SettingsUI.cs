using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>Settings screen – music, SFX, vibration.</summary>
public class SettingsUI : MonoBehaviour
{
    [SerializeField] private Slider  _musicSlider;
    [SerializeField] private Slider  _sfxSlider;
    [SerializeField] private Toggle  _vibrationToggle;
    [SerializeField] private Button  _backButton;

    private void Start()
    {
        var prog = PlayerProgressManager.Instance;
        if (prog == null) return;

        if (_musicSlider)
        {
            _musicSlider.value = prog.MusicVolume;
            _musicSlider.onValueChanged.AddListener(v => prog.SetMusicVolume(v));
        }
        if (_sfxSlider)
        {
            _sfxSlider.value = prog.SfxVolume;
            _sfxSlider.onValueChanged.AddListener(v => prog.SetSfxVolume(v));
        }
        if (_vibrationToggle)
        {
            _vibrationToggle.isOn = prog.VibrationEnabled;
            _vibrationToggle.onValueChanged.AddListener(v => prog.SetVibration(v));
        }

        _backButton?.onClick.AddListener(() =>
        {
            AudioManager.Instance?.PlayButtonClick();
            LevelManager.Instance?.LoadMainMenu();
        });
    }
}
