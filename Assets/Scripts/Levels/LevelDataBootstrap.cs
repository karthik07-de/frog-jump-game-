#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor utility – creates all 10 LevelData ScriptableObject assets
/// in Assets/Resources/LevelData/ if they don't already exist.
/// Run once via menu: JumpChain > Bootstrap Level Data
/// </summary>
public static class LevelDataBootstrap
{
    private struct LevelTemplate
    {
        public int    Number;
        public string Name;
        public string Description;
        public float  Length;
        public int    BaseReward;
        public int    Star1, Star2, Star3;
    }

    private static readonly LevelTemplate[] Templates =
    {
        new LevelTemplate { Number=1,  Name="Learn the Jump",    Description="Tap to jump over your first obstacle!",         Length=60f,  BaseReward=10,  Star1=2,  Star2=4,  Star3=5  },
        new LevelTemplate { Number=2,  Name="Rock Jumper",       Description="Jump over the rocks in your path.",             Length=65f,  BaseReward=12,  Star1=4,  Star2=6,  Star3=8  },
        new LevelTemplate { Number=3,  Name="Coin Collector",    Description="Grab all the coins along the way!",             Length=70f,  BaseReward=12,  Star1=8,  Star2=12, Star3=15 },
        new LevelTemplate { Number=4,  Name="Cross the Gap",     Description="Don't fall into the water gap!",               Length=75f,  BaseReward=14,  Star1=4,  Star2=6,  Star3=8  },
        new LevelTemplate { Number=5,  Name="Moving Ground",     Description="Time your jumps on the moving platform.",       Length=80f,  BaseReward=14,  Star1=5,  Star2=8,  Star3=10 },
        new LevelTemplate { Number=6,  Name="Spring Frog",       Description="Use the jump pads to fly high!",               Length=85f,  BaseReward=15,  Star1=5,  Star2=8,  Star3=10 },
        new LevelTemplate { Number=7,  Name="Double Trouble",    Description="Two types of obstacles ahead – stay sharp!",   Length=90f,  BaseReward=16,  Star1=6,  Star2=9,  Star3=12 },
        new LevelTemplate { Number=8,  Name="Full Harvest",      Description="Don't miss a single coin!",                    Length=95f,  BaseReward=18,  Star1=12, Star2=16, Star3=20 },
        new LevelTemplate { Number=9,  Name="Long Jump",         Description="The longest gap you've seen so far!",          Length=120f, BaseReward=18,  Star1=5,  Star2=8,  Star3=10 },
        new LevelTemplate { Number=10, Name="Mini Boss Course",  Description="A full obstacle course to prove your skills!", Length=150f, BaseReward=30,  Star1=10, Star2=18, Star3=25 },
    };

    [MenuItem("JumpChain/Bootstrap Level Data")]
    public static void CreateAllLevelData()
    {
        const string folder = "Assets/Resources/LevelData";

        // Ensure folder exists
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets/Resources", "LevelData");

        foreach (var t in Templates)
        {
            string path = $"{folder}/LevelData_{t.Number:D2}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<LevelData>(path);
            if (existing != null) continue; // skip if already exists

            var data = ScriptableObject.CreateInstance<LevelData>();
            // Use SerializedObject to set private fields
            var so = new SerializedObject(data);
            so.FindProperty("_levelNumber").intValue   = t.Number;
            so.FindProperty("_levelName").stringValue  = t.Name;
            so.FindProperty("_description").stringValue= t.Description;
            so.FindProperty("_levelLength").floatValue = t.Length;
            so.FindProperty("_baseReward").intValue    = t.BaseReward;
            so.FindProperty("_starThreshold1").intValue= t.Star1;
            so.FindProperty("_starThreshold2").intValue= t.Star2;
            so.FindProperty("_starThreshold3").intValue= t.Star3;
            so.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.CreateAsset(data, path);
            Debug.Log($"[Bootstrap] Created {path}");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[Bootstrap] All LevelData assets created.");
    }
}
#endif
