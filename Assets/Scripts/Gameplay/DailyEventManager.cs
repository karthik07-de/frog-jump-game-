using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Daily Event Manager — drives rotating time-limited events.
/// Events auto-activate based on day of week / month.
/// Active event modifiers are applied via the event system.
/// </summary>
public class DailyEventManager : MonoBehaviour
{
    public static DailyEventManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Events
    // ──────────────────────────────────────────────
    public static readonly UnityEvent<DailyEvent> OnEventActivated   = new UnityEvent<DailyEvent>();
    public static readonly UnityEvent<DailyEvent> OnEventDeactivated = new UnityEvent<DailyEvent>();

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [SerializeField] private DailyEventData[] _events;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    public DailyEvent ActiveEvent { get; private set; }

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (_events == null || _events.Length == 0)
            GenerateDefaultEvents();
    }

    private void Start()
    {
        EvaluateCurrentEvent();
    }

    // ──────────────────────────────────────────────
    //  Evaluation
    // ──────────────────────────────────────────────
    private void EvaluateCurrentEvent()
    {
        DateTime now = DateTime.Now;
        DailyEventData best = null;

        foreach (var e in _events)
        {
            if (e == null) continue;
            if (IsActive(e, now)) { best = e; break; }
        }

        if (best != null)
        {
            ActiveEvent = new DailyEvent(best);
            OnEventActivated.Invoke(ActiveEvent);
            AnalyticsManager.Instance?.LogEvent("daily_event_active",
                "event", best.EventId);
        }
    }

    private bool IsActive(DailyEventData e, DateTime now)
    {
        return e.TriggerType switch
        {
            EventTrigger.Weekend   => now.DayOfWeek == DayOfWeek.Saturday
                                   || now.DayOfWeek == DayOfWeek.Sunday,
            EventTrigger.DayOfWeek => (int)now.DayOfWeek == e.TargetDayOfWeek,
            EventTrigger.Monthly   => now.Day == e.TargetDayOfMonth,
            EventTrigger.Always    => true,
            _                      => false
        };
    }

    // ──────────────────────────────────────────────
    //  Modifier helpers
    // ──────────────────────────────────────────────
    public float CoinMultiplier => ActiveEvent?.CoinMultiplier  ?? 1f;
    public float GemMultiplier  => ActiveEvent?.GemMultiplier   ?? 1f;
    public float SpeedMultiplier => ActiveEvent?.SpeedMultiplier ?? 1f;

    // ──────────────────────────────────────────────
    //  Default event table
    // ──────────────────────────────────────────────
    private void GenerateDefaultEvents()
    {
        _events = new DailyEventData[]
        {
            new DailyEventData
            {
                EventId = "double_coins_weekend", DisplayName = "Double Coins Weekend!",
                Description = "Earn 2x coins all weekend!", Icon = null,
                TriggerType = EventTrigger.Weekend,
                CoinMultiplier = 2f
            },
            new DailyEventData
            {
                EventId = "double_gems_monday", DisplayName = "Gem Monday!",
                Description = "Earn 2x gems today!", Icon = null,
                TriggerType = EventTrigger.DayOfWeek, TargetDayOfWeek = 1,
                GemMultiplier = 2f
            },
            new DailyEventData
            {
                EventId = "speed_wednesday", DisplayName = "Speed Wednesday!",
                Description = "Frog runs faster today!", Icon = null,
                TriggerType = EventTrigger.DayOfWeek, TargetDayOfWeek = 3,
                SpeedMultiplier = 1.3f
            },
            new DailyEventData
            {
                EventId = "treasure_hunt", DisplayName = "Treasure Hunt!",
                Description = "Extra coins hidden in levels!", Icon = null,
                TriggerType = EventTrigger.DayOfWeek, TargetDayOfWeek = 5,
                CoinMultiplier = 1.5f
            },
            new DailyEventData
            {
                EventId = "monthly_event", DisplayName = "Monthly Mega Event!",
                Description = "Legendary rewards await!", Icon = null,
                TriggerType = EventTrigger.Monthly, TargetDayOfMonth = 1,
                CoinMultiplier = 3f, GemMultiplier = 2f
            },
        };
    }
}

// ──────────────────────────────────────────────────────────────
//  Data types
// ──────────────────────────────────────────────────────────────
[Serializable]
public class DailyEventData
{
    public string     EventId;
    public string     DisplayName;
    public string     Description;
    public Sprite     Icon;
    public EventTrigger TriggerType;
    public int        TargetDayOfWeek;   // 0=Sun..6=Sat
    public int        TargetDayOfMonth;  // 1..31
    public float      CoinMultiplier     = 1f;
    public float      GemMultiplier      = 1f;
    public float      SpeedMultiplier    = 1f;
}

public class DailyEvent
{
    public string  EventId       { get; }
    public string  DisplayName   { get; }
    public string  Description   { get; }
    public Sprite  Icon          { get; }
    public float   CoinMultiplier  { get; }
    public float   GemMultiplier   { get; }
    public float   SpeedMultiplier { get; }

    public DailyEvent(DailyEventData d)
    {
        EventId        = d.EventId;
        DisplayName    = d.DisplayName;
        Description    = d.Description;
        Icon           = d.Icon;
        CoinMultiplier  = d.CoinMultiplier;
        GemMultiplier   = d.GemMultiplier;
        SpeedMultiplier = d.SpeedMultiplier;
    }
}

public enum EventTrigger { Weekend, DayOfWeek, Monthly, Always }
