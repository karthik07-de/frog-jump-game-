using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Persists player data: coins, unlocked levels, settings.
/// Uses PlayerPrefs for simplicity; swap for a save system later.
/// </summary>
public class PlayerProgressManager : MonoBehaviour
{
    public static PlayerProgressManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Events
    // ──────────────────────────────────────────────
    public static event System.Action OnCoinsUpdated;

    // ──────────────────────────────────────────────
    //  PlayerPrefs Keys
    // ──────────────────────────────────────────────
    private const string KEY_COINS          = "TotalCoins";
    private const string KEY_MAX_LEVEL      = "MaxUnlockedLevel";
    private const string KEY_SFX_VOL        = "SfxVolume";
    private const string KEY_MUSIC_VOL      = "MusicVolume";
    private const string KEY_VIBRATION      = "Vibration";
    private const string KEY_DAILY_REWARD   = "LastDailyReward";

    // ──────────────────────────────────────────────
    //  Cached values
    // ──────────────────────────────────────────────
    public int  TotalCoins         { get; private set; }
    public int  MaxUnlockedLevel   { get; private set; }
    public float SfxVolume         { get; private set; }
    public float MusicVolume       { get; private set; }
    public bool VibrationEnabled   { get; private set; }

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }

    // ──────────────────────────────────────────────
    //  Load / Save
    // ──────────────────────────────────────────────
    private void Load()
    {
        TotalCoins       = PlayerPrefs.GetInt(KEY_COINS, 0);
        MaxUnlockedLevel = PlayerPrefs.GetInt(KEY_MAX_LEVEL, 1);
        SfxVolume        = PlayerPrefs.GetFloat(KEY_SFX_VOL, 1f);
        MusicVolume      = PlayerPrefs.GetFloat(KEY_MUSIC_VOL, 0.7f);
        VibrationEnabled = PlayerPrefs.GetInt(KEY_VIBRATION, 1) == 1;
    }

    public void Save()
    {
        PlayerPrefs.SetInt(KEY_COINS,   TotalCoins);
        PlayerPrefs.SetInt(KEY_MAX_LEVEL, MaxUnlockedLevel);
        PlayerPrefs.SetFloat(KEY_SFX_VOL,   SfxVolume);
        PlayerPrefs.SetFloat(KEY_MUSIC_VOL,  MusicVolume);
        PlayerPrefs.SetInt(KEY_VIBRATION, VibrationEnabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    // ──────────────────────────────────────────────
    //  Coins
    // ──────────────────────────────────────────────
    public void AddCoins(int amount)
    {
        TotalCoins = Mathf.Max(0, TotalCoins + amount);
        Save();
        OnCoinsUpdated?.Invoke();
    }

    public bool SpendCoins(int amount)
    {
        if (TotalCoins < amount) return false;
        TotalCoins -= amount;
        Save();
        return true;
    }

    // ──────────────────────────────────────────────
    //  Level Unlock
    // ──────────────────────────────────────────────
    public void UnlockNextLevel(int currentLevel)
    {
        int next = currentLevel + 1;
        if (next > MaxUnlockedLevel)
        {
            MaxUnlockedLevel = next;
            Save();
        }
    }

    public bool IsLevelUnlocked(int level) => level <= MaxUnlockedLevel;

    // ──────────────────────────────────────────────
    //  Settings
    // ──────────────────────────────────────────────
    public void SetSfxVolume(float v)
    {
        SfxVolume = Mathf.Clamp01(v);
        AudioManager.Instance?.ApplySfxVolume(SfxVolume);
        Save();
    }

    public void SetMusicVolume(float v)
    {
        MusicVolume = Mathf.Clamp01(v);
        AudioManager.Instance?.ApplyMusicVolume(MusicVolume);
        Save();
    }

    public void SetVibration(bool enabled)
    {
        VibrationEnabled = enabled;
        Save();
    }

    // ──────────────────────────────────────────────
    //  Daily Reward
    // ──────────────────────────────────────────────
    public bool CanClaimDailyReward()
    {
        string last = PlayerPrefs.GetString(KEY_DAILY_REWARD, "");
        if (string.IsNullOrEmpty(last)) return true;
        System.DateTime lastDate = System.DateTime.Parse(last);
        return System.DateTime.Now.Date > lastDate.Date;
    }

    public void ClaimDailyReward(int coins)
    {
        AddCoins(coins);
        PlayerPrefs.SetString(KEY_DAILY_REWARD, System.DateTime.Now.ToString("O"));
        PlayerPrefs.Save();
    }
}
