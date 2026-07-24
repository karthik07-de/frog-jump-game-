using UnityEngine;

/// <summary>
/// ScriptableObject that describes a single level.
/// Create via Assets > Create > JumpChain > Level Data
/// </summary>
[CreateAssetMenu(menuName = "JumpChain/Level Data", fileName = "LevelData_")]
public class LevelData : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private int    _levelNumber  = 1;
    [SerializeField] private string _levelName    = "Learn the Jump";
    [TextArea(2, 4)]
    [SerializeField] private string _description  = "";

    [Header("Scene")]
    [SerializeField] private string _sceneName    = "Gameplay";

    [Header("Objectives")]
    [SerializeField] private int    _coinGoal     = 0;    // 0 = no goal
    [SerializeField] private int    _starThreshold1 = 0;  // coins for 1-star
    [SerializeField] private int    _starThreshold2 = 0;  // coins for 2-stars
    [SerializeField] private int    _starThreshold3 = 0;  // coins for 3-stars

    [Header("Rewards")]
    [SerializeField] private int    _baseReward   = 10;   // coins on completion
    [SerializeField] private int    _bonusReward  = 5;

    [Header("Layout")]
    [SerializeField] private float  _levelLength  = 100f;
    [SerializeField] private LevelLayout _layout;

    // ──────────────────────────────────────────────
    //  Public Getters
    // ──────────────────────────────────────────────
    public int         LevelNumber   => _levelNumber;
    public string      LevelName     => _levelName;
    public string      Description   => _description;
    public string      SceneName     => _sceneName;
    public int         CoinGoal      => _coinGoal;
    public int         BaseReward    => _baseReward;
    public int         BonusReward   => _bonusReward;
    public float       LevelLength   => _levelLength;
    public LevelLayout Layout        => _layout;

    public int GetStars(int coinsCollected)
    {
        if (coinsCollected >= _starThreshold3) return 3;
        if (coinsCollected >= _starThreshold2) return 2;
        if (coinsCollected >= _starThreshold1) return 1;
        return 0;
    }
}

// ──────────────────────────────────────────────────────────────
//  Supporting types (kept in same file for simplicity)
// ──────────────────────────────────────────────────────────────
[System.Serializable]
public class LevelLayout
{
    public LevelSegment[] Segments;
}

[System.Serializable]
public class LevelSegment
{
    public string SegmentPrefabKey; // key for ObjectPoolManager
    public Vector3 Position;
    public Quaternion Rotation;
}
