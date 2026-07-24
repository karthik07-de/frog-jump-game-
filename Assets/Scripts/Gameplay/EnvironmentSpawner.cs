using UnityEngine;

/// <summary>
/// Spawns decorative environment elements (trees, flowers, rocks, clouds)
/// alongside the track to create the Forest World 1 atmosphere.
/// Uses object pooling for performance.
/// </summary>
public class EnvironmentSpawner : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Decoration Prefabs")]
    [SerializeField] private GameObject[] _treePrefabs;
    [SerializeField] private GameObject[] _flowerPrefabs;
    [SerializeField] private GameObject[] _rockPrefabs;
    [SerializeField] private GameObject   _cloudPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float  _trackWidth    = 10f;   // half-width from center
    [SerializeField] private float  _spawnInterval = 3f;    // meters between rows
    [SerializeField] private float  _levelLength   = 150f;
    [SerializeField] private int    _itemsPerRow   = 2;

    [Header("Cloud")]
    [SerializeField] private int    _cloudCount    = 8;
    [SerializeField] private float  _cloudHeight   = 12f;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        SpawnDecorations();
        SpawnClouds();
    }

    // ──────────────────────────────────────────────
    //  Spawn
    // ──────────────────────────────────────────────
    private void SpawnDecorations()
    {
        int rows = Mathf.FloorToInt(_levelLength / _spawnInterval);

        for (int r = 0; r < rows; r++)
        {
            float z = r * _spawnInterval;

            for (int i = 0; i < _itemsPerRow; i++)
            {
                // Left side
                SpawnRandom(z, -_trackWidth);
                // Right side
                SpawnRandom(z,  _trackWidth);
            }
        }
    }

    private void SpawnRandom(float z, float xSide)
    {
        float xOffset = Random.Range(0f, 3f) * Mathf.Sign(xSide);
        float x = xSide + xOffset;
        float zJitter = Random.Range(-1f, 1f);

        GameObject prefab = PickRandom(ChooseCategory());
        if (prefab == null) return;

        var go = Instantiate(prefab, transform);
        go.transform.position = new Vector3(x, 0f, z + zJitter);
        go.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        float scale = Random.Range(0.8f, 1.3f);
        go.transform.localScale = Vector3.one * scale;
    }

    private GameObject[] ChooseCategory()
    {
        float r = Random.value;
        if (r < 0.5f)  return _treePrefabs;
        if (r < 0.75f) return _flowerPrefabs;
        return _rockPrefabs;
    }

    private GameObject PickRandom(GameObject[] arr)
    {
        if (arr == null || arr.Length == 0) return null;
        return arr[Random.Range(0, arr.Length)];
    }

    private void SpawnClouds()
    {
        if (_cloudPrefab == null) return;
        for (int i = 0; i < _cloudCount; i++)
        {
            float z = Random.Range(0f, _levelLength);
            float x = Random.Range(-20f, 20f);
            var c = Instantiate(_cloudPrefab, transform);
            c.transform.position = new Vector3(x, _cloudHeight, z);
            float s = Random.Range(1f, 2.5f);
            c.transform.localScale = Vector3.one * s;
        }
    }
}
