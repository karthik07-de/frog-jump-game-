using UnityEngine;

/// <summary>
/// Platform that oscillates between two local-space waypoints.
/// Carries the player smoothly using velocity-based movement.
/// </summary>
public class MovingPlatform : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    public enum MoveAxis { X, Y, Z }

    [Header("Movement")]
    [SerializeField] private MoveAxis _axis      = MoveAxis.X;
    [SerializeField] private float    _distance  = 3f;
    [SerializeField] private float    _speed     = 2f;
    [SerializeField] private bool     _pingPong  = true;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private Vector3 _startPos;
    private float   _travelTime;
    private float   _timer;
    private int     _direction = 1;

    private void Start()
    {
        _startPos   = transform.position;
        _travelTime = _distance / _speed;
    }

    private void Update()
    {
        _timer += Time.deltaTime * _direction;

        if (_pingPong)
        {
            if (_timer >= _travelTime) { _timer = _travelTime; _direction = -1; }
            if (_timer <= 0f)          { _timer = 0f;          _direction =  1; }
        }
        else
        {
            _timer = Mathf.Repeat(_timer, _travelTime);
        }

        float t   = _timer / _travelTime;
        float sin = Mathf.Sin(t * Mathf.PI); // smooth easing via sine
        Vector3 move = _axis switch
        {
            MoveAxis.X => new Vector3(_distance * sin, 0f, 0f),
            MoveAxis.Y => new Vector3(0f, _distance * sin, 0f),
            MoveAxis.Z => new Vector3(0f, 0f, _distance * sin),
            _           => Vector3.zero
        };

        transform.position = _startPos + move;
    }

    // ──────────────────────────────────────────────
    //  Carry player on top
    // ──────────────────────────────────────────────
    private void OnCollisionStay(Collision col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            // Move player with platform delta this frame
            col.transform.position += GetDelta();
        }
    }

    private Vector3 _prevPos;
    private Vector3 GetDelta()
    {
        Vector3 delta = transform.position - _prevPos;
        _prevPos      = transform.position;
        return delta;
    }

    private void LateUpdate() => _prevPos = transform.position;
}
