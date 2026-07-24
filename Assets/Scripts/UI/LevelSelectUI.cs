using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Level selection grid. Spawns a LevelButton for each level.
/// Locked levels show a padlock; unlocked show the level number and star rating.
/// </summary>
public class LevelSelectUI : MonoBehaviour
{
    [Header("Grid")]
    [SerializeField] private Transform       _gridContainer;
    [SerializeField] private LevelButtonItem _levelButtonPrefab;

    [Header("Navigation")]
    [SerializeField] private Button          _backButton;

    private void Start()
    {
        _backButton?.onClick.AddListener(() =>
        {
            AudioManager.Instance?.PlayButtonClick();
            LevelManager.Instance?.LoadMainMenu();
        });

        PopulateGrid();
    }

    private void PopulateGrid()
    {
        if (_gridContainer == null || _levelButtonPrefab == null) return;

        int total = LevelManager.Instance?.TotalLevels ?? 0;

        for (int i = 0; i < total; i++)
        {
            var data      = LevelManager.Instance?.GetLevel(i);
            bool unlocked = PlayerProgressManager.Instance?.IsLevelUnlocked(i + 1) ?? false;

            var item = Instantiate(_levelButtonPrefab, _gridContainer);
            int capturedIndex = i;
            item.Setup(
                data?.LevelNumber ?? i + 1,
                data?.LevelName   ?? $"Level {i + 1}",
                unlocked,
                () =>
                {
                    AudioManager.Instance?.PlayButtonClick();
                    LevelManager.Instance?.LoadLevel(capturedIndex);
                }
            );
        }
    }
}

// ──────────────────────────────────────────────────────────────
//  Level Button Item component (one per cell)
// ──────────────────────────────────────────────────────────────
public class LevelButtonItem : MonoBehaviour
{
    [SerializeField] private Button              _button;
    [SerializeField] private TextMeshProUGUI     _numberText;
    [SerializeField] private TextMeshProUGUI     _nameText;
    [SerializeField] private GameObject          _lockIcon;
    [SerializeField] private GameObject          _starsContainer;
    [SerializeField] private Image[]             _starImages;
    [SerializeField] private Sprite              _starFilled;
    [SerializeField] private Sprite              _starEmpty;

    public void Setup(int number, string levelName, bool unlocked,
                      System.Action onClickCallback)
    {
        if (_numberText) _numberText.text = number.ToString();
        if (_nameText)   _nameText.text   = levelName;
        if (_lockIcon)   _lockIcon.SetActive(!unlocked);
        if (_starsContainer) _starsContainer.SetActive(unlocked);

        _button.interactable = unlocked;
        if (unlocked) _button.onClick.AddListener(() => onClickCallback?.Invoke());
    }
}
