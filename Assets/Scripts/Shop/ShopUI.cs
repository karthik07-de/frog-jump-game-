using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Shop UI controller.
/// • Category tab bar switches between Characters / Accessories / Effects / Worlds / Premium
/// • Item grid spawns ShopItemCell prefabs
/// • Right panel shows 3D preview, description, buy/equip buttons
/// • Purchase feedback: coin animation, unlock burst, sound
/// </summary>
public class ShopUI : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Root")]
    [SerializeField] private CanvasGroup _rootGroup;
    [SerializeField] private Button      _closeButton;

    [Header("Category Tabs")]
    [SerializeField] private Button[]    _categoryButtons;    // index matches ShopCategory enum
    [SerializeField] private Image[]     _categoryUnderlines;
    [SerializeField] private Color       _tabActiveColor   = new Color(1f, 0.85f, 0.2f);
    [SerializeField] private Color       _tabInactiveColor = new Color(0.6f, 0.6f, 0.6f);

    [Header("Grid")]
    [SerializeField] private Transform       _gridRoot;
    [SerializeField] private ShopItemCell    _cellPrefab;
    [SerializeField] private ScrollRect      _scrollRect;

    [Header("Detail Panel")]
    [SerializeField] private GameObject      _detailPanel;
    [SerializeField] private Transform       _previewAnchor;    // 3D preview placed here
    [SerializeField] private TextMeshProUGUI _itemNameText;
    [SerializeField] private TextMeshProUGUI _itemDescText;
    [SerializeField] private TextMeshProUGUI _priceText;
    [SerializeField] private Image           _currencyIcon;
    [SerializeField] private Sprite          _coinSprite;
    [SerializeField] private Sprite          _gemSprite;
    [SerializeField] private Button          _buyButton;
    [SerializeField] private Button          _equipButton;
    [SerializeField] private TextMeshProUGUI _buyButtonText;
    [SerializeField] private TextMeshProUGUI _equipButtonText;
    [SerializeField] private GameObject      _ownedBadge;
    [SerializeField] private GameObject      _equippedBadge;

    [Header("Currency Display")]
    [SerializeField] private TextMeshProUGUI _coinWalletText;
    [SerializeField] private TextMeshProUGUI _gemWalletText;

    [Header("Feedback")]
    [SerializeField] private Animator       _purchaseAnimator;
    [SerializeField] private AudioClip      _purchaseSfx;
    [SerializeField] private AudioClip      _equipSfx;
    [SerializeField] private AudioClip      _errorSfx;
    [SerializeField] private ParticleSystem _purchaseBurst;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private ShopCategory           _activeCategory    = ShopCategory.Characters;
    private ShopItemData           _selectedItem;
    private GameObject             _previewInstance;
    private readonly List<ShopItemCell> _activeCells = new List<ShopItemCell>();

    private static readonly int ANIM_PURCHASE = Animator.StringToHash("Purchase");

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        _closeButton?.onClick.AddListener(Hide);

        for (int i = 0; i < _categoryButtons.Length; i++)
        {
            int idx = i;
            _categoryButtons[i]?.onClick.AddListener(() => SwitchCategory((ShopCategory)idx));
        }

        _buyButton?.onClick.AddListener(OnBuyPressed);
        _equipButton?.onClick.AddListener(OnEquipPressed);

        ShopManager.OnItemPurchased.AddListener(OnItemPurchased);
        ShopManager.OnItemEquipped.AddListener(OnItemEquipped);
        PlayerProgressManager.OnCoinsUpdated += RefreshWallet;
        GemManager.OnGemsChanged.AddListener(v => RefreshWallet());

        RefreshWallet();
        SwitchCategory(ShopCategory.Characters);
        Hide(instant: true);
    }

    private void OnDestroy()
    {
        ShopManager.OnItemPurchased.RemoveListener(OnItemPurchased);
        ShopManager.OnItemEquipped.RemoveListener(OnItemEquipped);
        PlayerProgressManager.OnCoinsUpdated -= RefreshWallet;
    }

    // ──────────────────────────────────────────────
    //  Show / Hide
    // ──────────────────────────────────────────────
    public void Show()
    {
        gameObject.SetActive(true);
        StartCoroutine(FadeGroup(_rootGroup, 0f, 1f, 0.25f));
        RefreshWallet();
    }

    public void Hide(bool instant = false)
    {
        if (instant) { _rootGroup.alpha = 0f; gameObject.SetActive(false); return; }
        StartCoroutine(FadeAndHide());
    }

    private void Hide() => Hide(false);

    private IEnumerator FadeAndHide()
    {
        yield return StartCoroutine(FadeGroup(_rootGroup, 1f, 0f, 0.2f));
        gameObject.SetActive(false);
    }

    // ──────────────────────────────────────────────
    //  Category switching
    // ──────────────────────────────────────────────
    private void SwitchCategory(ShopCategory cat)
    {
        _activeCategory = cat;

        for (int i = 0; i < _categoryButtons.Length; i++)
        {
            bool active = i == (int)cat;
            if (_categoryUnderlines.Length > i && _categoryUnderlines[i])
                _categoryUnderlines[i].color = active ? _tabActiveColor : _tabInactiveColor;
        }

        PopulateGrid();
        ClearDetail();
        AudioManager.Instance?.PlayButtonClick();
    }

    // ──────────────────────────────────────────────
    //  Grid population
    // ──────────────────────────────────────────────
    private void PopulateGrid()
    {
        foreach (var cell in _activeCells)
            if (cell != null) Destroy(cell.gameObject);
        _activeCells.Clear();

        if (_cellPrefab == null || _gridRoot == null) return;
        if (ShopManager.Instance == null) return;

        foreach (var item in ShopManager.Instance.AllItems)
        {
            if (item == null || item.Category != _activeCategory) continue;

            var cell = Instantiate(_cellPrefab, _gridRoot);
            cell.Setup(item,
                owned:    ShopManager.Instance.IsOwned(item.ItemId),
                equipped: ShopManager.Instance.IsEquipped(item.ItemId),
                onClick:  () => SelectItem(item));
            _activeCells.Add(cell);
        }

        // Reset scroll
        if (_scrollRect) _scrollRect.verticalNormalizedPosition = 1f;
    }

    // ──────────────────────────────────────────────
    //  Item selection
    // ──────────────────────────────────────────────
    private void SelectItem(ShopItemData item)
    {
        _selectedItem = item;
        RefreshDetail();
        AudioManager.Instance?.PlayButtonClick();
    }

    private void ClearDetail()
    {
        _selectedItem = null;
        if (_detailPanel) _detailPanel.SetActive(false);
        DestroyPreview();
    }

    private void RefreshDetail()
    {
        if (_selectedItem == null) return;
        if (_detailPanel)  _detailPanel.SetActive(true);

        bool owned    = ShopManager.Instance?.IsOwned(_selectedItem.ItemId)    ?? false;
        bool equipped = ShopManager.Instance?.IsEquipped(_selectedItem.ItemId) ?? false;

        if (_itemNameText) _itemNameText.text = _selectedItem.DisplayName;
        if (_itemDescText) _itemDescText.text = _selectedItem.Description;

        // Price display
        if (_priceText)
        {
            _priceText.text = _selectedItem.IsFree ? "FREE" : _selectedItem.Price.ToString("N0");
            _priceText.gameObject.SetActive(!owned);
        }
        if (_currencyIcon)
        {
            _currencyIcon.sprite = _selectedItem.Currency == CurrencyType.Gems ? _gemSprite : _coinSprite;
            _currencyIcon.gameObject.SetActive(!owned && !_selectedItem.IsFree);
        }

        // Badges
        if (_ownedBadge)    _ownedBadge.SetActive(owned);
        if (_equippedBadge) _equippedBadge.SetActive(equipped);

        // Buttons
        if (_buyButton)
        {
            _buyButton.gameObject.SetActive(!owned);
            _buyButton.interactable = CanAfford(_selectedItem);
        }
        if (_equipButton)
        {
            _equipButton.gameObject.SetActive(owned && IsEquippable(_selectedItem));
            if (_equipButtonText)
                _equipButtonText.text = equipped ? "Equipped ✓" : "Equip";
            _equipButton.interactable = !equipped;
        }

        // 3D Preview
        SpawnPreview(_selectedItem.PreviewPrefab);
    }

    private bool CanAfford(ShopItemData item)
    {
        if (item.IsFree) return true;
        return item.Currency switch
        {
            CurrencyType.Coins => (PlayerProgressManager.Instance?.TotalCoins ?? 0) >= item.Price,
            CurrencyType.Gems  => (GemManager.Instance?.TotalGems              ?? 0) >= item.Price,
            _                  => false
        };
    }

    private bool IsEquippable(ShopItemData item)
        => item.Category == ShopCategory.Characters || item.Category == ShopCategory.Accessories;

    // ──────────────────────────────────────────────
    //  3D Preview
    // ──────────────────────────────────────────────
    private void SpawnPreview(GameObject prefab)
    {
        DestroyPreview();
        if (prefab == null || _previewAnchor == null) return;

        _previewInstance = Instantiate(prefab, _previewAnchor);
        _previewInstance.transform.localPosition = Vector3.zero;
        _previewInstance.transform.localRotation = Quaternion.identity;

        // Add slow rotation for presentation
        _previewInstance.AddComponent<PreviewRotator>();
    }

    private void DestroyPreview()
    {
        if (_previewInstance != null) Destroy(_previewInstance);
        _previewInstance = null;
    }

    // ──────────────────────────────────────────────
    //  Buy / Equip buttons
    // ──────────────────────────────────────────────
    private void OnBuyPressed()
    {
        if (_selectedItem == null) return;

        var result = ShopManager.Instance?.TryPurchase(_selectedItem.ItemId)
                     ?? PurchaseResult.ItemNotFound;

        if (result == PurchaseResult.Success)
        {
            AudioManager.Instance?.PlaySfx(_purchaseSfx);
            _purchaseBurst?.Play();
            _purchaseAnimator?.SetTrigger(ANIM_PURCHASE);
        }
        else
        {
            AudioManager.Instance?.PlaySfx(_errorSfx);
            StartCoroutine(ShakeButton(_buyButton));
        }
    }

    private void OnEquipPressed()
    {
        if (_selectedItem == null) return;
        ShopManager.Instance?.TryEquip(_selectedItem.ItemId);
        AudioManager.Instance?.PlaySfx(_equipSfx);
    }

    // ──────────────────────────────────────────────
    //  Event responses
    // ──────────────────────────────────────────────
    private void OnItemPurchased(string id)
    {
        RefreshDetail();
        RefreshCellForItem(id);
        RefreshWallet();
    }

    private void OnItemEquipped(string id)
    {
        RefreshDetail();
        foreach (var cell in _activeCells)
            cell?.RefreshEquipped(ShopManager.Instance?.IsEquipped(cell.ItemId) ?? false);
    }

    // ──────────────────────────────────────────────
    //  Wallet display
    // ──────────────────────────────────────────────
    private void RefreshWallet()
    {
        if (_coinWalletText)
            _coinWalletText.text = (PlayerProgressManager.Instance?.TotalCoins ?? 0).ToString("N0");
        if (_gemWalletText)
            _gemWalletText.text = (GemManager.Instance?.TotalGems ?? 0).ToString("N0");
    }

    private void RefreshCellForItem(string id)
    {
        foreach (var cell in _activeCells)
        {
            if (cell?.ItemId == id)
                cell.SetOwned(true);
        }
    }

    // ──────────────────────────────────────────────
    //  Helpers
    // ──────────────────────────────────────────────
    private IEnumerator FadeGroup(CanvasGroup cg, float from, float to, float dur)
    {
        if (cg == null) yield break;
        float t = 0f;
        cg.blocksRaycasts = true;
        while (t < dur)
        {
            cg.alpha = Mathf.Lerp(from, to, EasingFunctions.EaseOutCubic(t / dur));
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        cg.alpha = to;
        if (Mathf.Approximately(to, 0f)) cg.blocksRaycasts = false;
    }

    private IEnumerator ShakeButton(Button btn)
    {
        if (btn == null) yield break;
        var rect = btn.GetComponent<RectTransform>();
        if (rect == null) yield break;
        float dur = 0.3f, freq = 30f, amp = 6f;
        float t = 0f;
        while (t < dur)
        {
            rect.anchoredPosition = Vector2.right * (Mathf.Sin(t * freq) * amp * (1f - t / dur));
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        rect.anchoredPosition = Vector2.zero;
    }
}

// ──────────────────────────────────────────────────────────────
//  PreviewRotator  (lightweight in-file helper)
// ──────────────────────────────────────────────────────────────
public class PreviewRotator : MonoBehaviour
{
    [SerializeField] private float _speed = 30f;
    private void Update() => transform.Rotate(Vector3.up, _speed * Time.unscaledDeltaTime);
}
