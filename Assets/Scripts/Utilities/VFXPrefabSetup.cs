#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// Creates starter VFX particle system prefabs.
/// Run via: JumpChain > Create VFX Prefabs
/// </summary>
public static class VFXPrefabSetup
{
    private const string FOLDER = "Assets/VFX/Particles";

    [MenuItem("JumpChain/Create VFX Prefabs")]
    public static void CreateAll()
    {
        EnsureFolder();

        CreateJumpDust();
        CreateLandingDust();
        CreateCoinSparkle();
        CreateVictoryConfetti();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[VFX] Particle prefabs created.");
    }

    // ──────────────────────────────────────────────
    //  Jump Dust
    // ──────────────────────────────────────────────
    private static void CreateJumpDust()
    {
        var go = new GameObject("JumpDust");
        var ps = go.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.duration        = 0.3f;
        main.loop            = false;
        main.startLifetime   = new ParticleSystem.MinMaxCurve(0.3f, 0.6f);
        main.startSpeed      = new ParticleSystem.MinMaxCurve(1.5f, 3f);
        main.startSize       = new ParticleSystem.MinMaxCurve(0.1f, 0.25f);
        main.startColor      = new Color(0.8f, 0.75f, 0.6f, 0.8f);
        main.maxParticles    = 15;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 10) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Hemisphere;
        shape.radius    = 0.2f;

        var vel = ps.velocityOverLifetime;
        vel.enabled = true;

        var col = ps.colorOverLifetime;
        col.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0.8f, 0f), new GradientAlphaKey(0f, 1f) });
        col.color = gradient;

        Save(go, "JumpDust");
    }

    // ──────────────────────────────────────────────
    //  Landing Dust
    // ──────────────────────────────────────────────
    private static void CreateLandingDust()
    {
        var go = new GameObject("LandingDust");
        var ps = go.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.duration      = 0.4f;
        main.loop          = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 0.7f);
        main.startSpeed    = new ParticleSystem.MinMaxCurve(1f, 2.5f);
        main.startSize     = new ParticleSystem.MinMaxCurve(0.15f, 0.3f);
        main.startColor    = new Color(0.75f, 0.68f, 0.55f, 0.9f);
        main.maxParticles  = 20;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 15) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius    = 0.3f;

        var col = ps.colorOverLifetime;
        col.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0f, 1f) });
        col.color = gradient;

        Save(go, "LandingDust");
    }

    // ──────────────────────────────────────────────
    //  Coin Sparkle
    // ──────────────────────────────────────────────
    private static void CreateCoinSparkle()
    {
        var go = new GameObject("CoinSparkle");
        var ps = go.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.duration      = 0.5f;
        main.loop          = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.6f);
        main.startSpeed    = new ParticleSystem.MinMaxCurve(2f, 5f);
        main.startSize     = new ParticleSystem.MinMaxCurve(0.05f, 0.15f);
        main.startColor    = new Color(1f, 0.9f, 0.2f);
        main.maxParticles  = 20;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 12) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius    = 0.1f;

        var col = ps.colorOverLifetime;
        col.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(new Color(1f,0.9f,0.3f), 0f),
                    new GradientColorKey(new Color(1f,0.6f,0.1f), 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        col.color = gradient;

        Save(go, "CoinSparkle");
    }

    // ──────────────────────────────────────────────
    //  Victory Confetti
    // ──────────────────────────────────────────────
    private static void CreateVictoryConfetti()
    {
        var go = new GameObject("VictoryConfetti");
        var ps = go.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.duration          = 2f;
        main.loop              = false;
        main.startLifetime     = new ParticleSystem.MinMaxCurve(1f, 2.5f);
        main.startSpeed        = new ParticleSystem.MinMaxCurve(4f, 8f);
        main.startSize         = new ParticleSystem.MinMaxCurve(0.1f, 0.3f);
        main.startRotation     = new ParticleSystem.MinMaxCurve(0f, 360f * Mathf.Deg2Rad);
        main.startColor        = new ParticleSystem.MinMaxGradient(
            new Color(1f, 0.2f, 0.2f), new Color(0.2f, 0.4f, 1f));
        main.gravityModifier   = 0.3f;
        main.maxParticles      = 60;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 50) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle     = 35f;
        shape.radius    = 0.3f;

        Save(go, "VictoryConfetti");
    }

    // ──────────────────────────────────────────────
    //  Helpers
    // ──────────────────────────────────────────────
    private static void Save(GameObject go, string name)
    {
        string path = $"{FOLDER}/{name}.prefab";
        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        Debug.Log($"[VFX] Saved {path}");
    }

    private static void EnsureFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/VFX"))
            AssetDatabase.CreateFolder("Assets", "VFX");
        if (!AssetDatabase.IsValidFolder(FOLDER))
            AssetDatabase.CreateFolder("Assets/VFX", "Particles");
    }
}
#endif
