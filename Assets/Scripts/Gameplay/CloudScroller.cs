using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Infinite-scrolling cloud system for the 3D gameplay world.
/// Clouds are reused from a small pool and reset behind the camera.
/// </summary>
public class CloudScroller : MonoBehaviour
{
    [System.Serializable]
    private struct CloudEntry
    {
        public Transform Cloud;
        public float      Speed;
        public float      SpawnX;
    }

    [Header("References")]
    [SerializeField] private Transform    _playerTransform;
    [SerializeField] private Transform[]  _cloudTransforms;

    [Header("Settings")]
    [SerializeField] private float _scrollSpeed    = 4f;
    [SerializeField] private float _resetDistance  = 80f;
    [SerializeField] private float _spawnDistance  = 40f;
    [SerializeField] private float _heightMin      = 8f;
    [SerializeField] private float _heightMax      = 14f;

    private readonly List<CloudEntry> _clouds = new List<CloudEntry>();

    private void Start()
    {
        if (_playerTransform == null)
        {
            var pc = FindObjectOfType<PlayerController>();
            if (pc) _playerTransform = pc.transform;
        }

        foreach (var t in _cloudTransforms)
        {
            _clouds.Add(new CloudEntry
            {
                Cloud  = t,
                Speed  = _scrollSpeed * Random.Range(0.8f, 1.2f),
                SpawnX = Random.Range(-20f, 20f)
            });
        }
    }

    private void Update()
    {
        if (_playerTransform == null) return;

        for (int i = 0; i < _clouds.Count; i++)
        {
            var entry = _clouds[i];
            // Move clouds backward relative to player forward direction
            entry.Cloud.position += Vector3.back * (entry.Speed * Time.deltaTime);

            // Reset if too far behind player
            float dz = _playerTransform.position.z - entry.Cloud.position.z;
            if (dz > _resetDistance)
            {
                entry.Cloud.position = new Vector3(
                    entry.SpawnX,
                    Random.Range(_heightMin, _heightMax),
                    _playerTransform.position.z + _spawnDistance + Random.Range(0f, 20f));
                entry.SpawnX = Random.Range(-20f, 20f);
            }

            _clouds[i] = entry;
        }
    }
}
