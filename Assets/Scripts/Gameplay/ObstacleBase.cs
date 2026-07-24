using UnityEngine;

/// <summary>
/// Base class for all obstacles.
/// Derived classes override OnPlayerHit() for custom behavior.
/// </summary>
[RequireComponent(typeof(Collider))]
public abstract class ObstacleBase : MonoBehaviour
{
    [SerializeField] protected bool _isDeadly = true;

    private void OnCollisionEnter(Collision col)
    {
        if (!_isDeadly) return;
        if (col.gameObject.CompareTag("Player"))
            OnPlayerHit(col.gameObject.GetComponent<PlayerController>());
    }

    protected virtual void OnPlayerHit(PlayerController player)
    {
        player?.Die();
    }
}

// ──────────────────────────────────────────────────────────────
//  Concrete obstacle types
// ──────────────────────────────────────────────────────────────

/// <summary>Static rock / log obstacle.</summary>
public class StaticObstacle : ObstacleBase { }

/// <summary>Small spike obstacle – deadly on touch.</summary>
public class SpikeObstacle : ObstacleBase { }

/// <summary>
/// Rolling log obstacle that moves toward the player.
/// </summary>
public class RollingLog : ObstacleBase
{
    [Header("Roll")]
    [SerializeField] private float _rollSpeed = 3f;
    [SerializeField] private float _rollDistance = 10f;
    [SerializeField] private Vector3 _rollDirection = Vector3.back;

    private Vector3 _startPos;

    private void Start() => _startPos = transform.position;

    private void Update()
    {
        transform.position += _rollDirection * (_rollSpeed * Time.deltaTime);
        transform.Rotate(Vector3.right, _rollSpeed * 60f * Time.deltaTime, Space.World);

        if (Vector3.Distance(transform.position, _startPos) > _rollDistance)
            transform.position = _startPos;
    }
}
