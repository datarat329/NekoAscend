using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

namespace NekoAscend.Editor
{
    public static class NekoAscendHit5Setup
    {
        [MenuItem("NekoAscend/Setup/Hito 5 - Peligros, Checkpoint y Respawn")]
        public static void SetupHit5()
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

            // PlayerHealth
            var healthType = FindType("NekoAscend.Player.PlayerHealth");
            if (healthType != null)
            {
                var health = player.GetComponent(healthType);
                if (health == null) health = player.AddComponent(healthType);
                SerializedObject so = new SerializedObject(health);
                SetRef(so, "spriteRenderer", player.GetComponent<SpriteRenderer>());
                SetRef(so, "movement", player.GetComponent(FindType("NekoAscend.Player.PlayerMovement")));
                SetRef(so, "animatorBridge", player.GetComponent(FindType("NekoAscend.Player.PlayerAnimatorBridge")));
                SetRef(so, "body", player.GetComponent<Rigidbody2D>());
                SetRef(so, "animator", player.GetComponent<Animator>());
                var invProp = so.FindProperty("invincibilityDuration");
                if (invProp != null) invProp.floatValue = 1.5f;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // GameManager
            if (FindObjectOfTypeByName("GameManager") == null)
            {
                GameObject gm = new GameObject("GameManager");
                var gmType = FindType("NekoAscend.Common.GameManager");
                if (gmType != null)
                {
                    var gmComp = gm.AddComponent(gmType);
                    SerializedObject so = new SerializedObject(gmComp);
                    SetRef(so, "player", player.transform);
                    SetRef(so, "playerHealth", player.GetComponent(healthType));
                    SetRef(so, "playerRb", player.GetComponent<Rigidbody2D>());
                    var posProp = so.FindProperty("defaultSpawnPosition");
                    if (posProp != null) posProp.vector3Value = player.transform.position;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            // Spikes
            CreateHazard("Spikes_Test", new Vector3(3f, -1.2f, 0f), new Vector3(2f, 0.5f, 1f), new Color(1f, 0.2f, 0.6f, 1f));

            // Kill zone below
            CreateHazard("KillZone_Bottom", new Vector3(0f, -8f, 0f), new Vector3(60f, 2f, 1f), new Color(1f, 0f, 0f, 0.2f));

            // Checkpoint
            CreateCheckpoint("Checkpoint_01", new Vector3(-2f, -1.2f, 0f));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[NekoAscend] Hito 5 listo: GameManager, PlayerHealth, pinchos, killzone y checkpoint creados.");
        }

        private static void CreateHazard(string name, Vector3 pos, Vector3 scale, Color color)
        {
            if (GameObject.Find(name) != null) return;
            GameObject go = new GameObject(name);
            go.transform.position = pos;
            go.transform.localScale = scale;
            int hazardLayer = LayerMask.NameToLayer("Hazard");
            if (hazardLayer >= 0) go.layer = hazardLayer;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetOrCreateBoxSprite();
            sr.color = color;
            if (SortingLayer.layers.Any(l => l.name == "FX")) sr.sortingLayerName = "FX";

            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = Vector2.one;

            var hazardType = FindType("NekoAscend.Common.Hazard");
            if (hazardType != null) go.AddComponent(hazardType);
        }

        private static void CreateCheckpoint(string name, Vector3 pos)
        {
            if (GameObject.Find(name) != null) return;
            GameObject go = new GameObject(name);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(0.8f, 1.2f, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetOrCreateBoxSprite();
            sr.color = new Color(0.5f, 1f, 0.4f, 0.8f);
            if (SortingLayer.layers.Any(l => l.name == "Props")) sr.sortingLayerName = "Props";

            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = Vector2.one;

            var cpType = FindType("NekoAscend.Common.Checkpoint");
            if (cpType != null) go.AddComponent(cpType);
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

        private static void SetRef(SerializedObject so, string prop, Object value)
        {
            var p = so.FindProperty(prop);
            if (p != null && value != null) p.objectReferenceValue = value;
        }

        private static GameObject FindObjectOfTypeByName(string name)
        {
            return GameObject.Find(name);
        }
    }
}
