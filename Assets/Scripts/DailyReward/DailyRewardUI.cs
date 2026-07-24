using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 30-day reward calendar UI.
/// • Displays a 5×6 grid of day cells
/// • Highlights today's reward
/// • Shows countdown timer to next claim
/// • Plays claim animation (coin/gem burst + confetti)
/// </summary>
public class DailyRewardUI : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Panel")]
    [SerializeField] private CanvasGroup        _rootGroup;
    [SerializeField] private Button             _closeButton;

    [Header("Calendar Grid")]
    [SerializeField] private Transform          _gridRoot;
    [SerializeField] private DailyRewardCell    _cellPrefab;

    [Header("Today's Reward Spotlight")]
    [SerializeField] private Image              _todayIcon;
    [SerializeField] private TextMeshProUGUI    _todayLabel;
    [SerializeField] private Button             _claimButton;
    [SerializeField] private TextMeshProUGUI    _claimButtonText;

    [Header("Timer")]
    [SerializeField] private TextMeshProUGUI    _timerText;

    [Header("Streak")]
    [SerializeField] private TextMeshProUGUI    _streakText;

    [Header("Claim FX")]
    [SerializeField] private ParticleSystem     _claimBurstPS;
    [SerializeField] private Animator           _claimAnimator;
    [SerializeField] private AudioClip          _claimSfx;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private static readonly int ANIM_CLAIM = Animator.StringToHash("Claim");

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        _closeButton?.onClick.AddListener(Hide);
        _claimButton?.onClick.AddListener(OnClaim);
        DailyRewardManager.OnRewardClaimed.AddListener(OnRewardClaimed);
        Hide(instant: true);
    }

    private void OnDestroy()
    {
        DailyRewardManager.OnRewardClaimed.RemoveListener(OnRewardClaimed);
    }

    private void Update()
    {
        if (gameObject.activeInHierarchy)
            UpdateTimer();
    }

    // ──────────────────────────────────────────────
    //  Show / Hide
    // ──────────────────────────────────────────────
    public void Show()
    {
        gameObject.SetActive(true);
        BuildGrid();
        RefreshTodaySpotlight();
        StartCoroutine(FadeGroup(_rootGroup, 0f, 1f, 0.3f));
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
    //  Grid
    // ──────────────────────────────────────────────
    private void BuildGrid()
    {
        if (_gridRoot == null || _cellPrefab == null) return;

        // Clear existing
        foreach (Transform child in _gridRoot)
            Destroy(child.gameObject);

        var mgr = DailyRewardManager.Instance;
        if (mgr == null) return;

        int today = mgr.CurrentDay;

        for (int i = 0; i < 30; i++)
        {
            var entry  = mgr.GetRewardForDay(i);
            var cell   = Instantiate(_cellPrefab, _gridRoot);
            bool past  = i < today;
            bool isNow = i == today;
            cell.Setup(entry, i + 1, past, isNow);
        }
    }

    // ──────────────────────────────────────────────
    //  Today spotlight
    // ──────────────────────────────────────────────
    private void RefreshTodaySpotlight()
    {
        var mgr = DailyRewardManager.Instance;
        if (mgr == null) return;

        bool canClaim = mgr.CanClaimToday();
        var entry     = mgr.GetRewardForDay(mgr.CurrentDay);

        if (_todayIcon && entry?.Icon != null)  _todayIcon.sprite = entry.Icon;
        if (_todayLabel) _todayLabel.text = entry?.Label ?? $"Day {mgr.CurrentDay + 1}";
        if (_claimButton) _claimButton.interactable = canClaim;
        if (_claimButtonText) _claimButtonText.text = canClaim ? "Claim!" : "Claimed ✓";

        var save = SaveManager.Instance?.Current;
        if (_streakText && save != null)
            _streakText.text = $"🔥 Streak: {save.DailyRewardStreak} days";
    }

    private void UpdateTimer()
    {
        if (_timerText == null) return;
        var mgr = DailyRewardManager.Instance;
        if (mgr == null) return;

        if (mgr.CanClaimToday())
        {
            _timerText.text = "";
            return;
        }

        var ts = mgr.TimeUntilNextClaim();
        _timerText.text = $"Next reward: {ts.Hours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
    }

    // ──────────────────────────────────────────────
    //  Claim
    // ──────────────────────────────────────────────
    private void OnClaim()
    {
        if (DailyRewardManager.Instance?.TryClaim() == true)
        {
            _claimBurstPS?.Play();
            _claimAnimator?.SetTrigger(ANIM_CLAIM);
            AudioManager.Instance?.PlaySfx(_claimSfx);
        }
    }

    private void OnRewardClaimed(int day, DailyRewardEntry entry)
    {
        BuildGrid();
        RefreshTodaySpotlight();
    }

    // ──────────────────────────────────────────────
    //  Helpers
    // ──────────────────────────────────────────────
    private IEnumerator FadeGroup(CanvasGroup cg, float from, float to, float dur)
    {
        if (cg == null) yield break;
        float t = 0f;
        cg.blocksRaycasts = to > 0.5f;
        while (t < dur)
        {
            cg.alpha = Mathf.Lerp(from, to, t / dur);
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        cg.alpha = to;
        cg.blocksRaycasts = to > 0.5f;
    }
}

// ──────────────────────────────────────────────────────────────
//  Calendar cell
// ──────────────────────────────────────────────────────────────
public class DailyRewardCell : MonoBehaviour
{
    [SerializeField] private Image           _icon;
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private TextMeshProUGUI _rewardLabel;
    [SerializeField] private GameObject      _claimedOverlay;
    [SerializeField] private GameObject      _todayGlow;
    [SerializeField] private Image           _legendaryBorder;
    [SerializeField] private Color           _legendaryColor = new Color(1f, 0.8f, 0.1f);

    public void Setup(DailyRewardEntry entry, int dayNumber, bool claimed, bool isToday)
    {
        if (_dayText)    _dayText.text    = $"Day {dayNumber}";
        if (_icon && entry?.Icon != null) _icon.sprite = entry.Icon;
        if (_rewardLabel)
        {
            if (entry == null) { _rewardLabel.text = ""; }
            else if (!string.IsNullOrEmpty(entry.Label)) _rewardLabel.text = entry.Label;
            else if (entry.Gems  > 0)  _rewardLabel.text = $"{entry.Gems} 💎";
            else if (entry.Coins > 0)  _rewardLabel.text = $"{entry.Coins} 🪙";
        }

        if (_claimedOverlay) _claimedOverlay.SetActive(claimed);
        if (_todayGlow)      _todayGlow.SetActive(isToday);
        if (_legendaryBorder) _legendaryBorder.color = (entry?.IsLegendary == true) ? _legendaryColor : Color.clear;
    }
}
