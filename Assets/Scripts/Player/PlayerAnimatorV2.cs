using System.Collections;
using UnityEngine;

/// <summary>
/// Phase 2 replacement animator that adds:
///   - Run / Walk blend via Speed parameter
///   - Double Jump trigger + mid-air trail
///   - Hit animation (non-lethal obstacle stagger)
///   - Dance / Wave / Sleep idle variations triggered by idle timer
///   - Footstep audio at correct walk/run cadence
///   - Landing shake integration
///
/// Drop this on the Frog prefab INSTEAD of PlayerAnimator (or alongside it –
/// this component extends PlayerAnimator, so keep PlayerAnimator removed and
/// use only this one).
/// </summary>
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(PlayerController))]
public class PlayerAnimatorV2 : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Animator Parameter Hash IDs  (cached for GC-free calls)
    // ──────────────────────────────────────────────
    // Floats
    private static readonly int P_SPEED        = Animator.StringToHash("Speed");
    private static readonly int P_VERTICAL_VEL = Animator.StringToHash("VerticalVelocity");
    // Bools
    private static readonly int P_IS_GROUNDED  = Animator.StringToHash("IsGrounded");
    private static readonly int P_IS_JUMPING   = Animator.StringToHash("IsJumping");
    private static readonly int P_IS_RUNNING   = Animator.StringToHash("IsRunning");
    // Triggers
    private static readonly int T_JUMP         = Animator.StringToHash("Jump");
    private static readonly int T_DOUBLE_JUMP  = Animator.StringToHash("DoubleJump");
    private static readonly int T_LAND         = Animator.StringToHash("Land");
    private static readonly int T_CELEBRATE    = Animator.StringToHash("Celebrate");
    private static readonly int T_DANCE        = Animator.StringToHash("Dance");
    private static readonly int T_WAVE         = Animator.StringToHash("Wave");
    private static readonly int T_SLEEP        = Animator.StringToHash("Sleep");
    private static readonly int T_HIT          = Animator.StringToHash("Hit");
    private static readonly int T_FAIL         = Animator.StringToHash("Fail");

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Speed Thresholds")]
    [SerializeField] private float _walkThreshold    = 0.5f;
    [SerializeField] private float _runThreshold     = 4.0f;
    [SerializeField] private float _smoothTime       = 0.08f;   // speed damp

    [Header("Idle Variations")]
    [SerializeField] private float _idleTimeForDance = 12f;
    [SerializeField] private float _idleTimeForWave  = 6f;
    [SerializeField] private float _idleTimeForSleep = 25f;

    [Header("Footsteps")]
    [SerializeField] private float _walkStepInterval = 0.55f;
    [SerializeField] private float _runStepInterval  = 0.30f;

    [Header("Landing Shake")]
    [SerializeField] private float _heavyLandSpeed   = 8f;   // fall speed that triggers heavy land
    [SerializeField] private float _landShakeAmp     = 0.2f;
    [SerializeField] private float _landShakeDur     = 0.15f;

    // ──────────────────────────────────────────────
    //  References (found at runtime)
    // ──────────────────────────────────────────────
    private Animator         _anim;
    private PlayerController _ctrl;
    private CameraController _cam;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private float _smoothSpeed      = 0f;
    private float _idleTimer        = 0f;
    private float _footstepTimer    = 0f;
    private bool  _wasGrounded      = false;
    private float _fallSpeed        = 0f;     // track max fall velocity for landing
    private bool  _idleVariPlayed   = false;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        _anim = GetComponent<Animator>();
        _ctrl = GetComponent<PlayerController>();
    }

    private void Start()
    {
        _cam = FindObjectOfType<CameraController>();
    }

    // ──────────────────────────────────────────────
    //  Update  ─  drives all parameters every frame
    // ──────────────────────────────────────────────
    private void Update()
    {
        if (_ctrl == null) return;

        Vector3 vel       = _ctrl.Velocity;
        float   horizSpeed = new Vector2(vel.x, vel.z).magnitude;

        // ── Speed param (smooth damp for blending)
        _smoothSpeed = Mathf.SmoothDamp(_smoothSpeed, horizSpeed,
                           ref _smoothSpeed, _smoothTime);
        _anim.SetFloat(P_SPEED,        _smoothSpeed);
        _anim.SetFloat(P_VERTICAL_VEL, vel.y);
        _anim.SetBool(P_IS_GROUNDED,   _ctrl.IsGrounded);
        _anim.SetBool(P_IS_JUMPING,    !_ctrl.IsGrounded && vel.y > 0f);
        _anim.SetBool(P_IS_RUNNING,    horizSpeed >= _runThreshold);

        // ── Track fall speed for landing impact
        if (!_ctrl.IsGrounded && vel.y < _fallSpeed)
            _fallSpeed = vel.y;

        // ── Landing
        if (!_wasGrounded && _ctrl.IsGrounded)
            OnLanded();

        _wasGrounded = _ctrl.IsGrounded;

        // ── Idle variation timer
        if (_ctrl.IsGrounded && horizSpeed < _walkThreshold)
        {
            _idleTimer += Time.deltaTime;
            CheckIdleVariations();
        }
        else
        {
            _idleTimer      = 0f;
            _idleVariPlayed = false;
        }

        // ── Footstep audio
        if (_ctrl.IsGrounded && horizSpeed > _walkThreshold)
            UpdateFootsteps(horizSpeed);
        else
            _footstepTimer = 0f;
    }

    // ──────────────────────────────────────────────
    //  Landing event
    // ──────────────────────────────────────────────
    private void OnLanded()
    {
        _anim.SetTrigger(T_LAND);

        if (-_fallSpeed >= _heavyLandSpeed)
        {
            // Heavy landing – bigger shake + heavy land SFX
            _cam?.Shake(_landShakeAmp * 1.5f, 18f, _landShakeDur * 1.5f);
            AudioManagerExtended.Instance?.PlayLandHeavy();
            VFXManager.Instance?.Play(VFXManager.VFXType.LandingDust, transform.position);
        }
        else
        {
            // Normal landing
            _cam?.Shake(_landShakeAmp, 15f, _landShakeDur);
            AudioManager.Instance?.PlayLand();
            VFXManager.Instance?.Play(VFXManager.VFXType.LandingDust, transform.position);
        }

        _fallSpeed = 0f;
    }

    // ──────────────────────────────────────────────
    //  Idle variations
    // ──────────────────────────────────────────────
    private void CheckIdleVariations()
    {
        if (_idleVariPlayed) return;

        if (_idleTimer >= _idleTimeForSleep)
        {
            _anim.SetTrigger(T_SLEEP);
            _idleVariPlayed = true;
        }
        else if (_idleTimer >= _idleTimeForDance)
        {
            _anim.SetTrigger(T_DANCE);
            _idleVariPlayed = true;
        }
        else if (_idleTimer >= _idleTimeForWave)
        {
            _anim.SetTrigger(T_WAVE);
            _idleVariPlayed = true;
        }
    }

    // ──────────────────────────────────────────────
    //  Footsteps
    // ──────────────────────────────────────────────
    private void UpdateFootsteps(float speed)
    {
        float interval = speed >= _runThreshold ? _runStepInterval : _walkStepInterval;
        _footstepTimer -= Time.deltaTime;
        if (_footstepTimer <= 0f)
        {
            _footstepTimer = interval;
            AudioManagerExtended.Instance?.PlayRunFootstep();
        }
    }

    // ──────────────────────────────────────────────
    //  Public API  (called by PlayerController / obstacle scripts)
    // ──────────────────────────────────────────────
    public void SetJumping(bool value)
    {
        _anim.SetBool(P_IS_JUMPING, value);
        if (value) _anim.SetTrigger(T_JUMP);
    }

    public void TriggerDoubleJump()
    {
        _anim.SetTrigger(T_DOUBLE_JUMP);
        AudioManagerExtended.Instance?.PlayDoubleJump();
        VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.DoubleJumpTrail,
            transform.position + Vector3.up * 0.4f);
    }

    public void TriggerLand()        { /* handled in Update via OnLanded() */ }
    public void TriggerCelebration() => _anim.SetTrigger(T_CELEBRATE);
    public void TriggerFailure()     => _anim.SetTrigger(T_FAIL);
    public void TriggerHit()         => _anim.SetTrigger(T_HIT);
    public void TriggerDance()       => _anim.SetTrigger(T_DANCE);
    public void TriggerWave()        => _anim.SetTrigger(T_WAVE);
    public void TriggerSleep()       => _anim.SetTrigger(T_SLEEP);
}
