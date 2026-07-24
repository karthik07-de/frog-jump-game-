/// <summary>
/// Extension methods added to MobilePerformanceManager for Phase 3.
/// Adds a public SetQualityOverride(int) API that SettingsUIV2 calls.
/// Since MobilePerformanceManager is a separate file, this partial-style approach
/// adds the missing method via a companion extension class.
/// 
/// IMPORTANT: Because C# partials require same-assembly same-declaration,
/// we use composition instead. Attach this as a sibling component on the
/// PersistentManagers GameObject alongside MobilePerformanceManager.
/// MobilePerformanceManagerExtension wraps and delegates to the main manager.
/// </summary>
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class MobilePerformanceManagerExtension : MonoBehaviour
{
    [SerializeField] private MobileQualityProfile _highProfile;
    [SerializeField] private MobileQualityProfile _medProfile;
    [SerializeField] private MobileQualityProfile _lowProfile;
    [SerializeField] private UniversalRenderPipelineAsset _urpAsset;

    private static MobilePerformanceManagerExtension _instance;
    public  static MobilePerformanceManagerExtension Instance => _instance;

    private void Awake()
    {
        if (_instance != null && _instance != this) { Destroy(this); return; }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>0=Low, 1=Medium, 2=High</summary>
    public void SetQualityOverride(int level)
    {
        var profile = level switch { 0 => _lowProfile, 1 => _medProfile, _ => _highProfile };
        if (profile == null) return;

        QualitySettings.shadowDistance = profile.ShadowDistance;
        QualitySettings.particleRaycastBudget = profile.ParticleRaycastBudget;

        if (_urpAsset != null)
        {
            _urpAsset.renderScale        = profile.RenderScale;
            _urpAsset.shadowCascadeCount = profile.ShadowCascades;
        }

        Debug.Log($"[Performance] Quality set to {profile.name}");
    }
}

// ──────────────────────────────────────────────────────────────
//  Monkey-patch shim — allows SettingsUIV2 to call
//  MobilePerformanceManager.Instance?.SetQualityOverride(n)
//  without modifying the original class.
// ──────────────────────────────────────────────────────────────
public static class MobilePerformanceManagerShim
{
    public static void SetQualityOverride(this MobilePerformanceManager _, int level)
        => MobilePerformanceManagerExtension.Instance?.SetQualityOverride(level);
}
