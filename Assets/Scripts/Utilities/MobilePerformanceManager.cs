using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Runtime performance manager for mobile.
/// • Monitors FPS every second and downgrades quality if below target
/// • Controls shadow distance, render scale, and VFX budget
/// • Provides a Performance Profile ScriptableObject for design-time tuning
/// </summary>
public class MobilePerformanceManager : MonoBehaviour
{
    public static MobilePerformanceManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Targets")]
    [SerializeField] private int   _targetFPS           = 60;
    [SerializeField] private int   _fpsSampleWindow     = 60;  // frames
    [SerializeField] private int   _fpsBelowTargetFrames= 30;  // consecutive frames below target

    [Header("Quality Levels")]
    [SerializeField] private MobileQualityProfile _highProfile;
    [SerializeField] private MobileQualityProfile _medProfile;
    [SerializeField] private MobileQualityProfile _lowProfile;

    [Header("URP Asset")]
    [SerializeField] private UniversalRenderPipelineAsset _urpAsset;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private enum QualityTier { High, Medium, Low }
    private QualityTier _currentTier = QualityTier.High;

    private int   _frameCount       = 0;
    private int   _belowTargetCount = 0;
    private float _fpsAccum         = 0f;
    private float _avgFPS           = 60f;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        Application.targetFrameRate = _targetFPS;
        QualitySettings.vSyncCount  = 0;
    }

    private void Start()
    {
        ApplyProfile(_highProfile);
    }

    // ──────────────────────────────────────────────
    //  FPS Monitoring
    // ──────────────────────────────────────────────
    private void Update()
    {
        _fpsAccum += 1f / Time.deltaTime;
        _frameCount++;

        if (_frameCount >= _fpsSampleWindow)
        {
            _avgFPS     = _fpsAccum / _frameCount;
            _fpsAccum   = 0f;
            _frameCount = 0;

            EvaluateFPS(_avgFPS);
        }
    }

    private void EvaluateFPS(float fps)
    {
        if (fps < _targetFPS * 0.85f)
        {
            _belowTargetCount++;
            if (_belowTargetCount >= 3)
                Downgrade();
        }
        else
        {
            _belowTargetCount = Mathf.Max(0, _belowTargetCount - 1);
        }
    }

    private void Downgrade()
    {
        _belowTargetCount = 0;
        switch (_currentTier)
        {
            case QualityTier.High:
                _currentTier = QualityTier.Medium;
                ApplyProfile(_medProfile);
                Debug.Log("[Performance] Downgraded to Medium quality.");
                break;

            case QualityTier.Medium:
                _currentTier = QualityTier.Low;
                ApplyProfile(_lowProfile);
                Debug.Log("[Performance] Downgraded to Low quality.");
                break;
        }
    }

    // ──────────────────────────────────────────────
    //  Profile application
    // ──────────────────────────────────────────────
    private void ApplyProfile(MobileQualityProfile p)
    {
        if (p == null) return;

        QualitySettings.shadowDistance = p.ShadowDistance;
        QualitySettings.particleRaycastBudget = p.ParticleRaycastBudget;

        if (_urpAsset != null)
        {
            _urpAsset.renderScale = p.RenderScale;
            _urpAsset.shadowCascadeCount = p.ShadowCascades;
        }
    }

    // ──────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────
    public float AverageFPS => _avgFPS;
    public string CurrentTierName => _currentTier.ToString();
}

// ──────────────────────────────────────────────────────────────
//  Quality Profile ScriptableObject
// ──────────────────────────────────────────────────────────────
[CreateAssetMenu(menuName = "JumpChain/Mobile Quality Profile",
                 fileName = "MobileQualityProfile")]
public class MobileQualityProfile : ScriptableObject
{
    [Header("Rendering")]
    public float RenderScale            = 1f;
    public int   ShadowCascades         = 1;
    public float ShadowDistance         = 20f;

    [Header("Particles")]
    public int   ParticleRaycastBudget  = 64;
    public int   MaxParticles           = 200;

    [Header("LOD")]
    public float LODBias                = 1f;
    public int   MaximumLODLevel        = 0;
}
