using UnityEngine;

/// <summary>
/// Third-person camera with smooth follow, dynamic zoom, obstacle avoidance,
/// and camera shake support.
/// </summary>
public class CameraController : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Target")]
    [SerializeField] private Transform _target;

    [Header("Offset")]
    [SerializeField] private Vector3 _offset = new Vector3(0f, 5f, -8f);
    [SerializeField] private float   _minZoom = -6f;
    [SerializeField] private float   _maxZoom = -12f;

    [Header("Smoothing")]
    [SerializeField] private float _positionDamping  = 5f;
    [SerializeField] private float _rotationDamping  = 4f;
    [SerializeField] private float _zoomDamping      = 3f;

    [Header("Look Ahead")]
    [SerializeField] private float _lookAheadAmount  = 3f;
    [SerializeField] private float _lookAheadDamping = 2f;

    [Header("Obstacle Avoidance")]
    [SerializeField] private LayerMask _obstacleMask;
    [SerializeField] private float     _minDistFromObstacle = 0.5f;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private Vector3 _currentVelocity;
    private Vector3 _lookAheadVelocity;
    private Vector3 _currentLookAhead;
    private float   _currentZoom;
    private float   _zoomVelocity;

    // Shake
    private float   _shakeAmplitude;
    private float   _shakeFrequency;
    private float   _shakeTimer;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        if (_target == null)
        {
            var pc = FindObjectOfType<PlayerController>();
            if (pc != null) _target = pc.transform;
        }

        _currentZoom = _offset.z;
        transform.position = CalculateDesiredPosition();
    }

    private void LateUpdate()
    {
        if (_target == null || !GameManager.Instance.IsPlaying) return;

        UpdateZoom();
        UpdateLookAhead();
        UpdatePosition();
        UpdateRotation();
        ApplyShake();
    }

    // ──────────────────────────────────────────────
    //  Position / Rotation
    // ──────────────────────────────────────────────
    private void UpdatePosition()
    {
        Vector3 desired = CalculateDesiredPosition();
        desired = CheckObstacles(desired);

        transform.position = Vector3.SmoothDamp(
            transform.position, desired, ref _currentVelocity,
            1f / _positionDamping, Mathf.Infinity, Time.deltaTime);
    }

    private void UpdateRotation()
    {
        Vector3 lookTarget = _target.position + _currentLookAhead;
        Quaternion desired = Quaternion.LookRotation(
            (lookTarget - transform.position).normalized);

        transform.rotation = Quaternion.Slerp(
            transform.rotation, desired, Time.deltaTime * _rotationDamping);
    }

    private void UpdateLookAhead()
    {
        Vector3 ahead = _target.forward * _lookAheadAmount;
        _currentLookAhead = Vector3.SmoothDamp(
            _currentLookAhead, ahead, ref _lookAheadVelocity,
            1f / _lookAheadDamping);
    }

    private void UpdateZoom()
    {
        // Speed-based zoom: faster = zoom out
        var pc = _target.GetComponent<PlayerController>();
        float speedFactor = pc != null ? Mathf.Clamp01(pc.Velocity.magnitude / 15f) : 0f;
        float targetZoom  = Mathf.Lerp(_minZoom, _maxZoom, speedFactor);

        _currentZoom = Mathf.SmoothDamp(
            _currentZoom, targetZoom, ref _zoomVelocity,
            1f / _zoomDamping);
    }

    private Vector3 CalculateDesiredPosition()
    {
        Vector3 off = _offset;
        off.z = _currentZoom;
        return _target.position + _target.rotation * off + _currentLookAhead;
    }

    // ──────────────────────────────────────────────
    //  Obstacle Avoidance (simple raycast)
    // ──────────────────────────────────────────────
    private Vector3 CheckObstacles(Vector3 desired)
    {
        Vector3 dir = desired - _target.position;
        float   dist = dir.magnitude;

        if (Physics.Raycast(_target.position, dir.normalized, out RaycastHit hit,
                            dist, _obstacleMask))
        {
            float safeDistance = hit.distance - _minDistFromObstacle;
            return _target.position + dir.normalized * Mathf.Max(safeDistance, 1f);
        }

        return desired;
    }

    // ──────────────────────────────────────────────
    //  Camera Shake API
    // ──────────────────────────────────────────────
    public void Shake(float amplitude = 0.3f, float frequency = 20f, float duration = 0.3f)
    {
        _shakeAmplitude = amplitude;
        _shakeFrequency = frequency;
        _shakeTimer     = duration;
    }

    private void ApplyShake()
    {
        if (_shakeTimer <= 0f) return;

        _shakeTimer -= Time.deltaTime;
        float t = _shakeTimer > 0f ? _shakeTimer : 0f;
        Vector3 shake = new Vector3(
            Mathf.Sin(Time.time * _shakeFrequency)           * _shakeAmplitude * t,
            Mathf.Sin(Time.time * _shakeFrequency * 1.3f)    * _shakeAmplitude * t,
            0f);
        transform.position += shake;
    }
}
