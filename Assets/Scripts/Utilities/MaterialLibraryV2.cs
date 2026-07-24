#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// Phase 2 material library. Creates URP materials for all new obstacles and collectibles.
/// Run via: JumpChain > Create Phase 2 Materials  (or through Phase2SetupWizard)
/// </summary>
public static class MaterialLibraryV2
{
    private const string FOLDER = "Assets/Materials";

    [MenuItem("JumpChain/Create Phase 2 Materials")]
    public static void CreateAll()
    {
        EnsureFolder();

        // Collectibles
        CreateEmissive("M_Gem",          new Color(0.15f, 0.4f,  1f),   new Color(0f,   0.6f, 2.5f), 0.9f, 0.3f);
        CreateEmissive("M_CoinGlow",     new Color(1f,    0.85f, 0.1f), new Color(1.5f, 1.2f, 0f),   0.8f, 0.3f);

        // Obstacles
        CreateEmissive("M_Laser",        new Color(1f,   0.1f, 0.1f),   new Color(3f, 0f, 0f),        0.9f, 0.1f);
        CreateEmissive("M_FireGlow",     new Color(1f,   0.5f, 0.05f),  new Color(2f, 0.8f, 0f),      0.8f, 0.1f);
        CreateEmissive("M_Portal",       new Color(0.5f, 0.1f, 1f),     new Color(1f, 0.2f, 3f),      0.85f, 0.2f);
        CreateEmissive("M_JumpSpring",   new Color(1f,   0.3f, 0.3f),   new Color(2f, 0.4f, 0.2f),    0.7f, 0.4f);
        Create("M_Ice",                  new Color(0.75f, 0.9f, 1f),    0.7f, metallic: 0.2f, smoothness: 0.95f);
        Create("M_Mud",                  new Color(0.42f, 0.3f, 0.16f), 1f,  metallic: 0f,   smoothness: 0.1f);
        Create("M_Spike",                new Color(0.6f,  0.6f, 0.62f), 1f,  metallic: 0.8f, smoothness: 0.6f);

        // Environment
        Create("M_GrassAnimated",        new Color(0.25f, 0.6f, 0.15f), 1f);
        Create("M_WaterDeep",            new Color(0.05f, 0.3f, 0.7f),  0.55f, smoothness: 0.95f);
        Create("M_RiverFoam",            new Color(0.9f,  0.95f, 1f),   0.7f,  smoothness: 0.8f);
        Create("M_SunRay",               new Color(1f,    0.95f, 0.7f), 0.15f, smoothness: 0.05f);

        AssetDatabase.SaveAssets();
        Debug.Log("[Materials V2] Phase 2 materials created.");
    }

    // ──────────────────────────────────────────────
    //  Helpers
    // ──────────────────────────────────────────────
    private static void Create(string name, Color color, float alpha = 1f,
        float metallic = 0f, float smoothness = 0.5f)
    {
        string path = $"{FOLDER}/{name}.mat";
        if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) return;

        var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        var c   = color; c.a = alpha;
        mat.color               = c;
        mat.SetFloat("_Metallic",   metallic);
        mat.SetFloat("_Smoothness", smoothness);

        if (alpha < 1f)
        {
            mat.SetFloat("_Surface", 1);
            mat.SetFloat("_Blend",   0);
        }

        AssetDatabase.CreateAsset(mat, path);
    }

    private static void CreateEmissive(string name, Color base_, Color emission,
        float smoothness = 0.5f, float metallic = 0f)
    {
        string path = $"{FOLDER}/{name}.mat";
        if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) return;

        var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.color               = base_;
        mat.SetFloat("_Metallic",   metallic);
        mat.SetFloat("_Smoothness", smoothness);
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", emission);
        mat.globalIlluminationFlags =
            MaterialGlobalIlluminationFlags.BakedEmissive;

        AssetDatabase.CreateAsset(mat, path);
    }

    private static void EnsureFolder()
    {
        if (!AssetDatabase.IsValidFolder(FOLDER))
            AssetDatabase.CreateFolder("Assets", "Materials");
    }
}
#endif
