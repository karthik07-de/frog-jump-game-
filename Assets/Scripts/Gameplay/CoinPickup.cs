using System.Collections;
using UnityEngine;

/// <summary>
/// Floating rotating coin. Plays collect animation and returns to pool on pickup.
/// </summary>
public class CoinPickup : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Rotation")]
    [SerializeField] private float _rotationSpeed = 120f;

    [Header("Float")]
    [SerializeField] private float _floatAmplitude = 0.2f;
    [SerializeField] private float _floatFrequency = 1.5f;

    [Header("Collect")]
    [SerializeField] private float _collectAnimDuration = 0.3f;
    [SerializeField] private int   _coinValue = 1;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private Vector3  _originPos;
    private bool     _collected = false;
    private Renderer _renderer;
    private Collider _col;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        _renderer = GetComponentInChildren<Renderer>();
        _col      = GetComponent<Collider>();
    }

    private void OnEnable()
    {
        _originPos = transform.position;
        _collected = false;
        if (_renderer) _renderer.enabled = true;
        if (_col)      _col.enabled      = true;
    }

    private void Update()
    {
        if (_collected) return;

        // Rotate
        transform.Rotate(Vector3.up, _rotationSpeed * Time.deltaTime, Space.World);

        // Float
        float y = _originPos.y + Mathf.Sin(Time.time * _floatFrequency * Mathf.PI * 2f)
                  * _floatAmplitude;
        transform.position = new Vector3(transform.position.x, y, transform.position.z);
    }

    // ──────────────────────────────────────────────
    //  Collect
    // ──────────────────────────────────────────────
    public void Collect()
    {
        if (_collected) return;
        _collected = true;

        GameManager.Instance?.AddCoin(_coinValue);
        AudioManager.Instance?.PlayCoin();
        VFXManager.Instance?.Play(VFXManager.VFXType.CoinSparkle, transform.position);

        // Hide collider immediately, animate then disable
        if (_col) _col.enabled = false;
        StartCoroutine(CollectAnim());
    }

    private IEnumerator CollectAnim()
    {
        float t = 0f;
        Vector3 startPos   = transform.position;
        Vector3 startScale = transform.localScale;

        while (t < _collectAnimDuration)
        {
            float p = t / _collectAnimDuration;
            transform.position   = startPos + Vector3.up * (p * 1.5f);
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, p);
            t += Time.deltaTime;
            yield return null;
        }

        // Return to pool
        ObjectPoolManager.Instance?.Despawn("Coin", gameObject);
        gameObject.SetActive(false);
    }
}
