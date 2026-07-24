#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor utility — applies mobile-optimized texture import settings
/// to all textures in Assets/Textures and Assets/UI.
///
/// Settings applied:
///   • Android:  ETC2 RGBA8 / ASTC 6x6 for modern devices
///   • iOS:      ASTC 6x6 (supported on A7+ / all modern iPhones)
///   • Max size:  512 for UI, 1024 for world textures, 2048 for hero assets
///   • Generate mipmaps: off for UI, on for world
///   • Aniso level: 2 for world, 1 for UI
///
/// Run via: JumpChain > Optimize Textures for Mobile
/// </summary>
public static class TextureOptimizer
{
    [MenuItem("JumpChain/Optimize Textures for Mobile")]
    public static void OptimizeAll()
    {
        int changed = 0;

        // World textures
        changed += ProcessFolder("Assets/Textures",
            maxSize: 1024, genMips: true,  aniso: 2,
            androidFormat: TextureImporterFormat.ETC2_RGBA8,
            iosFormat:     TextureImporterFormat.ASTC_6x6);

        // UI textures (sprites)
        changed += ProcessFolder("Assets/UI",
            maxSize: 512,  genMips: false, aniso: 1,
            androidFormat: TextureImporterFormat.ETC2_RGBA8,
            iosFormat:     TextureImporterFormat.ASTC_6x6,
            isSprite: true);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[TextureOptimizer] Processed {changed} textures.");
    }

    private static int ProcessFolder(string folder, int maxSize, bool genMips, int aniso,
        TextureImporterFormat androidFormat, TextureImporterFormat iosFormat,
        bool isSprite = false)
    {
        if (!AssetDatabase.IsValidFolder(folder)) return 0;

        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { folder });
        int count = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) continue;

            bool dirty = false;

            // Sprite type
            if (isSprite && imp.textureType != TextureImporterType.Sprite)
            { imp.textureType = TextureImporterType.Sprite; dirty = true; }

            // Mip maps
            if (imp.mipmapEnabled != genMips)
            { imp.mipmapEnabled = genMips; dirty = true; }

            // Aniso
            if (imp.anisoLevel != aniso)
            { imp.anisoLevel = aniso; dirty = true; }

            // Android platform settings
            var android = imp.GetPlatformTextureSettings("Android");
            if (!android.overridden || android.maxTextureSize > maxSize
                || android.format != androidFormat)
            {
                android.overridden     = true;
                android.maxTextureSize = maxSize;
                android.format         = androidFormat;
                android.compressionQuality = 100;
                imp.SetPlatformTextureSettings(android);
                dirty = true;
            }

            // iOS platform settings
            var ios = imp.GetPlatformTextureSettings("iPhone");
            if (!ios.overridden || ios.maxTextureSize > maxSize
                || ios.format != iosFormat)
            {
                ios.overridden     = true;
                ios.maxTextureSize = maxSize;
                ios.format         = iosFormat;
                ios.compressionQuality = 100;
                imp.SetPlatformTextureSettings(ios);
                dirty = true;
            }

            if (dirty)
            {
                EditorUtility.SetDirty(imp);
                imp.SaveAndReimport();
                count++;
            }
        }

        return count;
    }
}
#endif
