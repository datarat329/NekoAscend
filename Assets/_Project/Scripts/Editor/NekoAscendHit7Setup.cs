using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

namespace NekoAscend.Editor
{
    public static class NekoAscendHit7Setup
    {
        [MenuItem("NekoAscend/Setup/Hito 7 - Crear puzzle de prueba")]
        public static void SetupHit7()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (scene.name != "Sandbox")
            {
                string path = "Assets/_Project/Scenes/Sandbox.unity";
                if (System.IO.File.Exists(path)) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            }

            GameObject player = GameObject.Find("Player");
            if (player != null)
            {
                var ropeGrabType = FindType("NekoAscend.Common.RopeGrab");
                if (ropeGrabType != null && player.GetComponent(ropeGrabType) == null)
                {
                    var rg = player.AddComponent(ropeGrabType);
                    SerializedObject so = new SerializedObject(rg);
                    SetRef(so, "playerRb", player.GetComponent<Rigidbody2D>());
                    SetRef(so, "input", player.GetComponent(FindType("NekoAscend.Player.PlayerInputReader")));
                    SetRef(so, "movement", player.GetComponent(FindType("NekoAscend.Player.PlayerMovement")));
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            CreatePushableBlock();
            CreateDoorAndSwitch();
            CreateRope();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[NekoAscend] Hito 7: puzzle de prueba creado.");
        }

        private static void CreatePushableBlock()
        {
            if (GameObject.Find("PushableBlock_Test") != null) return;
            GameObject go = new GameObject("PushableBlock_Test");
            go.transform.position = new Vector3(-3f, -0.8f, 0f);
            go.transform.localScale = new Vector3(1f, 1f, 1f);
            int layer = LayerMask.NameToLayer("Pushable");
            if (layer >= 0) go.layer = layer;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetOrCreateBoxSprite();
            sr.color = new Color(0.8f, 0.6f, 0.2f, 1f);
            if (SortingLayer.layers.Any(l => l.name == "Props")) sr.sortingLayerName = "Props";

            var col = go.AddComponent<BoxCollider2D>();
            col.size = Vector2.one;
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.mass = 8f;
            rb.freezeRotation = true;
            rb.gravityScale = 3f;
        }

        private static void CreateDoorAndSwitch()
        {
            if (GameObject.Find("Door_Test") != null) return;
            GameObject door = new GameObject("Door_Test");
            door.transform.position = new Vector3(8f, -0.5f, 0f);
            door.transform.localScale = new Vector3(1f, 2f, 1f);
            var sr = door.AddComponent<SpriteRenderer>();
            sr.sprite = GetOrCreateBoxSprite();
            sr.color = new Color(1f, 0.3f, 0.3f, 1f);
            if (SortingLayer.layers.Any(l => l.name == "Props")) sr.sortingLayerName = "Props";
            var col = door.AddComponent<BoxCollider2D>(); col.size = Vector2.one;
            var doorType = FindType("NekoAscend.Common.Door");
            Component doorComp = doorType != null ? door.AddComponent(doorType) : null;
            if (doorComp != null)
            {
                SerializedObject so = new SerializedObject(doorComp);
                SetRef(so, "doorCollider", col);
                SetRef(so, "doorRenderer", sr);
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // Switch
            GameObject sw = new GameObject("Switch_Test");
            sw.transform.position = new Vector3(5f, -1.4f, 0f);
            sw.transform.localScale = new Vector3(1f, 0.3f, 1f);
            var srSw = sw.AddComponent<SpriteRenderer>();
            srSw.sprite = GetOrCreateBoxSprite();
            srSw.color = Color.yellow;
            var colSw = sw.AddComponent<BoxCollider2D>();
            colSw.isTrigger = true;
            colSw.size = Vector2.one;
            var swType = FindType("NekoAscend.Common.SwitchTrigger");
            if (swType != null)
            {
                var swComp = sw.AddComponent(swType);
                // Conectar evento onActivated -> Door.Open (se hace facil en inspector; aqui lo dejamos listo)
                // No conectamos UnityEvent por codigo complejo; usuario puede arrastrar. Pero para agilidad intentamos.
                SerializedObject so = new SerializedObject(swComp);
                var onAct = so.FindProperty("onActivated");
                // Conexion manual por inspector si no se puede automatizar.
                so.ApplyModifiedPropertiesWithoutUndo();
                Debug.Log("[NekoAscend] Switch creado. Asigna Door_Test.Open() en el evento OnActivated del Switch_Test en Inspector (1 arrastre).");
            }
        }

        private static void CreateRope()
        {
            if (GameObject.Find("Rope_Root") != null) return;

            GameObject root = new GameObject("Rope_Root");
            root.transform.position = new Vector3(-8f, 3f, 0f);

            Rigidbody2D prev = null;
            int segments = 5;
            for (int i = 0; i < segments; i++)
            {
                GameObject seg = new GameObject("RopeSegment_" + i);
                seg.transform.SetParent(root.transform);
                seg.transform.position = new Vector3(-8f, 3f - (i * 0.6f), 0f);
                seg.transform.localScale = new Vector3(0.2f, 0.6f, 1f);

                var sr = seg.AddComponent<SpriteRenderer>();
                sr.sprite = GetOrCreateBoxSprite();
                sr.color = new Color(0.9f, 0.9f, 0.7f, 1f);
                if (SortingLayer.layers.Any(l => l.name == "Props")) sr.sortingLayerName = "Props";

                var col = seg.AddComponent<BoxCollider2D>();
                col.isTrigger = true;
                col.size = Vector2.one;

                var rb = seg.AddComponent<Rigidbody2D>();
                rb.gravityScale = 1f;
                rb.mass = 0.5f;

                var hj = seg.AddComponent<HingeJoint2D>();
                hj.connectedBody = prev;
                hj.autoConfigureConnectedAnchor = true;

                var ropeSegType = FindType("NekoAscend.Common.RopeSegment");
                if (ropeSegType != null) seg.AddComponent(ropeSegType);

                if (i == 0)
                {
                    rb.bodyType = RigidbodyType2D.Kinematic; // ancla
                }

                prev = rb;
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

        private static void SetRef(SerializedObject so, string prop, Object value)
        {
            var p = so.FindProperty(prop);
            if (p != null && value != null) p.objectReferenceValue = value;
        }
    }
}
