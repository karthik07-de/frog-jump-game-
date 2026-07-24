using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Standalone animated progress bar widget.
/// • Smooth fill animation with configurable easing
/// • Color gradient across the fill (green → yellow → red or custom)
/// • Milestone pulse — bar flashes and scales briefly at 25/50/75/100%
/// • Optional percentage text label
/// </summary>
[RequireComponent(typeof(Slider))]
public class AnimatedProgressBar : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Fill")]
    [SerializeField] private Image            _fillImage;
    [SerializeField] private Gradient         _fillGradient;
    [SerializeField] private float            _smoothSpeed   = 6f;
    [SerializeField] private bool             _useEasing     = true;

    [Header("Label")]
    [SerializeField] private TextMeshProUGUI  _percentLabel;
    [SerializeField] private bool             _showPercent   = false;

    [Header("Milestone Pulse")]
    [SerializeField] private float[]          _milestones    = { 0.25f, 0.5f, 0.75f, 1f };
    [SerializeField] private float            _pulseScale    = 1.08f;
    [SerializeField] private float            _pulseDuration = 0.2f;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private Slider    _slider;
    private float     _displayValue   = 0f;
    private float     _targetValue    = 0f;
    private bool[]    _milestoneFired;
    private Coroutine _pulseRoutine;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        _slider          = GetComponent<Slider>();
        _milestoneFired  = new bool[_milestones?.Length ?? 0];
    }

    private void OnEnable()  => GameManager.OnProgressChanged.AddListener(SetTarget);
    private void OnDisable() => GameManager.OnProgressChanged.RemoveListener(SetTarget);

    // ──────────────────────────────────────────────
    //  Update
    // ──────────────────────────────────────────────
    private void Update()
    {
        if (Mathf.Approximately(_displayValue, _targetValue)) return;

        float prev      = _displayValue;
        float delta     = (_targetValue - _displayValue) * Time.deltaTime * _smoothSpeed;
        _displayValue   = Mathf.MoveTowards(_displayValue, _targetValue, Mathf.Abs(delta) + 0.001f);

        _slider.value   = _displayValue;

        // Color gradient
        if (_fillImage != null && _fillGradient != null)
            _fillImage.color = _fillGradient.Evaluate(_displayValue);

        // Percent label
        if (_showPercent && _percentLabel != null)
            _percentLabel.text = $"{Mathf.RoundToInt(_displayValue * 100f)}%";

        // Milestone checks
        CheckMilestones(_displayValue);
    }

    // ──────────────────────────────────────────────
    //  API
    // ──────────────────────────────────────────────
    public void SetTarget(float value)
    {
        _targetValue = Mathf.Clamp01(value);
    }

    public void ResetBar()
    {
        _displayValue = 0f;
        _targetValue  = 0f;
        _slider.value = 0f;
        for (int i = 0; i < _milestoneFired.Length; i++)
            _milestoneFired[i] = false;
    }

    // ──────────────────────────────────────────────
    //  Milestones
    // ──────────────────────────────────────────────
    private void CheckMilestones(float v)
    {
        if (_milestones == null) return;
        for (int i = 0; i < _milestones.Length; i++)
        {
            if (!_milestoneFired[i] && v >= _milestones[i])
            {
                _milestoneFired[i] = true;
                if (_pulseRoutine != null) StopCoroutine(_pulseRoutine);
                _pulseRoutine = StartCoroutine(Pulse());
            }
        }
    }

    private IEnumerator Pulse()
    {
        float elapsed = 0f;
        while (elapsed < _pulseDuration)
        {
            float t = elapsed / _pulseDuration;
            float s = Mathf.Lerp(1f, _pulseScale,
                Mathf.Sin(t * Mathf.PI));
            transform.localScale = Vector3.one * s;
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localScale = Vector3.one;
    }
}
