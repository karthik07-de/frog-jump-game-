#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// Phase 2 VFX prefab creator. Creates all new particle systems.
/// Run via: JumpChain > Create Phase 2 VFX Prefabs
/// </summary>
public static class VFXPrefabSetupV2
{
    private const string FOLDER = "Assets/VFX/Particles";

    [MenuItem("JumpChain/Create Phase 2 VFX Prefabs")]
    public static void CreateAll()
    {
        EnsureFolder();

        CreateGemSparkle();
        CreateFireLoop();
        CreateWaterSplash();
        CreateLaserSparks();
        CreateExplosion();
        CreateMagicPortal();
        CreatePortalTravel();
        CreateCloudDust();
        CreateIceCrack();
        CreateMudSlide();
        CreateGravityPulse();
        CreateWindStream();
        CreateDoubleJumpTrail();
        CreateBladeTrail();
        CreateBridgeSplinter();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[VFX Phase 2] All particle prefabs created.");
    }

    // ──────────────────────────────────────────────
    //  Gem Sparkle — blue/purple burst
    // ──────────────────────────────────────────────
    private static void CreateGemSparkle()
    {
        var go = new GameObject("GemSparkle");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration      = 0.6f;  main.loop          = false;
        main.startLifetime = Range(0.4f, 0.8f);
        main.startSpeed    = Range(3f, 7f);
        main.startSize     = Range(0.06f, 0.18f);
        main.startColor    = new ParticleSystem.MinMaxGradient(
            new Color(0.4f, 0.6f, 1f), new Color(0.8f, 0.3f, 1f));
        main.maxParticles  = 25;
        main.gravityModifier = 0.1f;

        Burst(ps, 20);
        Shape(ps, ParticleSystemShapeType.Sphere, 0.12f);
        ColorFade(ps, 1f, 0f);
        Save(go, "GemSparkle");
    }

    // ──────────────────────────────────────────────
    //  Fire Loop — looping orange/yellow flame
    // ──────────────────────────────────────────────
    private static void CreateFireLoop()
    {
        var go = new GameObject("FireLoop");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration         = 1f;    main.loop       = true;
        main.startLifetime    = Range(0.4f, 0.8f);
        main.startSpeed       = Range(1f, 2.5f);
        main.startSize        = Range(0.15f, 0.4f);
        main.startColor       = new ParticleSystem.MinMaxGradient(
            new Color(1f, 0.5f, 0.05f), new Color(1f, 0.85f, 0f));
        main.maxParticles     = 40;
        main.simulationSpace  = ParticleSystemSimulationSpace.World;

        var emission = ps.emission; emission.rateOverTime = 30;
        Shape(ps, ParticleSystemShapeType.Cone, 0.15f);
        ColorFade(ps, 0.9f, 0f);
        Save(go, "FireLoop");
    }

    // ──────────────────────────────────────────────
    //  Water Splash
    // ──────────────────────────────────────────────
    private static void CreateWaterSplash()
    {
        var go = new GameObject("WaterSplash");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration      = 0.5f;  main.loop          = false;
        main.startLifetime = Range(0.3f, 0.6f);
        main.startSpeed    = Range(3f, 8f);
        main.startSize     = Range(0.05f, 0.2f);
        main.startColor    = new Color(0.4f, 0.7f, 1f, 0.85f);
        main.maxParticles  = 30;
        main.gravityModifier = 1.2f;

        Burst(ps, 24);
        Shape(ps, ParticleSystemShapeType.Hemisphere, 0.2f);
        ColorFade(ps, 0.85f, 0f);
        Save(go, "WaterSplash");
    }

    // ──────────────────────────────────────────────
    //  Laser Sparks
    // ──────────────────────────────────────────────
    private static void CreateLaserSparks()
    {
        var go = new GameObject("LaserSparks");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration      = 0.3f;  main.loop          = false;
        main.startLifetime = Range(0.1f, 0.3f);
        main.startSpeed    = Range(4f, 10f);
        main.startSize     = Range(0.02f, 0.1f);
        main.startColor    = new Color(1f, 0.2f, 0.1f);
        main.maxParticles  = 30;
        main.gravityModifier = 0.3f;

        Burst(ps, 20);
        Shape(ps, ParticleSystemShapeType.Sphere, 0.05f);
        ColorFade(ps, 1f, 0f);
        Save(go, "LaserSparks");
    }

    // ──────────────────────────────────────────────
    //  Explosion
    // ──────────────────────────────────────────────
    private static void CreateExplosion()
    {
        var go = new GameObject("Explosion");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration      = 0.4f;  main.loop          = false;
        main.startLifetime = Range(0.3f, 0.6f);
        main.startSpeed    = Range(5f, 12f);
        main.startSize     = Range(0.1f, 0.4f);
        main.startColor    = new ParticleSystem.MinMaxGradient(
            new Color(1f, 0.7f, 0.1f), new Color(1f, 0.2f, 0f));
        main.maxParticles  = 50;
        main.gravityModifier = 0.4f;

        Burst(ps, 40);
        Shape(ps, ParticleSystemShapeType.Sphere, 0.3f);
        ColorFade(ps, 0.9f, 0f);
        Save(go, "Explosion");
    }

    // ──────────────────────────────────────────────
    //  Magic Portal
    // ──────────────────────────────────────────────
    private static void CreateMagicPortal()
    {
        var go = new GameObject("MagicPortal");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration         = 1f;    main.loop       = true;
        main.startLifetime    = Range(0.8f, 1.4f);
        main.startSpeed       = Range(0.5f, 1.5f);
        main.startSize        = Range(0.05f, 0.15f);
        main.startColor       = new ParticleSystem.MinMaxGradient(
            new Color(0.5f, 0.1f, 1f), new Color(0.2f, 0.6f, 1f));
        main.maxParticles     = 60;
        main.simulationSpace  = ParticleSystemSimulationSpace.World;

        var emission = ps.emission; emission.rateOverTime = 30;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius    = 0.6f;
        shape.radiusThickness = 0.1f;
        ColorFade(ps, 1f, 0f);
        Save(go, "MagicPortal");
    }

    // ──────────────────────────────────────────────
    //  Portal Travel flash
    // ──────────────────────────────────────────────
    private static void CreatePortalTravel()
    {
        var go = new GameObject("PortalTravel");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration      = 0.5f;  main.loop          = false;
        main.startLifetime = Range(0.2f, 0.5f);
        main.startSpeed    = Range(2f, 6f);
        main.startSize     = Range(0.08f, 0.25f);
        main.startColor    = new Color(0.7f, 0.3f, 1f, 0.9f);
        main.maxParticles  = 35;

        Burst(ps, 30);
        Shape(ps, ParticleSystemShapeType.Sphere, 0.3f);
        ColorFade(ps, 0.9f, 0f);
        Save(go, "PortalTravel");
    }

    // ──────────────────────────────────────────────
    //  Cloud / Wind Dust
    // ──────────────────────────────────────────────
    private static void CreateCloudDust()
    {
        var go = new GameObject("CloudDust");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration      = 0.8f;  main.loop          = false;
        main.startLifetime = Range(0.5f, 1.0f);
        main.startSpeed    = Range(0.5f, 2f);
        main.startSize     = Range(0.2f, 0.6f);
        main.startColor    = new Color(0.9f, 0.9f, 0.85f, 0.6f);
        main.maxParticles  = 15;

        Burst(ps, 10);
        Shape(ps, ParticleSystemShapeType.Hemisphere, 0.3f);
        ColorFade(ps, 0.6f, 0f);
        Save(go, "CloudDust");
    }

    // ──────────────────────────────────────────────
    //  Ice Crack
    // ──────────────────────────────────────────────
    private static void CreateIceCrack()
    {
        var go = new GameObject("IceCrack");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration      = 0.4f;  main.loop          = false;
        main.startLifetime = Range(0.3f, 0.5f);
        main.startSpeed    = Range(2f, 5f);
        main.startSize     = Range(0.05f, 0.2f);
        main.startColor    = new Color(0.7f, 0.9f, 1f, 0.9f);
        main.maxParticles  = 20;
        main.gravityModifier = 0.5f;

        Burst(ps, 15);
        Shape(ps, ParticleSystemShapeType.Circle, 0.15f);
        ColorFade(ps, 0.9f, 0f);
        Save(go, "IceCrack");
    }

    // ──────────────────────────────────────────────
    //  Mud Slide
    // ──────────────────────────────────────────────
    private static void CreateMudSlide()
    {
        var go = new GameObject("MudSlide");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration      = 0.6f;  main.loop          = false;
        main.startLifetime = Range(0.4f, 0.8f);
        main.startSpeed    = Range(1f, 3f);
        main.startSize     = Range(0.1f, 0.3f);
        main.startColor    = new Color(0.45f, 0.32f, 0.18f, 0.85f);
        main.maxParticles  = 20;
        main.gravityModifier = 0.8f;

        Burst(ps, 16);
        Shape(ps, ParticleSystemShapeType.Cone, 0.2f);
        ColorFade(ps, 0.85f, 0f);
        Save(go, "MudSlide");
    }

    // ──────────────────────────────────────────────
    //  Gravity Pulse
    // ──────────────────────────────────────────────
    private static void CreateGravityPulse()
    {
        var go = new GameObject("GravityPulse");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration         = 1f;    main.loop       = true;
        main.startLifetime    = Range(0.6f, 1.0f);
        main.startSpeed       = Range(0.5f, 1.5f);
        main.startSize        = Range(0.04f, 0.12f);
        main.startColor       = new Color(0.3f, 1f, 0.5f, 0.6f);
        main.maxParticles     = 30;
        main.gravityModifier  = -0.3f;  // float upward

        var emission = ps.emission; emission.rateOverTime = 15;
        Shape(ps, ParticleSystemShapeType.Sphere, 1f);
        ColorFade(ps, 0.6f, 0f);
        Save(go, "GravityPulse");
    }

    // ──────────────────────────────────────────────
    //  Wind Stream
    // ──────────────────────────────────────────────
    private static void CreateWindStream()
    {
        var go = new GameObject("WindStream");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration         = 1f;    main.loop       = true;
        main.startLifetime    = Range(0.5f, 1.0f);
        main.startSpeed       = Range(5f, 10f);
        main.startSize        = Range(0.05f, 0.15f);
        main.startColor       = new Color(0.9f, 0.95f, 1f, 0.5f);
        main.maxParticles     = 50;
        main.simulationSpace  = ParticleSystemSimulationSpace.World;

        var emission = ps.emission; emission.rateOverTime = 30;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale     = new Vector3(6f, 4f, 0.1f);
        ColorFade(ps, 0.5f, 0f);
        Save(go, "WindStream");
    }

    // ──────────────────────────────────────────────
    //  Double Jump Trail
    // ──────────────────────────────────────────────
    private static void CreateDoubleJumpTrail()
    {
        var go = new GameObject("DoubleJumpTrail");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration      = 0.4f;  main.loop          = false;
        main.startLifetime = Range(0.3f, 0.5f);
        main.startSpeed    = Range(2f, 5f);
        main.startSize     = Range(0.08f, 0.2f);
        main.startColor    = new ParticleSystem.MinMaxGradient(
            new Color(0.5f, 1f, 0.5f), new Color(1f, 1f, 0.3f));
        main.maxParticles  = 20;

        Burst(ps, 16);
        Shape(ps, ParticleSystemShapeType.Hemisphere, 0.25f);
        ColorFade(ps, 0.9f, 0f);
        Save(go, "DoubleJumpTrail");
    }

    // ──────────────────────────────────────────────
    //  Blade Trail
    // ──────────────────────────────────────────────
    private static void CreateBladeTrail()
    {
        var go = new GameObject("BladeTrail");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration         = 1f;    main.loop       = true;
        main.startLifetime    = Range(0.05f, 0.15f);
        main.startSpeed       = Range(0.5f, 1.5f);
        main.startSize        = Range(0.02f, 0.06f);
        main.startColor       = new Color(0.9f, 0.9f, 0.9f, 0.5f);
        main.maxParticles     = 30;

        var emission = ps.emission; emission.rateOverTime = 60;
        Shape(ps, ParticleSystemShapeType.Sphere, 0.3f);
        ColorFade(ps, 0.5f, 0f);
        Save(go, "BladeTrail");
    }

    // ──────────────────────────────────────────────
    //  Bridge Splinter
    // ──────────────────────────────────────────────
    private static void CreateBridgeSplinter()
    {
        var go = new GameObject("BridgeSplinter");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration      = 0.5f;  main.loop          = false;
        main.startLifetime = Range(0.4f, 0.8f);
        main.startSpeed    = Range(3f, 7f);
        main.startSize     = Range(0.05f, 0.2f);
        main.startColor    = new Color(0.55f, 0.38f, 0.2f, 0.9f);
        main.maxParticles  = 30;
        main.gravityModifier = 1f;
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, 360f * Mathf.Deg2Rad);

        Burst(ps, 25);
        Shape(ps, ParticleSystemShapeType.Box, 0.5f);
        ColorFade(ps, 0.9f, 0f);
        Save(go, "BridgeSplinter");
    }

    // ──────────────────────────────────────────────
    //  Helpers
    // ──────────────────────────────────────────────
    private static ParticleSystem.MinMaxCurve Range(float a, float b)
        => new ParticleSystem.MinMaxCurve(a, b);

    private static void Burst(ParticleSystem ps, int count)
    {
        var e = ps.emission;
        e.rateOverTime = 0;
        e.SetBursts(new[] { new ParticleSystem.Burst(0f, count) });
    }

    private static void Shape(ParticleSystem ps, ParticleSystemShapeType type, float radius)
    {
        var s = ps.shape;
        s.shapeType = type;
        s.radius    = radius;
    }

    private static void ColorFade(ParticleSystem ps, float startAlpha, float endAlpha)
    {
        var col = ps.colorOverLifetime;
        col.enabled = true;
        var g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(startAlpha, 0f), new GradientAlphaKey(endAlpha, 1f) });
        col.color = g;
    }

    private static void Save(GameObject go, string name)
    {
        EnsureFolder();
        string path = $"{FOLDER}/{name}.prefab";
        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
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
