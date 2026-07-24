using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Achievement panel UI.
/// • Scrollable list of achievement cells
/// • Animated unlock toast notification (shown in-game)
/// • Claim button rewards with coin/gem burst
/// </summary>
public class AchievementUI : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Panel")]
    [SerializeField] private CanvasGroup       _rootGroup;
    [SerializeField] private Button            _closeButton;

    [Header("List")]
    [SerializeField] private Transform         _listRoot;
    [SerializeField] private AchievementCell   _cellPrefab;

    [Header("Toast")]
    [SerializeField] private GameObject        _toastPanel;
    [SerializeField] private TextMeshProUGUI   _toastTitle;
    [SerializeField] private Image             _toastIcon;
    [SerializeField] private float             _toastDuration = 3f;
    [SerializeField] private Animator          _toastAnimator;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private readonly List<AchievementCell>  _cells = new List<AchievementCell>();
    private Coroutine _toastRoutine;
    private static readonly int ANIM_SHOW = Animator.StringToHash("Show");

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        _closeButton?.onClick.AddListener(Hide);
        AchievementManager.OnAchievementUnlocked.AddListener(OnUnlocked);
        AchievementManager.OnAchievementClaimed.AddListener(_ => RefreshAll());

        if (_toastPanel) _toastPanel.SetActive(false);
        Hide(instant: true);
    }

    private void OnDestroy()
    {
        AchievementManager.OnAchievementUnlocked.RemoveListener(OnUnlocked);
    }

    // ──────────────────────────────────────────────
    //  Show / Hide
    // ──────────────────────────────────────────────
    public void Show()
    {
        gameObject.SetActive(true);
        PopulateList();
        StartCoroutine(FadeGroup(_rootGroup, 0f, 1f, 0.25f));
        AudioManager.Instance?.PlayButtonClick();
    }

    public void Hide(bool instant = false)
    {
        if (instant) { _rootGroup.alpha = 0f; gameObject.SetActive(false); return; }
        StartCoroutine(FadeAndHide());
    }

    private void Hide() => Hide(false);

    private IEnumerator FadeAndHide()
    {
        yield return StartCoroutine(FadeGroup(_rootGroup, 1f, 0f, 0.2f));
        gameObject.SetActive(false);
    }

    // ──────────────────────────────────────────────
    //  List
    // ──────────────────────────────────────────────
    private void PopulateList()
    {
        foreach (var c in _cells) if (c) Destroy(c.gameObject);
        _cells.Clear();

        var mgr = AchievementManager.Instance;
        if (mgr == null || _cellPrefab == null || _listRoot == null) return;

        foreach (var ach in mgr.AllAchievements)
        {
            if (ach == null) continue;
            var cell = Instantiate(_cellPrefab, _listRoot);
            cell.Setup(ach,
                mgr.GetProgress(ach.AchievementId),
                mgr.IsComplete(ach.AchievementId),
                mgr.IsClaimed(ach.AchievementId),
                () => { mgr.TryClaim(ach.AchievementId); });
            _cells.Add(cell);
        }
    }

    private void RefreshAll()
    {
        var mgr = AchievementManager.Instance;
        if (mgr == null) return;
        for (int i = 0; i < _cells.Count; i++)
        {
            var ach = mgr.AllAchievements[i];
            if (ach == null) continue;
            _cells[i]?.Refresh(
                mgr.GetProgress(ach.AchievementId),
                mgr.IsComplete(ach.AchievementId),
                mgr.IsClaimed(ach.AchievementId));
        }
    }

    // ──────────────────────────────────────────────
    //  Toast notification (shown in-game on unlock)
    // ──────────────────────────────────────────────
    private void OnUnlocked(AchievementData ach)
    {
        if (_toastRoutine != null) StopCoroutine(_toastRoutine);
        _toastRoutine = StartCoroutine(ShowToast(ach));
    }

    private IEnumerator ShowToast(AchievementData ach)
    {
        if (_toastPanel == null) yield break;
        if (_toastTitle) _toastTitle.text = $"🏆 {ach.DisplayName}";
        if (_toastIcon && ach.Icon) _toastIcon.sprite = ach.Icon;

        _toastPanel.SetActive(true);
        _toastAnimator?.SetTrigger(ANIM_SHOW);

        yield return new WaitForSecondsRealtime(_toastDuration);

        _toastPanel.SetActive(false);
    }

    // ──────────────────────────────────────────────
    //  Helper
    // ──────────────────────────────────────────────
    private IEnumerator FadeGroup(CanvasGroup cg, float from, float to, float dur)
    {
        if (cg == null) yield break;
        float t = 0f;
        cg.blocksRaycasts = true;
        while (t < dur)
        {
            cg.alpha = Mathf.Lerp(from, to, t / dur);
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        cg.alpha = to;
        if (Mathf.Approximately(to, 0f)) cg.blocksRaycasts = false;
    }
}

// ──────────────────────────────────────────────────────────────
//  Achievement Cell
// ──────────────────────────────────────────────────────────────
public class AchievementCell : MonoBehaviour
{
    [SerializeField] private Image           _icon;
    [SerializeField] private TextMeshProUGUI _title;
    [SerializeField] private TextMeshProUGUI _desc;
    [SerializeField] private TextMeshProUGUI _rewardText;
    [SerializeField] private Slider          _progressBar;
    [SerializeField] private TextMeshProUGUI _progressText;
    [SerializeField] private Button          _claimButton;
    [SerializeField] private GameObject      _claimedBadge;
    [SerializeField] private Image           _lockedOverlay;
    [SerializeField] private Animator        _claimAnimator;

    private AchievementData _data;
    private static readonly int ANIM_CLAIM = Animator.StringToHash("Claim");

    public void Setup(AchievementData data, int progress, bool complete, bool claimed,
                      System.Action onClaim)
    {
        _data = data;
        if (_icon && data.Icon) _icon.sprite = data.Icon;
        if (_title) _title.text = data.IsHidden && !complete ? "???" : data.DisplayName;
        if (_desc)  _desc.text  = data.IsHidden && !complete ? "Keep playing to discover" : data.Description;

        string reward = data.RewardCurrency == CurrencyType.Gems
            ? $"+{data.RewardAmount} 💎" : $"+{data.RewardAmount} 🪙";
        if (_rewardText) _rewardText.text = reward;

        Refresh(progress, complete, claimed);

        _claimButton?.onClick.RemoveAllListeners();
        _claimButton?.onClick.AddListener(() =>
        {
            onClaim?.Invoke();
            _claimAnimator?.SetTrigger(ANIM_CLAIM);
            AudioManager.Instance?.PlayButtonClick();
        });
    }

    public void Refresh(int progress, bool complete, bool claimed)
    {
        if (_progressBar)
        {
            _progressBar.maxValue = _data?.TargetValue ?? 1;
            _progressBar.value    = progress;
        }
        if (_progressText)
            _progressText.text = $"{progress} / {_data?.TargetValue}";

        if (_claimButton)   _claimButton.gameObject.SetActive(complete && !claimed);
        if (_claimedBadge)  _claimedBadge.SetActive(claimed);
        if (_lockedOverlay) _lockedOverlay.gameObject.SetActive(!complete);
    }
}
