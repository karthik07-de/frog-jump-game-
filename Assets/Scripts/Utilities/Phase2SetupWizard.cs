#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// Phase 2 one-click setup wizard.
/// Run via: JumpChain > Run Phase 2 Setup
/// </summary>
public static class Phase2SetupWizard
{
    [MenuItem("JumpChain/Run Phase 2 Setup")]
    public static void RunSetup()
    {
        CreateFolders();
        VFXPrefabSetupV2.CreateAll();
        FrogAnimatorSetupV2.Create();
        MaterialLibraryV2.CreateAll();
        GPUInstancingHelper.EnableAll();
        OcclusionCullingHelper.MarkStatic();

        Debug.Log("[JumpChain Phase 2] ✓ Setup complete!");
        EditorUtility.DisplayDialog("Jump Chain – Phase 2 Setup",
            "Phase 2 setup complete!\n\n" +
            "✓ VFX particle prefabs created\n" +
            "✓ Phase 2 Frog Animator Controller created\n" +
            "✓ Phase 2 materials created\n" +
            "✓ GPU Instancing enabled on all materials\n" +
            "✓ Occlusion Static marked\n\n" +
            "Next steps:\n" +
            "1. Assign PlayerAnimatorV2 instead of PlayerAnimator on Frog prefab\n" +
            "2. Assign new FrogAnimatorControllerV2 to the Animator component\n" +
            "3. Add DoubleJump component to Frog prefab\n" +
            "4. Add PlayerTrail component to Frog prefab\n" +
            "5. Assign Phase 2 VFX prefabs to VFXManagerExtended\n" +
            "6. Assign Phase 2 audio clips to AudioManagerExtended\n" +
            "7. Add GemManager to PersistentManagers prefab\n" +
            "8. Add CoinManager to PersistentManagers prefab\n" +
            "9. Bake lighting and occlusion\n" +
            "10. Run: JumpChain > Optimize Textures for Mobile",
            "Got it!");
    }

    private static void CreateFolders()
    {
        string[] folders =
        {
            "Assets/Scripts/Environment",
            "Assets/Scripts/Gameplay/Obstacles",
            "Assets/Prefabs/Obstacles",
            "Assets/Prefabs/Collectibles",
            "Assets/Audio/SFX/Obstacles",
            "Assets/Audio/SFX/Player",
            "Assets/Audio/Ambient",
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
    }
}
#endif
