using System.Collections;
using UnityEngine;

/// <summary>
/// Phase 2 camera — extends the Phase 1 CameraController concept with:
///   • Perlin-noise trauma shake (not simple sine — feels cinematic)
///   • Victory cinematic mode  (pull back + slight orbit)
///   • Game-over death freeze + slow zoom-in
///   • Smooth state machine: Follow / Victory / Death / Cutscene
///   • Field-of-view pulse on sprint
///
/// Attach this INSTEAD of CameraController (or disable CameraController
/// and enable this one — same Shake() API so obstacle code works with both).
/// </summary>
public class CameraControllerV2 : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Target")]
    [SerializeField] private Transform _target;

    [Header("Follow Offset")]
    [SerializeField] private Vector3 _offset          = new Vector3(0f, 5f, -8f);
    [SerializeField] private float   _minZoom         = -6f;
    [SerializeField] private float   _maxZoom         = -12f;

    [Header("Smoothing")]
    [SerializeField] private float _posDamping        = 6f;
    [SerializeField] private float _rotDamping        = 5f;
    [SerializeField] private float _zoomDamping       = 3f;

    [Header("Look Ahead")]
    [SerializeField] private float _lookAheadDist     = 3f;
    [SerializeField] private float _lookAheadDamping  = 3f;

    [Header("FOV")]
    [SerializeField] private Camera _cam;
    [SerializeField] private float  _normalFOV        = 60f;
    [SerializeField] private float  _sprintFOV        = 68f;
    [SerializeField] private float  _fovDamping       = 4f;
    [SerializeField] private float  _sprintSpeedThresh = 8f;

    [Header("Obstacle Avoidance")]
    [SerializeField] private LayerMask _obstacleMask;
    [SerializeField] private float     _minCamDist    = 0.5f;

    [Header("Victory Cam")]
    [SerializeField] private float _victoryPullBack   = 4f;    // extra Z offset
    [SerializeField] private float _victoryOrbitSpeed = 15f;   // deg/s orbit around player
    [SerializeField] private float _victoryFOV        = 55f;
    [SerializeField] private float _victoryBlendTime  = 1.2f;

    [Header("Death Cam")]
    [SerializeField] private float _deathZoomIn       = 2f;    // units to move toward player
    [SerializeField] private float _deathSlowTime     = 0.4f;  // timescale target
    [SerializeField] private float _deathBlendTime    = 0.8f;

    // ──────────────────────────────────────────────
    //  Shake  (trauma system — Squirrel Eiserloh method)
    // ──────────────────────────────────────────────
    [Header("Shake")]
    [SerializeField] private float _traumaDecay       = 1.8f;   // trauma units/sec
    [SerializeField] private float _maxShakePos       = 0.4f;
    [SerializeField] private float _maxShakeRot       = 4f;
    [SerializeField] private float _shakeFrequency    = 25f;

    private float   _trauma        = 0f;   // 0..1
    private float   _seedX, _seedY, _seedZ, _seedRX, _seedRY;

    // ──────────────────────────────────────────────
    //  State machine
    // ──────────────────────────────────────────────
    private enum CamState { Follow, Victory, Death }
    private CamState _state = CamState.Follow;

    // ──────────────────────────────────────────────
    //  Runtime state
    // ──────────────────────────────────────────────
    private Vector3 _currentVelocity;
    private Vector3 _lookAheadVel;
    private Vector3 _currentLookAhead;
    private float   _currentZoom;
    private float   _zoomVel;
    private float   _currentFOV;
    private float   _fovVel;

    private Vector3    _victoryAnchor;
    private float      _victoryOrbitAngle;
    private Coroutine  _stateRoutine;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        // Random Perlin seed offsets so multiple cameras don't shake identically
        _seedX  = Random.Range(0f, 100f);
        _seedY  = Random.Range(0f, 100f);
        _seedZ  = Random.Range(0f, 100f);
        _seedRX = Random.Range(0f, 100f);
        _seedRY = Random.Range(0f, 100f);

        if (_cam == null) _cam = GetComponent<Camera>();
        if (_cam != null) _currentFOV = _cam.fieldOfView;
    }

    private void Start()
    {
        if (_target == null)
        {
            var pc = FindObjectOfType<PlayerController>();
            if (pc != null) _target = pc.transform;
        }

        _currentZoom = _offset.z;
        if (_cam) _cam.fieldOfView = _normalFOV;

        // Subscribe to game state changes
        GameManager.OnGameStateChanged.AddListener(OnGameStateChanged);
    }

    private void OnDestroy()
    {
        GameManager.OnGameStateChanged.RemoveListener(OnGameStateChanged);
    }

    // ──────────────────────────────────────────────
    //  LateUpdate — runs after all gameplay logic
    // ──────────────────────────────────────────────
    private void LateUpdate()
    {
        if (_target == null) return;

        switch (_state)
        {
            case CamState.Follow:  UpdateFollow();  break;
            case CamState.Victory: UpdateVictory(); break;
            case CamState.Death:   UpdateDeath();   break;
        }

        ApplyTraumaShake();
        DecayTrauma();
        UpdateFOV();
    }

    // ──────────────────────────────────────────────
    //  Follow mode
    // ──────────────────────────────────────────────
    private void UpdateFollow()
    {
        UpdateLookAhead();
        UpdateZoom();
        UpdatePosition();
        UpdateRotation();
    }

    private void UpdateLookAhead()
    {
        Vector3 ahead = _target.forward * _lookAheadDist;
        _currentLookAhead = Vector3.SmoothDamp(_currentLookAhead, ahead,
            ref _lookAheadVel, 1f / _lookAheadDamping);
    }

    private void UpdateZoom()
    {
        var pc = _target.GetComponent<PlayerController>();
        float spd = pc != null ? pc.Velocity.magnitude : 0f;
        float targetZ = Mathf.Lerp(_minZoom, _maxZoom, Mathf.Clamp01(spd / 15f));
        _currentZoom = Mathf.SmoothDamp(_currentZoom, targetZ, ref _zoomVel,
            1f / _zoomDamping);
    }

    private void UpdatePosition()
    {
        Vector3 desired = DesiredFollowPos();
        desired = AvoidObstacles(desired);
        transform.position = Vector3.SmoothDamp(transform.position, desired,
            ref _currentVelocity, 1f / _posDamping);
    }

    private void UpdateRotation()
    {
        Vector3 look = _target.position + _currentLookAhead;
        Vector3 dir  = (look - transform.position).normalized;
        if (dir == Vector3.zero) return;
        Quaternion desired = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, desired,
            Time.deltaTime * _rotDamping);
    }

    private Vector3 DesiredFollowPos()
    {
        Vector3 off = _offset;
        off.z = _currentZoom;
        return _target.position + _target.rotation * off + _currentLookAhead;
    }

    // ──────────────────────────────────────────────
    //  Victory mode
    // ──────────────────────────────────────────────
    private void UpdateVictory()
    {
        _victoryOrbitAngle += _victoryOrbitSpeed * Time.unscaledDeltaTime;

        float rad = Mathf.Abs(_currentZoom) + _victoryPullBack;
        float x   = Mathf.Sin(_victoryOrbitAngle * Mathf.Deg2Rad) * rad;
        float z   = Mathf.Cos(_victoryOrbitAngle * Mathf.Deg2Rad) * rad;

        Vector3 desired = _victoryAnchor + new Vector3(x, _offset.y * 1.3f, -z);
        transform.position = Vector3.SmoothDamp(transform.position, desired,
            ref _currentVelocity, 0.3f);

        Quaternion desired2 = Quaternion.LookRotation(
            (_victoryAnchor + Vector3.up * 0.5f - transform.position).normalized);
        transform.rotation = Quaternion.Slerp(transform.rotation, desired2,
            Time.unscaledDeltaTime * _rotDamping);
    }

    // ──────────────────────────────────────────────
    //  Death mode
    // ──────────────────────────────────────────────
    private void UpdateDeath()
    {
        Vector3 desired = DesiredFollowPos() + transform.forward * _deathZoomIn;
        transform.position = Vector3.SmoothDamp(transform.position, desired,
            ref _currentVelocity, 1f / (_posDamping * 0.5f));
        UpdateRotation();
    }

    // ──────────────────────────────────────────────
    //  Obstacle avoidance
    // ──────────────────────────────────────────────
    private Vector3 AvoidObstacles(Vector3 desired)
    {
        Vector3 dir  = desired - _target.position;
        float   dist = dir.magnitude;
        if (Physics.Raycast(_target.position, dir.normalized, out RaycastHit hit,
                            dist, _obstacleMask))
        {
            return _target.position + dir.normalized *
                   Mathf.Max(hit.distance - _minCamDist, 1f);
        }
        return desired;
    }

    // ──────────────────────────────────────────────
    //  FOV
    // ──────────────────────────────────────────────
    private void UpdateFOV()
    {
        if (_cam == null) return;
        var pc = _target?.GetComponent<PlayerController>();
        float speed = pc != null ? pc.Velocity.magnitude : 0f;
        float targetFOV = _state == CamState.Victory ? _victoryFOV
                        : speed >= _sprintSpeedThresh ? _sprintFOV
                        : _normalFOV;

        _currentFOV = Mathf.SmoothDamp(_currentFOV, targetFOV, ref _fovVel,
            1f / _fovDamping);
        _cam.fieldOfView = _currentFOV;
    }

    // ──────────────────────────────────────────────
    //  Trauma shake  (Perlin noise based)
    // ──────────────────────────────────────────────
    /// <summary>
    /// Add camera trauma (0..1). Trauma is squared for shake intensity,
    /// giving a natural feel. Multiple calls stack additively up to 1.
    /// </summary>
    public void AddTrauma(float amount)
    {
        _trauma = Mathf.Clamp01(_trauma + amount);
    }

    /// <summary>Legacy API — converts amplitude/dur to trauma units.</summary>
    public void Shake(float amplitude = 0.3f, float frequency = 20f, float duration = 0.3f)
    {
        AddTrauma(amplitude * 0.8f);
    }

    private void ApplyTraumaShake()
    {
        if (_trauma <= 0f) return;

        float shake = _trauma * _trauma;   // squared = non-linear feel
        float t     = Time.time * _shakeFrequency;

        Vector3 posOffset = new Vector3(
            (Mathf.PerlinNoise(_seedX, t) * 2f - 1f) * _maxShakePos * shake,
            (Mathf.PerlinNoise(_seedY, t) * 2f - 1f) * _maxShakePos * shake,
            (Mathf.PerlinNoise(_seedZ, t) * 2f - 1f) * _maxShakePos * shake * 0.5f);

        Quaternion rotOffset = Quaternion.Euler(
            (Mathf.PerlinNoise(_seedRX, t) * 2f - 1f) * _maxShakeRot * shake,
            (Mathf.PerlinNoise(_seedRY, t) * 2f - 1f) * _maxShakeRot * shake,
            0f);

        transform.position  += posOffset;
        transform.rotation  *= rotOffset;
    }

    private void DecayTrauma()
    {
        _trauma = Mathf.Max(0f, _trauma - _traumaDecay * Time.deltaTime);
    }

    // ──────────────────────────────────────────────
    //  Game state listener
    // ──────────────────────────────────────────────
    private void OnGameStateChanged(GameManager.GameState state)
    {
        if (_stateRoutine != null) StopCoroutine(_stateRoutine);

        switch (state)
        {
            case GameManager.GameState.LevelComplete:
                _stateRoutine = StartCoroutine(EnterVictory());
                break;

            case GameManager.GameState.GameOver:
                _stateRoutine = StartCoroutine(EnterDeath());
                break;

            case GameManager.GameState.Playing:
                _state = CamState.Follow;
                if (_cam) _cam.fieldOfView = _normalFOV;
                break;
        }
    }

    private IEnumerator EnterVictory()
    {
        _victoryAnchor     = _target.position;
        _victoryOrbitAngle = 0f;

        float elapsed = 0f;
        while (elapsed < _victoryBlendTime)
        {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        _state = CamState.Victory;
    }

    private IEnumerator EnterDeath()
    {
        AddTrauma(0.7f);

        // Slow motion effect
        float elapsed = 0f;
        while (elapsed < _deathBlendTime)
        {
            Time.timeScale = Mathf.Lerp(1f, _deathSlowTime, elapsed / _deathBlendTime);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        _state = CamState.Death;
    }
}
