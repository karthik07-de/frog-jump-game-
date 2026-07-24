using System.Collections;
using UnityEngine;

/// <summary>
/// Rolling rock obstacle — a large boulder that patrols a path
/// and crushes the player on contact.
/// </summary>
public class RollingRock : ObstacleBase
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Path")]
    [SerializeField] private Vector3 _direction      = Vector3.back;
    [SerializeField] private float   _speed          = 5f;
    [SerializeField] private float   _patrolDistance = 12f;

    [Header("Roll")]
    [SerializeField] private Transform _rockMesh;     // the visual mesh that rotates

    [Header("Spawn")]
    [SerializeField] private float _startDelay = 0f;  // phase offset

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private Vector3 _startPos;
    private float   _travelled = 0f;
    private bool    _active    = false;
    private float   _initTimer = 0f;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        _startPos = transform.position;
        VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.CloudDust, _startPos);
    }

    // ──────────────────────────────────────────────
    //  Update
    // ──────────────────────────────────────────────
    private void Update()
    {
        if (!_active)
        {
            _initTimer += Time.deltaTime;
            if (_initTimer >= _startDelay) _active = true;
            return;
        }

        float step = _speed * Time.deltaTime;
        transform.position += _direction.normalized * step;
        _travelled += step;

        // Rotate mesh based on travel
        if (_rockMesh != null)
        {
            float circumference = 2f * Mathf.PI; // approx unit sphere
            float degrees = (step / circumference) * 360f;
            _rockMesh.Rotate(Vector3.right, degrees, Space.World);
        }

        // Reset when past patrol distance
        if (_travelled >= _patrolDistance)
        {
            transform.position = _startPos;
            _travelled = 0f;
            VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.CloudDust, _startPos);
        }
    }

    // ──────────────────────────────────────────────
    //  Hit
    // ──────────────────────────────────────────────
    protected override void OnPlayerHit(PlayerController player)
    {
        AudioManagerExtended.Instance?.PlayExplosion();
        FindObjectOfType<CameraController>()?.Shake(0.5f, 20f, 0.4f);
        VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.Explosion,
            player.transform.position);
        base.OnPlayerHit(player);
    }
}
