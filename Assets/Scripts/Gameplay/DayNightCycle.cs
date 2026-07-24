using UnityEngine;

/// <summary>
/// Soft day-lighting controller for World 1 (Forest).
/// Animates the directional light and ambient color slightly for a living atmosphere.
/// Not a full day-night cycle – just a warm gentle drift to add life.
/// </summary>
public class DayNightCycle : MonoBehaviour
{
    [Header("Directional Light")]
    [SerializeField] private Light _sun;
    [SerializeField] private float _swayDegrees   = 5f;
    [SerializeField] private float _swaySpeed     = 0.15f;

    [Header("Colors")]
    [SerializeField] private Color _colorA = new Color(1f,   0.95f, 0.8f);
    [SerializeField] private Color _colorB = new Color(0.95f,0.9f,  0.7f);
    [SerializeField] private float _colorLerpSpeed = 0.1f;

    private float _baseXAngle;

    private void Start()
    {
        if (_sun == null) _sun = FindObjectOfType<Light>();
        if (_sun != null) _baseXAngle = _sun.transform.eulerAngles.x;
    }

    private void Update()
    {
        if (_sun == null) return;

        // Gentle sway
        float angle = _baseXAngle + Mathf.Sin(Time.time * _swaySpeed) * _swayDegrees;
        var euler = _sun.transform.eulerAngles;
        euler.x = angle;
        _sun.transform.eulerAngles = euler;

        // Color drift
        float t = (Mathf.Sin(Time.time * _colorLerpSpeed) + 1f) * 0.5f;
        _sun.color = Color.Lerp(_colorA, _colorB, t);
    }
}
