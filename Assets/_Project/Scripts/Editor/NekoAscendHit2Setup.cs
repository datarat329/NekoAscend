using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NekoAscend.Editor
{
    /// <summary>
    /// Automatiza Hito 2: importa sprites de Cat 2, crea config, arma Player prefab y escena Sandbox.
    /// Menu: NekoAscend/Setup/Hito 2 - Automatizar
    /// </summary>
    public static class NekoAscendHit2Setup
    {
        private const string CatFolder = "Assets/_Project/Art/Sprites/4 Cat 2";
        private const string ConfigPath = "Assets/_Project/Settings/ScriptableObjects/PlayerMovementConfig.asset";
        private const string PrefabPath = "Assets/_Project/Prefabs/Player/Player.prefab";
        private const string ScenePath = "Assets/_Project/Scenes/Sandbox.unity";
        private const string InputActionsPath = "Assets/_Project/Settings/InputActions/PlayerInputActions.inputactions";
        private const string NoFrictionMatPath = "Assets/_Project/Settings/PhysicsMaterials2D/PM2D_NoFriction.physicsMaterial2D";

        [MenuItem("NekoAscend/Setup/Hito 2 - Automatizar")]
        public static void SetupHit2()
        {
            try
            {
                ConfigureCatSprites();
                ScriptableObject config = EnsureMovementConfig();
                GameObject playerPrefab = EnsurePlayerPrefab(config);
                EnsureSandboxScene(playerPrefab);

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log("[NekoAscend] Hito 2 automatizado. Revisa la escena Sandbox y dale Play.");
            }
            catch (Exception ex)
            {
                Debug.LogError("[NekoAscend] Error automatizando Hito 2: " + ex.Message + "\n" + ex.StackTrace);
            }
        }

        private static void ConfigureCatSprites()
        {
            ConfigureSpriteSheet(Path.Combine(CatFolder, "Idle.png").Replace("\\", "/"), 48, 48, 4);
            ConfigureSpriteSheet(Path.Combine(CatFolder, "Walk.png").Replace("\\", "/"), 48, 48, 6);
            ConfigureSpriteSheet(Path.Combine(CatFolder, "Attack.png").Replace("\\", "/"), 48, 48, 4);
            ConfigureSpriteSheet(Path.Combine(CatFolder, "Hurt.png").Replace("\\", "/"), 48, 48, 2);
            ConfigureSpriteSheet(Path.Combine(CatFolder, "Death.png").Replace("\\", "/"), 48, 48, 4);
        }

        private static void ConfigureSpriteSheet(string assetPath, int cellW, int cellH, int frameCount)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogWarning("[NekoAscend] No se encontro sprite para importar: " + assetPath);
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = 32f; // 48px / 32 = 1.5 unidades (altura objetivo de Nova)
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;

            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteExtrude = 1;
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            settings.spritePixelsPerUnit = 32f;
            importer.SetTextureSettings(settings);

            var metas = new SpriteMetaData[frameCount];
            for (int i = 0; i < frameCount; i++)
            {
                metas[i] = new SpriteMetaData
                {
                    name = Path.GetFileNameWithoutExtension(assetPath) + "_" + i,
                    rect = new Rect(i * cellW, 0, cellW, cellH),
                    alignment = (int)SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f)
                };
            }

            // Unity 6 usa spritesheet en lugar de spritesheetMetadata en algunos flujos, pero la API sigue.
            #pragma warning disable CS0618
            importer.spritesheet = metas;
            #pragma warning restore CS0618

            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();
            Debug.Log("[NekoAscend] Sprite configurado: " + assetPath);
        }

        private static ScriptableObject EnsureMovementConfig()
        {
            var existing = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ConfigPath);
            if (existing != null)
            {
                Debug.Log("[NekoAscend] Config existente: " + ConfigPath);
                return existing;
            }

            EnsureFolder("Assets/_Project/Settings/ScriptableObjects");
            Type configType = FindType("NekoAscend.Player.PlayerMovementConfig");
            if (configType == null)
            {
                throw new Exception("No se encontro la clase PlayerMovementConfig. Compila el proyecto primero.");
            }

            ScriptableObject config = ScriptableObject.CreateInstance(configType);
            AssetDatabase.CreateAsset(config, ConfigPath);
            EditorUtility.SetDirty(config);
            Debug.Log("[NekoAscend] Config creada: " + ConfigPath);
            return config;
        }

        private static GameObject EnsurePlayerPrefab(ScriptableObject config)
        {
            EnsureFolder("Assets/_Project/Prefabs/Player");

            GameObject existingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (existingPrefab != null)
            {
                Debug.Log("[NekoAscend] Prefab Player ya existe, se actualiza estructura basica: " + PrefabPath);
                // Para no pisar trabajo del usuario, solo aseguramos que exista.
                return existingPrefab;
            }

            GameObject player = new GameObject("Player");
            try
            {
                // Tag/Layer
                player.tag = "Player";
                int playerLayer = LayerMask.NameToLayer("Player");
                if (playerLayer >= 0) player.layer = playerLayer;

                // Sprite
                SpriteRenderer sr = player.AddComponent<SpriteRenderer>();
                sr.sprite = LoadSprite("Assets/_Project/Art/Sprites/4 Cat 2/Idle.png", "Idle_0");
                int sortingLayerId = SortingLayer.NameToID("Player");
                if (SortingLayer.layers.Any(l => l.name == "Player"))
                {
                    sr.sortingLayerName = "Player";
                }

                // Rigidbody2D
                Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
                rb.bodyType = RigidbodyType2D.Dynamic;
                rb.gravityScale = 3f;
                rb.freezeRotation = true;
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                rb.interpolation = RigidbodyInterpolation2D.Interpolate;

                // Collider
                CapsuleCollider2D col = player.AddComponent<CapsuleCollider2D>();
                col.direction = CapsuleDirection2D.Vertical;
                col.size = new Vector2(0.7f, 1.1f);
                col.offset = new Vector2(0f, -0.15f);
                PhysicsMaterial2D noFriction = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(NoFrictionMatPath);
                if (noFriction != null)
                {
                    col.sharedMaterial = noFriction;
                }

                // PlayerInput
                Type playerInputType = FindType("UnityEngine.InputSystem.PlayerInput");
                Component playerInput = null;
                if (playerInputType != null)
                {
                    playerInput = player.AddComponent(playerInputType);
                    UnityEngine.Object actionsAsset = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(InputActionsPath);
                    if (actionsAsset != null)
                    {
                        SerializedObject soInput = new SerializedObject(playerInput);
                        SerializedProperty actionsProp = soInput.FindProperty("m_Actions");
                        if (actionsProp != null)
                        {
                            actionsProp.objectReferenceValue = actionsAsset;
                        }
                        SerializedProperty defaultMapProp = soInput.FindProperty("m_DefaultActionMap");
                        if (defaultMapProp != null)
                        {
                            defaultMapProp.stringValue = "Player";
                        }
                        soInput.ApplyModifiedPropertiesWithoutUndo();
                    }
                }
                else
                {
                    Debug.LogWarning("[NekoAscend] No se encontro PlayerInput. Verifica paquete Input System.");
                }

                // Scripts
                Type inputReaderType = FindType("NekoAscend.Player.PlayerInputReader");
                Type sensorsType = FindType("NekoAscend.Player.PlayerCollisionSensors");
                Type movementType = FindType("NekoAscend.Player.PlayerMovement");

                Component inputReader = inputReaderType != null ? player.AddComponent(inputReaderType) : null;
                Component sensors = sensorsType != null ? player.AddComponent(sensorsType) : null;
                Component movement = movementType != null ? player.AddComponent(movementType) : null;

                // Hijos
                Transform groundCheck = CreateChild(player.transform, "GroundCheck", new Vector3(0f, -0.75f, 0f));
                Transform wallCheckLeft = CreateChild(player.transform, "WallCheckLeft", new Vector3(-0.35f, -0.2f, 0f));
                Transform wallCheckRight = CreateChild(player.transform, "WallCheckRight", new Vector3(0.35f, -0.2f, 0f));
                Transform ceilingCheck = CreateChild(player.transform, "CeilingCheck", new Vector3(0f, 0.45f, 0f));

                // Referencias sensors
                if (sensors != null)
                {
                    SerializedObject soSensors = new SerializedObject(sensors);
                    SetRef(soSensors, "groundCheck", groundCheck);
                    SetRef(soSensors, "wallCheckLeft", wallCheckLeft);
                    SetRef(soSensors, "wallCheckRight", wallCheckRight);
                    SetRef(soSensors, "ceilingCheck", ceilingCheck);
                    SetVector2(soSensors, "groundCheckSize", new Vector2(0.6f, 0.1f));
                    SetVector2(soSensors, "wallCheckSize", new Vector2(0.1f, 0.8f));
                    SetVector2(soSensors, "ceilingCheckSize", new Vector2(0.5f, 0.1f));
                    SetLayerMask(soSensors, "groundLayer", "Ground");
                    SetLayerMask(soSensors, "clingWallLayer", "ClingWall");
                    soSensors.ApplyModifiedPropertiesWithoutUndo();
                }

                // Referencias input reader
                if (inputReader != null && playerInput != null)
                {
                    SerializedObject soReader = new SerializedObject(inputReader);
                    SetRef(soReader, "playerInput", playerInput);
                    soReader.ApplyModifiedPropertiesWithoutUndo();
                }

                // Referencias movement
                if (movement != null)
                {
                    SerializedObject soMove = new SerializedObject(movement);
                    SetRef(soMove, "config", config);
                    SetRef(soMove, "bodyCollider", col);
                    soMove.ApplyModifiedPropertiesWithoutUndo();
                }

                GameObject prefab = PrefabUtility.SaveAsPrefabAsset(player, PrefabPath);
                Debug.Log("[NekoAscend] Prefab Player creado: " + PrefabPath);
                return prefab;
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(player);
            }
        }

        private static void EnsureSandboxScene(GameObject playerPrefab)
        {
            Scene scene;
            if (File.Exists(ScenePath))
            {
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }
            else
            {
                EnsureFolder("Assets/_Project/Scenes");
                scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            }

            // Ground
            if (GameObject.Find("Ground_Test") == null)
            {
                GameObject ground = new GameObject("Ground_Test");
                ground.transform.position = new Vector3(0f, -2f, 0f);
                ground.transform.localScale = new Vector3(20f, 1f, 1f);
                int groundLayer = LayerMask.NameToLayer("Ground");
                if (groundLayer >= 0) ground.layer = groundLayer;

                SpriteRenderer sr = ground.AddComponent<SpriteRenderer>();
                sr.sprite = GetOrCreateBoxSprite();
                sr.color = new Color(0.23f, 0.18f, 0.56f, 1f); // tono morado plataforma
                if (SortingLayer.layers.Any(l => l.name == "Ground")) sr.sortingLayerName = "Ground";

                BoxCollider2D col = ground.AddComponent<BoxCollider2D>();
                col.size = new Vector2(1f, 1f);
                col.offset = Vector2.zero;
            }

            // Player
            if (GameObject.Find("Player") == null && playerPrefab != null)
            {
                GameObject playerInstance = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab, scene);
                playerInstance.transform.position = new Vector3(0f, -0.5f, 0f);
            }

            // Camera setup
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                cam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
            }
            cam.orthographic = true;
            cam.transform.position = new Vector3(0f, 0f, -10f);

            // Pixel Perfect Camera (por tipo, para no romper compilacion si cambia assembly)
            TryAddComponentByTypeName(cam.gameObject, "UnityEngine.U2D.PixelPerfectCamera", comp =>
            {
                SerializedObject so = new SerializedObject(comp);
                SetInt(so, "m_AssetsPPU", 16);
                SetInt(so, "m_RefResolutionX", 320);
                SetInt(so, "m_RefResolutionY", 180);
                SetBool(so, "m_CropFrameX", false);
                SetBool(so, "m_CropFrameY", false);
                SetBool(so, "m_GridSnapping", true);
                so.ApplyModifiedPropertiesWithoutUndo();
            });

            // Cinemachine Brain (CM3)
            TryAddComponentByTypeName(cam.gameObject, "Unity.Cinemachine.CinemachineBrain", _ => { });

            // Cinemachine Camera (CM3)
            GameObject cmObj = GameObject.Find("CM_PlayerCam");
            if (cmObj == null)
            {
                cmObj = new GameObject("CM_PlayerCam");
            }
            Component cmCam = TryAddComponentByTypeName(cmObj, "Unity.Cinemachine.CinemachineCamera", comp =>
            {
                SerializedObject so = new SerializedObject(comp);
                SerializedProperty targetProp = so.FindProperty("Target.TrackingTarget");
                if (targetProp != null)
                {
                    GameObject player = GameObject.Find("Player");
                    if (player != null) targetProp.objectReferenceValue = player.transform;
                }
                // Lens ortografico
                SerializedProperty lensProp = so.FindProperty("Lens.OrthographicSize");
                if (lensProp != null) lensProp.floatValue = 5.625f; // 180px / (2*16ppu)
                SerializedProperty orthoProp = so.FindProperty("Lens.ModeOverride");
                // no forzamos, solo size
                so.ApplyModifiedPropertiesWithoutUndo();
            });

            // Guardar escena
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("[NekoAscend] Escena Sandbox lista: " + ScenePath);
        }

        private static Transform CreateChild(Transform parent, string name, Vector3 localPos)
        {
            Transform existing = parent.Find(name);
            if (existing != null) return existing;
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.localPosition = localPos;
            return go.transform;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string[] parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }
                current = next;
            }
        }

        private static Type FindType(string fullName)
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type t = asm.GetType(fullName);
                if (t != null) return t;
            }
            return null;
        }

        private static Component TryAddComponentByTypeName(GameObject go, string typeName, Action<Component> configure)
        {
            Type t = FindType(typeName);
            if (t == null)
            {
                Debug.LogWarning("[NekoAscend] No se encontro tipo: " + typeName + " (puede faltar paquete).");
                return null;
            }

            Component comp = go.GetComponent(t);
            if (comp == null) comp = go.AddComponent(t);
            configure?.Invoke(comp);
            return comp;
        }

        private static Sprite LoadSprite(string assetPath, string spriteName)
        {
            UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            return assets.OfType<Sprite>().FirstOrDefault(s => s.name == spriteName);
        }

        private static void SetRef(SerializedObject so, string prop, UnityEngine.Object value)
        {
            SerializedProperty p = so.FindProperty(prop);
            if (p != null) p.objectReferenceValue = value;
        }

        private static void SetVector2(SerializedObject so, string prop, Vector2 value)
        {
            SerializedProperty p = so.FindProperty(prop);
            if (p != null) p.vector2Value = value;
        }

        private static void SetLayerMask(SerializedObject so, string prop, string layerName)
        {
            SerializedProperty p = so.FindProperty(prop);
            if (p == null) return;
            int layer = LayerMask.NameToLayer(layerName);
            if (layer < 0) return;
            p.intValue = 1 << layer;
        }

        private static void SetInt(SerializedObject so, string prop, int value)
        {
            SerializedProperty p = so.FindProperty(prop);
            if (p != null) p.intValue = value;
        }

        private static void SetBool(SerializedObject so, string prop, bool value)
        {
            SerializedProperty p = so.FindProperty(prop);
            if (p != null) p.boolValue = value;
        }

        private static Sprite GetOrCreateBoxSprite()
        {
            const string path = "Assets/_Project/Art/Sprites/WhiteBox_16.png";
            Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (existing != null) return existing;

            EnsureFolder("Assets/_Project/Art/Sprites");
            Texture2D tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            Color[] pixels = Enumerable.Repeat(Color.white, 16 * 16).ToArray();
            tex.SetPixels(pixels);
            tex.Apply();
            tex.filterMode = FilterMode.Point;

            byte[] png = tex.EncodeToPNG();
            File.WriteAllBytes(path, png);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);

            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 16f;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
