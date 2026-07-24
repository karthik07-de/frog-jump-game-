using System.Collections;
using UnityEngine;

/// <summary>
/// Sticky mud zone — temporarily slows the player's forward speed
/// and plays a squelching effect. Not deadly, just annoying.
/// </summary>
public class StickyMud : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Slow")]
    [SerializeField] private float _speedMultiplier = 0.4f;  // fraction of normal speed
    [SerializeField] private float _exitRecoverTime = 0.8f;  // time to return to full speed

    [Header("VFX")]
    [SerializeField] private ParticleSystem _mudSplashPS;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private PlayerSpeedModifier _activeModifier;
    private float               _squelchTimer = 0f;
    private const float         SQUELCH_INTERVAL = 0.5f;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    // ──────────────────────────────────────────────
    //  Trigger
    // ──────────────────────────────────────────────
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        var mod = other.GetComponent<PlayerSpeedModifier>();
        if (mod == null) mod = other.gameObject.AddComponent<PlayerSpeedModifier>();

        mod.Apply(_speedMultiplier);
        _activeModifier = mod;

        AudioManagerExtended.Instance?.PlayMudSquelch();
        _mudSplashPS?.Play();
        VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.MudSlide,
            other.ClosestPoint(transform.position));
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        _squelchTimer -= Time.deltaTime;
        if (_squelchTimer <= 0f)
        {
            AudioManagerExtended.Instance?.PlayMudSquelch();
            _squelchTimer = SQUELCH_INTERVAL;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        _activeModifier?.Remove(_exitRecoverTime);
        _activeModifier = null;
        _squelchTimer   = 0f;
    }
}
