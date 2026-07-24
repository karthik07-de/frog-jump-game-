using UnityEngine;

/// <summary>
/// Placed in the first scene (SplashScreen).
/// Instantiates the persistent manager prefab that holds all singleton managers.
/// The prefab is marked DontDestroyOnLoad so it lives across all scenes.
/// </summary>
public class PersistentManagersBootstrap : MonoBehaviour
{
    [SerializeField] private GameObject _managersPrefab;

    private static bool _initialized = false;

    private void Awake()
    {
        if (_initialized) return;
        _initialized = true;

        if (_managersPrefab != null)
        {
            var go = Instantiate(_managersPrefab);
            DontDestroyOnLoad(go);
        }
        else
        {
            // Fallback: create managers manually
            CreateManager<GameManager>("GameManager");
            CreateManager<LevelManager>("LevelManager");
            CreateManager<PlayerProgressManager>("PlayerProgressManager");
            CreateManager<AudioManager>("AudioManager");
            CreateManager<VFXManager>("VFXManager");
            CreateManager<ObjectPoolManager>("ObjectPoolManager");
            CreateManager<UITransitionManager>("UITransitionManager");
        }
    }

    private static T CreateManager<T>(string name) where T : MonoBehaviour
    {
        var go  = new GameObject(name);
        var mgr = go.AddComponent<T>();
        DontDestroyOnLoad(go);
        return mgr;
    }
}
