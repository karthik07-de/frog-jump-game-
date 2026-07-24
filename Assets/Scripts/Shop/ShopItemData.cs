using UnityEngine;

/// <summary>
/// ScriptableObject describing one purchasable item in the shop.
/// Create via: Assets > Create > JumpChain > Shop > Shop Item
/// </summary>
[CreateAssetMenu(menuName = "JumpChain/Shop/Shop Item", fileName = "ShopItem_")]
public class ShopItemData : ScriptableObject
{
    // ──────────────────────────────────────────────
    //  Identity
    // ──────────────────────────────────────────────
    [Header("Identity")]
    public string  ItemId;          // unique key, e.g. "skin_ninja"
    public string  DisplayName;
    [TextArea(2, 3)]
    public string  Description;
    public Sprite  Icon;            // 2D icon for grid view
    public GameObject PreviewPrefab; // 3D preview prefab for shop panel

    // ──────────────────────────────────────────────
    //  Category
    // ──────────────────────────────────────────────
    [Header("Category")]
    public ShopCategory  Category;
    public ShopItemRarity Rarity = ShopItemRarity.Common;

    // ──────────────────────────────────────────────
    //  Pricing
    // ──────────────────────────────────────────────
    [Header("Pricing")]
    public CurrencyType  Currency      = CurrencyType.Coins;
    public int           Price         = 100;
    public bool          IsFree        = false;   // starter items
    public bool          IsPremiumOnly = false;   // real-money IAP placeholder

    // ──────────────────────────────────────────────
    //  Unlock
    // ──────────────────────────────────────────────
    [Header("Unlock")]
    public int           RequiredLevel = 0;       // 0 = no requirement
    public bool          IsLimitedTime = false;
}

// ──────────────────────────────────────────────────────────────
//  Supporting enums
// ──────────────────────────────────────────────────────────────
public enum ShopCategory
{
    Characters,     // Frog skins
    Accessories,    // Hats, glasses, back items
    Effects,        // Trails, jump effects, victory effects
    Worlds,         // Background theme unlocks
    Premium,        // Coin packs, gem packs
}

public enum ShopItemRarity
{
    Common,
    Rare,
    Epic,
    Legendary
}

public enum CurrencyType
{
    Coins,
    Gems,
    RealMoney   // IAP placeholder
}
