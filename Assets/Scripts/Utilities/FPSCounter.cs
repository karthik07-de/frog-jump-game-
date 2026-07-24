using UnityEngine;
using TMPro;

/// <summary>
/// Optional debug FPS overlay. Disable in production builds.
/// </summary>
public class FPSCounter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _label;
    [SerializeField] private float           _updateInterval = 0.5f;
    [SerializeField] private bool            _showInRelease  = false;

    private float _timer;
    private int   _frameCount;
    private float _fps;

    private void Start()
    {
#if !UNITY_EDITOR
        if (!_showInRelease) { gameObject.SetActive(false); return; }
#endif
        Application.targetFrameRate = 60;
    }

    private void Update()
    {
        _frameCount++;
        _timer += Time.unscaledDeltaTime;
        if (_timer >= _updateInterval)
        {
            _fps        = _frameCount / _timer;
            _timer      = 0f;
            _frameCount = 0;
            if (_label) _label.text = $"FPS: {_fps:0}";
        }
    }
}
