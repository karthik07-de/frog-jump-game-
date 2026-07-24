#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor utility — enables GPU Instancing on all materials in
/// Assets/Materials. Also enables instancing on environment prefabs
/// that share materials (grass, trees, rocks).
///
/// Run via: JumpChain > Enable GPU Instancing
/// </summary>
public static class GPUInstancingHelper
{
    [MenuItem("JumpChain/Enable GPU Instancing")]
    public static void EnableAll()
    {
        int count = 0;
        string[] guids = AssetDatabase.FindAssets("t:Material", new[] { "Assets/Materials" });

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) continue;

            if (!mat.enableInstancing)
            {
                mat.enableInstancing = true;
                EditorUtility.SetDirty(mat);
                count++;
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"[GPU Instancing] Enabled on {count} materials.");
    }
}
#endif
