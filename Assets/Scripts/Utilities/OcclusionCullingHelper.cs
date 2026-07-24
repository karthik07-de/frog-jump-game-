#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor utility that marks all static environment objects as
/// Occluder Static + Occludee Static so Unity's occlusion culling
/// bake can process them.
///
/// Run via: JumpChain > Mark Occlusion Static
/// Then bake via Window > Rendering > Occlusion Culling > Bake.
/// </summary>
public static class OcclusionCullingHelper
{
    [MenuItem("JumpChain/Mark Occlusion Static")]
    public static void MarkStatic()
    {
        int count = 0;
        // Find all renderers in Environment layer
        var allObjects = GameObject.FindObjectsOfType<Renderer>();

        foreach (var r in allObjects)
        {
            string name = r.gameObject.name.ToLower();
            // Skip player, VFX, UI, and dynamic objects
            if (r.gameObject.CompareTag("Player"))  continue;
            if (r.gameObject.CompareTag("Obstacle") && r.GetComponent<Rigidbody>() != null) continue;
            if (r.gameObject.layer == LayerMask.NameToLayer("UI")) continue;

            var flags = GameObjectUtility.GetStaticEditorFlags(r.gameObject);
            flags |= StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic;
            GameObjectUtility.SetStaticEditorFlags(r.gameObject, flags);
            count++;
        }

        Debug.Log($"[Occlusion] Marked {count} objects as Occlusion Static.");
        EditorUtility.DisplayDialog("Occlusion Static",
            $"Marked {count} objects as Occlusion Static.\n" +
            "Now bake via:\n  Window → Rendering → Occlusion Culling → Bake",
            "OK");
    }

    [MenuItem("JumpChain/Mark Lightmap Static")]
    public static void MarkLightmapStatic()
    {
        int count = 0;
        var allObjects = GameObject.FindObjectsOfType<MeshRenderer>();

        foreach (var r in allObjects)
        {
            if (r.gameObject.CompareTag("Player")) continue;
            if (r.GetComponent<Rigidbody>() != null) continue; // dynamic objects

            var flags = GameObjectUtility.GetStaticEditorFlags(r.gameObject);
            flags |= StaticEditorFlags.ContributeGI;
            GameObjectUtility.SetStaticEditorFlags(r.gameObject, flags);
            r.receiveGI = ReceiveGI.Lightmaps;
            count++;
        }

        Debug.Log($"[Lightmap] Marked {count} renderers as Contribute GI.");
    }
}
#endif
