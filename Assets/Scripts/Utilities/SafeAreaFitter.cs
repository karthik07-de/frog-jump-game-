using UnityEngine;

/// <summary>
/// Applies device safe-area insets to a RectTransform so UI doesn't
/// overlap notches or home indicators on modern phones.
/// Attach to the root Canvas RectTransform.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitter : MonoBehaviour
{
    private RectTransform _rect;
    private Rect          _appliedArea;

    private void Awake() => _rect = GetComponent<RectTransform>();

    private void Start()  => Apply();

    private void Apply()
    {
        Rect area = Screen.safeArea;
        if (area == _appliedArea) return;
        _appliedArea = area;

        Vector2 anchorMin = area.position;
        Vector2 anchorMax = area.position + area.size;

        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;

        _rect.anchorMin = anchorMin;
        _rect.anchorMax = anchorMax;
    }
}
