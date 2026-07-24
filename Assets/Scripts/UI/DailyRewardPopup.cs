using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>Modal popup shown when the player claims the daily reward.</summary>
public class DailyRewardPopup : MonoBehaviour
{
    public static DailyRewardPopup Instance { get; private set; }

    [SerializeField] private GameObject      _panel;
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private Button          _claimButton;
    [SerializeField] private Animator        _animator;

    private static readonly int TRIG_SHOW = Animator.StringToHash("Show");

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        if (_panel) _panel.SetActive(false);
    }

    private void Start()
    {
        _claimButton?.onClick.AddListener(Close);
    }

    public void Show(int amount)
    {
        if (_panel) _panel.SetActive(true);
        if (_amountText) _amountText.text = $"+{amount} Coins!";
        _animator?.SetTrigger(TRIG_SHOW);
    }

    private void Close()
    {
        AudioManager.Instance?.PlayButtonClick();
        if (_panel) _panel.SetActive(false);
    }
}
