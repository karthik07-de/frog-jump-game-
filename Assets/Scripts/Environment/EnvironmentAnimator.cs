using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central scene-level environment animator.
/// Spawns and manages: flying birds, butterflies, floating particles (pollen/dust).
/// Owns the bird and butterfly pools for reuse across a long level.
/// </summary>
public class EnvironmentAnimator : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Birds")]
    [SerializeField] private FlyingBird  _birdPrefab;
    [SerializeField] private int         _birdCount     = 6;

    [Header("Butterflies")]
    [SerializeField] private Butterfly   _butterflyPrefab;
    [SerializeField] private int         _butterflyCount = 8;
    [SerializeField] private float       _butterflySpawnRadius = 15f;

    [Header("Floating Dust / Pollen")]
    [SerializeField] private ParticleSystem _pollenPS;   // looping ambient pollen

    [Header("Wind Puffs")]
    [SerializeField] private float _windPuffInterval = 5f;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private readonly List<FlyingBird> _birds        = new List<FlyingBird>();
    private readonly List<Butterfly>  _butterflies  = new List<Butterfly>();
    private float                     _windPuffTimer = 0f;
    private Transform                 _playerTransform;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        var pc = FindObjectOfType<PlayerController>();
        if (pc) _playerTransform = pc.transform;

        SpawnBirds();
        SpawnButterflies();

        if (_pollenPS != null && !_pollenPS.isPlaying)
            _pollenPS.Play();
    }

    private void Update()
    {
        // Occasional wind puff cloud VFX near player
        _windPuffTimer -= Time.deltaTime;
        if (_windPuffTimer <= 0f)
        {
            _windPuffTimer = _windPuffInterval + Random.Range(-1f, 2f);

            if (_playerTransform != null)
            {
                Vector3 puffPos = _playerTransform.position
                    + new Vector3(Random.Range(-8f, 8f), Random.Range(0.5f, 2f),
                                  Random.Range(-5f, 10f));
                VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.CloudDust, puffPos);
            }
        }
    }

    // ──────────────────────────────────────────────
    //  Spawn
    // ──────────────────────────────────────────────
    private void SpawnBirds()
    {
        if (_birdPrefab == null) return;
        for (int i = 0; i < _birdCount; i++)
        {
            Vector3 pos = new Vector3(
                Random.Range(-20f, 20f),
                Random.Range(7f, 14f),
                Random.Range(0f, 80f));
            var b = Instantiate(_birdPrefab, pos, Quaternion.identity, transform);
            _birds.Add(b);
        }
    }

    private void SpawnButterflies()
    {
        if (_butterflyPrefab == null) return;
        for (int i = 0; i < _butterflyCount; i++)
        {
            Vector3 pos = new Vector3(
                Random.Range(-_butterflySpawnRadius, _butterflySpawnRadius),
                Random.Range(0.3f, 1.5f),
                Random.Range(0f, 50f));
            Instantiate(_butterflyPrefab, pos, Quaternion.identity, transform);
        }
    }
}
