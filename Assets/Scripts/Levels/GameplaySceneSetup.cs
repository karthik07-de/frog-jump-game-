using UnityEngine;

/// <summary>
/// Runtime bootstrap placed in the Gameplay scene.
/// Finds or creates all required manager instances and sets initial state.
/// </summary>
public class GameplaySceneSetup : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private Transform  _spawnPoint;

    [Header("Camera")]
    [SerializeField] private CameraController _cameraController;

    private void Awake()
    {
        // Ensure managers exist (they might be DontDestroyOnLoad from bootstrap)
        EnsureManagers();
    }

    private void Start()
    {
        SpawnPlayer();
        AudioManager.Instance?.PlayGameplayMusic();
        AudioManager.Instance?.PlayForestAmbient();
    }

    private void EnsureManagers()
    {
        if (GameManager.Instance == null)
            new GameObject("GameManager").AddComponent<GameManager>();

        if (LevelManager.Instance == null)
            new GameObject("LevelManager").AddComponent<LevelManager>();

        if (PlayerProgressManager.Instance == null)
            new GameObject("PlayerProgressManager").AddComponent<PlayerProgressManager>();
    }

    private void SpawnPlayer()
    {
        if (_playerPrefab == null) return;

        Vector3 pos = _spawnPoint != null ? _spawnPoint.position : Vector3.zero;
        var player  = Instantiate(_playerPrefab, pos, Quaternion.identity);

        // Point camera to player
        if (_cameraController != null)
        {
            // CameraController finds player automatically in its Start()
        }
    }
}
