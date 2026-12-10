using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Ruta: Assets/_Project/Scripts/Editor/NekoAscendHit8Setup.cs
/// Menú: NekoAscend > Hito 8 - Crear enemigo  y  NekoAscend > Hito 10 - Construir Nivel 1
/// </summary>
public static class NekoAscendHit8Setup
{
    const string SpritePath = "Assets/_Project/Art/Sprites/Placeholder_Square.png";
    const string TilePath = "Assets/_Project/Art/Tilesets/Placeholder_Ground.asset";
    const string EnemyPrefabPath = "Assets/_Project/Prefabs/Enemies/Purgador.prefab";

    // Plataformas del Nivel 1: { fila Y, X inicial, X final }  (1 unidad = 1 tile)
    static readonly int[][] Platforms =
    {
        new[] { 3, 8, 13 },  new[] { 6, 16, 21 },  new[] { 9, 22, 27 },
        new[] { 12, 12, 18 }, new[] { 15, 5, 10 },  new[] { 18, 12, 14 },
        new[] { 21, 18, 24 }, new[] { 24, 8, 15 },  new[] { 27, 2, 6 },
        new[] { 30, 10, 12 }, new[] { 33, 16, 22 }, new[] { 36, 23, 27 },
        new[] { 39, 14, 20 }, new[] { 42, 6, 12 },  new[] { 45, 14, 19 }
    };

    // Pinchos: { X, Y de la fila de la plataforma }
    static readonly int[][] Spikes =
    {
        new[] { 19, 6 }, new[] { 7, 15 }, new[] { 21, 21 }, new[] { 19, 33 }, new[] { 9, 42 }
    };

    // Checkpoints: { X, Y de la fila de la plataforma }
    static readonly int[][] Checkpoints =
    {
        new[] { 15, 12 }, new[] { 11, 24 }, new[] { 25, 36 }
    };

    const int Width = 30;
    const int Height = 52;

    // ------------------------------------------------------------------ MENÚS

    [MenuItem("NekoAscend/Hito 8 - Crear enemigo perseguidor")]
    public static void CreateEnemyMenu()
    {
        var player = FindPlayer();
        Vector3 pos = player != null ? player.transform.position + Vector3.down * 12f : Vector3.zero;
        var enemy = CreateEnemy(pos);
        Selection.activeGameObject = enemy;
        MarkDirty(enemy);
        Debug.Log("Purgador creado. Dale Play y empieza a perseguirte después de 2 segundos.");
    }

    [MenuItem("NekoAscend/Hito 10 - Construir Nivel 1 completo")]
    public static void BuildLevel1()
    {
        var old = GameObject.Find("Level_01");
        if (old != null) UnityEngine.Object.DestroyImmediate(old);

        var root = new GameObject("Level_01");

        // ----- Grid + Tilemap -----
        var grid = new GameObject("Grid");
        grid.transform.SetParent(root.transform);
        grid.AddComponent<Grid>();

        var tmGo = new GameObject("Ground");
        tmGo.transform.SetParent(grid.transform);
        var tm = tmGo.AddComponent<Tilemap>();
        var tr = tmGo.AddComponent<TilemapRenderer>();
        tmGo.AddComponent<CompositeCollider2D>();            // añade Rigidbody2D solo
        var rb = tmGo.GetComponent<Rigidbody2D>();
        if (rb != null) rb.bodyType = RigidbodyType2D.Static;
        var tc = tmGo.AddComponent<TilemapCollider2D>();
        tc.compositeOperation = Collider2D.CompositeOperation.Merge;
        tm.color = new Color(0.23f, 0.18f, 0.56f);           // violeta #3A2E8F
        TrySortingLayer(tr, "Ground");
        TrySetLayer(tmGo, "Ground");

        var tile = GetTile();

        // Suelo y paredes
        for (int x = 0; x < Width; x++)
        {
            tm.SetTile(new Vector3Int(x, 0, 0), tile);
            tm.SetTile(new Vector3Int(x, -1, 0), tile);
        }
        for (int y = -1; y < Height; y++)
        {
            tm.SetTile(new Vector3Int(0, y, 0), tile);
            tm.SetTile(new Vector3Int(Width - 1, y, 0), tile);
        }
        // Plataformas
        foreach (var p in Platforms)
            for (int x = p[1]; x <= p[2]; x++)
                tm.SetTile(new Vector3Int(x, p[0], 0), tile);

        // ----- Pinchos -----
        var hazards = new GameObject("Hazards");
        hazards.transform.SetParent(root.transform);
        foreach (var s in Spikes)
        {
            var go = MakeBlock("Pinchos", hazards.transform,
                new Vector3(s[0] + 0.5f, s[1] + 1f + 0.25f, 0f),
                new Vector3(1f, 0.5f, 1f), new Color(1f, 0.18f, 0.58f), "Hazard", true);
            TryAdd(go, "Hazard");
        }

        // ----- Checkpoints -----
        var cps = new GameObject("Checkpoints");
        cps.transform.SetParent(root.transform);
        int n = 1;
        foreach (var c in Checkpoints)
        {
            var go = MakeBlock("Checkpoint_" + n++, cps.transform,
                new Vector3(c[0] + 0.5f, c[1] + 1f + 0.5f, 0f),
                new Vector3(0.5f, 1f, 1f), new Color(0.49f, 1f, 0.42f), null, true);
            var col = go.GetComponent<BoxCollider2D>();
            col.size = new Vector2(2f, 1.5f);
            TrySetTag(go, "Checkpoint");
            TryAdd(go, "Checkpoint");
        }

        // ----- Meta -----
        var exit = MakeBlock("LevelExit", root.transform,
            new Vector3(16.5f, 47f, 0f), new Vector3(1.5f, 2f, 1f),
            new Color(1f, 0.82f, 0.25f), null, true);
        exit.AddComponent<LevelExit>();

        // ----- Jugador al inicio y enemigo -----
        var player = FindPlayer();
        Vector3 start = new Vector3(3.5f, 2f, 0f);
        if (player != null)
        {
            player.transform.position = start;
            var prb = player.GetComponent<Rigidbody2D>();
            if (prb != null) prb.linearVelocity = Vector2.zero;
        }
        else
        {
            Debug.LogWarning("No encontré el Player (tag Player) en esta escena. Colócalo manualmente en X=3.5, Y=2.");
        }

        CreateEnemy(new Vector3(3.5f, -10f, 0f));

        MarkDirty(root);
        Selection.activeGameObject = root;
        Debug.Log("Nivel 1 construido. Guarda la escena (Ctrl+S) y dale Play.");
    }

    // ------------------------------------------------------------------ ENEMIGO

    static GameObject CreateEnemy(Vector3 pos)
    {
        var old = GameObject.Find("Purgador");
        if (old != null) UnityEngine.Object.DestroyImmediate(old);

        var go = new GameObject("Purgador");
        go.transform.position = pos;
        go.transform.localScale = new Vector3(2f, 2f, 1f);

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetSquareSprite();
        sr.color = new Color(0.55f, 0.1f, 0.9f);
        TrySortingLayer(sr, "Foreground");

        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.45f;

        TrySetLayer(go, "Enemy");

        var chaser = go.AddComponent<ChaserEnemy>();
        var player = FindPlayer();
        if (player != null) chaser.target = player.transform;

        EnsureFolder("Assets/_Project/Prefabs/Enemies");
        PrefabUtility.SaveAsPrefabAssetAndConnect(go, EnemyPrefabPath, InteractionMode.UserAction);
        return go;
    }

    // ------------------------------------------------------------------ AYUDAS

    static GameObject MakeBlock(string name, Transform parent, Vector3 pos, Vector3 scale,
                                Color color, string layerName, bool trigger)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.transform.localScale = scale;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetSquareSprite();
        sr.color = color;
        TrySortingLayer(sr, "Props");

        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = trigger;

        if (!string.IsNullOrEmpty(layerName)) TrySetLayer(go, layerName);
        return go;
    }

    static Sprite GetSquareSprite()
    {
        var existing = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
        if (existing != null) return existing;

        EnsureFolder("Assets/_Project/Art/Sprites");

        var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
        var px = new Color[16 * 16];
        for (int i = 0; i < px.Length; i++) px[i] = Color.white;
        tex.SetPixels(px);
        tex.Apply();
        File.WriteAllBytes(SpritePath, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(SpritePath);
        var imp = (TextureImporter)AssetImporter.GetAtPath(SpritePath);
        imp.textureType = TextureImporterType.Sprite;
        imp.spritePixelsPerUnit = 16;
        imp.filterMode = FilterMode.Point;
        imp.mipmapEnabled = false;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
    }

    static Tile GetTile()
    {
        var tile = AssetDatabase.LoadAssetAtPath<Tile>(TilePath);
        if (tile != null) return tile;

        EnsureFolder("Assets/_Project/Art/Tilesets");
        tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = GetSquareSprite();
        tile.colliderType = Tile.ColliderType.Grid;
        AssetDatabase.CreateAsset(tile, TilePath);
        AssetDatabase.SaveAssets();
        return tile;
    }

    static void EnsureFolder(string folder)
    {
        if (AssetDatabase.IsValidFolder(folder)) return;
        string parent = Path.GetDirectoryName(folder).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
    }

    static GameObject FindPlayer()
    {
        try { return GameObject.FindGameObjectWithTag("Player"); }
        catch { return null; }
    }

    static void TrySetLayer(GameObject go, string layerName)
    {
        int l = LayerMask.NameToLayer(layerName);
        if (l >= 0) go.layer = l;
    }

    static void TrySetTag(GameObject go, string tag)
    {
        try { go.tag = tag; } catch { /* el tag no existe, se ignora */ }
    }

    static void TrySortingLayer(Renderer r, string layerName)
    {
        if (SortingLayer.layers.Any(l => l.name == layerName)) r.sortingLayerName = layerName;
    }

    // Añade un script por nombre (por si tus scripts usan namespace)
    static void TryAdd(GameObject go, string typeName)
    {
        var t = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => { try { return a.GetTypes(); } catch { return new Type[0]; } })
            .FirstOrDefault(x => x.Name == typeName && typeof(MonoBehaviour).IsAssignableFrom(x));

        if (t == null) { Debug.LogWarning("No encontré el script '" + typeName + "'. Añádelo a mano a " + go.name); return; }
        go.AddComponent(t);
    }

    static void MarkDirty(GameObject go)
    {
        if (go != null && go.scene.IsValid()) EditorSceneManager.MarkSceneDirty(go.scene);
    }
}
