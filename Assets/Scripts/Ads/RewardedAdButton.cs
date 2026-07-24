using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Drop on any Button to make it show a rewarded ad.
/// Configure context, success callback, and loading state in the Inspector.
/// Handles: loading indicator, disabled state when no ad available,
/// double-coins reward display, and continue-after-death flow.
/// </summary>
[RequireComponent(typeof(Button))]
public class RewardedAdButton : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Context")]
    [SerializeField] private RewardedAdContext  _context = RewardedAdContext.DoubleCoins;

    [Header("Labels")]
    [SerializeField] private TextMeshProUGUI    _buttonLabel;
    [SerializeField] private string             _readyText    = "Watch Ad 📺";
    [SerializeField] private string             _loadingText  = "Loading…";
    [SerializeField] private string             _unavailText  = "No Ad Available";

    [Header("Loading")]
    [SerializeField] private GameObject         _spinner;

    [Header("Callbacks (set in code if needed)")]
    public System.Action OnSuccess;
    public System.Action OnFail;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private Button _button;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake() => _button = GetComponent<Button>();

    private void Start()
    {
        _button.onClick.AddListener(OnClick);
        if (_spinner) _spinner.SetActive(false);
        SetLabel(_readyText);
    }

    // ──────────────────────────────────────────────
    //  Click
    // ──────────────────────────────────────────────
    private void OnClick()
    {
        AudioManager.Instance?.PlayButtonClick();
        _button.interactable = false;
        if (_spinner) _spinner.SetActive(true);
        SetLabel(_loadingText);

        AdsManager.Instance?.ShowRewarded(_context,
            onSuccess: () =>
            {
                if (_spinner) _spinner.SetActive(false);
                SetLabel(_readyText);
                _button.interactable = true;
                OnSuccess?.Invoke();
            },
            onFail: () =>
            {
                if (_spinner) _spinner.SetActive(false);
                SetLabel(_unavailText);
                StartCoroutine(ReEnableAfterDelay(3f));
                OnFail?.Invoke();
            });
    }

    private IEnumerator ReEnableAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        _button.interactable = true;
        SetLabel(_readyText);
    }

    private void SetLabel(string text)
    {
        if (_buttonLabel) _buttonLabel.text = text;
    }
}
