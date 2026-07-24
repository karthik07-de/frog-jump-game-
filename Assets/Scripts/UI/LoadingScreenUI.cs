using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Animated loading screen with:
/// • Smooth animated progress bar
/// • Rotating loading tips
/// • Frog character animation
/// • Minimum display time to avoid flicker
/// • Fade in/out transitions
/// </summary>
public class LoadingScreenUI : MonoBehaviour
{
    public static LoadingScreenUI Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Progress")]
    [SerializeField] private Slider             _progressBar;
    [SerializeField] private TextMeshProUGUI    _progressText;
    [SerializeField] private Image              _progressFill;
    [SerializeField] private Gradient           _progressGradient;

    [Header("Tips")]
    [SerializeField] private TextMeshProUGUI    _tipText;
    [SerializeField] private float              _tipChangeDuration = 3f;
    [SerializeField] private string[]           _tips;

    [Header("Character")]
    [SerializeField] private Animator           _frogAnimator;
    [SerializeField] private float              _characterBounceSpeed = 1.5f;
    [SerializeField] private Transform          _characterTransform;

    [Header("Background")]
    [SerializeField] private Image              _bgImage;
    [SerializeField] private Sprite[]           _worldBgs;

    [Header("Timing")]
    [SerializeField] private float              _minDisplayTime = 1.2f;
    [SerializeField] private CanvasGroup        _rootGroup;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private float     _targetProgress   = 0f;
    private float     _displayedProgress = 0f;
    private float     _tipTimer;
    private int       _tipIndex;
    private float     _startTime;
    private Coroutine _tipRoutine;

    private static readonly int ANIM_RUN = Animator.StringToHash("IsRunning");

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        gameObject.SetActive(false);

        if (_tips == null || _tips.Length == 0)
            GenerateDefaultTips();
    }

    // ──────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────
    public void Show(int worldIndex = 0)
    {
        gameObject.SetActive(true);
        _startTime         = Time.realtimeSinceStartup;
        _targetProgress    = 0f;
        _displayedProgress = 0f;

        // Set world background
        if (_bgImage && _worldBgs != null && worldIndex < _worldBgs.Length)
            _bgImage.sprite = _worldBgs[worldIndex];

        if (_rootGroup) _rootGroup.alpha = 1f;
        if (_frogAnimator) _frogAnimator.SetBool(ANIM_RUN, true);

        StartTips();
    }

    public void SetProgress(float value)
    {
        _targetProgress = Mathf.Clamp01(value);
    }

    public IEnumerator WaitAndHide()
    {
        // Ensure minimum display time
        float elapsed = Time.realtimeSinceStartup - _startTime;
        if (elapsed < _minDisplayTime)
            yield return new WaitForSecondsRealtime(_minDisplayTime - elapsed);

        // Animate to 100%
        _targetProgress = 1f;
        while (_displayedProgress < 0.99f)
            yield return null;

        // Fade out
        yield return StartCoroutine(FadeOut(0.4f));
        gameObject.SetActive(false);
        StopTips();
    }

    // ──────────────────────────────────────────────
    //  Update
    // ──────────────────────────────────────────────
    private void Update()
    {
        // Smooth progress
        _displayedProgress = Mathf.MoveTowards(_displayedProgress, _targetProgress,
            Time.unscaledDeltaTime * 0.8f);

        if (_progressBar)  _progressBar.value = _displayedProgress;
        if (_progressText) _progressText.text  = $"{Mathf.RoundToInt(_displayedProgress * 100f)}%";
        if (_progressFill && _progressGradient != null)
            _progressFill.color = _progressGradient.Evaluate(_displayedProgress);

        // Character bounce
        if (_characterTransform)
        {
            float bounce = Mathf.Sin(Time.unscaledTime * _characterBounceSpeed * Mathf.PI * 2f) * 5f;
            _characterTransform.localPosition = new Vector3(
                _characterTransform.localPosition.x,
                bounce,
                _characterTransform.localPosition.z);
        }
    }

    // ──────────────────────────────────────────────
    //  Tips rotation
    // ──────────────────────────────────────────────
    private void StartTips()
    {
        _tipIndex = 0;
        ShowTip(0);
        if (_tipRoutine != null) StopCoroutine(_tipRoutine);
        _tipRoutine = StartCoroutine(RotateTips());
    }

    private void StopTips()
    {
        if (_tipRoutine != null) StopCoroutine(_tipRoutine);
    }

    private void ShowTip(int index)
    {
        if (_tipText == null || _tips == null || _tips.Length == 0) return;
        _tipText.text = _tips[index % _tips.Length];
    }

    private IEnumerator RotateTips()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(_tipChangeDuration);
            _tipIndex = (_tipIndex + 1) % (_tips?.Length ?? 1);
            yield return StartCoroutine(FadeTip());
        }
    }

    private IEnumerator FadeTip()
    {
        if (_tipText == null) yield break;
        float t = 0f;
        while (t < 0.3f)
        {
            _tipText.alpha = 1f - t / 0.3f;
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        ShowTip(_tipIndex);
        t = 0f;
        while (t < 0.3f)
        {
            _tipText.alpha = t / 0.3f;
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        _tipText.alpha = 1f;
    }

    // ──────────────────────────────────────────────
    //  Fade
    // ──────────────────────────────────────────────
    private IEnumerator FadeOut(float dur)
    {
        if (_rootGroup == null) yield break;
        float t = 0f;
        while (t < dur)
        {
            _rootGroup.alpha = 1f - t / dur;
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        _rootGroup.alpha = 0f;
    }

    // ──────────────────────────────────────────────
    //  Default tips
    // ──────────────────────────────────────────────
    private void GenerateDefaultTips()
    {
        _tips = new string[]
        {
            "💡 Tap and hold to jump higher!",
            "💡 Swipe left/right to change lanes.",
            "💡 Collect gems for premium rewards.",
            "💡 Watch ads to double your coins!",
            "💡 Complete daily missions for extra gems.",
            "💡 Spin the lucky wheel every day!",
            "💡 Unlock new worlds for fresh challenges.",
            "💡 Check the shop for exclusive frog skins.",
            "💡 Sign in to save your progress to the cloud.",
            "💡 3-star a level to earn bonus coins!",
            "💡 Double-jump with a second tap mid-air.",
            "💡 Achievements give permanent rewards.",
            "💡 Claim your daily reward every day for a streak bonus.",
        };
    }
}
