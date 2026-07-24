using System;
using UnityEngine;

/// <summary>
/// Unified mobile input handler.
/// Detects tap, hold, swipe-left, and swipe-right from touch or mouse (editor).
/// </summary>
public class InputHandler : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Events
    // ──────────────────────────────────────────────
    public event Action OnTapBegan;
    public event Action OnTapEnded;
    public event Action OnSwipeLeft;
    public event Action OnSwipeRight;

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Swipe")]
    [SerializeField] private float _swipeThreshold = 50f;  // pixels
    [SerializeField] private float _swipeTimeLimit = 0.3f; // seconds

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private Vector2 _touchStart;
    private float   _touchStartTime;
    private bool    _touchActive;
    private bool    _swipeFired;

    // ──────────────────────────────────────────────
    //  Update – handles both touch and mouse input
    // ──────────────────────────────────────────────
    private void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

#if UNITY_EDITOR || UNITY_STANDALONE
        HandleMouseInput();
#else
        HandleTouchInput();
#endif
    }

    // ──────────────────────────────────────────────
    //  Touch
    // ──────────────────────────────────────────────
    private void HandleTouchInput()
    {
        if (Input.touchCount == 0) return;

        Touch touch = Input.GetTouch(0);

        switch (touch.phase)
        {
            case TouchPhase.Began:
                BeginTouch(touch.position);
                break;

            case TouchPhase.Moved:
                TryFireSwipe(touch.position);
                break;

            case TouchPhase.Ended:
            case TouchPhase.Canceled:
                EndTouch(touch.position);
                break;
        }
    }

    // ──────────────────────────────────────────────
    //  Mouse (Editor)
    // ──────────────────────────────────────────────
    private void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0)) BeginTouch(Input.mousePosition);
        if (Input.GetMouseButton(0))     TryFireSwipe(Input.mousePosition);
        if (Input.GetMouseButtonUp(0))   EndTouch(Input.mousePosition);
    }

    // ──────────────────────────────────────────────
    //  Core logic
    // ──────────────────────────────────────────────
    private void BeginTouch(Vector2 pos)
    {
        _touchStart     = pos;
        _touchStartTime = Time.time;
        _touchActive    = true;
        _swipeFired     = false;
        OnTapBegan?.Invoke();
    }

    private void TryFireSwipe(Vector2 pos)
    {
        if (!_touchActive || _swipeFired) return;

        float elapsed = Time.time - _touchStartTime;
        if (elapsed > _swipeTimeLimit) return;

        Vector2 delta = pos - _touchStart;
        if (Mathf.Abs(delta.x) < _swipeThreshold) return;

        _swipeFired = true;

        if (delta.x < 0)
            OnSwipeLeft?.Invoke();
        else
            OnSwipeRight?.Invoke();
    }

    private void EndTouch(Vector2 pos)
    {
        if (!_touchActive) return;
        _touchActive = false;
        OnTapEnded?.Invoke();
    }
}
