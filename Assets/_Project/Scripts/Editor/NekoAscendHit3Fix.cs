using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NekoAscend.Editor
{
    public static class NekoAscendHit3Fix
    {
        [MenuItem("NekoAscend/Setup/Fix Hito 3 - Paredes y Sensores")]
        public static void FixHit3()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (scene.name != "Sandbox")
            {
                string path = "Assets/_Project/Scenes/Sandbox.unity";
                if (System.IO.File.Exists(path))
                {
                    scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                }
            }

            GameObject player = GameObject.Find("Player");
            if (player == null)
            {
                Debug.LogWarning("[NekoAscend] No se encontro Player en la escena.");
                return;
            }

            var sensorsType = FindType("NekoAscend.Player.PlayerCollisionSensors");
            if (sensorsType != null)
            {
                var sensors = player.GetComponent(sensorsType);
                if (sensors != null)
                {
                    SerializedObject so = new SerializedObject(sensors);
                    SetVector2(so, "groundCheckSize", new Vector2(0.55f, 0.1f));
                    SetVector2(so, "wallCheckSize", new Vector2(0.2f, 0.8f));
                    SetVector2(so, "ceilingCheckSize", new Vector2(0.45f, 0.1f));
                    SetLayerMask(so, "groundLayer", "Ground");
                    SetLayerMask(so, "clingWallLayer", "ClingWall");

                    // Asignar bodyCollider si falta
                    var bodyCol = player.GetComponent<CapsuleCollider2D>();
                    var bodyProp = so.FindProperty("bodyCollider");
                    if (bodyProp != null && bodyProp.objectReferenceValue == null && bodyCol != null)
                    {
                        bodyProp.objectReferenceValue = bodyCol;
                    }

                    // Asegurar refs de checks
                    SetRefIfNull(so, "groundCheck", player.transform.Find("GroundCheck"));
                    SetRefIfNull(so, "wallCheckLeft", player.transform.Find("WallCheckLeft"));
                    SetRefIfNull(so, "wallCheckRight", player.transform.Find("WallCheckRight"));
                    SetRefIfNull(so, "ceilingCheck", player.transform.Find("CeilingCheck"));

                    so.ApplyModifiedPropertiesWithoutUndo();
                    Debug.Log("[NekoAscend] Sensores del Player actualizados.");
                }
            }

            // Asegurar que las paredes de prueba existen
            EnsureWall("Wall_Test_Ground", new Vector3(6f, 1f, 0f), new Vector3(1f, 8f, 1f), "Ground", false);
            EnsureWall("Wall_Test_Cling", new Vector3(-6f, 1f, 0f), new Vector3(1f, 8f, 1f), "ClingWall", true);

            // Asegurar config tiene wallTouchRefillsAirJumps
            string configPath = "Assets/_Project/Settings/ScriptableObjects/PlayerMovementConfig.asset";
            var config = AssetDatabase.LoadAssetAtPath<ScriptableObject>(configPath);
            if (config != null)
            {
                SerializedObject soConfig = new SerializedObject(config);
                SetBoolIfExists(soConfig, "wallTouchRefillsAirJumps", true);
                SetBoolIfExists(soConfig, "enableWallCling", true);
                SetFloatIfExists(soConfig, "wallJumpHorizontalVelocity", 9f);
                SetFloatIfExists(soConfig, "wallJumpVerticalVelocity", 13.5f);
                soConfig.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(config);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[NekoAscend] Fix Hito 3 aplicado. Prueba wall jump/slide/cling de nuevo.");
        }

        private static void EnsureWall(string name, Vector3 pos, Vector3 scale, string layerName, bool addWallSurface)
        {
            if (GameObject.Find(name) != null) return;
            GameObject wall = new GameObject(name);
            wall.transform.position = pos;
            wall.transform.localScale = scale;
            int layer = LayerMask.NameToLayer(layerName);
            if (layer >= 0) wall.layer = layer;
            SpriteRenderer sr = wall.AddComponent<SpriteRenderer>();
            sr.sprite = GetOrCreateBoxSprite();
            sr.color = addWallSurface ? new Color(0.2f, 0.9f, 0.8f, 0.9f) : new Color(0.35f, 0.35f, 0.5f, 1f);
            BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
            col.size = Vector2.one;
            if (addWallSurface)
            {
                var type = FindType("NekoAscend.Environment.WallSurface");
                if (type != null) wall.AddComponent(type);
            }
        }

        private static Sprite GetOrCreateBoxSprite()
        {
            const string path = "Assets/_Project/Art/Sprites/WhiteBox_16.png";
            Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (existing != null) return existing;
            string[] guids = AssetDatabase.FindAssets("t:Sprite", new[] { "Assets/_Project/Art/Sprites" });
            if (guids.Length > 0) return AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(guids[0]));
            return null;
        }

        private static System.Type FindType(string fullName)
        {
            foreach (var asm in System.AppDomain.CurrentDomain.GetAssemblies())
            {
                var t = asm.GetType(fullName);
                if (t != null) return t;
            }
            return null;
        }

        private static void SetVector2(SerializedObject so, string prop, Vector2 value)
        {
            var p = so.FindProperty(prop);
            if (p != null) p.vector2Value = value;
        }

        private static void SetLayerMask(SerializedObject so, string prop, string layerName)
        {
            var p = so.FindProperty(prop);
            if (p == null) return;
            int layer = LayerMask.NameToLayer(layerName);
            if (layer < 0) return;
            p.intValue = 1 << layer;
        }

        private static void SetRefIfNull(SerializedObject so, string prop, Transform value)
        {
            var p = so.FindProperty(prop);
            if (p != null && p.objectReferenceValue == null) p.objectReferenceValue = value;
        }

        private static void SetBoolIfExists(SerializedObject so, string prop, bool value)
        {
            var p = so.FindProperty(prop);
            if (p != null) p.boolValue = value;
        }

        private static void SetFloatIfExists(SerializedObject so, string prop, float value)
        {
            var p = so.FindProperty(prop);
            if (p != null) p.floatValue = value;
        }
    }
}
