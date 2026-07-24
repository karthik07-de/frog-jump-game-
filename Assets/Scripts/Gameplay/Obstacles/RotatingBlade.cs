using System.Collections;
using UnityEngine;

/// <summary>
/// Continuously spinning blade obstacle.
/// Spins on a configurable axis. Plays whoosh SFX at blade-tip speed threshold.
/// Shows blade trail VFX when active.
/// </summary>
public class RotatingBlade : ObstacleBase
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Spin")]
    [SerializeField] private Vector3 _spinAxis      = Vector3.up;
    [SerializeField] private float   _spinSpeed     = 180f;  // deg/s
    [SerializeField] private float   _spinAccel     = 60f;   // deg/s² ramp-up

    [Header("Audio")]
    [SerializeField] private float   _whooshInterval = 0.4f;  // seconds between whoosh plays

    [Header("Hit Feedback")]
    [SerializeField] private float   _shakeAmplitude = 0.4f;
    [SerializeField] private float   _shakeDuration  = 0.25f;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private float _currentSpeed = 0f;
    private float _whooshTimer  = 0f;
    private ParticleSystem _trailVFX;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        _trailVFX = VFXManagerExtended.Instance?.PlayLooped(
            VFXManagerExtended.P2VFX.BladeTrail, transform);
    }

    private void OnDisable()
    {
        if (_trailVFX != null)
            VFXManagerExtended.Instance?.Stop(_trailVFX);
    }

    // ──────────────────────────────────────────────
    //  Update
    // ──────────────────────────────────────────────
    private void Update()
    {
        // Ramp up to full speed
        _currentSpeed = Mathf.MoveTowards(_currentSpeed, _spinSpeed,
                            _spinAccel * Time.deltaTime);

        transform.Rotate(_spinAxis, _currentSpeed * Time.deltaTime, Space.Self);

        // Periodic whoosh sound
        _whooshTimer -= Time.deltaTime;
        if (_whooshTimer <= 0f && _currentSpeed > _spinSpeed * 0.5f)
        {
            AudioManagerExtended.Instance?.PlayBladeWhoosh();
            _whooshTimer = _whooshInterval;
        }
    }

    // ──────────────────────────────────────────────
    //  Hit
    // ──────────────────────────────────────────────
    protected override void OnPlayerHit(PlayerController player)
    {
        AudioManagerExtended.Instance?.PlayHitObstacle();
        FindObjectOfType<CameraController>()?.Shake(_shakeAmplitude, 25f, _shakeDuration);
        VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.Explosion,
            transform.position);
        base.OnPlayerHit(player);
    }
}
