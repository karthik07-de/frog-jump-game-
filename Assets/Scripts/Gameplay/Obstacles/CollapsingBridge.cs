using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Bridge that shakes, plays creak sounds, then collapses when the player steps on it.
/// Resets after a configurable delay.
/// </summary>
public class CollapsingBridge : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Planks")]
    [SerializeField] private List<Rigidbody> _planks;
    [SerializeField] private float           _shakeDelay      = 1.0f;  // time on bridge before shake
    [SerializeField] private float           _collapseDelay   = 0.8f;  // shake → collapse
    [SerializeField] private float           _resetDelay      = 5f;    // time before bridge resets

    [Header("Shake")]
    [SerializeField] private float           _shakeAmplitude  = 0.04f;
    [SerializeField] private float           _shakeFrequency  = 18f;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private enum BridgeState { Idle, ShakeWarning, Collapsed, Resetting }
    private BridgeState _state = BridgeState.Idle;

    private float                    _playerOnTimer = 0f;
    private List<Vector3>            _plankStartPos = new List<Vector3>();
    private List<Quaternion>         _plankStartRot = new List<Quaternion>();

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        foreach (var plank in _planks)
        {
            _plankStartPos.Add(plank.position);
            _plankStartRot.Add(plank.rotation);
            plank.isKinematic = true;
        }
    }

    // ──────────────────────────────────────────────
    //  Update
    // ──────────────────────────────────────────────
    private void Update()
    {
        if (_state == BridgeState.ShakeWarning)
        {
            float shake = Mathf.Sin(Time.time * _shakeFrequency) * _shakeAmplitude;
            foreach (var plank in _planks)
            {
                if (plank != null)
                    plank.MovePosition(plank.position + new Vector3(shake, 0f, 0f));
            }
        }
    }

    // ──────────────────────────────────────────────
    //  Trigger
    // ──────────────────────────────────────────────
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || _state != BridgeState.Idle) return;
        StartCoroutine(CollapseSequence());
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        _playerOnTimer = 0f;
    }

    // ──────────────────────────────────────────────
    //  Collapse Sequence
    // ──────────────────────────────────────────────
    private IEnumerator CollapseSequence()
    {
        // Shake warning
        _state = BridgeState.ShakeWarning;
        AudioManagerExtended.Instance?.PlayBridgeCreak();

        yield return new WaitForSeconds(_shakeDelay);

        // Collapse
        _state = BridgeState.Collapsed;
        AudioManagerExtended.Instance?.PlayBridgeCollapse();
        VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.BridgeSplinter,
            transform.position);
        FindObjectOfType<CameraController>()?.Shake(0.35f, 15f, 0.4f);

        foreach (var plank in _planks)
        {
            if (plank == null) continue;
            plank.isKinematic = false;
            // Random collapse force
            plank.AddForce(new Vector3(
                UnityEngine.Random.Range(-2f, 2f),
                UnityEngine.Random.Range(-5f, -2f),
                UnityEngine.Random.Range(-1f, 1f)),
                ForceMode.Impulse);
            plank.AddTorque(UnityEngine.Random.insideUnitSphere * 3f, ForceMode.Impulse);
        }

        yield return new WaitForSeconds(_resetDelay);

        // Reset
        StartCoroutine(ResetBridge());
    }

    private IEnumerator ResetBridge()
    {
        _state = BridgeState.Resetting;
        float duration = 1.5f;
        float elapsed  = 0f;

        // Capture current positions
        var currentPos = new List<Vector3>();
        var currentRot = new List<Quaternion>();
        foreach (var plank in _planks)
        {
            plank.isKinematic = true;
            currentPos.Add(plank.position);
            currentRot.Add(plank.rotation);
        }

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            for (int i = 0; i < _planks.Count; i++)
            {
                if (_planks[i] == null) continue;
                _planks[i].MovePosition(Vector3.Lerp(currentPos[i], _plankStartPos[i], t));
                _planks[i].MoveRotation(Quaternion.Slerp(currentRot[i], _plankStartRot[i], t));
            }
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Snap to rest
        for (int i = 0; i < _planks.Count; i++)
        {
            if (_planks[i] == null) continue;
            _planks[i].MovePosition(_plankStartPos[i]);
            _planks[i].MoveRotation(_plankStartRot[i]);
        }

        _state = BridgeState.Idle;
    }
}
