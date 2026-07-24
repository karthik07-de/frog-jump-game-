using UnityEngine;

/// <summary>
/// ScriptableObject describing one game world (Forest, Snow, Desert, etc.).
/// Each world has 100 levels, unique visuals, music, and obstacles.
/// Create via: Assets > Create > JumpChain > World Data
/// </summary>
[CreateAssetMenu(menuName = "JumpChain/World Data", fileName = "WorldData_")]
public class WorldData : ScriptableObject
{
    // ──────────────────────────────────────────────
    //  Identity
    // ──────────────────────────────────────────────
    [Header("Identity")]
    public int     WorldIndex;
    public string  WorldId;
    public string  DisplayName;
    [TextArea(2, 3)]
    public string  Description;
    public Sprite  MapIcon;           // shown on world map
    public Sprite  BackgroundBanner;  // wide banner in level select
    public Color   ThemeColor = Color.white;

    // ──────────────────────────────────────────────
    //  Levels
    // ──────────────────────────────────────────────
    [Header("Levels")]
    public int     LevelCount = 100;
    public int     LevelStartIndex;   // global level index of level 1 in this world

    // ──────────────────────────────────────────────
    //  Scene
    // ──────────────────────────────────────────────
    [Header("Scene")]
    public string  GameplaySceneName;  // overrides default Gameplay scene
    public string  WorldMapNodeId;     // ID used in WorldMapController

    // ──────────────────────────────────────────────
    //  Audio / Visual
    // ──────────────────────────────────────────────
    [Header("Atmosphere")]
    public AudioClip   BackgroundMusic;
    public AudioClip   AmbientSound;
    public Color       FogColor         = new Color(0.7f, 0.85f, 0.7f);
    public float       FogDensity       = 0.02f;
    public Color       AmbientLightColor = new Color(1f, 0.95f, 0.8f);
    public bool        HasWeatherEffect  = false;
    public string      WeatherVFXKey;   // key in ObjectPoolManager

    // ──────────────────────────────────────────────
    //  Unlock
    // ──────────────────────────────────────────────
    [Header("Unlock")]
    public bool        IsDefault        = false;   // World 1 is free
    public CurrencyType UnlockCurrency  = CurrencyType.Coins;
    public int          UnlockPrice     = 500;
    public int          RequiredStars   = 0;        // stars from previous world

    // ──────────────────────────────────────────────
    //  World IDs
    // ──────────────────────────────────────────────
    public static class IDs
    {
        public const string Forest       = "world_forest";
        public const string Snow         = "world_snow";
        public const string Desert       = "world_desert";
        public const string CandyLand    = "world_candy";
        public const string Volcano      = "world_volcano";
        public const string Space        = "world_space";
        public const string Underwater   = "world_underwater";
        public const string SkyIslands   = "world_sky";
        public const string RobotFactory = "world_robot";
        public const string JungleTemple = "world_jungle";
    }
}
