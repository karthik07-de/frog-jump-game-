using UnityEngine;

/// <summary>
/// Configures Unity's physics settings at runtime for optimal mobile performance.
/// Called once at app start via PersistentManagersBootstrap.
///
/// Also provides a static helper that other scripts can call to create
/// physics materials with the correct settings for each surface type.
/// </summary>
public class PhysicsOptimizer : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Fixed Timestep")]
    [Tooltip("0.02 = 50 Hz (default). 0.0167 = 60 Hz — match target FPS")]
    [SerializeField] private float  _fixedTimestep          = 0.02f;
    [SerializeField] private float  _maxAllowedTimestep     = 0.05f;   // cap for slow frames

    [Header("Solver")]
    [SerializeField] private int    _defaultSolverIterations      = 6;
    [SerializeField] private int    _defaultSolverVelocityIters   = 1;

    [Header("Layers — no collision")]
    [Tooltip("Layers that should NEVER collide with each other (e.g. Environment vs Environment)")]
    [SerializeField] private string[] _noCollideLayerPairs = new string[]
    {
        "Environment,Environment",
        "Environment,UI",
        "Collectible,Collectible",
        "Collectible,Environment"
    };

    [Header("Gravity")]
    [SerializeField] private Vector3 _gravity = new Vector3(0f, -20f, 0f);

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        Apply();
    }

    public void Apply()
    {
        // Timestep
        Time.fixedDeltaTime       = _fixedTimestep;
        Time.maximumDeltaTime     = _maxAllowedTimestep;

        // Solver iterations (lower = faster, still stable for platformer)
        Physics.defaultSolverIterations         = _defaultSolverIterations;
        Physics.defaultSolverVelocityIterations = _defaultSolverVelocityIters;

        // Gravity
        Physics.gravity = _gravity;

        // Layer collision matrix
        SetupLayerIgnores();

        // Broadphase: SAP is better than BVH for mostly-static scenes
        Physics.broadphaseType = BroadphaseType.SweepAndPruneBroadphase;

        // Queries don't trigger contact events = cheaper
        Physics.queriesHitBackfaces = false;
        Physics.queriesHitTriggers  = true;   // keep for collectibles

        Debug.Log("[PhysicsOptimizer] Applied mobile physics settings.");
    }

    private void SetupLayerIgnores()
    {
        foreach (var pair in _noCollideLayerPairs)
        {
            var parts = pair.Split(',');
            if (parts.Length != 2) continue;

            int layerA = LayerMask.NameToLayer(parts[0].Trim());
            int layerB = LayerMask.NameToLayer(parts[1].Trim());

            if (layerA < 0 || layerB < 0)
            {
                Debug.LogWarning($"[PhysicsOptimizer] Layer not found in pair: '{pair}'");
                continue;
            }

            Physics.IgnoreLayerCollision(layerA, layerB, true);
        }
    }

    // ──────────────────────────────────────────────
    //  Static helpers — create physics materials
    // ──────────────────────────────────────────────
    /// <summary>Standard ground material — medium friction, no bounce.</summary>
    public static PhysicMaterial CreateGroundMaterial()
    {
        return new PhysicMaterial("Ground")
        {
            dynamicFriction  = 0.4f,
            staticFriction   = 0.5f,
            bounciness       = 0f,
            frictionCombine  = PhysicMaterialCombine.Average,
            bounceCombine    = PhysicMaterialCombine.Minimum
        };
    }

    /// <summary>Ice surface — near-zero friction.</summary>
    public static PhysicMaterial CreateIceMaterial()
    {
        return new PhysicMaterial("Ice")
        {
            dynamicFriction  = 0.05f,
            staticFriction   = 0.05f,
            bounciness       = 0f,
            frictionCombine  = PhysicMaterialCombine.Minimum,
            bounceCombine    = PhysicMaterialCombine.Average
        };
    }

    /// <summary>Bouncy spring pad material.</summary>
    public static PhysicMaterial CreateSpringMaterial()
    {
        return new PhysicMaterial("Spring")
        {
            dynamicFriction  = 0.2f,
            staticFriction   = 0.2f,
            bounciness       = 0.8f,
            frictionCombine  = PhysicMaterialCombine.Minimum,
            bounceCombine    = PhysicMaterialCombine.Maximum
        };
    }
}
