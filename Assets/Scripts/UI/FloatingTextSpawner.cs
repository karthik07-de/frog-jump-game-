using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

/// <summary>
/// World-space floating text spawner.
/// Spawns "+1", "+Gem", score text, etc. above collectibles.
/// Pooled to avoid GC allocations.
/// 
/// Usage: place one instance in the Gameplay scene (or on PersistentManagers).
/// Call FloatingTextSpawner.Instance.Spawn("+1", position, Color.yellow);
/// </summary>
public class FloatingTextSpawner : MonoBehaviour
{
    public static FloatingTextSpawner Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Prefab")]
    [SerializeField] private FloatingTextItem _prefab;
    [SerializeField] private int              _poolSize = 16;

    [Header("Defaults")]
    [SerializeField] private float _defaultRiseSpeed  = 2.0f;
    [SerializeField] private float _defaultDuration   = 0.9f;
    [SerializeField] private float _defaultFontSize   = 4f;

    // ──────────────────────────────────────────────
    //  Pool
    // ──────────────────────────────────────────────
    private readonly Queue<FloatingTextItem> _pool = new Queue<FloatingTextItem>();

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Build();
    }

    private void Build()
    {
        if (_prefab == null) return;
        for (int i = 0; i < _poolSize; i++)
        {
            var item = Instantiate(_prefab, transform);
            item.gameObject.SetActive(false);
            item.OnExpired += ReturnToPool;
            _pool.Enqueue(item);
        }
    }

    // ──────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────
    public void Spawn(string text, Vector3 worldPos,
        Color? color     = null,
        float? fontSize  = null,
        float? duration  = null,
        float? riseSpeed = null)
    {
        if (_pool.Count == 0) return;

        var item = _pool.Dequeue();
        item.transform.position = worldPos;
        item.gameObject.SetActive(true);
        item.Play(
            text,
            color     ?? Color.white,
            fontSize  ?? _defaultFontSize,
            duration  ?? _defaultDuration,
            riseSpeed ?? _defaultRiseSpeed);
    }

    /// <summary>Convenience: "+1" coin popup.</summary>
    public void SpawnCoin(Vector3 pos) =>
        Spawn("+1", pos + Vector3.up * 0.4f, new Color(1f, 0.9f, 0.1f), 3.5f);

    /// <summary>Convenience: "+1 💎" gem popup.</summary>
    public void SpawnGem(Vector3 pos) =>
        Spawn("+1", pos + Vector3.up * 0.4f, new Color(0.4f, 0.6f, 1f), 3.8f);

    private void ReturnToPool(FloatingTextItem item)
    {
        item.gameObject.SetActive(false);
        _pool.Enqueue(item);
    }
}

// ──────────────────────────────────────────────────────────────
//  FloatingTextItem  —  lives on the same prefab as the TMP text
// ──────────────────────────────────────────────────────────────
public class FloatingTextItem : MonoBehaviour
{
    public event System.Action<FloatingTextItem> OnExpired;

    [SerializeField] private TextMeshPro _label;

    private Coroutine _routine;

    private void Awake()
    {
        if (_label == null) _label = GetComponent<TextMeshPro>();
    }

    public void Play(string text, Color color, float fontSize, float duration, float riseSpeed)
    {
        if (_label)
        {
            _label.text      = text;
            _label.color     = color;
            _label.fontSize  = fontSize;
        }

        if (_routine != null) StopCoroutine(_routine);
        _routine = StartCoroutine(Animate(duration, riseSpeed, color));
    }

    private IEnumerator Animate(float duration, float riseSpeed, Color baseColor)
    {
        float elapsed = 0f;
        Vector3 startPos = transform.position;
        Camera cam = Camera.main;

        while (elapsed < duration)
        {
            float t = elapsed / duration;

            // Rise
            transform.position = startPos + Vector3.up * (riseSpeed * elapsed);

            // Scale: pop up then shrink
            float scale = Mathf.Lerp(0f, 1.2f,
                Mathf.Clamp01(elapsed / (duration * 0.2f)));
            scale = Mathf.Lerp(scale, 0f,
                Mathf.Clamp01((elapsed - duration * 0.6f) / (duration * 0.4f)));
            transform.localScale = Vector3.one * scale;

            // Fade
            if (_label)
            {
                Color c = baseColor;
                c.a = Mathf.Lerp(1f, 0f, Mathf.Clamp01((elapsed - duration * 0.5f)
                                                         / (duration * 0.5f)));
                _label.color = c;
            }

            // Always face camera
            if (cam != null)
                transform.forward = cam.transform.forward;

            elapsed += Time.deltaTime;
            yield return null;
        }

        OnExpired?.Invoke(this);
    }
}
