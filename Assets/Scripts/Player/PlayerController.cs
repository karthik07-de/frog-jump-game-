using System.Collections;
using UnityEngine;

/// <summary>
/// Frog player controller.
/// Auto-runs forward; player controls Jump and Lane change via touch/swipe.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerController : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector Settings
    // ──────────────────────────────────────────────
    [Header("Movement")]
    [SerializeField] private float _forwardSpeed    = 5f;
    [SerializeField] private float _laneWidth       = 2f;
    [SerializeField] private float _laneChangeSpeed = 10f;
    [SerializeField] private int   _laneCount       = 3;   // -1, 0, +1

    [Header("Jump")]
    [SerializeField] private float _jumpForce       = 8f;
    [SerializeField] private float _holdJumpBonus   = 4f;  // extra force when holding
    [SerializeField] private float _maxHoldTime     = 0.4f;
    [SerializeField] private float _gravityScale    = 3f;  // extra gravity for snappy arc
    [SerializeField] private LayerMask _groundMask;

    [Header("Ground Check")]
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private float     _groundRadius = 0.15f;

    [Header("Death")]
    [SerializeField] private float _fallDeathY = -10f;

    // ──────────────────────────────────────────────
    //  References
    // ──────────────────────────────────────────────
    private Rigidbody       _rb;
    private PlayerAnimator  _animator;
    private InputHandler    _input;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private bool  _isGrounded    = false;
    private bool  _isJumping     = false;
    private bool  _isDead        = false;
    private int   _currentLane   = 0;   // -1, 0, 1
    private float _targetX       = 0f;
    private float _holdTimer     = 0f;
    private bool  _holdingJump   = false;

    // Progress tracking
    private float  _levelLength  = 100f;
    private float  _startZ;

    // ──────────────────────────────────────────────
    //  Properties
    // ──────────────────────────────────────────────
    public bool IsGrounded => _isGrounded;
    public bool IsDead     => _isDead;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        _rb       = GetComponent<Rigidbody>();
        _animator = GetComponent<PlayerAnimator>();
        _input    = GetComponent<InputHandler>();

        _rb.constraints = RigidbodyConstraints.FreezeRotation;
        _rb.useGravity  = true;
    }

    private void Start()
    {
        _startZ      = transform.position.z;
        _targetX     = transform.position.x;

        // Try to get level length from LevelController
        var lc = FindObjectOfType<LevelController>();
        if (lc != null) _levelLength = lc.LevelLength;
    }

    private void OnEnable()
    {
        _input.OnTapBegan      += HandleTapBegan;
        _input.OnTapEnded      += HandleTapEnded;
        _input.OnSwipeLeft     += MoveLeft;
        _input.OnSwipeRight    += MoveRight;
    }

    private void OnDisable()
    {
        _input.OnTapBegan      -= HandleTapBegan;
        _input.OnTapEnded      -= HandleTapEnded;
        _input.OnSwipeLeft     -= MoveLeft;
        _input.OnSwipeRight    -= MoveRight;
    }

    // ──────────────────────────────────────────────
    //  Update
    // ──────────────────────────────────────────────
    private void Update()
    {
        if (_isDead || !GameManager.Instance.IsPlaying) return;

        CheckGround();
        HandleHoldJump();
        TrackProgress();
        CheckFallDeath();
    }

    private void FixedUpdate()
    {
        if (_isDead || !GameManager.Instance.IsPlaying) return;

        ApplyMovement();
        ApplyExtraGravity();
    }

    // ──────────────────────────────────────────────
    //  Movement
    // ──────────────────────────────────────────────
    private void ApplyMovement()
    {
        // Auto-forward
        float z = _forwardSpeed;

        // Smooth lane change on X
        float x = Mathf.Lerp(_rb.position.x, _targetX, Time.fixedDeltaTime * _laneChangeSpeed);

        _rb.velocity = new Vector3(
            (x - _rb.position.x) / Time.fixedDeltaTime,
            _rb.velocity.y,
            z
        );
    }

    private void ApplyExtraGravity()
    {
        if (!_isGrounded)
            _rb.AddForce(Vector3.down * (_gravityScale * -Physics.gravity.y), ForceMode.Acceleration);
    }

    // ──────────────────────────────────────────────
    //  Lane change
    // ──────────────────────────────────────────────
    private void MoveLeft()
    {
        if (_isDead) return;
        _currentLane = Mathf.Max(_currentLane - 1, -(_laneCount / 2));
        _targetX     = _currentLane * _laneWidth;
        AudioManager.Instance?.PlaySfx(null); // optional swoosh
    }

    private void MoveRight()
    {
        if (_isDead) return;
        _currentLane = Mathf.Min(_currentLane + 1, _laneCount / 2);
        _targetX     = _currentLane * _laneWidth;
    }

    // ──────────────────────────────────────────────
    //  Jump
    // ──────────────────────────────────────────────
    private void HandleTapBegan()
    {
        if (_isDead || !_isGrounded) return;
        _isJumping   = true;
        _holdingJump = true;
        _holdTimer   = 0f;

        _rb.velocity = new Vector3(_rb.velocity.x, _jumpForce, _rb.velocity.z);
        _animator?.SetJumping(true);
        AudioManager.Instance?.PlayJump();
        VFXManager.Instance?.Play(VFXManager.VFXType.JumpDust, _groundCheck.position);
        GameManager.Instance?.RegisterJump();
    }

    private void HandleTapEnded()
    {
        _holdingJump = false;
    }

    private void HandleHoldJump()
    {
        if (!_holdingJump || !_isJumping) return;
        _holdTimer += Time.deltaTime;
        if (_holdTimer < _maxHoldTime)
        {
            // Gradually add upward force while holding
            _rb.AddForce(Vector3.up * (_holdJumpBonus * (1f - _holdTimer / _maxHoldTime)),
                ForceMode.Acceleration);
        }
        else
        {
            _holdingJump = false;
        }
    }

    // ──────────────────────────────────────────────
    //  Ground detection
    // ──────────────────────────────────────────────
    private void CheckGround()
    {
        bool wasGrounded = _isGrounded;
        _isGrounded = Physics.CheckSphere(_groundCheck.position, _groundRadius, _groundMask,
                          QueryTriggerInteraction.Ignore);

        if (!wasGrounded && _isGrounded)
        {
            // Just landed
            _isJumping = false;
            _animator?.SetJumping(false);
            _animator?.TriggerLand();
            VFXManager.Instance?.Play(VFXManager.VFXType.LandingDust, _groundCheck.position);
            AudioManager.Instance?.PlayLand();
        }
    }

    // ──────────────────────────────────────────────
    //  Progress
    // ──────────────────────────────────────────────
    private void TrackProgress()
    {
        float dist = transform.position.z - _startZ;
        float progress = Mathf.Clamp01(dist / _levelLength);
        GameManager.Instance?.SetProgress(progress);
    }

    // ──────────────────────────────────────────────
    //  Death
    // ──────────────────────────────────────────────
    private void CheckFallDeath()
    {
        if (transform.position.y < _fallDeathY) Die();
    }

    public void Die()
    {
        if (_isDead) return;
        _isDead = true;
        _rb.velocity = Vector3.zero;
        _animator?.TriggerFailure();
        AudioManager.Instance?.PlayFailure();
        StartCoroutine(TriggerGameOver());
    }

    private IEnumerator TriggerGameOver()
    {
        yield return new WaitForSeconds(1.5f);
        GameManager.Instance?.SetState(GameManager.GameState.GameOver);
    }

    // ──────────────────────────────────────────────
    //  Collision – obstacles
    // ──────────────────────────────────────────────
    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Obstacle") && !_isDead)
            Die();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            var coin = other.GetComponent<CoinPickup>();
            coin?.Collect();
        }
        else if (other.CompareTag("Finish"))
        {
            if (!_isDead)
                StartCoroutine(TriggerLevelComplete());
        }
        else if (other.CompareTag("JumpPad"))
        {
            var pad = other.GetComponent<JumpPad>();
            pad?.Launch(this);
        }
    }

    private IEnumerator TriggerLevelComplete()
    {
        _rb.velocity = Vector3.zero;
        _isDead      = true; // reuse flag to stop movement
        _animator?.TriggerCelebration();
        AudioManager.Instance?.PlayVictory();
        VFXManager.Instance?.Play(VFXManager.VFXType.VictoryConfetti, transform.position + Vector3.up);
        yield return new WaitForSeconds(1.5f);
        GameManager.Instance?.SetState(GameManager.GameState.LevelComplete);
    }

    // ──────────────────────────────────────────────
    //  External launch (Jump Pad)
    // ──────────────────────────────────────────────
    public void ApplyJumpForce(float force)
    {
        _rb.velocity = new Vector3(_rb.velocity.x, force, _rb.velocity.z);
        _isJumping   = true;
        _animator?.SetJumping(true);
        AudioManager.Instance?.PlayJump();
    }

    // ──────────────────────────────────────────────
    //  Getters for Camera
    // ──────────────────────────────────────────────
    public Vector3 Velocity => _rb.velocity;
}
