using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Coin pool manager. Spawns and recycles CoinPickup instances.
/// Replaces the old ObjectPoolManager coin logic with a dedicated, type-safe manager.
/// </summary>
public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Pool")]
    [SerializeField] private CoinPickupV2  _coinPrefab;
    [SerializeField] private int           _poolSize = 40;

    [Header("Patterns")]
    [SerializeField] private float _floatHeight = 1.0f;  // default spawn height above ground

    // ──────────────────────────────────────────────
    //  Pool
    // ──────────────────────────────────────────────
    private readonly Queue<CoinPickupV2> _pool = new Queue<CoinPickupV2>();

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        BuildPool();
    }

    private void BuildPool()
    {
        if (_coinPrefab == null) return;
        for (int i = 0; i < _poolSize; i++)
        {
            var c = Instantiate(_coinPrefab, transform);
            c.gameObject.SetActive(false);
            c.OnReturnToPool += ReturnToPool;
            _pool.Enqueue(c);
        }
    }

    // ──────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────
    /// <summary>Spawn a coin at a world position.</summary>
    public CoinPickupV2 SpawnCoin(Vector3 position, int value = 1)
    {
        if (_pool.Count == 0) return null;
        var coin = _pool.Dequeue();
        coin.transform.position = position + Vector3.up * _floatHeight;
        coin.gameObject.SetActive(true);
        coin.Initialize(value);
        return coin;
    }

    /// <summary>Spawn a line of coins from start to end with count coins.</summary>
    public void SpawnLine(Vector3 start, Vector3 end, int count, int value = 1)
    {
        for (int i = 0; i < count; i++)
        {
            float t = count > 1 ? (float)i / (count - 1) : 0f;
            SpawnCoin(Vector3.Lerp(start, end, t), value);
        }
    }

    /// <summary>Spawn coins in an arc shape.</summary>
    public void SpawnArc(Vector3 center, float radius, int count, int value = 1)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = (float)i / count * Mathf.PI * 2f;
            Vector3 pos = center + new Vector3(Mathf.Cos(angle) * radius, 0f,
                                               Mathf.Sin(angle) * radius);
            SpawnCoin(pos, value);
        }
    }

    private void ReturnToPool(CoinPickupV2 coin)
    {
        coin.gameObject.SetActive(false);
        _pool.Enqueue(coin);
    }
}
