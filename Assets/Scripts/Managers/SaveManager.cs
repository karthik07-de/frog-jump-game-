using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central save manager for Jump Chain Phase 3.
/// Replaces the scattered PlayerPrefs calls with a unified, versioned JSON
/// save document stored to Application.persistentDataPath.
/// Falls back to PlayerPrefs for trivial per-key reads during migration.
///
/// Architecture
/// ─────────────
///  SaveData (POCO) is serialised to JSON → single file.
///  All managers read/write through SaveManager.Current.
///  Auto-save fires after every level completion and on application pause.
/// </summary>
public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Constants
    // ──────────────────────────────────────────────
    private const string SAVE_FILE   = "jumpchain_save.json";
    private const int    SAVE_VERSION = 3;

    // ──────────────────────────────────────────────
    //  Public access
    // ──────────────────────────────────────────────
    public SaveData Current { get; private set; } = new SaveData();

    // ──────────────────────────────────────────────
    //  Events
    // ──────────────────────────────────────────────
    public static event Action OnSaved;
    public static event Action OnLoaded;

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

    private void OnApplicationPause(bool pause) { if (pause) Save(); }
    private void OnApplicationQuit()             => Save();

    // ──────────────────────────────────────────────
    //  Load
    // ──────────────────────────────────────────────
    public void Load()
    {
        string path = System.IO.Path.Combine(Application.persistentDataPath, SAVE_FILE);

        if (System.IO.File.Exists(path))
        {
            try
            {
                string json = System.IO.File.ReadAllText(path);
                Current = JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveManager] Load failed: {e.Message}. Using fresh save.");
                Current = new SaveData();
            }
        }
        else
        {
            Current = MigrateFromPlayerPrefs();
        }

        Current.Version = SAVE_VERSION;
        OnLoaded?.Invoke();
    }

    // ──────────────────────────────────────────────
    //  Save
    // ──────────────────────────────────────────────
    public void Save()
    {
        try
        {
            string path = System.IO.Path.Combine(Application.persistentDataPath, SAVE_FILE);
            string json = JsonUtility.ToJson(Current, prettyPrint: false);
            System.IO.File.WriteAllText(path, json);
            OnSaved?.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveManager] Save failed: {e.Message}");
        }
    }

    // ──────────────────────────────────────────────
    //  Reset (debug / new game)
    // ──────────────────────────────────────────────
    public void DeleteSave()
    {
        string path = System.IO.Path.Combine(Application.persistentDataPath, SAVE_FILE);
        if (System.IO.File.Exists(path))
            System.IO.File.Delete(path);
        Current = new SaveData();
        PlayerPrefs.DeleteAll();
        Save();
    }

    // ──────────────────────────────────────────────
    //  Convenience helpers
    // ──────────────────────────────────────────────
    public bool HasItem(string itemId)
        => Current.OwnedItemIds.Contains(itemId);

    public void GrantItem(string itemId)
    {
        if (!Current.OwnedItemIds.Contains(itemId))
        {
            Current.OwnedItemIds.Add(itemId);
            Save();
        }
    }

    public bool IsWorldUnlocked(string worldId)
        => Current.UnlockedWorldIds.Contains(worldId);

    public void UnlockWorld(string worldId)
    {
        if (!Current.UnlockedWorldIds.Contains(worldId))
        {
            Current.UnlockedWorldIds.Add(worldId);
            Save();
        }
    }

    // ──────────────────────────────────────────────
    //  Migration from PlayerPrefs (Phase 1 / 2)
    // ──────────────────────────────────────────────
    private SaveData MigrateFromPlayerPrefs()
    {
        var d = new SaveData
        {
            Coins          = PlayerPrefs.GetInt("TotalCoins", 0),
            Gems           = PlayerPrefs.GetInt("TotalGems",  0),
            MaxUnlockedLevel = PlayerPrefs.GetInt("MaxUnlockedLevel", 1),
            SfxVolume      = PlayerPrefs.GetFloat("SfxVolume", 1f),
            MusicVolume    = PlayerPrefs.GetFloat("MusicVolume", 0.7f),
            VibrationOn    = PlayerPrefs.GetInt("Vibration", 1) == 1,
        };
        d.UnlockedWorldIds.Add(WorldData.IDs.Forest);
        d.OwnedItemIds.Add(SkinData.IDs.Classic);
        d.EquippedSkinId = SkinData.IDs.Classic;
        return d;
    }
}

// ──────────────────────────────────────────────────────────────
//  Save Data POCO  (must be JSON-serialisable — no Dictionaries)
// ──────────────────────────────────────────────────────────────
[Serializable]
public class SaveData
{
    // Meta
    public int     Version             = 3;

    // Currency
    public int     Coins               = 0;
    public int     Gems                = 0;

    // Progress
    public int     MaxUnlockedLevel    = 1;
    public int     TotalLevelsComplete = 0;
    public int     TotalCoinsCollected = 0;
    public int     TotalJumps          = 0;
    public int     TotalDeaths         = 0;

    // Settings
    public float   SfxVolume           = 1f;
    public float   MusicVolume         = 0.7f;
    public bool    VibrationOn         = true;
    public int     GraphicsQuality     = 2;    // 0=Low 1=Med 2=High
    public string  Language            = "en";

    // Shop / Skins
    public string  EquippedSkinId      = SkinData.IDs.Classic;
    public string  EquippedHatId       = "";
    public string  EquippedGlassesId   = "";
    public string  EquippedBackId      = "";
    public List<string> OwnedItemIds   = new List<string>();

    // World unlock
    public List<string> UnlockedWorldIds = new List<string>();

    // World progress  (parallel arrays — JSON-friendly)
    public List<string> WorldProgressIds    = new List<string>();
    public List<int>    WorldProgressStars  = new List<int>();   // total stars per world
    public List<int>    WorldProgressLevels = new List<int>();   // max level reached

    // Achievements  (parallel arrays)
    public List<string> AchievementIds      = new List<string>();
    public List<int>    AchievementProgress = new List<int>();
    public List<bool>   AchievementClaimed  = new List<bool>();

    // Missions  (parallel arrays)
    public List<string> MissionIds          = new List<string>();
    public List<int>    MissionProgress     = new List<int>();
    public List<bool>   MissionClaimed      = new List<bool>();

    // Daily reward
    public string  LastDailyRewardDate  = "";
    public int     DailyRewardStreak    = 0;
    public int     CurrentDailyRewardDay = 0;

    // Lucky spin
    public string  LastSpinDate         = "";
    public int     BonusSpins           = 0;

    // Statistics
    public int     SpinsTotal           = 0;
    public int     PurchasesTotal       = 0;
}
