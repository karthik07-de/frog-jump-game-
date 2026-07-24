using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Lucky Spin Wheel UI.
/// • Smooth deceleration spin animation using AnimationCurve
/// • Segments built procedurally from LuckySpinManager.AllRewards
/// • Result panel with reward animation
/// • Countdown timer to next free spin
/// </summary>
public class LuckySpinUI : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Panel")]
    [SerializeField] private CanvasGroup        _rootGroup;
    [SerializeField] private Button             _closeButton;

    [Header("Wheel")]
    [SerializeField] private RectTransform      _wheelTransform;    // the spinning image
    [SerializeField] private Image              _wheelImage;        // filled by segments
    [SerializeField] private SpinSegmentCell[]  _segmentCells;      // UI cells around wheel

    [Header("Spin Mechanics")]
    [SerializeField] private Button             _spinButton;
    [SerializeField] private TextMeshProUGUI    _spinButtonText;
    [SerializeField] private float              _minSpinDuration   = 3f;
    [SerializeField] private float              _maxSpinDuration   = 5f;
    [SerializeField] private float              _extraRotations    = 5f;   // full extra loops
    [SerializeField] private AnimationCurve     _spinCurve;

    [Header("Timer")]
    [SerializeField] private TextMeshProUGUI    _timerText;
    [SerializeField] private TextMeshProUGUI    _bonusSpinsText;

    [Header("Result")]
    [SerializeField] private GameObject         _resultPanel;
    [SerializeField] private TextMeshProUGUI    _resultLabel;
    [SerializeField] private Image              _resultIcon;
    [SerializeField] private Button             _resultCloseButton;
    [SerializeField] private ParticleSystem     _resultBurstPS;
    [SerializeField] private Animator           _resultAnimator;

    [Header("Audio")]
    [SerializeField] private AudioClip          _spinTickSfx;
    [SerializeField] private AudioClip          _spinResultSfx;
    [SerializeField] private AudioClip          _legendaryResultSfx;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private bool      _spinning         = false;
    private float     _currentAngle     = 0f;
    private static readonly int ANIM_SHOW = Animator.StringToHash("Show");

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        _closeButton?.onClick.AddListener(Hide);
        _spinButton?.onClick.AddListener(OnSpinPressed);
        _resultCloseButton?.onClick.AddListener(() => _resultPanel?.SetActive(false));

        if (_spinCurve.length == 0)
            _spinCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        if (_resultPanel) _resultPanel.SetActive(false);
        Hide(instant: true);
    }

    private void Update()
    {
        if (gameObject.activeInHierarchy)
        {
            RefreshSpinButton();
            UpdateTimer();
        }
    }

    // ──────────────────────────────────────────────
    //  Show / Hide
    // ──────────────────────────────────────────────
    public void Show()
    {
        gameObject.SetActive(true);
        PopulateSegments();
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
    //  Segments
    // ──────────────────────────────────────────────
    private void PopulateSegments()
    {
        var rewards = LuckySpinManager.Instance?.AllRewards;
        if (rewards == null || _segmentCells == null) return;

        int count = Mathf.Min(rewards.Length, _segmentCells.Length);
        float anglePerSegment = 360f / count;

        for (int i = 0; i < count; i++)
        {
            _segmentCells[i]?.Setup(rewards[i], i * anglePerSegment, anglePerSegment);
        }
    }

    // ──────────────────────────────────────────────
    //  Spin
    // ──────────────────────────────────────────────
    private void OnSpinPressed()
    {
        if (_spinning) return;

        int segmentIndex = LuckySpinManager.Instance?.BeginSpin() ?? -1;
        if (segmentIndex < 0)
        {
            AudioManager.Instance?.PlayButtonClick();
            return;
        }

        StartCoroutine(SpinRoutine(segmentIndex));
    }

    private IEnumerator SpinRoutine(int targetSegment)
    {
        _spinning = true;
        if (_spinButton) _spinButton.interactable = false;

        var rewards = LuckySpinManager.Instance?.AllRewards;
        if (rewards == null || rewards.Length == 0) { _spinning = false; yield break; }

        // Calculate target angle
        float segAngle = 360f / rewards.Length;
        float targetAngle = 360f - (targetSegment * segAngle + segAngle * 0.5f); // point to top
        float totalRotation = (_extraRotations * 360f) + targetAngle + (360f - _currentAngle % 360f);
        float duration = UnityEngine.Random.Range(_minSpinDuration, _maxSpinDuration);

        float elapsed     = 0f;
        float startAngle  = _currentAngle;

        // Tick sound coroutine
        StartCoroutine(SpinTickSounds(duration));

        while (elapsed < duration)
        {
            float t     = elapsed / duration;
            float curve = _spinCurve.Evaluate(t);
            _currentAngle = startAngle + totalRotation * curve;

            if (_wheelTransform)
                _wheelTransform.localRotation = Quaternion.Euler(0f, 0f, -_currentAngle);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Snap to exact target
        _currentAngle = startAngle + totalRotation;
        if (_wheelTransform)
            _wheelTransform.localRotation = Quaternion.Euler(0f, 0f, -_currentAngle);

        // Grant reward
        LuckySpinManager.Instance?.GrantReward(targetSegment);
        ShowResult(rewards[targetSegment]);

        _spinning = false;
        if (_spinButton) _spinButton.interactable = true;
    }

    private IEnumerator SpinTickSounds(float duration)
    {
        float elapsed = 0f;
        float baseInterval = 0.15f;
        while (elapsed < duration)
        {
            float progress = elapsed / duration;
            float interval = Mathf.Lerp(baseInterval, 0.05f, Mathf.Clamp01(progress * 3f));
            interval = Mathf.Lerp(interval, 0.4f, Mathf.Clamp01((progress - 0.7f) / 0.3f));
            AudioManager.Instance?.PlaySfx(_spinTickSfx, 0.5f);
            yield return new WaitForSeconds(interval);
            elapsed += interval;
        }
    }

    // ──────────────────────────────────────────────
    //  Result
    // ──────────────────────────────────────────────
    private void ShowResult(SpinReward reward)
    {
        if (_resultPanel)  _resultPanel.SetActive(true);
        if (_resultLabel)  _resultLabel.text = reward.Label;
        if (_resultIcon && reward.Icon) _resultIcon.sprite = reward.Icon;

        _resultBurstPS?.Play();
        _resultAnimator?.SetTrigger(ANIM_SHOW);

        AudioClip clip = reward.IsLegendary ? _legendaryResultSfx : _spinResultSfx;
        AudioManager.Instance?.PlaySfx(clip);
    }

    // ──────────────────────────────────────────────
    //  UI refresh
    // ──────────────────────────────────────────────
    private void RefreshSpinButton()
    {
        if (_spinButton == null || _spinning) return;
        var mgr = LuckySpinManager.Instance;
        if (mgr == null) return;

        bool can = mgr.CanSpin();
        _spinButton.interactable = can;
        if (_spinButtonText)
            _spinButtonText.text = can
                ? (mgr.CanSpinFree() ? "FREE SPIN!" : $"SPIN ({mgr.BonusSpins} left)")
                : "Come back later";

        if (_bonusSpinsText)
            _bonusSpinsText.text = $"Extra spins: {mgr.BonusSpins}";
    }

    private void UpdateTimer()
    {
        if (_timerText == null) return;
        var mgr = LuckySpinManager.Instance;
        if (mgr == null) return;

        if (mgr.CanSpinFree()) { _timerText.text = ""; return; }

        var ts = mgr.TimeUntilFreeSpin();
        _timerText.text = $"Free spin in: {ts.Hours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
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
//  Spin Segment Cell
// ──────────────────────────────────────────────────────────────
public class SpinSegmentCell : MonoBehaviour
{
    [SerializeField] private Image           _bg;
    [SerializeField] private Image           _icon;
    [SerializeField] private TextMeshProUGUI _label;

    public void Setup(SpinReward reward, float startAngle, float sweepAngle)
    {
        if (reward == null) return;
        if (_bg)    _bg.color    = reward.Color;
        if (_icon && reward.Icon) _icon.sprite = reward.Icon;
        if (_label) _label.text  = reward.Label;

        // Position around wheel via rotation
        transform.localRotation = Quaternion.Euler(0f, 0f, -(startAngle + sweepAngle * 0.5f));
    }
}
