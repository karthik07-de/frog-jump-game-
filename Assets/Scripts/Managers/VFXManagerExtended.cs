using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Phase 2 VFX extension. Adds new pooled VFX types without modifying VFXManager.cs.
/// Uses its own separate pool dictionary keyed by the Phase2VFXType enum.
/// 
/// Usage: Add alongside VFXManager on the PersistentManagers prefab.
/// </summary>
public class VFXManagerExtended : MonoBehaviour
{
    public static VFXManagerExtended Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Phase 2 VFX types
    // ──────────────────────────────────────────────
    public enum P2VFX
    {
        GemSparkle,         // Gem collection burst
        FireLoop,           // Continuous fire (looping)
        WaterSplash,        // Water impact
        LaserSparks,        // Laser hit sparks
        Explosion,          // Obstacle explosion
        MagicPortal,        // Teleport portal glow
        PortalTravel,       // Player passes through portal
        CloudDust,          // Wind puff
        IceCrack,           // Ice platform cracking
        MudSlide,           // Mud slowdown visual
        GravityPulse,       // Gravity zone indicator
        WindStream,         // Wind zone particles
        DoubleJumpTrail,    // Double jump trail burst
        BladeTrail,         // Rotating blade trail
        BridgeSplinter,     // Collapsing bridge debris
        CoinFloatText,      // "+1" floating text spawn point
        GemFloatText        // "+1 Gem" floating text
    }

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [System.Serializable]
    private struct VFXEntry
    {
        public P2VFX          Type;
        public ParticleSystem Prefab;
        [Min(1)] public int   PoolSize;
    }

    [SerializeField] private VFXEntry[] _entries;

    // ──────────────────────────────────────────────
    //  Pool
    // ──────────────────────────────────────────────
    private readonly Dictionary<P2VFX, Queue<ParticleSystem>> _pools
        = new Dictionary<P2VFX, Queue<ParticleSystem>>();

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        BuildPools();
    }

    private void BuildPools()
    {
        foreach (var e in _entries)
        {
            if (e.Prefab == null) continue;
            var q = new Queue<ParticleSystem>();
            for (int i = 0; i < e.PoolSize; i++)
            {
                var ps = Instantiate(e.Prefab, transform);
                ps.gameObject.SetActive(false);
                q.Enqueue(ps);
            }
            _pools[e.Type] = q;
        }
    }

    // ──────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────
    /// <summary>
    /// Play a one-shot VFX at world position. Returns the ParticleSystem
    /// so callers can parent or configure it before it plays.
    /// </summary>
    public ParticleSystem Play(P2VFX type, Vector3 pos, Quaternion rot = default,
                               Transform parent = null)
    {
        if (!_pools.TryGetValue(type, out var pool)) return null;

        var ps = pool.Dequeue();
        pool.Enqueue(ps);

        ps.transform.SetParent(parent);
        ps.transform.position = pos;
        ps.transform.rotation = rot == default ? Quaternion.identity : rot;
        ps.gameObject.SetActive(true);
        ps.Play();

        float duration = ps.main.duration + ps.main.startLifetime.constantMax;
        if (!ps.main.loop)
            StartCoroutine(Return(ps, duration, parent));

        return ps;
    }

    /// <summary>Play a looping VFX attached to a transform (e.g., fire on obstacle).</summary>
    public ParticleSystem PlayLooped(P2VFX type, Transform parent)
    {
        if (!_pools.TryGetValue(type, out var pool)) return null;

        var ps = pool.Dequeue();
        pool.Enqueue(ps);

        ps.transform.SetParent(parent);
        ps.transform.localPosition = Vector3.zero;
        ps.transform.localRotation = Quaternion.identity;
        ps.gameObject.SetActive(true);
        ps.Play();
        return ps;
    }

    public void Stop(ParticleSystem ps)
    {
        if (ps == null) return;
        ps.Stop();
        ps.transform.SetParent(transform);
        ps.gameObject.SetActive(false);
    }

    private IEnumerator Return(ParticleSystem ps, float delay, Transform originalParent)
    {
        yield return new WaitForSeconds(delay);
        ps.Stop();
        ps.transform.SetParent(transform);
        ps.gameObject.SetActive(false);
    }
}
