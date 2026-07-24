using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Mission panel UI — shows Daily and Weekly tabs with progress bars and claim buttons.
/// </summary>
public class MissionUI : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Panel")]
    [SerializeField] private CanvasGroup     _rootGroup;
    [SerializeField] private Button          _closeButton;

    [Header("Tabs")]
    [SerializeField] private Button          _dailyTab;
    [SerializeField] private Button          _weeklyTab;
    [SerializeField] private Image           _dailyUnderline;
    [SerializeField] private Image           _weeklyUnderline;
    [SerializeField] private Color           _activeTabColor   = Color.yellow;
    [SerializeField] private Color           _inactiveTabColor = Color.gray;

    [Header("List")]
    [SerializeField] private Transform       _listRoot;
    [SerializeField] private MissionCell     _cellPrefab;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private bool _showingDaily = true;
    private readonly List<MissionCell> _cells = new List<MissionCell>();

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        _closeButton?.onClick.AddListener(Hide);
        _dailyTab?.onClick.AddListener(() => SwitchTab(true));
        _weeklyTab?.onClick.AddListener(() => SwitchTab(false));

        MissionManager.OnMissionComplete.AddListener(_ => RefreshList());
        MissionManager.OnMissionClaimed.AddListener(_ => RefreshList());

        Hide(instant: true);
    }

    private void OnDestroy()
    {
        MissionManager.OnMissionComplete.RemoveListener(_ => RefreshList());
        MissionManager.OnMissionClaimed.RemoveListener(_ => RefreshList());
    }

    // ──────────────────────────────────────────────
    //  Show / Hide
    // ──────────────────────────────────────────────
    public void Show()
    {
        gameObject.SetActive(true);
        SwitchTab(true);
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
    //  Tab
    // ──────────────────────────────────────────────
    private void SwitchTab(bool daily)
    {
        _showingDaily = daily;
        if (_dailyUnderline)  _dailyUnderline.color  = daily  ? _activeTabColor : _inactiveTabColor;
        if (_weeklyUnderline) _weeklyUnderline.color = !daily ? _activeTabColor : _inactiveTabColor;
        RefreshList();
        AudioManager.Instance?.PlayButtonClick();
    }

    // ──────────────────────────────────────────────
    //  List
    // ──────────────────────────────────────────────
    private void RefreshList()
    {
        foreach (var c in _cells) if (c) Destroy(c.gameObject);
        _cells.Clear();

        var mgr = MissionManager.Instance;
        if (mgr == null || _cellPrefab == null || _listRoot == null) return;

        var missions = _showingDaily ? mgr.DailyMissions : mgr.WeeklyMissions;
        foreach (var m in missions)
        {
            var cell = Instantiate(_cellPrefab, _listRoot);
            cell.Setup(m, mgr.GetProgress(m.MissionId), mgr.IsComplete(m.MissionId),
                       mgr.IsClaimed(m.MissionId), () => mgr.TryClaim(m.MissionId));
            _cells.Add(cell);
        }
    }

    // ──────────────────────────────────────────────
    //  Helpers
    // ──────────────────────────────────────────────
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

// ──────────────────────────────────────────────────────────────
//  Mission Cell
// ──────────────────────────────────────────────────────────────
public class MissionCell : MonoBehaviour
{
    [SerializeField] private Image           _icon;
    [SerializeField] private TextMeshProUGUI _title;
    [SerializeField] private TextMeshProUGUI _desc;
    [SerializeField] private Slider          _progressBar;
    [SerializeField] private TextMeshProUGUI _progressText;
    [SerializeField] private TextMeshProUGUI _rewardText;
    [SerializeField] private Button          _claimButton;
    [SerializeField] private GameObject      _claimedBadge;

    public void Setup(MissionData m, int progress, bool complete, bool claimed, System.Action onClaim)
    {
        if (_icon && m.Icon) _icon.sprite = m.Icon;
        if (_title) _title.text = m.DisplayName;
        if (_desc)  _desc.text  = m.Description;

        string reward = m.RewardCurrency == CurrencyType.Gems
            ? $"+{m.RewardAmount} 💎" : $"+{m.RewardAmount} 🪙";
        if (_rewardText) _rewardText.text = reward;

        if (_progressBar) { _progressBar.maxValue = m.TargetValue; _progressBar.value = progress; }
        if (_progressText) _progressText.text = $"{progress}/{m.TargetValue}";

        if (_claimButton)
        {
            _claimButton.gameObject.SetActive(complete && !claimed);
            _claimButton.onClick.RemoveAllListeners();
            _claimButton.onClick.AddListener(() =>
            {
                onClaim?.Invoke();
                AudioManager.Instance?.PlayButtonClick();
            });
        }
        if (_claimedBadge) _claimedBadge.SetActive(claimed);
    }
}
