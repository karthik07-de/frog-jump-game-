using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Tracks blue crystal gems — premium collectibles separate from coins.
/// Persists gem count via PlayerPrefs. Fires events for UI binding.
/// </summary>
public class GemManager : MonoBehaviour
{
    public static GemManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Events
    // ──────────────────────────────────────────────
    public static readonly UnityEvent<int> OnGemsChanged     = new UnityEvent<int>();
    public static readonly UnityEvent<int> OnSessionGemsChanged = new UnityEvent<int>();

    // ──────────────────────────────────────────────
    //  PlayerPrefs keys
    // ──────────────────────────────────────────────
    private const string KEY_GEMS = "TotalGems";

    // ──────────────────────────────────────────────
    //  Data
    // ──────────────────────────────────────────────
    public int TotalGems   { get; private set; }
    public int SessionGems { get; private set; }

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        TotalGems = PlayerPrefs.GetInt(KEY_GEMS, 0);
    }

    // ──────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────
    public void AddGem(int amount = 1)
    {
        TotalGems   += amount;
        SessionGems += amount;
        PlayerPrefs.SetInt(KEY_GEMS, TotalGems);
        PlayerPrefs.Save();
        OnGemsChanged.Invoke(TotalGems);
        OnSessionGemsChanged.Invoke(SessionGems);
    }

    public bool SpendGems(int amount)
    {
        if (TotalGems < amount) return false;
        TotalGems -= amount;
        PlayerPrefs.SetInt(KEY_GEMS, TotalGems);
        PlayerPrefs.Save();
        OnGemsChanged.Invoke(TotalGems);
        return true;
    }

    public void ResetSession()
    {
        SessionGems = 0;
        OnSessionGemsChanged.Invoke(0);
    }
}
