using System.Collections;
using UnityEngine;

/// <summary>
/// Teleport portal pair. Player entering PortalA is teleported to PortalB exit
/// with maintained velocity direction.
/// Both portals share a TeleportPortal component via the _linkedPortal reference.
/// </summary>
public class TeleportPortal : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Portal Link")]
    [SerializeField] private TeleportPortal _linkedPortal;
    [SerializeField] private Transform      _exitPoint;

    [Header("Visuals")]
    [SerializeField] private Renderer       _portalRenderer;
    [SerializeField] private Light          _portalLight;
    [SerializeField] private float          _rotateSpeed = 60f;
    [SerializeField] private Color          _portalColor = new Color(0.5f, 0.1f, 1f);

    [Header("Cooldown")]
    [SerializeField] private float          _teleportCooldown = 1.5f;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private float    _lastTeleportTime = -999f;
    private ParticleSystem _vfx;

    private MaterialPropertyBlock _mpb;
    private static readonly int EMISSION_COLOR = Shader.PropertyToID("_EmissionColor");

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        _mpb = new MaterialPropertyBlock();
        GetComponent<Collider>().isTrigger = true;
        if (_portalLight) _portalLight.color = _portalColor;
    }

    private void Start()
    {
        _vfx = VFXManagerExtended.Instance?.PlayLooped(
            VFXManagerExtended.P2VFX.MagicPortal, transform);
    }

    // ──────────────────────────────────────────────
    //  Update — animate portal
    // ──────────────────────────────────────────────
    private void Update()
    {
        transform.Rotate(Vector3.up, _rotateSpeed * Time.deltaTime, Space.Self);

        if (_portalRenderer != null)
        {
            _portalRenderer.GetPropertyBlock(_mpb);
            float t = (Mathf.Sin(Time.time * 2f) + 1f) * 0.5f;
            _mpb.SetColor(EMISSION_COLOR, _portalColor * Mathf.Lerp(1.5f, 3f, t));
            _portalRenderer.SetPropertyBlock(_mpb);
        }

        if (_portalLight != null)
            _portalLight.intensity = 1.5f + Mathf.Sin(Time.time * 3f) * 0.5f;

        AudioManagerExtended.Instance?.PlayPortalHum();
    }

    // ──────────────────────────────────────────────
    //  Trigger — Teleport
    // ──────────────────────────────────────────────
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (Time.time - _lastTriggerTime < _teleportCooldown) return;
        if (_linkedPortal == null || _linkedPortal._exitPoint == null) return;

        _lastTriggerTime                  = Time.time;
        _linkedPortal._lastTeleportTime   = Time.time; // prevent re-trigger at exit

        StartCoroutine(TeleportPlayer(other.GetComponent<PlayerController>()));
    }

    private float _lastTriggerTime = -999f;

    private IEnumerator TeleportPlayer(PlayerController player)
    {
        if (player == null) yield break;

        // VFX at entry
        VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.PortalTravel,
            transform.position);
        AudioManagerExtended.Instance?.PlayPortalTeleport();
        FindObjectOfType<CameraController>()?.Shake(0.2f, 15f, 0.2f);

        // Brief pause for dramatic effect
        yield return new WaitForSeconds(0.1f);

        // Move player to exit
        Transform exit = _linkedPortal._exitPoint;
        player.transform.SetPositionAndRotation(exit.position, exit.rotation);

        // VFX at exit
        VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.PortalTravel, exit.position);
        AudioManagerExtended.Instance?.PlayPortalTeleport();
    }
}
