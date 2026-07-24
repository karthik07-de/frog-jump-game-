using System.Collections;
using UnityEngine;

/// <summary>
/// Spawns the level geometry and manages level-specific logic at runtime.
/// One LevelController per Gameplay scene.
/// </summary>
public class LevelController : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Spawn Root")]
    [SerializeField] private Transform _levelRoot;

    [Header("Fallback Prefabs (if no LevelData segments)")]
    [SerializeField] private GameObject[] _segmentPrefabs;

    // ──────────────────────────────────────────────
    //  Runtime
    // ──────────────────────────────────────────────
    private LevelData _data;
    public float LevelLength { get; private set; } = 100f;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private IEnumerator Start()
    {
        // Wait one frame so LevelManager is ready
        yield return null;

        _data = LevelManager.Instance?.CurrentLevel;
        if (_data != null) LevelLength = _data.LevelLength;

        SpawnLevel();

        // Short delay then signal gameplay start
        yield return new WaitForSeconds(0.1f);
        GameManager.Instance?.SetState(GameManager.GameState.Playing);
    }

    // ──────────────────────────────────────────────
    //  Level Assembly
    // ──────────────────────────────────────────────
    private void SpawnLevel()
    {
        if (_data?.Layout?.Segments == null || _data.Layout.Segments.Length == 0)
        {
            SpawnFallback();
            return;
        }

        foreach (var seg in _data.Layout.Segments)
        {
            if (string.IsNullOrEmpty(seg.SegmentPrefabKey)) continue;
            ObjectPoolManager.Instance?.Spawn(
                seg.SegmentPrefabKey, seg.Position, seg.Rotation);
        }
    }

    private void SpawnFallback()
    {
        // Simple straight track fallback
        if (_segmentPrefabs == null) return;
        float z = 0f;
        foreach (var prefab in _segmentPrefabs)
        {
            var go = Instantiate(prefab, new Vector3(0f, 0f, z),
                                 Quaternion.identity, _levelRoot);
            var bounds = GetBounds(go);
            z += bounds.size.z > 0f ? bounds.size.z : 10f;
        }
    }

    private Bounds GetBounds(GameObject go)
    {
        var renderers = go.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
        var b = renderers[0].bounds;
        foreach (var r in renderers) b.Encapsulate(r.bounds);
        return b;
    }
}
