using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UI particle background — spawns and animates floating particles
/// directly in Screen Space Overlay canvas (no 3D ParticleSystem needed).
/// Used on Main Menu and Shop for a premium feel.
/// </summary>
public class ParticleBackground : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Particles")]
    [SerializeField] private int         _count          = 40;
    [SerializeField] private Sprite[]    _sprites;
    [SerializeField] private float       _minSize        = 8f;
    [SerializeField] private float       _maxSize        = 28f;

    [Header("Colors")]
    [SerializeField] private Color       _colorA         = new Color(1f, 0.85f, 0.2f, 0.4f);
    [SerializeField] private Color       _colorB         = new Color(0.4f, 0.7f, 1f, 0.3f);

    [Header("Movement")]
    [SerializeField] private float       _minSpeed       = 20f;
    [SerializeField] private float       _maxSpeed       = 60f;
    [SerializeField] private float       _rotatMinSpeed  = 10f;
    [SerializeField] private float       _rotatMaxSpeed  = 40f;

    // ──────────────────────────────────────────────
    //  Particle data (struct, avoids allocations)
    // ──────────────────────────────────────────────
    private struct Particle
    {
        public RectTransform Rect;
        public Image         Img;
        public Vector2       Velocity;
        public float         RotateSpeed;
        public float         AlphaPhase;
        public float         AlphaSpeed;
        public Color         BaseColor;
    }

    private readonly List<Particle> _particles = new List<Particle>();
    private RectTransform _canvasRect;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        _canvasRect = GetComponentInParent<Canvas>()?.GetComponent<RectTransform>();
        Spawn();
    }

    // ──────────────────────────────────────────────
    //  Spawn
    // ──────────────────────────────────────────────
    private void Spawn()
    {
        if (_sprites == null || _sprites.Length == 0) return;

        for (int i = 0; i < _count; i++)
        {
            var go   = new GameObject($"BgParticle_{i}", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);

            var rt  = go.GetComponent<RectTransform>();
            var img = go.GetComponent<Image>();

            float size = Random.Range(_minSize, _maxSize);
            rt.sizeDelta = Vector2.one * size;
            rt.anchoredPosition = RandomScreenPos();

            img.sprite          = _sprites[Random.Range(0, _sprites.Length)];
            img.raycastTarget   = false;

            Color c = Color.Lerp(_colorA, _colorB, Random.value);
            img.color = c;

            Vector2 dir = Random.insideUnitCircle.normalized;
            _particles.Add(new Particle
            {
                Rect        = rt,
                Img         = img,
                Velocity    = dir * Random.Range(_minSpeed, _maxSpeed),
                RotateSpeed = Random.Range(_rotatMinSpeed, _rotatMaxSpeed)
                              * (Random.value > 0.5f ? 1f : -1f),
                AlphaPhase  = Random.Range(0f, Mathf.PI * 2f),
                AlphaSpeed  = Random.Range(0.5f, 1.5f),
                BaseColor   = c
            });
        }
    }

    // ──────────────────────────────────────────────
    //  Update
    // ──────────────────────────────────────────────
    private void Update()
    {
        if (_canvasRect == null) return;
        Vector2 canvasSize = _canvasRect.sizeDelta;

        for (int i = 0; i < _particles.Count; i++)
        {
            var p = _particles[i];
            if (p.Rect == null) continue;

            // Move
            p.Rect.anchoredPosition += p.Velocity * Time.unscaledDeltaTime;

            // Rotate
            p.Rect.Rotate(0f, 0f, p.RotateSpeed * Time.unscaledDeltaTime);

            // Alpha pulse
            float alpha = p.BaseColor.a
                * (0.6f + Mathf.Sin(Time.unscaledTime * p.AlphaSpeed + p.AlphaPhase) * 0.4f);
            var c = p.BaseColor;
            c.a = alpha;
            p.Img.color = c;

            // Wrap around screen
            Vector2 pos = p.Rect.anchoredPosition;
            float hw = canvasSize.x * 0.5f + 30f;
            float hh = canvasSize.y * 0.5f + 30f;
            if (pos.x >  hw) pos.x = -hw;
            if (pos.x < -hw) pos.x =  hw;
            if (pos.y >  hh) pos.y = -hh;
            if (pos.y < -hh) pos.y =  hh;
            p.Rect.anchoredPosition = pos;

            _particles[i] = p;
        }
    }

    // ──────────────────────────────────────────────
    //  Helpers
    // ──────────────────────────────────────────────
    private Vector2 RandomScreenPos()
    {
        if (_canvasRect == null) return Vector2.zero;
        float hw = _canvasRect.sizeDelta.x * 0.5f;
        float hh = _canvasRect.sizeDelta.y * 0.5f;
        return new Vector2(Random.Range(-hw, hw), Random.Range(-hh, hh));
    }
}
