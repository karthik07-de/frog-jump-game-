#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// Phase 4 one-click setup wizard.
/// Run via: JumpChain > Run Phase 4 Setup
/// </summary>
public static class Phase4SetupWizard
{
    [MenuItem("JumpChain/Run Phase 4 Setup")]
    public static void RunSetup()
    {
        CreateFolders();
        CreateAdsConfig();
        CreateBalanceConfig();
        CreateQualityProfiles();
        BuildConfig.ConfigureAll();
        SpriteAtlasBuilder.BuildAll();
        GPUInstancingHelper.EnableAll();
        OcclusionCullingHelper.MarkLightmapStatic();

        Debug.Log("[JumpChain Phase 4] ✓ Setup complete!");

        EditorUtility.DisplayDialog("Jump Chain – Phase 4 Setup",
            "Phase 4 setup complete!\n\n" +
            "✓ Folder structure created\n" +
            "✓ AdsConfig asset created\n" +
            "✓ GameBalanceConfig asset created\n" +
            "✓ Quality profile assets created\n" +
            "✓ Build settings configured (Android + iOS)\n" +
            "✓ Sprite atlases built\n" +
            "✓ GPU Instancing enabled\n" +
            "✓ Lightmap static marked\n\n" +
            "REQUIRED MANUAL STEPS\n" +
            "─────────────────────\n" +
            "1. Import Google Mobile Ads SDK\n" +
            "   → Add ADMOB to Scripting Define Symbols\n\n" +
            "2. Import Firebase Unity SDK\n" +
            "   → Add FIREBASE to Scripting Define Symbols\n" +
            "   → Place google-services.json in Assets/\n\n" +
            "3. Import Play Games Plugin v11+\n" +
            "   → Add PLAYGAMES to Scripting Define Symbols\n" +
            "   → Run Play Games > Setup\n\n" +
            "4. Import Mobile Notifications package\n" +
            "   → Add UNITY_NOTIFICATIONS to Scripting Define Symbols\n\n" +
            "5. Import Addressables package\n" +
            "   → Add ADDRESSABLES to Scripting Define Symbols\n" +
            "   → Mark assets as Addressable in Inspector\n\n" +
            "6. Add all Phase 4 managers to PersistentManagers prefab\n\n" +
            "7. Configure Android Keystore before AAB build\n\n" +
            "See Assets/Scenes/Phase4SetupGuide.md for full details.",
            "Got it!");
    }

    // ──────────────────────────────────────────────
    //  Folders
    // ──────────────────────────────────────────────
    private static void CreateFolders()
    {
        string[] folders =
        {
            "Assets/Scripts/Ads",
            "Assets/Scripts/Analytics",
            "Assets/Scripts/Platform",
            "Assets/Scripts/Gameplay",
            "Assets/Resources",
            "Assets/Resources/Configs",
            "Assets/Builds",
            "Assets/Builds/Android",
            "Assets/Builds/iOS",
            "Assets/Plugins",
            "Assets/Plugins/Android",
            "Assets/Plugins/iOS",
            "Assets/StreamingAssets",
        };

        foreach (var path in folders)
        {
            string[] parts = path.Split('/');
            string cur = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = cur + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(cur, parts[i]);
                cur = next;
            }
        }

        AssetDatabase.Refresh();
        Debug.Log("[Phase4] Folders created.");
    }

    // ──────────────────────────────────────────────
    //  AdsConfig asset
    // ──────────────────────────────────────────────
    private static void CreateAdsConfig()
    {
        const string path = "Assets/Resources/AdsConfig.asset";
        if (AssetDatabase.LoadAssetAtPath<AdsConfig>(path) != null) return;

        var cfg = ScriptableObject.CreateInstance<AdsConfig>();
        // Inspector values are already set to test IDs by default
        AssetDatabase.CreateAsset(cfg, path);
        Debug.Log("[Phase4] AdsConfig created at " + path);
    }

    // ──────────────────────────────────────────────
    //  Balance Config asset
    // ──────────────────────────────────────────────
    private static void CreateBalanceConfig()
    {
        const string path = "Assets/Resources/GameBalanceConfig.asset";
        if (AssetDatabase.LoadAssetAtPath<GameBalanceConfig>(path) != null) return;

        var cfg = ScriptableObject.CreateInstance<GameBalanceConfig>();
        AssetDatabase.CreateAsset(cfg, path);
        Debug.Log("[Phase4] GameBalanceConfig created at " + path);
    }

    // ──────────────────────────────────────────────
    //  Quality profiles
    // ──────────────────────────────────────────────
    private static void CreateQualityProfiles()
    {
        CreateProfile("QualityProfile_High",   1.0f, 1, 25f, 256);
        CreateProfile("QualityProfile_Medium", 0.85f, 1, 15f, 128);
        CreateProfile("QualityProfile_Low",    0.70f, 0, 0f,  64);
        Debug.Log("[Phase4] Quality profiles created.");
    }

    private static void CreateProfile(string name, float renderScale, int cascades,
        float shadowDist, int particles)
    {
        string path = $"Assets/Resources/Configs/{name}.asset";
        if (AssetDatabase.LoadAssetAtPath<MobileQualityProfile>(path) != null) return;

        var p = ScriptableObject.CreateInstance<MobileQualityProfile>();
        var so = new SerializedObject(p);
        so.FindProperty("RenderScale").floatValue          = renderScale;
        so.FindProperty("ShadowCascades").intValue         = cascades;
        so.FindProperty("ShadowDistance").floatValue       = shadowDist;
        so.FindProperty("ParticleRaycastBudget").intValue  = particles;
        so.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.CreateAsset(p, path);
    }
}
#endif
