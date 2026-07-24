using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Google Play Games Services (GPGS) manager.
/// Wraps GPGS v11+ (Unity package) behind an interface.
///
/// Compiles without the package (#if PLAYGAMES guard).
/// Add PLAYGAMES to Scripting Define Symbols after importing:
///   https://github.com/playgameservices/play-games-plugin-for-unity
///
/// Features:
///  • Silent + interactive sign-in
///  • Achievement unlock / increment
///  • Leaderboard score submission
///  • Cloud Save (SavedGame API)
///  • Player profile display
/// </summary>
public class PlayGamesManager : MonoBehaviour
{
    public static PlayGamesManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Events
    // ──────────────────────────────────────────────
    public static readonly UnityEvent<bool>   OnSignInResult   = new UnityEvent<bool>();
    public static readonly UnityEvent<string> OnCloudSaveRead  = new UnityEvent<string>();
    public static readonly UnityEvent         OnCloudSaveWrite = new UnityEvent();

    // ──────────────────────────────────────────────
    //  Config
    // ──────────────────────────────────────────────
    [Header("Config")]
    [SerializeField] private PlayGamesConfig _config;
    [SerializeField] private bool            _autoSignIn      = true;
    [SerializeField] private bool            _verboseLogging  = false;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    public bool  IsSignedIn         { get; private set; } = false;
    public string LocalPlayerName   { get; private set; } = "Player";
    public string LocalPlayerId     { get; private set; } = "";

    // Cloud save filename
    private const string CLOUD_SAVE_FILE = "jumpchain_cloud.json";

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        ConfigurePlayGames();
        if (_autoSignIn) SignInSilent();
    }

    // ──────────────────────────────────────────────
    //  Configuration
    // ──────────────────────────────────────────────
    private void ConfigurePlayGames()
    {
#if PLAYGAMES
        GooglePlayGames.PlayGamesPlatform.DebugLogEnabled = _verboseLogging;
        GooglePlayGames.PlayGamesPlatform.Activate();
        Debug.Log("[GPGS] Platform activated.");
#else
        Log("GPGS package not installed — stub mode.");
#endif
    }

    // ──────────────────────────────────────────────
    //  Sign-In
    // ──────────────────────────────────────────────
    public void SignInSilent()
    {
#if PLAYGAMES
        PlayGamesPlatform.Instance.Authenticate(success =>
        {
            IsSignedIn = success;
            if (success) OnSignedIn();
            else         Log("Silent sign-in failed.");
            OnSignInResult.Invoke(success);
        });
#else
        Log("SignInSilent (stub) — treating as signed in.");
        IsSignedIn = true;
        LocalPlayerName = "TestPlayer";
        OnSignInResult.Invoke(true);
        SyncCloudToLocal();
#endif
    }

    public void SignInInteractive()
    {
#if PLAYGAMES
        Social.localUser.Authenticate(success =>
        {
            IsSignedIn = success;
            if (success) OnSignedIn();
            OnSignInResult.Invoke(success);
        });
#else
        SignInSilent();
#endif
    }

    private void OnSignedIn()
    {
#if PLAYGAMES
        LocalPlayerName = Social.localUser.userName;
        LocalPlayerId   = Social.localUser.id;
        Log($"Signed in as: {LocalPlayerName}");
        CrashReporter.Instance?.SetUserId(LocalPlayerId);
#endif
        AnalyticsManager.Instance?.LogEvent("gpgs_sign_in");
        SyncCloudToLocal();
    }

    public void SignOut()
    {
#if PLAYGAMES
        PlayGamesPlatform.Instance.SignOut();
#endif
        IsSignedIn = false;
        OnSignInResult.Invoke(false);
    }

    // ──────────────────────────────────────────────
    //  Achievements
    // ──────────────────────────────────────────────
    public void UnlockAchievement(string achievementId)
    {
        if (!IsSignedIn || string.IsNullOrEmpty(achievementId)) return;
#if PLAYGAMES
        Social.ReportProgress(achievementId, 100.0, success =>
        {
            if (_verboseLogging) Debug.Log($"[GPGS] Achievement unlock '{achievementId}': {success}");
        });
#else
        Log($"UnlockAchievement({achievementId}) stub");
#endif
        AnalyticsManager.Instance?.LogEvent("achievement_unlocked", "id", achievementId);
    }

    public void IncrementAchievement(string achievementId, int steps)
    {
        if (!IsSignedIn || string.IsNullOrEmpty(achievementId)) return;
#if PLAYGAMES
        PlayGamesPlatform.Instance.IncrementAchievement(achievementId, steps, success =>
        {
            if (_verboseLogging) Debug.Log($"[GPGS] Increment achievement '{achievementId}' by {steps}: {success}");
        });
#else
        Log($"IncrementAchievement({achievementId}, {steps}) stub");
#endif
    }

    public void ShowAchievementsUI()
    {
#if PLAYGAMES
        Social.ShowAchievementsUI();
#else
        Log("ShowAchievementsUI stub");
#endif
    }

    // ──────────────────────────────────────────────
    //  Leaderboards
    // ──────────────────────────────────────────────
    public void SubmitScore(string leaderboardId, long score)
    {
        if (!IsSignedIn || string.IsNullOrEmpty(leaderboardId)) return;
#if PLAYGAMES
        Social.ReportScore(score, leaderboardId, success =>
        {
            if (_verboseLogging) Debug.Log($"[GPGS] Score {score} → '{leaderboardId}': {success}");
        });
#else
        Log($"SubmitScore({score} → {leaderboardId}) stub");
#endif
        AnalyticsManager.Instance?.LogEvent("leaderboard_score", "board", leaderboardId,
            "score", score.ToString());
    }

    public void ShowLeaderboardUI(string leaderboardId = "")
    {
#if PLAYGAMES
        if (string.IsNullOrEmpty(leaderboardId))
            Social.ShowLeaderboardUI();
        else
            PlayGamesPlatform.Instance.ShowLeaderboardUI(leaderboardId);
#else
        Log($"ShowLeaderboardUI({leaderboardId}) stub");
#endif
    }

    // ──────────────────────────────────────────────
    //  Cloud Save
    // ──────────────────────────────────────────────
    public void SaveToCloud()
    {
        if (!IsSignedIn) return;

        var save = SaveManager.Instance?.Current;
        if (save == null) return;

        string json = UnityEngine.JsonUtility.ToJson(save);
        SaveToCloudInternal(json);
    }

    public void LoadFromCloud()
    {
        if (!IsSignedIn) return;
        LoadFromCloudInternal();
    }

    private void SyncCloudToLocal()
    {
        // On sign-in: load cloud, merge with local (cloud wins for progress)
        LoadFromCloud();
    }

#if PLAYGAMES
    private void SaveToCloudInternal(string json)
    {
        var platform = (GooglePlayGames.PlayGamesPlatform)Social.Active;
        platform.SavedGame.OpenWithManualConflictResolution(
            CLOUD_SAVE_FILE,
            GooglePlayGames.BasicApi.SavedGame.DataSource.ReadCacheOrNetwork,
            true,
            (status, game) =>
            {
                if (status != GooglePlayGames.BasicApi.SavedGame.SavedGameRequestStatus.Success) return;

                byte[] data = System.Text.Encoding.UTF8.GetBytes(json);
                var update = new GooglePlayGames.BasicApi.SavedGame.SavedGameMetadataUpdate.Builder()
                    .WithUpdatedDescription("Jump Chain Save")
                    .Build();

                platform.SavedGame.CommitUpdate(game, update, data, (commitStatus, _) =>
                {
                    if (commitStatus == GooglePlayGames.BasicApi.SavedGame.SavedGameRequestStatus.Success)
                        OnCloudSaveWrite.Invoke();
                });
            });
    }

    private void LoadFromCloudInternal()
    {
        var platform = (GooglePlayGames.PlayGamesPlatform)Social.Active;
        platform.SavedGame.OpenWithManualConflictResolution(
            CLOUD_SAVE_FILE,
            GooglePlayGames.BasicApi.SavedGame.DataSource.ReadCacheOrNetwork,
            true,
            (status, game) =>
            {
                if (status != GooglePlayGames.BasicApi.SavedGame.SavedGameRequestStatus.Success) return;

                platform.SavedGame.ReadBinaryData(game, (readStatus, bytes) =>
                {
                    if (readStatus != GooglePlayGames.BasicApi.SavedGame.SavedGameRequestStatus.Success
                        || bytes == null || bytes.Length == 0) return;

                    string json = System.Text.Encoding.UTF8.GetString(bytes);
                    MergeCloudData(json);
                    OnCloudSaveRead.Invoke(json);
                });
            });
    }
#else
    private void SaveToCloudInternal(string json) => Log("SaveToCloud (stub)");
    private void LoadFromCloudInternal()          => Log("LoadFromCloud (stub)");
#endif

    private void MergeCloudData(string cloudJson)
    {
        try
        {
            var cloudSave = JsonUtility.FromJson<SaveData>(cloudJson);
            var local     = SaveManager.Instance?.Current;
            if (cloudSave == null || local == null) return;

            // Cloud wins on progress metrics; local wins on settings
            bool cloudAhead = cloudSave.TotalLevelsComplete > local.TotalLevelsComplete;
            if (cloudAhead)
            {
                cloudSave.SfxVolume   = local.SfxVolume;
                cloudSave.MusicVolume = local.MusicVolume;
                cloudSave.VibrationOn = local.VibrationOn;
                cloudSave.Language    = local.Language;
                if (SaveManager.Instance != null)
                {
                    SaveManager.Instance.Current = cloudSave;
                    SaveManager.Instance.Save();
                }
            }

            Log($"Cloud merge complete. Cloud ahead: {cloudAhead}");
        }
        catch (Exception e)
        {
            Debug.LogError($"[GPGS] Cloud merge failed: {e.Message}");
        }
    }

    // ──────────────────────────────────────────────
    //  Helper
    // ──────────────────────────────────────────────
    private void Log(string msg)
    {
        if (_verboseLogging) Debug.Log($"[GPGS] {msg}");
    }
}
