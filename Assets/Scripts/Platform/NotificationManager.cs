using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Push Notification Manager.
/// Uses Unity's Mobile Notifications package (com.unity.mobile.notifications).
/// Compiles without it (#if UNITY_NOTIFICATIONS).
///
/// Package: Window > Package Manager > search "Mobile Notifications"
/// Add UNITY_NOTIFICATIONS to Scripting Define Symbols after install.
///
/// Schedules:
///  - Daily reward reminder (24h after last claim)
///  - Lucky spin reminder (24h after last spin)
///  - Comeback reward (3 days inactive)
///  - Weekend bonus (every Friday 18:00)
/// </summary>
public class NotificationManager : MonoBehaviour
{
    public static NotificationManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Channels")]
    [SerializeField] private string _channelId    = "jumpchain_general";
    [SerializeField] private string _channelName  = "Jump Chain";
    [SerializeField] private string _channelDesc  = "Game reminders and rewards";

    [Header("Settings")]
    [SerializeField] private bool   _enabled      = true;

    // ──────────────────────────────────────────────
    //  Notification IDs
    // ──────────────────────────────────────────────
    private const int ID_DAILY_REWARD  = 100;
    private const int ID_LUCKY_SPIN    = 101;
    private const int ID_COMEBACK      = 102;
    private const int ID_WEEKEND       = 103;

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
        InitChannel();
        RequestPermission();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused && _enabled)
            ScheduleAll();
        else if (!paused)
            CancelAll();
    }

    // ──────────────────────────────────────────────
    //  Init
    // ──────────────────────────────────────────────
    private void InitChannel()
    {
#if UNITY_NOTIFICATIONS && UNITY_ANDROID
        var channel = new Unity.Notifications.Android.AndroidNotificationChannel
        {
            Id          = _channelId,
            Name        = _channelName,
            Description = _channelDesc,
            Importance  = Unity.Notifications.Android.Importance.Default
        };
        Unity.Notifications.Android.AndroidNotificationCenter.RegisterNotificationChannel(channel);
#endif
    }

    private void RequestPermission()
    {
#if UNITY_NOTIFICATIONS && UNITY_IOS
        Unity.Notifications.iOS.AuthorizationRequest.IosNotificationAuthorization(
            Unity.Notifications.iOS.AuthorizationOption.Alert |
            Unity.Notifications.iOS.AuthorizationOption.Badge |
            Unity.Notifications.iOS.AuthorizationOption.Sound);
#endif
    }

    // ──────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────
    public bool NotificationsEnabled
    {
        get => _enabled && (SaveManager.Instance?.Current != null);
        set
        {
            _enabled = value;
            if (!value) CancelAll();
        }
    }

    public void ScheduleAll()
    {
        if (!_enabled) return;
        ScheduleDailyReward();
        ScheduleLuckySpin();
        ScheduleComeback();
        ScheduleWeekend();
    }

    public void CancelAll()
    {
#if UNITY_NOTIFICATIONS && UNITY_ANDROID
        Unity.Notifications.Android.AndroidNotificationCenter.CancelAllNotifications();
#elif UNITY_NOTIFICATIONS && UNITY_IOS
        Unity.Notifications.iOS.iOSNotificationCenter.RemoveAllScheduledNotifications();
#endif
    }

    // ──────────────────────────────────────────────
    //  Individual schedulers
    // ──────────────────────────────────────────────
    private void ScheduleDailyReward()
    {
        bool canClaim = DailyRewardManager.Instance?.CanClaimToday() ?? false;
        if (canClaim) return;  // No need to remind if already claimable

        var delay = DailyRewardManager.Instance?.TimeUntilNextClaim()
                    ?? TimeSpan.FromHours(24);

        Schedule(ID_DAILY_REWARD,
            "🎁 Daily Reward Ready!",
            "Your daily reward is waiting. Come collect it!",
            delay);
    }

    private void ScheduleLuckySpin()
    {
        bool canSpin = LuckySpinManager.Instance?.CanSpinFree() ?? false;
        if (canSpin) return;

        var delay = LuckySpinManager.Instance?.TimeUntilFreeSpin()
                    ?? TimeSpan.FromHours(24);

        Schedule(ID_LUCKY_SPIN,
            "🎰 Lucky Spin Ready!",
            "Spin the wheel for amazing prizes!",
            delay);
    }

    private void ScheduleComeback()
    {
        Schedule(ID_COMEBACK,
            "🐸 We miss you!",
            "The frogs need you! Come back for a special reward.",
            TimeSpan.FromDays(3));
    }

    private void ScheduleWeekend()
    {
        // Schedule for next Friday 18:00
        DateTime now  = DateTime.Now;
        int daysUntilFriday = ((int)DayOfWeek.Friday - (int)now.DayOfWeek + 7) % 7;
        if (daysUntilFriday == 0) daysUntilFriday = 7;
        DateTime target = now.Date.AddDays(daysUntilFriday).AddHours(18);
        TimeSpan delay  = target - now;

        Schedule(ID_WEEKEND,
            "🎉 Weekend Bonus!",
            "Double coins all weekend! Play now!",
            delay);
    }

    // ──────────────────────────────────────────────
    //  Platform-specific schedule
    // ──────────────────────────────────────────────
    private void Schedule(int id, string title, string body, TimeSpan delay)
    {
        if (delay <= TimeSpan.Zero) return;

#if UNITY_NOTIFICATIONS && UNITY_ANDROID
        var n = new Unity.Notifications.Android.AndroidNotification
        {
            Title        = title,
            Text         = body,
            FireTime     = DateTime.Now.Add(delay),
            SmallIcon    = "ic_notification",
            LargeIcon    = "ic_launcher"
        };
        Unity.Notifications.Android.AndroidNotificationCenter
            .SendNotificationWithExplicitID(n, _channelId, id);

#elif UNITY_NOTIFICATIONS && UNITY_IOS
        var n = new Unity.Notifications.iOS.iOSNotification
        {
            Identifier        = id.ToString(),
            Title             = title,
            Body              = body,
            ShowInForeground  = false,
            Trigger           = new Unity.Notifications.iOS.iOSNotificationTimeIntervalTrigger
            {
                TimeInterval = delay,
                Repeats      = false
            }
        };
        Unity.Notifications.iOS.iOSNotificationCenter.ScheduleNotification(n);

#else
        Debug.Log($"[Notifications] Schedule stub: '{title}' in {delay.TotalHours:F1}h");
#endif
    }
}
