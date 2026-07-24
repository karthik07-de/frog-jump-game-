using UnityEngine;

/// <summary>
/// ScriptableObject for a frog skin.
/// Each skin carries its own material set, color palette, and animator override.
/// Create via: Assets > Create > JumpChain > Shop > Skin Data
/// </summary>
[CreateAssetMenu(menuName = "JumpChain/Shop/Skin Data", fileName = "Skin_")]
public class SkinData : ScriptableObject
{
    // ──────────────────────────────────────────────
    //  Identity
    // ──────────────────────────────────────────────
    [Header("Identity")]
    public string  SkinId;
    public string  DisplayName;
    [TextArea(2, 3)]
    public string  Description;
    public Sprite  Icon;

    // ──────────────────────────────────────────────
    //  Visuals
    // ──────────────────────────────────────────────
    [Header("Visuals")]
    public Material[]             Materials;          // applied to frog skinned mesh
    public AnimatorOverrideController AnimOverride;   // optional unique animations
    public GameObject             PreviewPrefab;      // 3D preview model
    public Color                  TintColor = Color.white;

    // ──────────────────────────────────────────────
    //  Particles attached to skin
    // ──────────────────────────────────────────────
    [Header("Skin FX")]
    public GameObject IdleParticlePrefab;   // e.g. fire frog flames
    public GameObject TrailPrefab;          // e.g. ice frog snow trail

    // ──────────────────────────────────────────────
    //  Shop link
    // ──────────────────────────────────────────────
    [Header("Shop")]
    public ShopItemData ShopItem;   // reference back to purchasable entry

    // ──────────────────────────────────────────────
    //  All 15 skins defined as constants for lookup
    // ──────────────────────────────────────────────
    public static class IDs
    {
        public const string Classic  = "skin_classic";
        public const string Ninja    = "skin_ninja";
        public const string Pirate   = "skin_pirate";
        public const string Robot    = "skin_robot";
        public const string Samurai  = "skin_samurai";
        public const string King     = "skin_king";
        public const string Wizard   = "skin_wizard";
        public const string Alien    = "skin_alien";
        public const string Golden   = "skin_golden";
        public const string Crystal  = "skin_crystal";
        public const string Cyber    = "skin_cyber";
        public const string Fire     = "skin_fire";
        public const string Ice      = "skin_ice";
        public const string Jungle   = "skin_jungle";
        public const string Space    = "skin_space";
    }
}
