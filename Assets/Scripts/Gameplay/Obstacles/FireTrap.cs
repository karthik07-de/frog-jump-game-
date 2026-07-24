using System.Collections;
using UnityEngine;

/// <summary>
/// Fire trap that pulses on/off on a timer.
/// Deadly only during the active (burning) phase.
/// Shows fire VFX and plays crackle audio when active.
/// </summary>
public class FireTrap : ObstacleBase
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Timing")]
    [SerializeField] private float _onDuration    = 2.0f;
    [SerializeField] private float _offDuration   = 1.5f;
    [SerializeField] private float _startDelay    = 0f;   // phase offset between traps

    [Header("Visual")]
    [SerializeField] private Renderer[] _flameRenderers;
    [SerializeField] private Light      _fireLight;
    [SerializeField] private float      _lightFlicker = 0.2f;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private bool            _isBurning     = false;
    private float           _timer         = 0f;
    private ParticleSystem  _fireVFX;
    private float           _baseLightIntensity;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private new void Start()  // 'new' hides base if needed; avoid calling base.Start
    {
        _timer = -_startDelay;
        if (_fireLight) _baseLightIntensity = _fireLight.intensity;
        _fireVFX = VFXManagerExtended.Instance?.PlayLooped(
            VFXManagerExtended.P2VFX.FireLoop, transform);
        SetBurning(true);
    }

    // ──────────────────────────────────────────────
    //  Update
    // ──────────────────────────────────────────────
    private void Update()
    {
        _timer += Time.deltaTime;
        float phase = _isBurning ? _onDuration : _offDuration;

        if (_timer >= phase)
        {
            _timer = 0f;
            SetBurning(!_isBurning);
        }

        // Light flicker while burning
        if (_isBurning && _fireLight != null)
        {
            _fireLight.intensity = _baseLightIntensity
                + Mathf.PerlinNoise(Time.time * 8f, 0f) * _lightFlicker;
        }
    }

    // ──────────────────────────────────────────────
    //  State toggle
    // ──────────────────────────────────────────────
    private void SetBurning(bool on)
    {
        _isBurning = on;
        _isDeadly  = on;

        // Toggle renderers
        foreach (var r in _flameRenderers)
            if (r) r.enabled = on;

        // Toggle glow
        if (_fireLight) _fireLight.enabled = on;

        // Toggle VFX
        if (_fireVFX != null)
        {
            if (on) _fireVFX.Play();
            else    _fireVFX.Stop();
        }

        // Audio
        if (on) AudioManagerExtended.Instance?.PlayFireCrackle();
    }

    // ──────────────────────────────────────────────
    //  Hit
    // ──────────────────────────────────────────────
    protected override void OnPlayerHit(PlayerController player)
    {
        if (!_isBurning) return;
        AudioManagerExtended.Instance?.PlayExplosion();
        FindObjectOfType<CameraController>()?.Shake(0.5f, 20f, 0.3f);
        VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.Explosion,
            player.transform.position);
        base.OnPlayerHit(player);
    }
}
