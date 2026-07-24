using UnityEngine;

/// <summary>
/// ScriptableObject for a wearable accessory (hat, glasses, back item).
/// Create via: Assets > Create > JumpChain > Shop > Accessory Data
/// </summary>
[CreateAssetMenu(menuName = "JumpChain/Shop/Accessory Data", fileName = "Accessory_")]
public class AccessoryData : ScriptableObject
{
    // ──────────────────────────────────────────────
    //  Identity
    // ──────────────────────────────────────────────
    [Header("Identity")]
    public string  AccessoryId;
    public string  DisplayName;
    [TextArea(1, 3)]
    public string  Description;
    public Sprite  Icon;

    // ──────────────────────────────────────────────
    //  Type and attachment
    // ──────────────────────────────────────────────
    [Header("Attachment")]
    public AccessorySlot  Slot;
    public GameObject     Prefab;          // instantiated on the correct bone
    public string         AttachBoneName;  // e.g. "Head", "Spine", "Hips"
    public Vector3        LocalOffset;
    public Quaternion     LocalRotation = Quaternion.identity;
    public Vector3        LocalScale    = Vector3.one;

    // ──────────────────────────────────────────────
    //  Animation  (optional)
    // ──────────────────────────────────────────────
    [Header("Animation")]
    public bool  HasIdleAnim     = false;
    public float IdleSwayAngle   = 5f;
    public float IdleSwaySpeed   = 1.2f;

    // ──────────────────────────────────────────────
    //  Shop link
    // ──────────────────────────────────────────────
    [Header("Shop")]
    public ShopItemData ShopItem;

    // ──────────────────────────────────────────────
    //  Known IDs
    // ──────────────────────────────────────────────
    public static class IDs
    {
        // Hats
        public const string Crown       = "hat_crown";
        public const string Viking      = "hat_viking";
        public const string Cowboy      = "hat_cowboy";
        public const string Santa       = "hat_santa";
        public const string WizardHat   = "hat_wizard";
        // Glasses
        public const string Sunglasses  = "glasses_sun";
        public const string GamingGlass = "glasses_gaming";
        public const string FunnyEyes   = "glasses_funny";
        // Back
        public const string Cape        = "back_cape";
        public const string Wings       = "back_wings";
        public const string Jetpack     = "back_jetpack";
    }
}

public enum AccessorySlot { Hat, Glasses, Back }
