using System.Collections;
using UnityEngine;

/// <summary>
/// Laser beam obstacle.
/// States: Idle → Charging (warning) → Firing (deadly) → Cooldown.
/// Uses a LineRenderer for the beam visual.
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class LaserBeam : ObstacleBase
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Emitter")]
    [SerializeField] private Transform _emitterTip;
    [SerializeField] private Transform _receiverTip;

    [Header("Timing")]
    [SerializeField] private float _idleDuration    = 3f;
    [SerializeField] private float _chargeDuration  = 0.8f;
    [SerializeField] private float _fireDuration    = 1.2f;
    [SerializeField] private float _cooldownDuration = 0.5f;
    [SerializeField] private float _startDelay      = 0f;   // phase offset

    [Header("Beam Visuals")]
    [SerializeField] private Color _chargeColor     = new Color(1f, 0.5f, 0f);
    [SerializeField] private Color _fireColor       = new Color(1f, 0.1f, 0.1f);
    [SerializeField] private float _beamWidthIdle   = 0.04f;
    [SerializeField] private float _beamWidthFire   = 0.12f;
    [SerializeField] private Light _muzzleLight;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private enum LaserState { Idle, Charging, Firing, Cooldown }
    private LaserState  _state = LaserState.Idle;
    private float       _stateTimer = 0f;
    private LineRenderer _lr;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        _lr = GetComponent<LineRenderer>();
        _lr.positionCount = 2;
        SetBeamVisible(false);
        _stateTimer = -_startDelay;
        _isDeadly   = false;   // only deadly when Firing
    }

    // ──────────────────────────────────────────────
    //  Update — state machine
    // ──────────────────────────────────────────────
    private void Update()
    {
        _stateTimer += Time.deltaTime;

        switch (_state)
        {
            case LaserState.Idle:
                if (_stateTimer >= _idleDuration)
                    EnterCharging();
                break;

            case LaserState.Charging:
                UpdateCharging();
                if (_stateTimer >= _chargeDuration)
                    EnterFiring();
                break;

            case LaserState.Firing:
                UpdateFiring();
                if (_stateTimer >= _fireDuration)
                    EnterCooldown();
                break;

            case LaserState.Cooldown:
                if (_stateTimer >= _cooldownDuration)
                    EnterIdle();
                break;
        }

        // Beam endpoints
        if (_lr.enabled)
        {
            _lr.SetPosition(0, _emitterTip ? _emitterTip.position : transform.position);
            _lr.SetPosition(1, _receiverTip ? _receiverTip.position : transform.position + transform.forward * 10f);
        }
    }

    // ──────────────────────────────────────────────
    //  State transitions
    // ──────────────────────────────────────────────
    private void EnterIdle()
    {
        _state      = LaserState.Idle;
        _stateTimer = 0f;
        _isDeadly   = false;
        SetBeamVisible(false);
    }

    private void EnterCharging()
    {
        _state      = LaserState.Charging;
        _stateTimer = 0f;
        _isDeadly   = false;
        SetBeamVisible(true);
        AudioManagerExtended.Instance?.PlayLaserCharge();
        _lr.startColor = _lr.endColor = _chargeColor;
        _lr.startWidth = _lr.endWidth = _beamWidthIdle;
    }

    private void EnterFiring()
    {
        _state      = LaserState.Firing;
        _stateTimer = 0f;
        _isDeadly   = true;
        AudioManagerExtended.Instance?.PlayLaserFire();
        _lr.startColor = _lr.endColor = _fireColor;
        _lr.startWidth = _lr.endWidth = _beamWidthFire;
        VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.LaserSparks,
            _receiverTip ? _receiverTip.position : transform.position + transform.forward * 10f);
    }

    private void EnterCooldown()
    {
        _state      = LaserState.Cooldown;
        _stateTimer = 0f;
        _isDeadly   = false;
        SetBeamVisible(false);
    }

    // ──────────────────────────────────────────────
    //  Visual updates
    // ──────────────────────────────────────────────
    private void UpdateCharging()
    {
        float t = _stateTimer / _chargeDuration;
        float w = Mathf.Lerp(_beamWidthIdle, _beamWidthFire * 0.5f, t);
        _lr.startWidth = _lr.endWidth = w;

        // Flicker
        Color c = Color.Lerp(_chargeColor, _fireColor, t);
        c.a = Mathf.PingPong(Time.time * 8f, 1f);
        _lr.startColor = _lr.endColor = c;

        if (_muzzleLight)
            _muzzleLight.intensity = t * 2f;
    }

    private void UpdateFiring()
    {
        // Slight width oscillation
        float w = _beamWidthFire + Mathf.Sin(Time.time * 30f) * 0.02f;
        _lr.startWidth = _lr.endWidth = w;

        if (_muzzleLight)
            _muzzleLight.intensity = 2f + Mathf.Sin(Time.time * 20f) * 0.5f;
    }

    private void SetBeamVisible(bool visible)
    {
        _lr.enabled = visible;
        if (_muzzleLight) { _muzzleLight.enabled = visible; _muzzleLight.intensity = 0f; }
    }

    // ──────────────────────────────────────────────
    //  Trigger (beam uses trigger, not collision)
    // ──────────────────────────────────────────────
    private new void OnTriggerEnter(Collider other) { } // unused – uses ray check

    private void OnCollisionEnter(Collision col)
    {
        if (!_isDeadly) return;
        if (col.gameObject.CompareTag("Player"))
        {
            AudioManagerExtended.Instance?.PlayExplosion();
            VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.LaserSparks,
                col.contacts[0].point);
            FindObjectOfType<CameraController>()?.Shake(0.4f, 20f, 0.3f);
            col.gameObject.GetComponent<PlayerController>()?.Die();
        }
    }
}
