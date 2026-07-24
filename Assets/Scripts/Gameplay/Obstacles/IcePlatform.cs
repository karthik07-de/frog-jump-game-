using System.Collections;
using UnityEngine;

/// <summary>
/// Ice platform — makes the player slide (reduced friction).
/// Cracks visually when stepped on and resets after a delay.
/// </summary>
public class IcePlatform : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Ice")]
    [SerializeField] private float _slideFriction   = 0.05f;
    [SerializeField] private float _slideMultiplier = 0.7f;   // lateral velocity reduction factor

    [Header("Crack")]
    [SerializeField] private Renderer   _iceRenderer;
    [SerializeField] private Texture2D  _crackTexture;
    [SerializeField] private float      _crackResetDelay = 3f;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private bool   _cracked    = false;
    private PhysicMaterial _iceMat;

    private static readonly int CRACK_MAP = Shader.PropertyToID("_CrackMap");

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        // Create ice physics material
        _iceMat = new PhysicMaterial("Ice")
        {
            dynamicFriction  = _slideFriction,
            staticFriction   = _slideFriction,
            frictionCombine  = PhysicMaterialCombine.Minimum,
            bounceCombine    = PhysicMaterialCombine.Average
        };

        var col = GetComponent<Collider>();
        if (col) col.sharedMaterial = _iceMat;
    }

    // ──────────────────────────────────────────────
    //  Player Contact
    // ──────────────────────────────────────────────
    private void OnCollisionEnter(Collision col)
    {
        if (!col.gameObject.CompareTag("Player")) return;
        if (!_cracked) StartCoroutine(Crack());
    }

    private IEnumerator Crack()
    {
        _cracked = true;
        AudioManagerExtended.Instance?.PlayIceBreak();
        VFXManagerExtended.Instance?.Play(VFXManagerExtended.P2VFX.IceCrack, transform.position);

        // Show crack texture
        if (_iceRenderer != null && _crackTexture != null)
        {
            var mpb = new MaterialPropertyBlock();
            _iceRenderer.GetPropertyBlock(mpb);
            mpb.SetTexture(CRACK_MAP, _crackTexture);
            _iceRenderer.SetPropertyBlock(mpb);
        }

        yield return new WaitForSeconds(_crackResetDelay);

        // Reset
        if (_iceRenderer != null)
        {
            var mpb = new MaterialPropertyBlock();
            _iceRenderer.GetPropertyBlock(mpb);
            mpb.SetTexture(CRACK_MAP, null);
            _iceRenderer.SetPropertyBlock(mpb);
        }
        _cracked = false;
    }
}
