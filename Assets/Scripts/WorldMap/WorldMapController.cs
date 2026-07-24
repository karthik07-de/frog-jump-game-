using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Animated world map controller.
/// • Displays 10 world nodes with lock/unlock state
/// • Shows star progress per world
/// • Smooth camera pan to selected world
/// • Entrance animation when opening
/// </summary>
public class WorldMapController : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Camera")]
    [SerializeField] private RectTransform  _mapContentRoot;   // the scrollable map
    [SerializeField] private float          _cameraPanDuration = 0.6f;

    [Header("World Nodes")]
    [SerializeField] private WorldMapNode[] _nodes;

    [Header("Path Lines")]
    [SerializeField] private Image[]        _pathLines;        // lines connecting nodes

    [Header("Back Button")]
    [SerializeField] private Button         _backButton;

    [Header("Selected World Info")]
    [SerializeField] private CanvasGroup    _infoPanel;
    [SerializeField] private TextMeshProUGUI _worldNameText;
    [SerializeField] private TextMeshProUGUI _worldDescText;
    [SerializeField] private TextMeshProUGUI _worldStarsText;
    [SerializeField] private Button          _playButton;
    [SerializeField] private Button          _unlockButton;
    [SerializeField] private TextMeshProUGUI _unlockPriceText;
    [SerializeField] private Image           _unlockCurrencyIcon;
    [SerializeField] private Sprite          _coinSprite;
    [SerializeField] private Sprite          _gemSprite;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private WorldMapNode   _selectedNode;
    private Coroutine      _panRoutine;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        _backButton?.onClick.AddListener(() =>
        {
            AudioManager.Instance?.PlayButtonClick();
            LevelManager.Instance?.LoadMainMenu();
        });

        _playButton?.onClick.AddListener(OnPlayWorld);
        _unlockButton?.onClick.AddListener(OnUnlockWorld);

        BuildMap();
        HideInfoPanel();
    }

    // ──────────────────────────────────────────────
    //  Build
    // ──────────────────────────────────────────────
    private void BuildMap()
    {
        var shop = ShopManager.Instance;
        var save = SaveManager.Instance?.Current;
        if (shop == null || save == null) return;

        for (int i = 0; i < _nodes.Length; i++)
        {
            var node = _nodes[i];
            if (node == null) continue;

            var world     = shop.GetWorld(GetWorldIdForIndex(i));
            bool unlocked = save.UnlockedWorldIds.Contains(world?.WorldId ?? "");
            int  stars    = GetWorldStars(world?.WorldId ?? "");

            node.Setup(world, unlocked, stars, () => OnNodeClicked(node, world));
        }

        // Animate path lines
        StartCoroutine(AnimatePathLines());
    }

    // ──────────────────────────────────────────────
    //  Node selection
    // ──────────────────────────────────────────────
    private void OnNodeClicked(WorldMapNode node, WorldData world)
    {
        if (world == null) return;
        _selectedNode = node;
        AudioManager.Instance?.PlayButtonClick();
        ShowInfoPanel(world);
        PanToNode(node);
    }

    private void PanToNode(WorldMapNode node)
    {
        if (_panRoutine != null) StopCoroutine(_panRoutine);
        _panRoutine = StartCoroutine(PanTo(node.transform.position));
    }

    private IEnumerator PanTo(Vector3 worldPos)
    {
        if (_mapContentRoot == null) yield break;
        Vector3 start   = _mapContentRoot.anchoredPosition3D;
        // Convert world position to content-local offset
        Vector3 target  = -new Vector3(worldPos.x, worldPos.y, 0f);
        float   elapsed = 0f;
        while (elapsed < _cameraPanDuration)
        {
            float t = EasingFunctions.EaseOutCubic(elapsed / _cameraPanDuration);
            _mapContentRoot.anchoredPosition = Vector2.Lerp(start, target, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        _mapContentRoot.anchoredPosition = target;
    }

    // ──────────────────────────────────────────────
    //  Info panel
    // ──────────────────────────────────────────────
    private void ShowInfoPanel(WorldData world)
    {
        if (_infoPanel == null) return;
        _infoPanel.gameObject.SetActive(true);

        bool unlocked = SaveManager.Instance?.IsWorldUnlocked(world.WorldId) ?? false;
        int  stars    = GetWorldStars(world.WorldId);

        if (_worldNameText)  _worldNameText.text  = world.DisplayName;
        if (_worldDescText)  _worldDescText.text  = world.Description;
        if (_worldStarsText) _worldStarsText.text = $"⭐ {stars} / {world.LevelCount * 3}";

        if (_playButton)    _playButton.gameObject.SetActive(unlocked);
        if (_unlockButton)  _unlockButton.gameObject.SetActive(!unlocked);
        if (_unlockPriceText)
        {
            _unlockPriceText.text = world.UnlockPrice.ToString("N0");
            _unlockPriceText.gameObject.SetActive(!unlocked);
        }
        if (_unlockCurrencyIcon)
        {
            _unlockCurrencyIcon.sprite = world.UnlockCurrency == CurrencyType.Gems
                ? _gemSprite : _coinSprite;
        }

        StartCoroutine(FadeGroup(_infoPanel, 0f, 1f, 0.2f));
    }

    private void HideInfoPanel()
    {
        if (_infoPanel) { _infoPanel.alpha = 0f; _infoPanel.gameObject.SetActive(false); }
    }

    // ──────────────────────────────────────────────
    //  Buttons
    // ──────────────────────────────────────────────
    private void OnPlayWorld()
    {
        if (_selectedNode == null) return;
        var shop = ShopManager.Instance;
        // Get world index and start at first level
        // (level index = world.LevelStartIndex)
        // Implementation: LevelManager.LoadLevel(worldLevelStartIndex)
        Debug.Log($"[WorldMap] Play world: {_selectedNode.name}");
        AudioManager.Instance?.PlayButtonClick();
    }

    private void OnUnlockWorld()
    {
        if (_selectedNode == null) return;
        var shop = ShopManager.Instance;
        // Get world from node
        // shop.TryUnlockWorld(worldId);
        AudioManager.Instance?.PlayButtonClick();
        BuildMap();
    }

    // ──────────────────────────────────────────────
    //  Path line entrance animation
    // ──────────────────────────────────────────────
    private IEnumerator AnimatePathLines()
    {
        if (_pathLines == null) yield break;
        foreach (var line in _pathLines)
        {
            if (line == null) continue;
            float elapsed = 0f;
            float dur = 0.3f;
            while (elapsed < dur)
            {
                line.fillAmount = Mathf.Lerp(0f, 1f, elapsed / dur);
                elapsed += Time.deltaTime;
                yield return null;
            }
            line.fillAmount = 1f;
        }
    }

    // ──────────────────────────────────────────────
    //  Helpers
    // ──────────────────────────────────────────────
    private string GetWorldIdForIndex(int i)
    {
        return i switch
        {
            0 => WorldData.IDs.Forest,
            1 => WorldData.IDs.Snow,
            2 => WorldData.IDs.Desert,
            3 => WorldData.IDs.CandyLand,
            4 => WorldData.IDs.Volcano,
            5 => WorldData.IDs.Space,
            6 => WorldData.IDs.Underwater,
            7 => WorldData.IDs.SkyIslands,
            8 => WorldData.IDs.RobotFactory,
            9 => WorldData.IDs.JungleTemple,
            _ => ""
        };
    }

    private int GetWorldStars(string worldId)
    {
        var save = SaveManager.Instance?.Current;
        if (save == null) return 0;
        int idx = save.WorldProgressIds.IndexOf(worldId);
        return idx >= 0 ? save.WorldProgressStars[idx] : 0;
    }

    private IEnumerator FadeGroup(CanvasGroup cg, float from, float to, float dur)
    {
        if (cg == null) yield break;
        float t = 0f;
        cg.blocksRaycasts = to > 0.5f;
        while (t < dur) { cg.alpha = Mathf.Lerp(from, to, t / dur); t += Time.unscaledDeltaTime; yield return null; }
        cg.alpha = to;
        cg.blocksRaycasts = to > 0.5f;
    }
}

// ──────────────────────────────────────────────────────────────
//  World Map Node
// ──────────────────────────────────────────────────────────────
public class WorldMapNode : MonoBehaviour
{
    [SerializeField] private Button          _button;
    [SerializeField] private Image           _icon;
    [SerializeField] private Image           _lockIcon;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private Image[]         _starImages;
    [SerializeField] private Sprite          _starFull;
    [SerializeField] private Sprite          _starEmpty;
    [SerializeField] private Animator        _nodeAnimator;
    [SerializeField] private ParticleSystem  _unlockPS;

    private static readonly int ANIM_UNLOCK = Animator.StringToHash("Unlock");
    private static readonly int ANIM_IDLE   = Animator.StringToHash("Idle");

    public void Setup(WorldData world, bool unlocked, int stars, System.Action onClick)
    {
        if (world == null) return;
        if (_icon && world.MapIcon) _icon.sprite = world.MapIcon;
        if (_nameText) _nameText.text = world.DisplayName;
        if (_lockIcon) _lockIcon.gameObject.SetActive(!unlocked);

        // Star display (up to 3 representative stars from 300 max)
        if (_starImages != null)
        {
            int displayStars = Mathf.Clamp(stars / 100, 0, 3);
            for (int i = 0; i < _starImages.Length; i++)
            {
                if (_starImages[i])
                    _starImages[i].sprite = i < displayStars ? _starFull : _starEmpty;
            }
        }

        _button?.onClick.RemoveAllListeners();
        _button?.onClick.AddListener(() => onClick?.Invoke());
        _button.interactable = true;

        _nodeAnimator?.SetTrigger(unlocked ? ANIM_IDLE : ANIM_UNLOCK);
    }

    public void PlayUnlockEffect() => _unlockPS?.Play();
}
