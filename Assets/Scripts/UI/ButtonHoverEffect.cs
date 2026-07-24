using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Adds a subtle scale-up hover effect to UI buttons.
/// Also plays click feedback (scale-down then spring back).
/// Attach to any Button GameObject.
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonHoverEffect : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float _hoverScale   = 1.08f;
    [SerializeField] private float _pressedScale = 0.93f;
    [SerializeField] private float _animSpeed    = 12f;

    private Vector3 _targetScale = Vector3.one;
    private Coroutine _routine;

    // ──────────────────────────────────────────────
    //  Pointer events
    // ──────────────────────────────────────────────
    public void OnPointerEnter(PointerEventData _) => AnimateTo(_hoverScale);
    public void OnPointerExit(PointerEventData _)  => AnimateTo(1f);
    public void OnPointerDown(PointerEventData _)  => AnimateTo(_pressedScale);
    public void OnPointerUp(PointerEventData _)    => AnimateTo(_hoverScale);

    // ──────────────────────────────────────────────
    //  Animation
    // ──────────────────────────────────────────────
    private void AnimateTo(float scale)
    {
        _targetScale = Vector3.one * scale;
        if (_routine != null) StopCoroutine(_routine);
        _routine = StartCoroutine(ScaleTo(_targetScale));
    }

    private IEnumerator ScaleTo(Vector3 target)
    {
        while (Vector3.Distance(transform.localScale, target) > 0.001f)
        {
            transform.localScale = Vector3.Lerp(
                transform.localScale, target, Time.unscaledDeltaTime * _animSpeed);
            yield return null;
        }
        transform.localScale = target;
    }
}
