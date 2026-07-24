#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// One-click project setup wizard.
/// Run via: JumpChain > Run Full Setup
/// 
/// Creates all required folders, level data, prefabs,
/// and configures build settings.
/// </summary>
public static class ProjectSetupWizard
{
    [MenuItem("JumpChain/Run Full Setup")]
    public static void RunSetup()
    {
        CreateFolders();
        LevelDataBootstrap.CreateAllLevelData();
        FrogAnimatorSetup.CreateAnimator();
        LevelSegmentPrefabs.CreateAll();
        ConfigureBuildSettings();

        Debug.Log("[JumpChain] ✓ Full project setup complete!");
        EditorUtility.DisplayDialog("JumpChain Setup",
            "Project setup complete!\n\n" +
            "Next steps:\n" +
            "1. Import your art assets into Assets/Models and Assets/Textures\n" +
            "2. Create animation clips and assign to FrogAnimatorController\n" +
            "3. Build your scene using the prefabs in Assets/Prefabs\n" +
            "4. Assign audio clips in AudioManager\n" +
            "5. Assign VFX prefabs in VFXManager",
            "Got it!");
    }

    // ──────────────────────────────────────────────
    //  Folders
    // ──────────────────────────────────────────────
    private static void CreateFolders()
    {
        string[] folders =
        {
            "Assets/Animations",
            "Assets/Audio",
            "Assets/Audio/Music",
            "Assets/Audio/SFX",
            "Assets/Audio/Ambient",
            "Assets/Materials",
            "Assets/Models",
            "Assets/Models/Player",
            "Assets/Models/Environment",
            "Assets/Models/Obstacles",
            "Assets/Prefabs",
            "Assets/Prefabs/Player",
            "Assets/Prefabs/Obstacles",
            "Assets/Prefabs/Coins",
            "Assets/Prefabs/Segments",
            "Assets/Prefabs/VFX",
            "Assets/Prefabs/UI",
            "Assets/Prefabs/Managers",
            "Assets/Prefabs/Environment",
            "Assets/Resources",
            "Assets/Resources/LevelData",
            "Assets/Scenes",
            "Assets/Scripts/Player",
            "Assets/Scripts/Camera",
            "Assets/Scripts/UI",
            "Assets/Scripts/Managers",
            "Assets/Scripts/Gameplay",
            "Assets/Scripts/Levels",
            "Assets/Scripts/Utilities",
            "Assets/Textures",
            "Assets/UI",
            "Assets/UI/Icons",
            "Assets/UI/Sprites",
            "Assets/VFX",
            "Assets/VFX/Particles",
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
        Debug.Log("[Setup] Folders created.");
    }

    // ──────────────────────────────────────────────
    //  Build Settings
    // ──────────────────────────────────────────────
    private static void ConfigureBuildSettings()
    {
        // Set target frame rate
        PlayerSettings.defaultInterfaceOrientation   = UIOrientation.Portrait;
        PlayerSettings.stripEngineCode               = true;

        // Android
        PlayerSettings.Android.targetArchitectures   =
            AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;

        // iOS
        PlayerSettings.iOS.targetDevice              = iOSTargetDevice.iPhoneAndiPad;

        Debug.Log("[Setup] Build settings configured for Android + iOS.");
    }
}
#endif
