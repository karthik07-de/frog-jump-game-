using System.Collections;
using UnityEngine;

/// <summary>
/// Spring pad — launches the player with high vertical force and plays
/// a satisfying boing animation + bounce VFX. Extends existing JumpPad logic.
/// </summary>
public class SpringPad : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Launch")]
    [SerializeField] private float _launchForce    = 22f;
    [SerializeField] private float _cooldown       = 0.6f;

    [Header("Compression Animation")]
    [SerializeField] private Transform _springVisual;
    [SerializeField] private float     _compressScale   = 0.4f;
    [SerializeField] private float     _compressDuration = 0.08f;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private float _lastTriggerTime = -999f;
    private Vector3 _visualOriginalScale;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (_springVisual != null)
            _visualOriginalScale = _springVisual.localScale;
        GetComponent<Collider>().isTrigger = true;
    }

    // ──────────────────────────────────────────────
    //  Trigger
    // ──────────────────────────────────────────────
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (Time.time - _lastTriggerTime < _cooldown) return;
        _lastTriggerTime = Time.time;

        var player = other.GetComponent<PlayerController>();
        if (player == null) return;

        // Launch
        player.ApplyJumpForce(_launchForce);
        AudioManagerExtended.Instance?.PlaySpringBoing();
        VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.CloudDust,
            transform.position + Vector3.up * 0.1f);

        // Bounce animation
        if (_springVisual != null)
            StartCoroutine(BounceAnim());
    }

    // ──────────────────────────────────────────────
    //  Animation
    // ──────────────────────────────────────────────
    private IEnumerator BounceAnim()
    {
        // Compress
        float elapsed = 0f;
        Vector3 compressedScale = new Vector3(
            _visualOriginalScale.x * 1.3f,
            _visualOriginalScale.y * _compressScale,
            _visualOriginalScale.z * 1.3f);

        while (elapsed < _compressDuration)
        {
            _springVisual.localScale = Vector3.Lerp(
                _visualOriginalScale, compressedScale, elapsed / _compressDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Spring back with overshoot (using EaseOutBack)
        elapsed = 0f;
        float springDuration = _compressDuration * 2.5f;
        while (elapsed < springDuration)
        {
            float t = EasingFunctions.EaseOutBack(elapsed / springDuration);
            _springVisual.localScale = Vector3.Lerp(compressedScale, _visualOriginalScale, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        _springVisual.localScale = _visualOriginalScale;
    }
}
