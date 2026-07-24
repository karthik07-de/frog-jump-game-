#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Linq;

/// <summary>
/// Editor utility — auto-adds LODGroup components to environment prefabs
/// that contain "_LOD0", "_LOD1", "_LOD2" suffixed child objects.
///
/// Run via: JumpChain > Build LOD Groups
/// </summary>
public static class LODGroupBuilder
{
    [MenuItem("JumpChain/Build LOD Groups")]
    public static void BuildAll()
    {
        int count = 0;
        // Find all prefabs in the Models and Prefabs folders
        string[] guids = AssetDatabase.FindAssets("t:Prefab",
            new[] { "Assets/Models", "Assets/Prefabs/Environment" });

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var root    = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (root == null) continue;

            // Check if it already has LODGroup
            if (root.GetComponent<LODGroup>() != null) continue;

            // Check if it has LOD children
            bool hasLODs = root.GetComponentsInChildren<Transform>()
                .Any(t => t.name.Contains("_LOD0") || t.name.Contains("_LOD1"));

            if (!hasLODs) continue;

            using (var edit = new PrefabUtility.EditPrefabContentsScope(path))
            {
                var go    = edit.prefabContentsRoot;
                var group = go.AddComponent<LODGroup>();

                var lod0Renderers = GetRenderersWithSuffix(go, "_LOD0");
                var lod1Renderers = GetRenderersWithSuffix(go, "_LOD1");
                var lod2Renderers = GetRenderersWithSuffix(go, "_LOD2");

                var lods = new System.Collections.Generic.List<LOD>();

                if (lod0Renderers.Length > 0)
                    lods.Add(new LOD(0.6f, lod0Renderers));
                if (lod1Renderers.Length > 0)
                    lods.Add(new LOD(0.25f, lod1Renderers));
                if (lod2Renderers.Length > 0)
                    lods.Add(new LOD(0.08f, lod2Renderers));

                group.SetLODs(lods.ToArray());
                group.RecalculateBounds();
                count++;
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"[LOD] Built LOD groups on {count} prefabs.");
    }

    private static Renderer[] GetRenderersWithSuffix(GameObject root, string suffix)
    {
        return root.GetComponentsInChildren<Transform>()
            .Where(t => t.name.EndsWith(suffix))
            .SelectMany(t => t.GetComponentsInChildren<Renderer>())
            .ToArray();
    }
}
#endif
