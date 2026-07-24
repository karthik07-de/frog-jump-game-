using UnityEngine;

/// <summary>
/// Adds double-jump capability as a separate component on the Frog prefab.
/// Reads IsGrounded from PlayerController and injects force via Rigidbody.
/// Requires: PlayerController, PlayerAnimatorV2, InputHandler, Rigidbody.
/// </summary>
[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(Rigidbody))]
public class DoubleJump : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Double Jump")]
    [SerializeField] private float _doubleJumpForce  = 9f;
    [SerializeField] private int   _extraJumpsAllowed = 1;    // set 2 for triple-jump levels

    // ──────────────────────────────────────────────
    //  References
    // ──────────────────────────────────────────────
    private PlayerController  _ctrl;
    private Rigidbody         _rb;
    private PlayerAnimatorV2  _animV2;
    private InputHandler      _input;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private int  _jumpsUsed   = 0;
    private bool _wasGrounded = false;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        _ctrl   = GetComponent<PlayerController>();
        _rb     = GetComponent<Rigidbody>();
        _animV2 = GetComponent<PlayerAnimatorV2>();
        _input  = GetComponent<InputHandler>();
    }

    private void OnEnable()  => _input.OnTapBegan += TryDoubleJump;
    private void OnDisable() => _input.OnTapBegan -= TryDoubleJump;

    // ──────────────────────────────────────────────
    //  Update — reset jump counter on landing
    // ──────────────────────────────────────────────
    private void Update()
    {
        if (_ctrl.IsGrounded && !_wasGrounded)
            _jumpsUsed = 0;   // reset when landing
        _wasGrounded = _ctrl.IsGrounded;
    }

    // ──────────────────────────────────────────────
    //  Double Jump
    // ──────────────────────────────────────────────
    private void TryDoubleJump()
    {
        // Only trigger in mid-air after the first jump has been used
        if (_ctrl.IsGrounded) return;              // ground jump handled by PlayerController
        if (_ctrl.IsDead)     return;
        if (_jumpsUsed >= _extraJumpsAllowed) return;

        _jumpsUsed++;

        // Override vertical velocity then apply force
        _rb.velocity = new Vector3(_rb.velocity.x, _doubleJumpForce, _rb.velocity.z);

        _animV2?.TriggerDoubleJump();
        GameManager.Instance?.RegisterJump();
    }

    /// <summary>
    /// Grant extra jumps from a power-up or special platform.
    /// </summary>
    public void GrantExtraJump() => _jumpsUsed = Mathf.Max(0, _jumpsUsed - 1);

    public void ResetJumps() => _jumpsUsed = 0;
}
