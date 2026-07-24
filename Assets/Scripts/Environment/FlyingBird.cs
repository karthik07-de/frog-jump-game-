using UnityEngine;

/// <summary>
/// Bird that flies in a gentle lazy arc across the level.
/// Pooled by EnvironmentAnimator. Wing flap driven by animation curve.
/// Resets to a random start position when it passes out of view.
/// </summary>
public class FlyingBird : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Flight")]
    [SerializeField] private float _speed         = 4f;
    [SerializeField] private float _altitudeBase  = 8f;
    [SerializeField] private float _waveAmp       = 1.5f;   // vertical wave amplitude
    [SerializeField] private float _waveFreq      = 0.4f;

    [Header("Wing Flap")]
    [SerializeField] private Transform _leftWing;
    [SerializeField] private Transform _rightWing;
    [SerializeField] private AnimationCurve _flapCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [SerializeField] private float _flapSpeed    = 3f;
    [SerializeField] private float _flapAngle    = 35f;

    [Header("Patrol")]
    [SerializeField] private float _resetDistanceAhead = 60f;
    [SerializeField] private float _resetDistanceBehind = 20f;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private Transform _player;
    private float     _flapTimer   = 0f;
    private float     _phaseOffset;
    private Quaternion _leftBaseRot;
    private Quaternion _rightBaseRot;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        var pc = FindObjectOfType<PlayerController>();
        if (pc) _player = pc.transform;

        _phaseOffset = Random.Range(0f, Mathf.PI * 2f);

        if (_leftWing)  _leftBaseRot  = _leftWing.localRotation;
        if (_rightWing) _rightBaseRot = _rightWing.localRotation;

        // Face direction of travel
        Vector3 dir = (Random.value > 0.5f ? Vector3.right : Vector3.left)
                      + Vector3.forward * 0.5f;
        transform.forward = dir.normalized;
    }

    private void Update()
    {
        // Fly forward
        transform.position += transform.forward * (_speed * Time.deltaTime);

        // Vertical wave
        float y = _altitudeBase + Mathf.Sin((Time.time + _phaseOffset) * _waveFreq
                                            * Mathf.PI * 2f) * _waveAmp;
        var pos = transform.position;
        pos.y = y;
        transform.position = pos;

        // Wing flap
        _flapTimer += Time.deltaTime * _flapSpeed;
        float flapT  = _flapCurve.Evaluate(Mathf.PingPong(_flapTimer, 1f));
        float angle  = Mathf.Lerp(-_flapAngle, _flapAngle, flapT);

        if (_leftWing)  _leftWing.localRotation  = _leftBaseRot  * Quaternion.Euler(angle, 0f, 0f);
        if (_rightWing) _rightWing.localRotation = _rightBaseRot * Quaternion.Euler(-angle, 0f, 0f);

        // Reset if behind player
        if (_player != null)
        {
            float dz = _player.position.z - transform.position.z;
            if (dz > _resetDistanceBehind)
                ResetAhead();
        }
    }

    private void ResetAhead()
    {
        if (_player == null) return;
        transform.position = new Vector3(
            Random.Range(-15f, 15f),
            _altitudeBase + Random.Range(-2f, 2f),
            _player.position.z + _resetDistanceAhead + Random.Range(0f, 30f));

        // Randomize facing
        float angle = Random.Range(-30f, 30f);
        transform.forward = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
    }
}
