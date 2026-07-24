using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Object-pooled VFX spawning system.
/// All particle systems must be registered before play.
/// </summary>
public class VFXManager : MonoBehaviour
{
    public static VFXManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  VFX Types
    // ──────────────────────────────────────────────
    public enum VFXType
    {
        JumpDust,
        LandingDust,
        CoinSparkle,
        VictoryConfetti,
        PlayerTrail
    }

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [System.Serializable]
    private struct VFXEntry
    {
        public VFXType       Type;
        public ParticleSystem Prefab;
        [Min(1)] public int  PoolSize;
    }

    [SerializeField] private VFXEntry[] _entries;

    // ──────────────────────────────────────────────
    //  Pool
    // ──────────────────────────────────────────────
    private readonly Dictionary<VFXType, Queue<ParticleSystem>> _pools
        = new Dictionary<VFXType, Queue<ParticleSystem>>();

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        BuildPools();
    }

    private void BuildPools()
    {
        foreach (var entry in _entries)
        {
            if (entry.Prefab == null) continue;
            var q = new Queue<ParticleSystem>();
            for (int i = 0; i < entry.PoolSize; i++)
            {
                var ps = Instantiate(entry.Prefab, transform);
                ps.gameObject.SetActive(false);
                q.Enqueue(ps);
            }
            _pools[entry.Type] = q;
        }
    }

    // ──────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────
    /// <summary>Spawn a VFX at world position. Automatically returns to pool.</summary>
    public void Play(VFXType type, Vector3 worldPos, Quaternion rotation = default)
    {
        if (!_pools.TryGetValue(type, out var pool)) return;

        var ps = pool.Dequeue();
        pool.Enqueue(ps);

        ps.transform.position = worldPos;
        ps.transform.rotation = rotation == default ? Quaternion.identity : rotation;
        ps.gameObject.SetActive(true);
        ps.Play();

        // Auto-disable after duration
        StartCoroutine(ReturnAfterDuration(ps, ps.main.duration + ps.main.startLifetime.constantMax));
    }

    private System.Collections.IEnumerator ReturnAfterDuration(ParticleSystem ps, float delay)
    {
        yield return new WaitForSeconds(delay);
        ps.Stop();
        ps.gameObject.SetActive(false);
    }
}
