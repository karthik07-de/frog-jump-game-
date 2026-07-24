#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor utility to create all 10 level segment prefabs using primitive
/// geometry so the project is immediately playable without external assets.
/// Run via: JumpChain > Create Level Segment Prefabs
/// 
/// Each segment is a self-contained track chunk (10 m length) with:
///   - Ground plane
///   - Level-specific obstacles/coins/platforms
/// </summary>
public static class LevelSegmentPrefabs
{
    private const string PREFAB_FOLDER = "Assets/Prefabs/Segments";

    [MenuItem("JumpChain/Create Level Segment Prefabs")]
    public static void CreateAll()
    {
        EnsureFolder();

        CreateSegment_FlatGround();
        CreateSegment_RockObstacle();
        CreateSegment_CoinRow();
        CreateSegment_WaterGap();
        CreateSegment_MovingPlatform();
        CreateSegment_JumpPad();
        CreateSegment_DoubleObstacle();
        CreateSegment_CoinCourse();
        CreateSegment_LongGap();
        CreateSegment_MiniBoss();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[Segments] All level segment prefabs created.");
    }

    // ──────────────────────────────────────────────
    //  Helper
    // ──────────────────────────────────────────────
    private static void EnsureFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder(PREFAB_FOLDER))
            AssetDatabase.CreateFolder("Assets/Prefabs", "Segments");
    }

    private static GameObject CreateGround(Transform parent,
        float length = 10f, float width = 6f)
    {
        var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.SetParent(parent);
        ground.transform.localPosition = new Vector3(0f, -0.5f, length * 0.5f);
        ground.transform.localScale    = new Vector3(width, 1f, length);
        ground.tag = "Ground";

        // Green material
        var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.color = new Color(0.3f, 0.7f, 0.2f);
        ground.GetComponent<Renderer>().material = mat;
        return ground;
    }

    private static GameObject CreateRock(Vector3 localPos, Transform parent)
    {
        var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        rock.name = "Rock";
        rock.transform.SetParent(parent);
        rock.transform.localPosition = localPos;
        rock.transform.localScale    = new Vector3(0.8f, 0.7f, 0.8f);
        rock.tag = "Obstacle";
        rock.AddComponent<StaticObstacle>();
        var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.color = new Color(0.55f, 0.5f, 0.45f);
        rock.GetComponent<Renderer>().material = mat;
        return rock;
    }

    private static GameObject CreateCoin(Vector3 localPos, Transform parent)
    {
        var coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        coin.name = "Coin";
        coin.transform.SetParent(parent);
        coin.transform.localPosition = localPos;
        coin.transform.localScale    = new Vector3(0.4f, 0.06f, 0.4f);
        coin.tag = "Coin";
        coin.AddComponent<CoinPickup>();
        var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.color = new Color(1f, 0.85f, 0.1f);
        coin.GetComponent<Renderer>().material = mat;
        // Make trigger
        coin.GetComponent<Collider>().isTrigger = true;
        return coin;
    }

    // ──────────────────────────────────────────────
    //  Segment Creators
    // ──────────────────────────────────────────────
    private static void CreateSegment_FlatGround()
    {
        var root = new GameObject("Seg_FlatGround");
        CreateGround(root.transform);
        SavePrefab(root, "Seg_FlatGround");
        GameObject.DestroyImmediate(root);
    }

    private static void CreateSegment_RockObstacle()
    {
        var root = new GameObject("Seg_RockObstacle");
        CreateGround(root.transform);
        CreateRock(new Vector3(0f,  0.35f, 5f), root.transform);
        CreateRock(new Vector3(-2f, 0.35f, 8f), root.transform);
        SavePrefab(root, "Seg_RockObstacle");
        GameObject.DestroyImmediate(root);
    }

    private static void CreateSegment_CoinRow()
    {
        var root = new GameObject("Seg_CoinRow");
        CreateGround(root.transform);
        for (int i = 0; i < 5; i++)
            CreateCoin(new Vector3(0f, 1f, 2f + i * 1.5f), root.transform);
        SavePrefab(root, "Seg_CoinRow");
        GameObject.DestroyImmediate(root);
    }

    private static void CreateSegment_WaterGap()
    {
        var root = new GameObject("Seg_WaterGap");

        // Two platforms either side of a gap
        var platA = GameObject.CreatePrimitive(PrimitiveType.Cube);
        platA.name = "PlatformA"; platA.transform.SetParent(root.transform);
        platA.transform.localPosition = new Vector3(0f, -0.5f, 2f);
        platA.transform.localScale    = new Vector3(6f, 1f, 4f);
        platA.tag = "Ground";

        var platB = GameObject.CreatePrimitive(PrimitiveType.Cube);
        platB.name = "PlatformB"; platB.transform.SetParent(root.transform);
        platB.transform.localPosition = new Vector3(0f, -0.5f, 8f);
        platB.transform.localScale    = new Vector3(6f, 1f, 4f);
        platB.tag = "Ground";

        // Water (visual + death trigger)
        var water = GameObject.CreatePrimitive(PrimitiveType.Cube);
        water.name = "Water"; water.transform.SetParent(root.transform);
        water.transform.localPosition = new Vector3(0f, -0.6f, 5f);
        water.transform.localScale    = new Vector3(6f, 0.2f, 2f);
        water.tag = "Obstacle";
        water.GetComponent<Collider>().isTrigger = true;
        var wmat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        wmat.color = new Color(0.1f, 0.4f, 0.9f, 0.7f);
        water.GetComponent<Renderer>().material = wmat;

        root.AddComponent<WaterGap>();
        SavePrefab(root, "Seg_WaterGap");
        GameObject.DestroyImmediate(root);
    }

    private static void CreateSegment_MovingPlatform()
    {
        var root = new GameObject("Seg_MovingPlatform");
        CreateGround(root.transform, 4f); // short start pad
        
        var movPlat = GameObject.CreatePrimitive(PrimitiveType.Cube);
        movPlat.name = "MovingPlatform"; movPlat.transform.SetParent(root.transform);
        movPlat.transform.localPosition = new Vector3(0f, 0f, 6f);
        movPlat.transform.localScale    = new Vector3(3f, 0.3f, 3f);
        movPlat.tag = "Ground";
        var mp = movPlat.AddComponent<MovingPlatform>();
        var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.color = new Color(0.8f, 0.5f, 0.2f);
        movPlat.GetComponent<Renderer>().material = mat;

        var endPad = GameObject.CreatePrimitive(PrimitiveType.Cube);
        endPad.name = "EndPad"; endPad.transform.SetParent(root.transform);
        endPad.transform.localPosition = new Vector3(0f, -0.5f, 9f);
        endPad.transform.localScale    = new Vector3(6f, 1f, 2f);
        endPad.tag = "Ground";

        SavePrefab(root, "Seg_MovingPlatform");
        GameObject.DestroyImmediate(root);
    }

    private static void CreateSegment_JumpPad()
    {
        var root = new GameObject("Seg_JumpPad");
        CreateGround(root.transform);

        var pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pad.name = "JumpPad"; pad.transform.SetParent(root.transform);
        pad.transform.localPosition = new Vector3(0f, 0.1f, 5f);
        pad.transform.localScale    = new Vector3(1.5f, 0.1f, 1.5f);
        pad.tag = "JumpPad";
        pad.GetComponent<Collider>().isTrigger = true;
        pad.AddComponent<JumpPad>();
        var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.color = new Color(1f, 0.3f, 0.3f);
        pad.GetComponent<Renderer>().material = mat;

        SavePrefab(root, "Seg_JumpPad");
        GameObject.DestroyImmediate(root);
    }

    private static void CreateSegment_DoubleObstacle()
    {
        var root = new GameObject("Seg_DoubleObstacle");
        CreateGround(root.transform);
        CreateRock(new Vector3(-1f, 0.35f, 4f), root.transform);
        CreateRock(new Vector3(1f,  0.35f, 7f), root.transform);
        CreateCoin(new Vector3(0f,  1f,    5.5f), root.transform);
        SavePrefab(root, "Seg_DoubleObstacle");
        GameObject.DestroyImmediate(root);
    }

    private static void CreateSegment_CoinCourse()
    {
        var root = new GameObject("Seg_CoinCourse");
        CreateGround(root.transform);
        float[] xs = { -2f, 0f, 2f, -1f, 1f, 0f };
        for (int i = 0; i < xs.Length; i++)
            CreateCoin(new Vector3(xs[i], 1f, 1.5f + i * 1.3f), root.transform);
        CreateRock(new Vector3(1f, 0.35f, 5f), root.transform);
        SavePrefab(root, "Seg_CoinCourse");
        GameObject.DestroyImmediate(root);
    }

    private static void CreateSegment_LongGap()
    {
        var root = new GameObject("Seg_LongGap");

        var platA = GameObject.CreatePrimitive(PrimitiveType.Cube);
        platA.name = "Start"; platA.transform.SetParent(root.transform);
        platA.transform.localPosition = new Vector3(0f, -0.5f, 1.5f);
        platA.transform.localScale    = new Vector3(6f, 1f, 3f);
        platA.tag = "Ground";

        var platB = GameObject.CreatePrimitive(PrimitiveType.Cube);
        platB.name = "End"; platB.transform.SetParent(root.transform);
        platB.transform.localPosition = new Vector3(0f, -0.5f, 8.5f);
        platB.transform.localScale    = new Vector3(6f, 1f, 3f);
        platB.tag = "Ground";

        // Abyss
        var abyss = GameObject.CreatePrimitive(PrimitiveType.Cube);
        abyss.name = "Abyss"; abyss.transform.SetParent(root.transform);
        abyss.transform.localPosition = new Vector3(0f, -2f, 5f);
        abyss.transform.localScale    = new Vector3(6f, 0.2f, 4f);
        abyss.tag = "Obstacle";
        abyss.GetComponent<Collider>().isTrigger = true;

        SavePrefab(root, "Seg_LongGap");
        GameObject.DestroyImmediate(root);
    }

    private static void CreateSegment_MiniBoss()
    {
        var root = new GameObject("Seg_MiniBoss");
        // Long ground with mixed hazards
        CreateGround(root.transform, 20f);

        CreateRock(new Vector3(-1f, 0.35f, 3f),  root.transform);
        CreateRock(new Vector3(1f,  0.35f, 6f),  root.transform);
        CreateCoin(new Vector3(0f,  1f,    4.5f), root.transform);
        CreateCoin(new Vector3(-2f, 1f,    7f),   root.transform);
        CreateCoin(new Vector3(2f,  1f,    9f),   root.transform);
        CreateRock(new Vector3(0f,  0.35f, 11f),  root.transform);
        CreateRock(new Vector3(-1f, 0.35f, 14f),  root.transform);
        CreateRock(new Vector3(1f,  0.35f, 16f),  root.transform);
        CreateCoin(new Vector3(0f,  1f,    12.5f),root.transform);
        CreateCoin(new Vector3(0f,  1f,    18f),  root.transform);

        SavePrefab(root, "Seg_MiniBoss");
        GameObject.DestroyImmediate(root);
    }

    // ──────────────────────────────────────────────
    //  Save
    // ──────────────────────────────────────────────
    private static void SavePrefab(GameObject go, string name)
    {
        string path = $"{PREFAB_FOLDER}/{name}.prefab";
        PrefabUtility.SaveAsPrefabAsset(go, path);
        Debug.Log($"[Segments] Saved {path}");
    }
}
#endif
