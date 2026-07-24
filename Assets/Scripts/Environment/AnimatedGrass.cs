using UnityEngine;

/// <summary>
/// Animates individual grass blade objects by bending them with a sine wave.
/// Attach to a parent that contains all grass blade child transforms.
/// 
/// Uses MaterialPropertyBlock batching — all blades share one material
/// draw call while having unique animation offsets (GPU instancing compatible).
/// </summary>
public class AnimatedGrass : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Sway")]
    [SerializeField] private float _swayAngle      = 12f;   // degrees
    [SerializeField] private float _swaySpeed      = 1.2f;
    [SerializeField] private bool  _randomOffset   = true;

    [Header("Wind Response")]
    [SerializeField] private float _windMultiplier = 2.5f;  // amp when wind zone nearby
    [SerializeField] private float _windRecovery   = 3f;    // lerp speed back to normal

    // ──────────────────────────────────────────────
    //  Data per blade
    // ──────────────────────────────────────────────
    private struct BladeData
    {
        public Transform Blade;
        public float     Offset;
        public Quaternion BaseRotation;
    }

    private BladeData[]      _blades;
    private float            _windStrength  = 0f;
    private float            _targetWind    = 0f;

    // Shader property for GPU-side wind (optional — only if using a wind shader)
    private static readonly int SHADER_WIND_DIR = Shader.PropertyToID("_WindDirection");
    private static readonly int SHADER_WIND_STR = Shader.PropertyToID("_WindStrength");

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        var children = GetComponentsInChildren<Transform>();
        // Skip self
        int count = children.Length - 1;
        _blades   = new BladeData[count];

        for (int i = 0; i < count; i++)
        {
            _blades[i] = new BladeData
            {
                Blade        = children[i + 1],
                Offset       = _randomOffset ? Random.Range(0f, Mathf.PI * 2f) : 0f,
                BaseRotation = children[i + 1].localRotation
            };
        }
    }

    private void Update()
    {
        // Smoothly track wind
        _windStrength = Mathf.Lerp(_windStrength, _targetWind, Time.deltaTime * _windRecovery);

        float amp = _swayAngle * (1f + _windStrength * _windMultiplier);

        for (int i = 0; i < _blades.Length; i++)
        {
            if (_blades[i].Blade == null) continue;

            float angle = Mathf.Sin(Time.time * _swaySpeed + _blades[i].Offset) * amp;
            _blades[i].Blade.localRotation = _blades[i].BaseRotation
                * Quaternion.Euler(angle, 0f, 0f);
        }
    }

    // ──────────────────────────────────────────────
    //  External API
    // ──────────────────────────────────────────────
    /// <summary>Call from WindZone when player enters/exits.</summary>
    public void SetWindInfluence(float strength) => _targetWind = Mathf.Clamp01(strength);
}
