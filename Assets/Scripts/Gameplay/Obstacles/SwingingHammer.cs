using UnityEngine;

/// <summary>
/// Pendulum hammer obstacle.
/// Swings on a pivot point with configurable arc, speed, and timing.
/// Natural physics-feel via sine wave with slight damped effect.
/// </summary>
public class SwingingHammer : ObstacleBase
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Pivot")]
    [SerializeField] private Transform _pivot;       // parent pivot point
    [SerializeField] private Vector3   _swingAxis    = Vector3.right;
    [SerializeField] private float     _swingAngle   = 70f;    // max deg each side
    [SerializeField] private float     _swingSpeed   = 1.5f;   // oscillations per second
    [SerializeField] private float     _phaseOffset  = 0f;     // stagger multiple hammers

    [Header("Audio")]
    [SerializeField] private float     _audioSwingThreshold = 0.8f; // 0-1 normalized position

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private float _prevSin     = 0f;
    private bool  _audioFired  = false;

    // ──────────────────────────────────────────────
    //  Update
    // ──────────────────────────────────────────────
    private void Update()
    {
        if (_pivot == null) return;

        float t   = Time.time * _swingSpeed * Mathf.PI * 2f + _phaseOffset;
        float sin = Mathf.Sin(t);
        float angle = sin * _swingAngle;

        _pivot.localRotation = Quaternion.AngleAxis(angle, _swingAxis);

        // Fire audio at extremes
        float normalized = (sin + 1f) * 0.5f; // 0..1
        if (!_audioFired && (normalized > _audioSwingThreshold
            || normalized < (1f - _audioSwingThreshold)))
        {
            AudioManagerExtended.Instance?.PlayHammerSwing();
            _audioFired = true;
        }
        else if (normalized > 0.4f && normalized < 0.6f)
        {
            _audioFired = false;
        }

        _prevSin = sin;
    }

    // ──────────────────────────────────────────────
    //  Hit
    // ──────────────────────────────────────────────
    protected override void OnPlayerHit(PlayerController player)
    {
        AudioManagerExtended.Instance?.PlayExplosion();
        FindObjectOfType<CameraController>()?.Shake(0.6f, 22f, 0.35f);
        VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.Explosion,
            player.transform.position);
        base.OnPlayerHit(player);
    }
}
