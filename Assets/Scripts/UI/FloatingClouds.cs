using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Spawns floating cloud sprites on the Main Menu background
/// and loops them across the screen from right to left.
/// </summary>
public class FloatingClouds : MonoBehaviour
{
    [System.Serializable]
    private struct CloudData
    {
        public RectTransform Cloud;
        public float         Speed;
        public float         ResetX;
        public float         StartX;
    }

    [Header("Setup")]
    [SerializeField] private RectTransform[]  _cloudTransforms;
    [SerializeField] private float            _minSpeed  = 20f;
    [SerializeField] private float            _maxSpeed  = 60f;
    [SerializeField] private float            _offscreenLeft  = -1200f;
    [SerializeField] private float            _offscreenRight =  1200f;

    private readonly List<CloudData> _clouds = new List<CloudData>();

    private void Start()
    {
        foreach (var rt in _cloudTransforms)
        {
            _clouds.Add(new CloudData
            {
                Cloud  = rt,
                Speed  = Random.Range(_minSpeed, _maxSpeed),
                ResetX = _offscreenRight,
                StartX = _offscreenLeft,
            });
        }
    }

    private void Update()
    {
        for (int i = 0; i < _clouds.Count; i++)
        {
            var data = _clouds[i];
            Vector2 pos = data.Cloud.anchoredPosition;
            pos.x -= data.Speed * Time.deltaTime;

            if (pos.x < _offscreenLeft)
                pos.x = _offscreenRight + Random.Range(0f, 200f);

            data.Cloud.anchoredPosition = pos;
            _clouds[i] = data;
        }
    }
}
