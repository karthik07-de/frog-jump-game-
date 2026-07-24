using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Generic object pool manager.
/// Pools are keyed by prefab name for Inspector-friendliness.
/// </summary>
public class ObjectPoolManager : MonoBehaviour
{
    public static ObjectPoolManager Instance { get; private set; }

    [System.Serializable]
    public class PoolConfig
    {
        public string     Key;
        public GameObject Prefab;
        [Min(1)] public int  InitialSize = 5;
    }

    [SerializeField] private PoolConfig[] _pools;

    private readonly Dictionary<string, Queue<GameObject>> _poolDict
        = new Dictionary<string, Queue<GameObject>>();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        foreach (var cfg in _pools)
            CreatePool(cfg.Key, cfg.Prefab, cfg.InitialSize);
    }

    public void CreatePool(string key, GameObject prefab, int size)
    {
        if (_poolDict.ContainsKey(key)) return;
        var q = new Queue<GameObject>();
        for (int i = 0; i < size; i++)
        {
            var go = Instantiate(prefab, transform);
            go.SetActive(false);
            q.Enqueue(go);
        }
        _poolDict[key] = q;
    }

    public GameObject Spawn(string key, Vector3 pos, Quaternion rot)
    {
        if (!_poolDict.TryGetValue(key, out var pool))
        {
            Debug.LogWarning($"[Pool] Key '{key}' not found.");
            return null;
        }

        var go = pool.Dequeue();
        pool.Enqueue(go);

        go.transform.SetPositionAndRotation(pos, rot);
        go.SetActive(true);
        return go;
    }

    public void Despawn(string key, GameObject go)
    {
        go.SetActive(false);
    }
}
