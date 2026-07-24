using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Glassmorphism UI panel effect.
/// Requires a material using a blur/frosted-glass shader.
/// Provides animated appearance (fade + scale) and procedural gradient overlay.
/// 
/// Works with URP's BlurredBackground pass or a custom blur shader.
/// Fallback: semi-transparent dark overlay if no blur shader is available.
/// </summary>
[RequireComponent(typeof(Image))]
public class GlassmorphismPanel : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Glass Effect")]
    [SerializeField] private float  _blurStrength       = 8f;
    [SerializeField] private float  _opacity            = 0.3f;
    [SerializeField] private Color  _tintColor          = new Color(1f, 1f, 1f, 0.15f);
    [SerializeField] private Color  _borderColor        = new Color(1f, 1f, 1f, 0.4f);
    [SerializeField] private float  _borderWidth        = 1.5f;

    [Header("Shimmer")]
    [SerializeField] private bool   _shimmerEnabled     = true;
    [SerializeField] private float  _shimmerSpeed       = 1.5f;
    [SerializeField] private float  _shimmerIntensity   = 0.05f;

    // ──────────────────────────────────────────────
    //  Shader Property IDs
    // ──────────────────────────────────────────────
    private static readonly int ID_BLUR_STR   = Shader.PropertyToID("_BlurStrength");
    private static readonly int ID_OPACITY    = Shader.PropertyToID("_Opacity");
    private static readonly int ID_TINT       = Shader.PropertyToID("_TintColor");
    private static readonly int ID_BORDER_COL = Shader.PropertyToID("_BorderColor");
    private static readonly int ID_BORDER_W   = Shader.PropertyToID("_BorderWidth");
    private static readonly int ID_SHIMMER    = Shader.PropertyToID("_ShimmerOffset");

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private Image               _image;
    private Material            _instanceMat;
    private MaterialPropertyBlock _mpb;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        _image = GetComponent<Image>();
        _mpb   = new MaterialPropertyBlock();

        // Instance material so we can modify without affecting shared assets
        if (_image.material != null)
            _instanceMat = new Material(_image.material);
        else
        {
            // Fallback — semi-transparent overlay
            _instanceMat = new Material(Shader.Find("UI/Default"));
            _image.color  = new Color(_tintColor.r, _tintColor.g, _tintColor.b, _opacity);
        }

        if (_instanceMat)
        {
            _image.material = _instanceMat;
            ApplySettings();
        }
    }

    // ──────────────────────────────────────────────
    //  Update — shimmer
    // ──────────────────────────────────────────────
    private void Update()
    {
        if (!_shimmerEnabled || _instanceMat == null) return;

        float offset = Mathf.Sin(Time.unscaledTime * _shimmerSpeed) * _shimmerIntensity;

        // Try to set shimmer on material (only works with custom glass shader)
        if (_instanceMat.HasProperty(ID_SHIMMER))
            _instanceMat.SetFloat(ID_SHIMMER, offset);
    }

    // ──────────────────────────────────────────────
    //  Apply settings to material
    // ──────────────────────────────────────────────
    private void ApplySettings()
    {
        if (_instanceMat == null) return;

        if (_instanceMat.HasProperty(ID_BLUR_STR))   _instanceMat.SetFloat(ID_BLUR_STR, _blurStrength);
        if (_instanceMat.HasProperty(ID_OPACITY))     _instanceMat.SetFloat(ID_OPACITY, _opacity);
        if (_instanceMat.HasProperty(ID_TINT))        _instanceMat.SetColor(ID_TINT, _tintColor);
        if (_instanceMat.HasProperty(ID_BORDER_COL))  _instanceMat.SetColor(ID_BORDER_COL, _borderColor);
        if (_instanceMat.HasProperty(ID_BORDER_W))    _instanceMat.SetFloat(ID_BORDER_W, _borderWidth);
    }

    private void OnDestroy()
    {
        if (_instanceMat != null) Destroy(_instanceMat);
    }

#if UNITY_EDITOR
    private void OnValidate() => ApplySettings();
#endif
}
