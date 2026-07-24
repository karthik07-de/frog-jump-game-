#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// Creates a starter set of URP materials for the Forest World.
/// Run via: JumpChain > Create Starter Materials
/// </summary>
public static class MaterialLibrary
{
    private const string FOLDER = "Assets/Materials";

    [MenuItem("JumpChain/Create Starter Materials")]
    public static void CreateAll()
    {
        EnsureFolder();

        Create("M_GroundGrass",    new Color(0.30f, 0.65f, 0.20f));
        Create("M_Rock",           new Color(0.55f, 0.50f, 0.45f));
        Create("M_Wood",           new Color(0.60f, 0.40f, 0.22f));
        Create("M_Water",          new Color(0.10f, 0.45f, 0.90f), 0.4f);
        Create("M_Coin",           new Color(1.00f, 0.85f, 0.10f), 1f, metallic: 0.8f);
        Create("M_JumpPad",        new Color(1.00f, 0.30f, 0.30f));
        Create("M_FrogBody",       new Color(0.20f, 0.75f, 0.30f));
        Create("M_FrogBelly",      new Color(0.80f, 0.95f, 0.70f));
        Create("M_Cloud",          new Color(0.95f, 0.97f, 1.00f), 1f, smoothness: 0.05f);
        Create("M_Flower_Yellow",  new Color(1.00f, 0.90f, 0.10f));
        Create("M_Flower_Pink",    new Color(1.00f, 0.60f, 0.70f));
        Create("M_MovingPlatform", new Color(0.75f, 0.50f, 0.28f));
        Create("M_Sky",            new Color(0.52f, 0.80f, 0.98f));

        AssetDatabase.SaveAssets();
        Debug.Log("[Materials] Starter materials created.");
    }

    private static void Create(string name, Color color,
        float alpha = 1f, float metallic = 0f, float smoothness = 0.5f)
    {
        string path = $"{FOLDER}/{name}.mat";
        if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) return;

        var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        color.a      = alpha;
        mat.color    = color;
        mat.SetFloat("_Metallic",   metallic);
        mat.SetFloat("_Smoothness", smoothness);

        if (alpha < 1f)
        {
            mat.SetFloat("_Surface",  1); // Transparent
            mat.SetFloat("_Blend",    0); // Alpha
        }

        AssetDatabase.CreateAsset(mat, path);
    }

    private static void EnsureFolder()
    {
        if (!AssetDatabase.IsValidFolder(FOLDER))
            AssetDatabase.CreateFolder("Assets", "Materials");
    }
}
#endif
