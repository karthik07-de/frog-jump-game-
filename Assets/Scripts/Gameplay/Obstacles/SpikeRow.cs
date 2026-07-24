using UnityEngine;

/// <summary>
/// Row of retractable spikes.
/// Cycles: Hidden (safe) → Extending → Extended (deadly) → Retracting.
/// Child spike objects animate their Y scale.
/// </summary>
public class SpikeRow : ObstacleBase
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Spikes")]
    [SerializeField] private Transform[] _spikes;
    [SerializeField] private float       _extendedHeight = 0.8f;
    [SerializeField] private float       _retractedHeight = 0.02f;

    [Header("Timing")]
    [SerializeField] private float _hiddenDuration   = 2f;
    [SerializeField] private float _extendSpeed      = 4f;
    [SerializeField] private float _extendedDuration = 1.5f;
    [SerializeField] private float _retractSpeed     = 2f;
    [SerializeField] private float _startDelay       = 0f;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private enum SpikeState { Hidden, Extending, Extended, Retracting }
    private SpikeState _state = SpikeState.Hidden;
    private float      _stateTimer = 0f;
    private float      _currentHeight;
    private float      _initTimer = 0f;
    private bool       _started = false;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        _currentHeight = _retractedHeight;
        _isDeadly      = false;
        ApplyHeight(_retractedHeight);
    }

    // ──────────────────────────────────────────────
    //  Update — state machine
    // ──────────────────────────────────────────────
    private void Update()
    {
        if (!_started)
        {
            _initTimer += Time.deltaTime;
            if (_initTimer >= _startDelay) _started = true;
            return;
        }

        _stateTimer += Time.deltaTime;

        switch (_state)
        {
            case SpikeState.Hidden:
                if (_stateTimer >= _hiddenDuration)
                    EnterExtending();
                break;

            case SpikeState.Extending:
                _currentHeight = Mathf.MoveTowards(_currentHeight, _extendedHeight,
                    _extendSpeed * Time.deltaTime);
                ApplyHeight(_currentHeight);
                if (Mathf.Approximately(_currentHeight, _extendedHeight))
                    EnterExtended();
                break;

            case SpikeState.Extended:
                if (_stateTimer >= _extendedDuration)
                    EnterRetracting();
                break;

            case SpikeState.Retracting:
                _currentHeight = Mathf.MoveTowards(_currentHeight, _retractedHeight,
                    _retractSpeed * Time.deltaTime);
                ApplyHeight(_currentHeight);
                if (Mathf.Approximately(_currentHeight, _retractedHeight))
                    EnterHidden();
                break;
        }
    }

    // ──────────────────────────────────────────────
    //  State transitions
    // ──────────────────────────────────────────────
    private void EnterExtending()
    {
        _state      = SpikeState.Extending;
        _stateTimer = 0f;
        _isDeadly   = true;
    }

    private void EnterExtended()
    {
        _state      = SpikeState.Extended;
        _stateTimer = 0f;
    }

    private void EnterRetracting()
    {
        _state    = SpikeState.Retracting;
        _stateTimer = 0f;
        _isDeadly = false;
    }

    private void EnterHidden()
    {
        _state      = SpikeState.Hidden;
        _stateTimer = 0f;
    }

    // ──────────────────────────────────────────────
    //  Visual
    // ──────────────────────────────────────────────
    private void ApplyHeight(float h)
    {
        foreach (var spike in _spikes)
        {
            if (spike == null) continue;
            var s = spike.localScale;
            s.y = h;
            spike.localScale = s;
        }
    }

    // ──────────────────────────────────────────────
    //  Hit
    // ──────────────────────────────────────────────
    protected override void OnPlayerHit(PlayerController player)
    {
        AudioManagerExtended.Instance?.PlayHitObstacle();
        FindObjectOfType<CameraController>()?.Shake(0.4f, 18f, 0.25f);
        base.OnPlayerHit(player);
    }
}
