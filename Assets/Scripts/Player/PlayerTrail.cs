using UnityEngine;

/// <summary>
/// Manages the player's speed-trail effect.
/// Activates a TrailRenderer when the player is running fast,
/// and a particle trail during jumps.
/// </summary>
public class PlayerTrail : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Trail")]
    [SerializeField] private TrailRenderer _speedTrail;
    [SerializeField] private float         _trailActivateSpeed = 5f;

    [Header("Jump Particles")]
    [SerializeField] private ParticleSystem _jumpTrailPS;

    [Header("Colors")]
    [SerializeField] private Color _normalColor  = new Color(0.4f, 0.9f, 0.4f, 0.6f);
    [SerializeField] private Color _fastColor    = new Color(1f,   0.8f, 0.2f, 0.8f);

    // ──────────────────────────────────────────────
    //  References
    // ──────────────────────────────────────────────
    private PlayerController _ctrl;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake() => _ctrl = GetComponentInParent<PlayerController>();

    private void Update()
    {
        if (_ctrl == null) return;

        float speed = _ctrl.Velocity.magnitude;

        // Speed trail
        if (_speedTrail != null)
        {
            bool showTrail = speed > _trailActivateSpeed;
            _speedTrail.emitting = showTrail;
            if (showTrail)
            {
                float t = Mathf.Clamp01((speed - _trailActivateSpeed) / 5f);
                _speedTrail.startColor = Color.Lerp(_normalColor, _fastColor, t);
            }
        }

        // Jump trail particles
        if (_jumpTrailPS != null)
        {
            bool inAir = !_ctrl.IsGrounded && _ctrl.Velocity.y > 0f;
            var emission = _jumpTrailPS.emission;
            emission.enabled = inAir;
            if (inAir && !_jumpTrailPS.isPlaying) _jumpTrailPS.Play();
            if (!inAir && _jumpTrailPS.isPlaying)  _jumpTrailPS.Stop();
        }
    }
}
