using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Animates the coin counter with a smooth number-count-up effect
/// and a scale pop when coins are added.
/// </summary>
[RequireComponent(typeof(TextMeshProUGUI))]
public class CoinDisplayAnimator : MonoBehaviour
{
    [SerializeField] private float _countSpeed    = 8f;  // units per second
    [SerializeField] private float _popScale      = 1.25f;
    [SerializeField] private float _popDuration   = 0.15f;

    private TextMeshProUGUI _text;
    private int             _displayedValue  = 0;
    private int             _targetValue     = 0;
    private Coroutine       _countRoutine;
    private Coroutine       _popRoutine;

    private void Awake() => _text = GetComponent<TextMeshProUGUI>();

    private void OnEnable()  => GameManager.OnCoinsChanged.AddListener(SetTarget);
    private void OnDisable() => GameManager.OnCoinsChanged.RemoveListener(SetTarget);

    private void SetTarget(int value)
    {
        _targetValue = value;
        if (_countRoutine != null) StopCoroutine(_countRoutine);
        _countRoutine = StartCoroutine(CountUp());
        if (_popRoutine != null) StopCoroutine(_popRoutine);
        _popRoutine = StartCoroutine(Pop());
    }

    private IEnumerator CountUp()
    {
        while (_displayedValue != _targetValue)
        {
            int step = Mathf.CeilToInt(Mathf.Abs(_targetValue - _displayedValue)
                                       * Time.deltaTime * _countSpeed);
            step = Mathf.Max(1, step);

            _displayedValue += _displayedValue < _targetValue ? step : -step;
            _displayedValue  = Mathf.Clamp(_displayedValue,
                                Mathf.Min(_displayedValue, _targetValue),
                                Mathf.Max(_displayedValue, _targetValue));

            _text.text = _displayedValue.ToString();
            yield return null;
        }
        _text.text = _targetValue.ToString();
    }

    private IEnumerator Pop()
    {
        float t = 0f;
        while (t < _popDuration)
        {
            float s = Mathf.Lerp(1f, _popScale, Mathf.Sin(t / _popDuration * Mathf.PI));
            transform.localScale = Vector3.one * s;
            t += Time.deltaTime;
            yield return null;
        }
        transform.localScale = Vector3.one;
    }
}
