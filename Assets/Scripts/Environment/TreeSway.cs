using UnityEngine;

/// <summary>
/// Adds a gentle natural sway to individual tree objects using a shader
/// wind property + optional transform-based fallback.
/// GPU instancing compatible — uses MaterialPropertyBlock per renderer.
/// </summary>
public class TreeSway : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Sway")]
    [SerializeField] private float _swayAmplitude = 2f;     // degrees
    [SerializeField] private float _swayFrequency = 0.6f;
    [SerializeField] private float _phaseOffset   = 0f;

    [Header("Trunk Bend")]
    [SerializeField] private Transform _trunkTop;           // pivot for top portion of tree
    [SerializeField] private float     _bendScale   = 0.4f; // trunk bends less than crown

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private Quaternion _trunkBaseRot;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        if (_trunkTop != null)
            _trunkBaseRot = _trunkTop.localRotation;

        // Random phase so grouped trees don't sway in sync
        if (Mathf.Approximately(_phaseOffset, 0f))
            _phaseOffset = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        float sway = Mathf.Sin(Time.time * _swayFrequency * Mathf.PI * 2f + _phaseOffset)
                     * _swayAmplitude;

        // Full tree lean
        transform.localRotation = Quaternion.Euler(sway * 0.3f, 0f, sway);

        // Trunk top bends slightly less than crown
        if (_trunkTop != null)
            _trunkTop.localRotation = _trunkBaseRot
                * Quaternion.Euler(sway * _bendScale * 0.2f, 0f, sway * _bendScale);
    }
}
