using UnityEngine;

/// <summary>
/// Water-gap obstacle. Has a death zone trigger below the gap surface.
/// The player must jump over it. 
/// Tag the death-zone child collider as "Obstacle".
/// </summary>
public class WaterGap : MonoBehaviour
{
    [Header("Water Visual")]
    [SerializeField] private Transform _waterSurface;
    [SerializeField] private float     _waveAmplitude = 0.05f;
    [SerializeField] private float     _waveFrequency = 2f;

    private float _baseY;

    private void Start()
    {
        if (_waterSurface) _baseY = _waterSurface.localPosition.y;
    }

    private void Update()
    {
        if (_waterSurface == null) return;
        float y = _baseY + Mathf.Sin(Time.time * _waveFrequency * Mathf.PI * 2f)
                           * _waveAmplitude;
        var pos = _waterSurface.localPosition;
        pos.y = y;
        _waterSurface.localPosition = pos;
    }
}
