using UnityEngine;

/// <summary>
/// Gravity zone — locally overrides gravity while the player is inside.
/// Supports reversed gravity, low gravity, and high gravity modes.
/// Shows a visual gravity pulse indicator.
/// </summary>
public class GravityZone : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    public enum GravityMode { Low, High, Reversed, Zero }

    [Header("Settings")]
    [SerializeField] private GravityMode _mode            = GravityMode.Low;
    [SerializeField] private float       _lowGravity      = -2f;
    [SerializeField] private float       _highGravity     = -30f;
    [SerializeField] private float       _reverseGravity  = 15f;  // upward force

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private Rigidbody _playerRb;
    private bool      _active = false;
    private ParticleSystem _pulseVFX;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void Start()
    {
        _pulseVFX = VFXManagerExtended.Instance?.PlayLooped(
            VFXManagerExtended.P2VFX.GravityPulse, transform);
    }

    // ──────────────────────────────────────────────
    //  Physics override
    // ──────────────────────────────────────────────
    private void FixedUpdate()
    {
        if (!_active || _playerRb == null) return;

        switch (_mode)
        {
            case GravityMode.Low:
                // Cancel most of Unity gravity, apply reduced gravity
                _playerRb.AddForce(Vector3.up * (-Physics.gravity.y + _lowGravity),
                    ForceMode.Acceleration);
                break;

            case GravityMode.High:
                _playerRb.AddForce(Vector3.down * (-Physics.gravity.y + (-_highGravity)),
                    ForceMode.Acceleration);
                break;

            case GravityMode.Reversed:
                // Cancel gravity and apply upward force
                _playerRb.AddForce(Vector3.up * (-Physics.gravity.y + _reverseGravity),
                    ForceMode.Acceleration);
                break;

            case GravityMode.Zero:
                // Cancel gravity
                _playerRb.AddForce(-Physics.gravity, ForceMode.Acceleration);
                break;
        }
    }

    // ──────────────────────────────────────────────
    //  Trigger
    // ──────────────────────────────────────────────
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        _playerRb = other.GetComponent<Rigidbody>();
        _active   = true;
        VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.GravityPulse,
            other.transform.position);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        _active   = false;
        _playerRb = null;
    }
}
