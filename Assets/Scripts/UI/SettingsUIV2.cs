using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Phase 3 Settings UI — replaces SettingsUI.cs with:
/// • Music / SFX sliders
/// • Vibration toggle
/// • Graphics quality selector (Low / Medium / High)
/// • Language selector (stub)
/// • Privacy Policy / Restore Purchases buttons
/// • Cloud Save toggle
/// • Delete Save Data (with confirmation)
/// • Glassmorphism panel design (driven by material/shader in Inspector)
/// </summary>
public class SettingsUIV2 : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Panel")]
    [SerializeField] private CanvasGroup        _rootGroup;
    [SerializeField] private Button             _closeButton;

    [Header("Audio")]
    [SerializeField] private Slider             _musicSlider;
    [SerializeField] private Slider             _sfxSlider;
    [SerializeField] private TextMeshProUGUI    _musicValueText;
    [SerializeField] private TextMeshProUGUI    _sfxValueText;

    [Header("Gameplay")]
    [SerializeField] private Toggle             _vibrationToggle;

    [Header("Graphics")]
    [SerializeField] private Button[]           _qualityButtons;    // Low / Med / High
    [SerializeField] private Image[]            _qualityBorders;
    [SerializeField] private Color              _qualityActiveColor  = Color.yellow;
    [SerializeField] private Color              _qualityInactiveColor = Color.gray;

    [Header("Language")]
    [SerializeField] private Button             _langPrevButton;
    [SerializeField] private Button             _langNextButton;
    [SerializeField] private TextMeshProUGUI    _langText;
    private static readonly string[] LANGUAGES = { "English", "Spanish", "French", "German",
                                                     "Portuguese", "Japanese", "Korean", "Chinese" };

    [Header("Footer")]
    [SerializeField] private Button             _privacyButton;
    [SerializeField] private Button             _restoreButton;
    [SerializeField] private Button             _deleteSaveButton;

    [Header("Delete Confirmation")]
    [SerializeField] private GameObject         _deleteConfirmPanel;
    [SerializeField] private Button             _confirmDeleteButton;
    [SerializeField] private Button             _cancelDeleteButton;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private int _langIndex = 0;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        _closeButton?.onClick.AddListener(Hide);
        _privacyButton?.onClick.AddListener(OnPrivacy);
        _restoreButton?.onClick.AddListener(OnRestore);
        _deleteSaveButton?.onClick.AddListener(() => _deleteConfirmPanel?.SetActive(true));
        _confirmDeleteButton?.onClick.AddListener(OnDeleteConfirmed);
        _cancelDeleteButton?.onClick.AddListener(() => _deleteConfirmPanel?.SetActive(false));
        _langPrevButton?.onClick.AddListener(() => ChangeLanguage(-1));
        _langNextButton?.onClick.AddListener(() => ChangeLanguage(1));

        for (int i = 0; i < _qualityButtons.Length; i++)
        {
            int idx = i;
            _qualityButtons[i]?.onClick.AddListener(() => SetQuality(idx));
        }

        if (_deleteConfirmPanel) _deleteConfirmPanel.SetActive(false);
        Hide(instant: true);
    }

    // ──────────────────────────────────────────────
    //  Show / Hide
    // ──────────────────────────────────────────────
    public void Show()
    {
        gameObject.SetActive(true);
        LoadSettings();
        StartCoroutine(FadeGroup(_rootGroup, 0f, 1f, 0.25f));
    }

    public void Hide(bool instant = false)
    {
        if (instant) { if (_rootGroup) _rootGroup.alpha = 0f; gameObject.SetActive(false); return; }
        StartCoroutine(FadeAndHide());
    }

    private void Hide() => Hide(false);
    private IEnumerator FadeAndHide()
    {
        yield return StartCoroutine(FadeGroup(_rootGroup, 1f, 0f, 0.2f));
        gameObject.SetActive(false);
    }

    // ──────────────────────────────────────────────
    //  Load from save
    // ──────────────────────────────────────────────
    private void LoadSettings()
    {
        var save = SaveManager.Instance?.Current;
        var prog = PlayerProgressManager.Instance;

        float music = save?.MusicVolume ?? prog?.MusicVolume ?? 0.7f;
        float sfx   = save?.SfxVolume   ?? prog?.SfxVolume   ?? 1f;
        bool  vib   = save?.VibrationOn ?? prog?.VibrationEnabled ?? true;
        int   qual  = save?.GraphicsQuality ?? 2;

        if (_musicSlider)
        {
            _musicSlider.value = music;
            _musicSlider.onValueChanged.RemoveAllListeners();
            _musicSlider.onValueChanged.AddListener(OnMusicChanged);
        }
        if (_sfxSlider)
        {
            _sfxSlider.value = sfx;
            _sfxSlider.onValueChanged.RemoveAllListeners();
            _sfxSlider.onValueChanged.AddListener(OnSfxChanged);
        }
        if (_vibrationToggle)
        {
            _vibrationToggle.isOn = vib;
            _vibrationToggle.onValueChanged.RemoveAllListeners();
            _vibrationToggle.onValueChanged.AddListener(OnVibrationChanged);
        }

        SetQuality(qual, save: false);
        UpdateMusicText(music);
        UpdateSfxText(sfx);

        // Language
        if (save != null)
        {
            _langIndex = System.Array.IndexOf(LANGUAGES, save.Language);
            if (_langIndex < 0) _langIndex = 0;
            UpdateLangText();
        }
    }

    // ──────────────────────────────────────────────
    //  Handlers
    // ──────────────────────────────────────────────
    private void OnMusicChanged(float v)
    {
        PlayerProgressManager.Instance?.SetMusicVolume(v);
        if (SaveManager.Instance?.Current != null) SaveManager.Instance.Current.MusicVolume = v;
        UpdateMusicText(v);
        SaveManager.Instance?.Save();
    }

    private void OnSfxChanged(float v)
    {
        PlayerProgressManager.Instance?.SetSfxVolume(v);
        if (SaveManager.Instance?.Current != null) SaveManager.Instance.Current.SfxVolume = v;
        UpdateSfxText(v);
        SaveManager.Instance?.Save();
    }

    private void OnVibrationChanged(bool on)
    {
        PlayerProgressManager.Instance?.SetVibration(on);
        if (SaveManager.Instance?.Current != null) SaveManager.Instance.Current.VibrationOn = on;
        SaveManager.Instance?.Save();
    }

    private void SetQuality(int level, bool save = true)
    {
        for (int i = 0; i < _qualityButtons.Length; i++)
        {
            if (_qualityBorders.Length > i && _qualityBorders[i])
                _qualityBorders[i].color = i == level ? _qualityActiveColor : _qualityInactiveColor;
        }

        MobilePerformanceManager.Instance?.SetQualityOverride(level);

        if (save && SaveManager.Instance?.Current != null)
        {
            SaveManager.Instance.Current.GraphicsQuality = level;
            SaveManager.Instance.Save();
        }

        AudioManager.Instance?.PlayButtonClick();
    }

    private void ChangeLanguage(int dir)
    {
        _langIndex = (_langIndex + dir + LANGUAGES.Length) % LANGUAGES.Length;
        UpdateLangText();
        if (SaveManager.Instance?.Current != null)
        {
            SaveManager.Instance.Current.Language = LANGUAGES[_langIndex];
            SaveManager.Instance.Save();
        }
        AudioManager.Instance?.PlayButtonClick();
    }

    private void OnPrivacy()
    {
        Application.OpenURL("https://yourcompany.com/privacy");
        AudioManager.Instance?.PlayButtonClick();
    }

    private void OnRestore()
    {
        // IAP restore placeholder
        Debug.Log("[Settings] Restore Purchases requested");
        AudioManager.Instance?.PlayButtonClick();
    }

    private void OnDeleteConfirmed()
    {
        SaveManager.Instance?.DeleteSave();
        _deleteConfirmPanel?.SetActive(false);
        LevelManager.Instance?.LoadMainMenu();
    }

    // ──────────────────────────────────────────────
    //  UI refresh helpers
    // ──────────────────────────────────────────────
    private void UpdateMusicText(float v)
    {
        if (_musicValueText) _musicValueText.text = $"{Mathf.RoundToInt(v * 100)}%";
    }

    private void UpdateSfxText(float v)
    {
        if (_sfxValueText) _sfxValueText.text = $"{Mathf.RoundToInt(v * 100)}%";
    }

    private void UpdateLangText()
    {
        if (_langText) _langText.text = LANGUAGES[_langIndex];
    }

    private IEnumerator FadeGroup(CanvasGroup cg, float from, float to, float dur)
    {
        if (cg == null) yield break;
        float t = 0f;
        cg.blocksRaycasts = to > 0.5f;
        while (t < dur) { cg.alpha = Mathf.Lerp(from, to, t / dur); t += Time.unscaledDeltaTime; yield return null; }
        cg.alpha = to;
        cg.blocksRaycasts = to > 0.5f;
    }
}
