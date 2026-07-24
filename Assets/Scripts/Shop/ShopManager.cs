using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Shop Manager — handles all purchase logic, item ownership,
/// equip state, and fires events for UI to react to.
/// Does NOT manage UI — that lives in ShopUI.cs.
/// </summary>
public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Events
    // ──────────────────────────────────────────────
    public static readonly UnityEvent<string>          OnItemPurchased = new UnityEvent<string>();
    public static readonly UnityEvent<string>          OnItemEquipped  = new UnityEvent<string>();
    public static readonly UnityEvent<PurchaseResult>  OnPurchaseFailed = new UnityEvent<PurchaseResult>();

    // ──────────────────────────────────────────────
    //  Inspector — catalogue
    // ──────────────────────────────────────────────
    [Header("Item Catalogue")]
    [SerializeField] private ShopItemData[] _allItems;

    [Header("Skin Registry")]
    [SerializeField] private SkinData[]     _allSkins;

    [Header("Accessory Registry")]
    [SerializeField] private AccessoryData[] _allAccessories;

    [Header("World Registry")]
    [SerializeField] private WorldData[]     _allWorlds;

    // ──────────────────────────────────────────────
    //  Fast lookup caches (built at startup)
    // ──────────────────────────────────────────────
    private readonly Dictionary<string, ShopItemData>   _itemDict   = new Dictionary<string, ShopItemData>();
    private readonly Dictionary<string, SkinData>       _skinDict   = new Dictionary<string, SkinData>();
    private readonly Dictionary<string, AccessoryData>  _accDict    = new Dictionary<string, AccessoryData>();
    private readonly Dictionary<string, WorldData>      _worldDict  = new Dictionary<string, WorldData>();

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        BuildCaches();
        EnsureDefaults();
    }

    private void BuildCaches()
    {
        foreach (var item in _allItems)
            if (item != null) _itemDict[item.ItemId] = item;

        foreach (var skin in _allSkins)
            if (skin != null) _skinDict[skin.SkinId] = skin;

        foreach (var acc in _allAccessories)
            if (acc != null) _accDict[acc.AccessoryId] = acc;

        foreach (var world in _allWorlds)
            if (world != null) _worldDict[world.WorldId] = world;
    }

    private void EnsureDefaults()
    {
        // Classic skin is always owned
        SaveManager.Instance?.GrantItem(SkinData.IDs.Classic);
        // World 1 always unlocked
        SaveManager.Instance?.UnlockWorld(WorldData.IDs.Forest);
    }

    // ──────────────────────────────────────────────
    //  Purchase
    // ──────────────────────────────────────────────
    public PurchaseResult TryPurchase(string itemId)
    {
        if (!_itemDict.TryGetValue(itemId, out var item))
            return PurchaseResult.ItemNotFound;

        if (IsOwned(itemId))
            return PurchaseResult.AlreadyOwned;

        if (item.IsFree)
        {
            Grant(itemId);
            return PurchaseResult.Success;
        }

        bool paid = item.Currency switch
        {
            CurrencyType.Coins => PlayerProgressManager.Instance?.SpendCoins(item.Price) ?? false,
            CurrencyType.Gems  => GemManager.Instance?.SpendGems(item.Price)             ?? false,
            _                  => false
        };

        if (!paid)
        {
            OnPurchaseFailed.Invoke(PurchaseResult.InsufficientFunds);
            return PurchaseResult.InsufficientFunds;
        }

        Grant(itemId);
        return PurchaseResult.Success;
    }

    private void Grant(string itemId)
    {
        SaveManager.Instance?.GrantItem(itemId);
        SaveManager.Instance?.Save();
        OnItemPurchased.Invoke(itemId);

        // Achievement hook
        AchievementManager.Instance?.OnItemGranted(itemId);
    }

    // ──────────────────────────────────────────────
    //  Equip
    // ──────────────────────────────────────────────
    public bool TryEquip(string itemId)
    {
        if (!IsOwned(itemId)) return false;

        var save = SaveManager.Instance?.Current;
        if (save == null) return false;

        // Determine slot
        if (_skinDict.ContainsKey(itemId))
        {
            save.EquippedSkinId = itemId;
        }
        else if (_accDict.TryGetValue(itemId, out var acc))
        {
            switch (acc.Slot)
            {
                case AccessorySlot.Hat:     save.EquippedHatId     = itemId; break;
                case AccessorySlot.Glasses: save.EquippedGlassesId = itemId; break;
                case AccessorySlot.Back:    save.EquippedBackId    = itemId; break;
            }
        }

        SaveManager.Instance.Save();
        OnItemEquipped.Invoke(itemId);
        return true;
    }

    // ──────────────────────────────────────────────
    //  Queries
    // ──────────────────────────────────────────────
    public bool IsOwned(string itemId)
    {
        var save = SaveManager.Instance?.Current;
        return save != null && save.OwnedItemIds.Contains(itemId);
    }

    public bool IsEquipped(string itemId)
    {
        var save = SaveManager.Instance?.Current;
        if (save == null) return false;
        return save.EquippedSkinId    == itemId
            || save.EquippedHatId     == itemId
            || save.EquippedGlassesId == itemId
            || save.EquippedBackId    == itemId;
    }

    public SkinData      GetSkin(string id)      => _skinDict.TryGetValue(id, out var s)  ? s  : null;
    public AccessoryData GetAccessory(string id)  => _accDict.TryGetValue(id, out var a)   ? a  : null;
    public WorldData     GetWorld(string id)      => _worldDict.TryGetValue(id, out var w) ? w  : null;
    public ShopItemData  GetItem(string id)       => _itemDict.TryGetValue(id, out var i)  ? i  : null;

    public SkinData      GetEquippedSkin()        => GetSkin(SaveManager.Instance?.Current?.EquippedSkinId ?? "");
    public AccessoryData GetEquippedHat()         => GetAccessory(SaveManager.Instance?.Current?.EquippedHatId ?? "");
    public AccessoryData GetEquippedGlasses()     => GetAccessory(SaveManager.Instance?.Current?.EquippedGlassesId ?? "");
    public AccessoryData GetEquippedBack()        => GetAccessory(SaveManager.Instance?.Current?.EquippedBackId ?? "");

    public IReadOnlyDictionary<string, SkinData>      AllSkins        => _skinDict;
    public IReadOnlyDictionary<string, AccessoryData> AllAccessories  => _accDict;
    public IReadOnlyDictionary<string, WorldData>     AllWorlds       => _worldDict;
    public IReadOnlyList<ShopItemData>                AllItems
        => System.Array.AsReadOnly(_allItems ?? Array.Empty<ShopItemData>());

    // ──────────────────────────────────────────────
    //  World unlock
    // ──────────────────────────────────────────────
    public PurchaseResult TryUnlockWorld(string worldId)
    {
        if (!_worldDict.TryGetValue(worldId, out var world))
            return PurchaseResult.ItemNotFound;

        if (SaveManager.Instance?.IsWorldUnlocked(worldId) == true)
            return PurchaseResult.AlreadyOwned;

        bool paid = world.UnlockCurrency switch
        {
            CurrencyType.Coins => PlayerProgressManager.Instance?.SpendCoins(world.UnlockPrice) ?? false,
            CurrencyType.Gems  => GemManager.Instance?.SpendGems(world.UnlockPrice)             ?? false,
            _                  => false
        };

        if (!paid) return PurchaseResult.InsufficientFunds;

        SaveManager.Instance?.UnlockWorld(worldId);
        OnItemPurchased.Invoke(worldId);
        return PurchaseResult.Success;
    }
}

public enum PurchaseResult
{
    Success,
    AlreadyOwned,
    InsufficientFunds,
    ItemNotFound,
    RequirementsNotMet
}
