using UnityEngine;

/// <summary>
/// Butterfly that flutters near flowers in a figure-8 / random wandering pattern.
/// Wing flap via simple transform rotation on left/right wing children.
/// </summary>
public class Butterfly : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Wings")]
    [SerializeField] private Transform _leftWing;
    [SerializeField] private Transform _rightWing;
    [SerializeField] private float     _flapSpeed   = 8f;
    [SerializeField] private float     _flapAngle   = 50f;

    [Header("Wander")]
    [SerializeField] private float _wanderRadius   = 3f;
    [SerializeField] private float _moveSpeed      = 1.5f;
    [SerializeField] private float _waypointDelay  = 1.5f;
    [SerializeField] private float _hoverHeight    = 1f;
    [SerializeField] private float _heightVariance = 0.5f;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private Vector3   _homePos;
    private Vector3   _targetPos;
    private float     _waypointTimer = 0f;
    private Quaternion _lwBase, _rwBase;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        _homePos   = transform.position;
        _targetPos = PickTarget();
        if (_leftWing)  _lwBase = _leftWing.localRotation;
        if (_rightWing) _rwBase = _rightWing.localRotation;
    }

    private void Update()
    {
        // Move toward target
        transform.position = Vector3.MoveTowards(transform.position, _targetPos,
            _moveSpeed * Time.deltaTime);

        // Face direction of travel
        Vector3 dir = (_targetPos - transform.position);
        if (dir.sqrMagnitude > 0.01f)
            transform.forward = Vector3.Lerp(transform.forward,
                new Vector3(dir.x, 0f, dir.z).normalized, Time.deltaTime * 4f);

        // Pick new target when close
        _waypointTimer -= Time.deltaTime;
        if (Vector3.Distance(transform.position, _targetPos) < 0.2f
            || _waypointTimer <= 0f)
        {
            _targetPos    = PickTarget();
            _waypointTimer = _waypointDelay + Random.Range(0f, 1f);
        }

        // Wing flap
        float angle = Mathf.Sin(Time.time * _flapSpeed) * _flapAngle;
        if (_leftWing)  _leftWing.localRotation  = _lwBase * Quaternion.Euler(0f, angle, 0f);
        if (_rightWing) _rightWing.localRotation = _rwBase * Quaternion.Euler(0f, -angle, 0f);
    }

    private Vector3 PickTarget()
    {
        Vector2 r2 = Random.insideUnitCircle * _wanderRadius;
        return _homePos + new Vector3(r2.x, _hoverHeight + Random.Range(0f, _heightVariance), r2.y);
    }
}
