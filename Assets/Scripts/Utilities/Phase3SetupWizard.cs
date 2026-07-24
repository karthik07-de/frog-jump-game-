#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// Phase 3 one-click setup wizard.
/// Run via: JumpChain > Run Phase 3 Setup
/// </summary>
public static class Phase3SetupWizard
{
    [MenuItem("JumpChain/Run Phase 3 Setup")]
    public static void RunSetup()
    {
        CreateFolders();
        CreateScriptableObjects();
        Debug.Log("[JumpChain Phase 3] ✓ Setup complete!");

        EditorUtility.DisplayDialog("Jump Chain – Phase 3 Setup",
            "Phase 3 setup complete!\n\n" +
            "✓ Folder structure created\n" +
            "✓ ScriptableObject templates created\n\n" +
            "NEXT STEPS\n" +
            "──────────\n" +
            "1. Add SaveManager to PersistentManagers prefab\n" +
            "2. Add ShopManager + assign all ShopItemData assets\n" +
            "3. Add AchievementManager + assign AchievementData assets\n" +
            "4. Add DailyRewardManager (rewards auto-generated in code)\n" +
            "5. Add LuckySpinManager (rewards auto-generated in code)\n" +
            "6. Add MissionManager + assign MissionData pool\n" +
            "7. Add GemManager (already exists from Phase 2)\n" +
            "8. In each frog prefab, add SkinApplier component\n" +
            "9. Create ShopItemData SOs via: Create > JumpChain > Shop > Shop Item\n" +
            "10. Create WorldData SOs via: Create > JumpChain > World Data\n" +
            "11. Wire ShopUI, AchievementUI, etc. in MainMenuUIV3 Inspector\n" +
            "12. Add WorldMapController to WorldMap scene\n" +
            "See Assets/Scenes/Phase3SetupGuide.md for full details.",
            "Got it!");
    }

    private static void CreateFolders()
    {
        string[] folders =
        {
            "Assets/Scripts/Shop",
            "Assets/Scripts/Achievements",
            "Assets/Scripts/DailyReward",
            "Assets/Scripts/LuckySpin",
            "Assets/Scripts/Missions",
            "Assets/Scripts/WorldMap",
            "Assets/Resources/ShopItems",
            "Assets/Resources/Skins",
            "Assets/Resources/Accessories",
            "Assets/Resources/Worlds",
            "Assets/Resources/Achievements",
            "Assets/Resources/Missions",
            "Assets/Prefabs/Shop",
            "Assets/Prefabs/Skins",
            "Assets/Prefabs/UI/Shop",
            "Assets/Prefabs/UI/DailyReward",
            "Assets/Prefabs/UI/LuckySpin",
            "Assets/Prefabs/UI/Missions",
            "Assets/Prefabs/UI/Achievements",
            "Assets/UI/Shop",
            "Assets/UI/Achievements",
            "Assets/UI/DailyReward",
            "Assets/UI/Missions",
            "Assets/UI/WorldMap",
        };

        foreach (var path in folders)
        {
            string[] parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        AssetDatabase.Refresh();
        Debug.Log("[Phase3] Folders created.");
    }

    private static void CreateScriptableObjects()
    {
        // Create 10 WorldData assets
        string[] worldIds    = { "world_forest","world_snow","world_desert","world_candy",
                                  "world_volcano","world_space","world_underwater",
                                  "world_sky","world_robot","world_jungle" };
        string[] worldNames  = { "Forest","Snow","Desert","Candy Land",
                                  "Volcano","Space","Underwater",
                                  "Sky Islands","Robot Factory","Jungle Temple" };

        for (int i = 0; i < worldIds.Length; i++)
        {
            string path = $"Assets/Resources/Worlds/WorldData_{i+1:D2}.asset";
            if (AssetDatabase.LoadAssetAtPath<WorldData>(path) != null) continue;

            var w = ScriptableObject.CreateInstance<WorldData>();
            var so = new SerializedObject(w);
            so.FindProperty("WorldIndex").intValue      = i;
            so.FindProperty("WorldId").stringValue      = worldIds[i];
            so.FindProperty("DisplayName").stringValue  = worldNames[i];
            so.FindProperty("LevelCount").intValue      = 100;
            so.FindProperty("LevelStartIndex").intValue = i * 100;
            so.FindProperty("IsDefault").boolValue      = (i == 0);
            so.FindProperty("UnlockPrice").intValue     = i == 0 ? 0 : 500 + i * 100;
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(w, path);
        }

        // Create 15 SkinData shell assets
        CreateSkins();

        AssetDatabase.SaveAssets();
        Debug.Log("[Phase3] ScriptableObjects created.");
    }

    private static void CreateSkins()
    {
        string[] ids    = { "skin_classic","skin_ninja","skin_pirate","skin_robot","skin_samurai",
                            "skin_king","skin_wizard","skin_alien","skin_golden","skin_crystal",
                            "skin_cyber","skin_fire","skin_ice","skin_jungle","skin_space" };
        string[] names  = { "Classic","Ninja","Pirate","Robot","Samurai",
                            "King","Wizard","Alien","Golden","Crystal",
                            "Cyber","Fire","Ice","Jungle","Space" };
        int[]    prices = { 0,100,150,200,200,300,300,400,500,600,500,400,400,300,700 };
        bool[]   free   = { true,false,false,false,false,false,false,false,false,false,false,false,false,false,false };

        for (int i = 0; i < ids.Length; i++)
        {
            string skinPath = $"Assets/Resources/Skins/{names[i]}Skin.asset";
            if (AssetDatabase.LoadAssetAtPath<SkinData>(skinPath) == null)
            {
                var s = ScriptableObject.CreateInstance<SkinData>();
                var so = new SerializedObject(s);
                so.FindProperty("SkinId").stringValue     = ids[i];
                so.FindProperty("DisplayName").stringValue = $"{names[i]} Frog";
                so.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.CreateAsset(s, skinPath);
            }

            // Create matching ShopItem
            string shopPath = $"Assets/Resources/ShopItems/ShopItem_Skin_{names[i]}.asset";
            if (AssetDatabase.LoadAssetAtPath<ShopItemData>(shopPath) == null)
            {
                var item = ScriptableObject.CreateInstance<ShopItemData>();
                var so   = new SerializedObject(item);
                so.FindProperty("ItemId").stringValue      = ids[i];
                so.FindProperty("DisplayName").stringValue = $"{names[i]} Frog";
                so.FindProperty("Category").enumValueIndex = (int)ShopCategory.Characters;
                so.FindProperty("Price").intValue          = prices[i];
                so.FindProperty("IsFree").boolValue        = free[i];
                so.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.CreateAsset(item, shopPath);
            }
        }
    }
}
#endif
