using UnityEngine;

/// <summary>
/// ScriptableObject that maps prefab keys to GameObjects.
/// Used by LevelController and ObjectPoolManager to know which
/// prefab to instantiate for each segment key.
/// </summary>
[CreateAssetMenu(menuName = "JumpChain/Segment Library", fileName = "SegmentLibrary")]
public class SegmentLibrary : ScriptableObject
{
    [System.Serializable]
    public struct Entry
    {
        public string      Key;
        public GameObject  Prefab;
        [Min(1)] public int PoolSize;
    }

    [SerializeField] private Entry[] _entries;
    public Entry[] Entries => _entries;
}
