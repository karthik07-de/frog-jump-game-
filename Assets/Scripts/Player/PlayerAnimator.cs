using UnityEngine;

/// <summary>
/// Bridges PlayerController logic to the Animator component.
/// All animation parameter names are cached as IDs for performance.
/// </summary>
[RequireComponent(typeof(Animator))]
public class PlayerAnimator : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Animator Parameter IDs
    // ──────────────────────────────────────────────
    private static readonly int PARAM_SPEED       = Animator.StringToHash("Speed");
    private static readonly int PARAM_IS_JUMPING  = Animator.StringToHash("IsJumping");
    private static readonly int PARAM_IS_GROUNDED = Animator.StringToHash("IsGrounded");
    private static readonly int TRIG_JUMP         = Animator.StringToHash("Jump");
    private static readonly int TRIG_LAND         = Animator.StringToHash("Land");
    private static readonly int TRIG_CELEBRATE    = Animator.StringToHash("Celebrate");
    private static readonly int TRIG_FAIL         = Animator.StringToHash("Fail");
    private static readonly int TRIG_IDLE         = Animator.StringToHash("Idle");

    // ──────────────────────────────────────────────
    //  References
    // ──────────────────────────────────────────────
    private Animator         _animator;
    private PlayerController _controller;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        _animator   = GetComponent<Animator>();
        _controller = GetComponent<PlayerController>();
    }

    private void Update()
    {
        // Drive speed blend tree from horizontal velocity
        float speed = new Vector3(
            _controller.Velocity.x, 0f, _controller.Velocity.z).magnitude;
        _animator.SetFloat(PARAM_SPEED, speed, 0.1f, Time.deltaTime);
        _animator.SetBool(PARAM_IS_GROUNDED, _controller.IsGrounded);
    }

    // ──────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────
    public void SetJumping(bool value)
    {
        _animator.SetBool(PARAM_IS_JUMPING, value);
        if (value) _animator.SetTrigger(TRIG_JUMP);
    }

    public void TriggerLand()         => _animator.SetTrigger(TRIG_LAND);
    public void TriggerCelebration()  => _animator.SetTrigger(TRIG_CELEBRATE);
    public void TriggerFailure()      => _animator.SetTrigger(TRIG_FAIL);
    public void TriggerIdle()         => _animator.SetTrigger(TRIG_IDLE);
}
