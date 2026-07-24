using System.Collections;
using UnityEngine;

/// <summary>
/// Wind zone — pushes the player sideways (or backward/forward).
/// Shows wind stream VFX and plays wind audio while active.
/// Visually indicated by swaying grass/tree objects in range.
/// </summary>
public class WindZone : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Wind Force")]
    [SerializeField] private Vector3 _windDirection  = Vector3.right;
    [SerializeField] private float   _windStrength   = 8f;
    [SerializeField] private bool    _gusts          = true;
    [SerializeField] private float   _gustFrequency  = 0.5f;
    [SerializeField] private float   _gustAmplitude  = 4f;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private readonly System.Collections.Generic.List<Rigidbody> _playersInZone
        = new System.Collections.Generic.List<Rigidbody>();

    private ParticleSystem _windVFX;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void Start()
    {
        _windVFX = VFXManagerExtended.Instance?.PlayLooped(
            VFXManagerExtended.P2VFX.WindStream, transform);
        AudioManagerExtended.Instance?.PlayWindAmbient();
    }

    // ──────────────────────────────────────────────
    //  Physics
    // ──────────────────────────────────────────────
    private void FixedUpdate()
    {
        if (_playersInZone.Count == 0) return;

        float strength = _windStrength;
        if (_gusts)
            strength += Mathf.Sin(Time.time * _gustFrequency * Mathf.PI * 2f) * _gustAmplitude;

        foreach (var rb in _playersInZone)
        {
            if (rb != null)
                rb.AddForce(_windDirection.normalized * strength, ForceMode.Acceleration);
        }
    }

    // ──────────────────────────────────────────────
    //  Trigger
    // ──────────────────────────────────────────────
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        var rb = other.GetComponent<Rigidbody>();
        if (rb != null && !_playersInZone.Contains(rb))
        {
            _playersInZone.Add(rb);
            AudioManagerExtended.Instance?.PlayWindGust();
            VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.CloudDust,
                other.transform.position);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        var rb = other.GetComponent<Rigidbody>();
        if (rb != null) _playersInZone.Remove(rb);
    }
}
