using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays the gem count in the gameplay HUD and main menu.
/// Mirrors the CoinDisplayAnimator pattern with count-up + pop animation,
/// but uses a blue gem icon and the GemManager event.
/// </summary>
public class GemCounterUI : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("References")]
    [SerializeField] private TextMeshProUGUI _gemText;
    [SerializeField] private Image           _gemIcon;

    [Header("Animation")]
    [SerializeField] private float _countSpeed  = 10f;
    [SerializeField] private float _popScale    = 1.30f;
    [SerializeField] private float _popDuration = 0.18f;
    [SerializeField] private bool  _showSession = true;   // false = show total gem wallet

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private int       _displayedValue = 0;
    private int       _targetValue    = 0;
    private Coroutine _countRoutine;
    private Coroutine _popRoutine;
    private RectTransform _rect;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        _rect = GetComponent<RectTransform>();
    }

    private void Start()
    {
        // Sync with current value immediately (no animation on first frame)
        int initial = _showSession
            ? (GemManager.Instance?.SessionGems  ?? 0)
            : (GemManager.Instance?.TotalGems    ?? 0);
        _displayedValue = initial;
        _targetValue    = initial;
        if (_gemText) _gemText.text = initial.ToString();
    }

    private void OnEnable()
    {
        if (_showSession)
            GemManager.OnSessionGemsChanged.AddListener(OnGemsChanged);
        else
            GemManager.OnGemsChanged.AddListener(OnGemsChanged);
    }

    private void OnDisable()
    {
        GemManager.OnSessionGemsChanged.RemoveListener(OnGemsChanged);
        GemManager.OnGemsChanged.RemoveListener(OnGemsChanged);
    }

    // ──────────────────────────────────────────────
    //  Event handler
    // ──────────────────────────────────────────────
    private void OnGemsChanged(int newValue)
    {
        _targetValue = newValue;

        if (_countRoutine != null) StopCoroutine(_countRoutine);
        _countRoutine = StartCoroutine(CountUp());

        if (_popRoutine != null) StopCoroutine(_popRoutine);
        _popRoutine = StartCoroutine(Pop());
    }

    // ──────────────────────────────────────────────
    //  Coroutines
    // ──────────────────────────────────────────────
    private IEnumerator CountUp()
    {
        while (_displayedValue != _targetValue)
        {
            int step = Mathf.Max(1,
                Mathf.CeilToInt(Mathf.Abs(_targetValue - _displayedValue)
                                * Time.deltaTime * _countSpeed));

            _displayedValue += _displayedValue < _targetValue ? step : -step;
            _displayedValue  = _targetValue > _displayedValue
                                ? Mathf.Min(_displayedValue, _targetValue)
                                : Mathf.Max(_displayedValue, _targetValue);

            if (_gemText) _gemText.text = _displayedValue.ToString();
            yield return null;
        }
        if (_gemText) _gemText.text = _targetValue.ToString();
    }

    private IEnumerator Pop()
    {
        if (_rect == null) yield break;
        float elapsed = 0f;
        while (elapsed < _popDuration)
        {
            float s = Mathf.Lerp(1f, _popScale,
                Mathf.Sin(elapsed / _popDuration * Mathf.PI));
            _rect.localScale = Vector3.one * s;
            elapsed += Time.deltaTime;
            yield return null;
        }
        _rect.localScale = Vector3.one;
    }
}
