#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.U2D;
using UnityEditor.U2D;
using System.IO;

/// <summary>
/// Editor utility that creates Sprite Atlases for all UI texture folders.
/// Sprite atlases reduce draw calls and improve batching on mobile.
///
/// Run via: JumpChain > Build Sprite Atlases
///
/// Creates:
///   Assets/UI/Atlases/Atlas_UI_General.spriteatlase
///   Assets/UI/Atlases/Atlas_UI_Shop.spriteatlase
///   Assets/UI/Atlases/Atlas_UI_Icons.spriteatlase
/// </summary>
public static class SpriteAtlasBuilder
{
    private const string ATLAS_FOLDER = "Assets/UI/Atlases";

    [MenuItem("JumpChain/Build Sprite Atlases")]
    public static void BuildAll()
    {
        EnsureFolder();

        CreateAtlas("Atlas_UI_General", "Assets/UI/Sprites");
        CreateAtlas("Atlas_UI_Shop",    "Assets/UI/Shop");
        CreateAtlas("Atlas_UI_Icons",   "Assets/UI/Icons");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[SpriteAtlas] All atlases created/updated.");
    }

    private static void CreateAtlas(string atlasName, string sourceFolder)
    {
        if (!AssetDatabase.IsValidFolder(sourceFolder))
        {
            Debug.Log($"[SpriteAtlas] Skipping '{sourceFolder}' — folder not found.");
            return;
        }

        string path = $"{ATLAS_FOLDER}/{atlasName}.spriteatlase";

        SpriteAtlas atlas;
        if (AssetDatabase.LoadAssetAtPath<SpriteAtlas>(path) != null)
        {
            atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(path);
        }
        else
        {
            atlas = new SpriteAtlas();
            AssetDatabase.CreateAsset(atlas, path);
        }

        // Settings
        var settings = new SpriteAtlasTextureSettings
        {
            readable         = false,
            generateMipMaps  = false,
            sRGB             = true,
            filterMode       = FilterMode.Bilinear
        };
        atlas.SetTextureSettings(settings);

        var packingSettings = new SpriteAtlasPackingSettings
        {
            blockOffset  = 1,
            padding      = 4,
            enableRotation         = false,
            enableTightPacking     = false
        };
        atlas.SetPackingSettings(packingSettings);

        // Platform overrides — ASTC for iOS, ETC2 for Android
        var iosPlat = new TextureImporterPlatformSettings
        {
            name               = "iPhone",
            overridden         = true,
            maxTextureSize     = 2048,
            format             = TextureImporterFormat.ASTC_6x6,
            compressionQuality = 100
        };
        atlas.SetPlatformSettings(iosPlat);

        var androidPlat = new TextureImporterPlatformSettings
        {
            name               = "Android",
            overridden         = true,
            maxTextureSize     = 2048,
            format             = TextureImporterFormat.ETC2_RGBA8,
            compressionQuality = 100
        };
        atlas.SetPlatformSettings(androidPlat);

        // Add source folder as a packable
        var folder = AssetDatabase.LoadAssetAtPath<DefaultAsset>(sourceFolder);
        if (folder != null)
            atlas.Add(new Object[] { folder });

        EditorUtility.SetDirty(atlas);
        Debug.Log($"[SpriteAtlas] '{atlasName}' configured from '{sourceFolder}'.");
    }

    private static void EnsureFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/UI"))
            AssetDatabase.CreateFolder("Assets", "UI");
        if (!AssetDatabase.IsValidFolder(ATLAS_FOLDER))
            AssetDatabase.CreateFolder("Assets/UI", "Atlases");
    }
}
#endif
