using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// One cell in the shop grid. Displays icon, name, price, rarity border,
/// owned/equipped status badges. Minimal — all logic lives in ShopUI.
/// </summary>
public class ShopItemCell : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [SerializeField] private Button          _button;
    [SerializeField] private Image           _iconImage;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _priceText;
    [SerializeField] private Image           _rarityBorder;
    [SerializeField] private GameObject      _ownedOverlay;
    [SerializeField] private GameObject      _equippedDot;
    [SerializeField] private Image           _lockIcon;

    [Header("Rarity Colors")]
    [SerializeField] private Color _colorCommon    = new Color(0.7f, 0.7f, 0.7f);
    [SerializeField] private Color _colorRare      = new Color(0.3f, 0.6f, 1f);
    [SerializeField] private Color _colorEpic      = new Color(0.7f, 0.3f, 1f);
    [SerializeField] private Color _colorLegendary = new Color(1f,   0.7f, 0.1f);

    // ──────────────────────────────────────────────
    //  Data
    // ──────────────────────────────────────────────
    public string ItemId { get; private set; }

    // ──────────────────────────────────────────────
    //  Setup
    // ──────────────────────────────────────────────
    public void Setup(ShopItemData item, bool owned, bool equipped, System.Action onClick)
    {
        ItemId = item.ItemId;

        if (_iconImage)    _iconImage.sprite = item.Icon;
        if (_nameText)     _nameText.text    = item.DisplayName;

        if (_priceText)
        {
            _priceText.text = item.IsFree ? "FREE"
                : $"{item.Price} {(item.Currency == CurrencyType.Gems ? "💎" : "🪙")}";
            _priceText.gameObject.SetActive(!owned);
        }

        if (_rarityBorder)
        {
            _rarityBorder.color = item.Rarity switch
            {
                ShopItemRarity.Rare      => _colorRare,
                ShopItemRarity.Epic      => _colorEpic,
                ShopItemRarity.Legendary => _colorLegendary,
                _                       => _colorCommon
            };
        }

        if (_ownedOverlay)  _ownedOverlay.SetActive(owned);
        if (_equippedDot)   _equippedDot.SetActive(equipped);
        if (_lockIcon)      _lockIcon.gameObject.SetActive(!owned && !item.IsFree);

        _button?.onClick.RemoveAllListeners();
        _button?.onClick.AddListener(() => onClick?.Invoke());
    }

    public void SetOwned(bool owned)
    {
        if (_ownedOverlay) _ownedOverlay.SetActive(owned);
        if (_lockIcon)     _lockIcon.gameObject.SetActive(!owned);
        if (_priceText)    _priceText.gameObject.SetActive(!owned);
    }

    public void RefreshEquipped(bool equipped)
    {
        if (_equippedDot) _equippedDot.SetActive(equipped);
    }
}
