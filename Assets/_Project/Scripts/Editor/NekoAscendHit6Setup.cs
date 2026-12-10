using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

namespace NekoAscend.Editor
{
    public static class NekoAscendHit6Setup
    {
        [MenuItem("NekoAscend/Setup/Hito 6 - Crear plataformas de prueba")]
        public static void SetupHit6()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (scene.name != "Sandbox")
            {
                string path = "Assets/_Project/Scenes/Sandbox.unity";
                if (System.IO.File.Exists(path)) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            }

            CreateMovingPlatform();
            CreateCrumblingPlatform();
            CreateBlinkingPlatform();
            CreateOneWayPlatform();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[NekoAscend] Hito 6: plataformas de prueba creadas.");
        }

        private static void CreateMovingPlatform()
        {
            if (GameObject.Find("MovingPlatform_Test") != null) return;
            GameObject go = CreatePlatformBase("MovingPlatform_Test", new Vector3(10f, -0.5f, 0f), new Vector3(3f, 0.6f, 1f), new Color(0.4f, 0.8f, 1f, 1f));
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            // puntos
            GameObject p1 = new GameObject("Point_A"); p1.transform.position = new Vector3(10f, -0.5f, 0f);
            GameObject p2 = new GameObject("Point_B"); p2.transform.position = new Vector3(16f, 2f, 0f);
            p1.transform.SetParent(go.transform.parent);
            p2.transform.SetParent(go.transform.parent);

            var t = FindType("NekoAscend.Platforms.MovingPlatform");
            if (t != null)
            {
                var comp = go.AddComponent(t);
                SerializedObject so = new SerializedObject(comp);
                var points = so.FindProperty("points");
                if (points != null)
                {
                    points.arraySize = 2;
                    points.GetArrayElementAtIndex(0).objectReferenceValue = p1.transform;
                    points.GetArrayElementAtIndex(1).objectReferenceValue = p2.transform;
                }
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void CreateCrumblingPlatform()
        {
            if (GameObject.Find("CrumblingPlatform_Test") != null) return;
            GameObject go = CreatePlatformBase("CrumblingPlatform_Test", new Vector3(2f, 1.5f, 0f), new Vector3(2f, 0.6f, 1f), new Color(1f, 0.8f, 0.2f, 1f));
            var t = FindType("NekoAscend.Platforms.CrumblingPlatform");
            if (t != null) go.AddComponent(t);
        }

        private static void CreateBlinkingPlatform()
        {
            if (GameObject.Find("BlinkingPlatform_Test") != null) return;
            GameObject go = CreatePlatformBase("BlinkingPlatform_Test", new Vector3(-2f, 2.5f, 0f), new Vector3(2f, 0.6f, 1f), new Color(0.8f, 0.4f, 1f, 1f));
            var t = FindType("NekoAscend.Platforms.BlinkingPlatform");
            if (t != null) go.AddComponent(t);
        }

        private static void CreateOneWayPlatform()
        {
            if (GameObject.Find("OneWayPlatform_Test") != null) return;
            GameObject go = CreatePlatformBase("OneWayPlatform_Test", new Vector3(-4f, 0.5f, 0f), new Vector3(3f, 0.4f, 1f), new Color(0.5f, 1f, 0.6f, 1f));
            var col = go.GetComponent<BoxCollider2D>();
            col.usedByEffector = true;
            var eff = go.AddComponent<PlatformEffector2D>();
            eff.useOneWay = true;
            eff.surfaceArc = 170f;
            var t = FindType("NekoAscend.Platforms.OneWayDrop");
            if (t != null) go.AddComponent(t);
        }

        private static GameObject CreatePlatformBase(string name, Vector3 pos, Vector3 scale, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.position = pos;
            go.transform.localScale = scale;
            int groundLayer = LayerMask.NameToLayer("Ground");
            if (groundLayer >= 0) go.layer = groundLayer;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetOrCreateBoxSprite();
            sr.color = color;
            if (SortingLayer.layers.Any(l => l.name == "Ground")) sr.sortingLayerName = "Ground";

            var col = go.AddComponent<BoxCollider2D>();
            col.size = Vector2.one;
            return go;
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
    }
}
