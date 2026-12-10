using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Linq;

namespace NekoAscend.Editor
{
    public static class NekoAscendHit3Setup
    {
        [MenuItem("NekoAscend/Setup/Hito 3 - Crear prueba de paredes y UI energia")]
        public static void SetupHit3()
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

            EnsureWall("Wall_Test_Ground", new Vector3(6f, 1f, 0f), new Vector3(1f, 8f, 1f), "Ground", false);
            EnsureWall("Wall_Test_Cling", new Vector3(-6f, 1f, 0f), new Vector3(1f, 8f, 1f), "ClingWall", true);
            EnsureStaminaUI();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[NekoAscend] Hito 3: paredes de prueba y UI de energia creadas.");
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
            if (SortingLayer.layers.Any(l => l.name == "Ground")) sr.sortingLayerName = "Ground";

            BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
            col.size = Vector2.one;

            if (addWallSurface)
            {
                var type = FindType("NekoAscend.Environment.WallSurface");
                if (type != null)
                {
                    wall.AddComponent(type);
                }
            }
        }

        private static void EnsureStaminaUI()
        {
            if (GameObject.Find("HUD_Canvas") != null) return;

            GameObject canvasGo = new GameObject("HUD_Canvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject panel = new GameObject("ClingStaminaPanel");
            panel.transform.SetParent(canvasGo.transform, false);
            RectTransform panelRt = panel.AddComponent<RectTransform>();
            panelRt.anchorMin = new Vector2(0f, 1f);
            panelRt.anchorMax = new Vector2(0f, 1f);
            panelRt.pivot = new Vector2(0f, 1f);
            panelRt.anchoredPosition = new Vector2(20f, -20f);
            panelRt.sizeDelta = new Vector2(220f, 24f);
            Image panelImg = panel.AddComponent<Image>();
            panelImg.color = new Color(0f, 0f, 0f, 0.5f);

            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(panel.transform, false);
            RectTransform fillRt = fill.AddComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = new Vector2(3f, 3f);
            fillRt.offsetMax = new Vector2(-3f, -3f);
            Image fillImg = fill.AddComponent<Image>();
            fillImg.color = new Color(0f, 0.9f, 1f, 0.95f);
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillOrigin = 0;
            fillImg.fillAmount = 1f;

            GameObject label = new GameObject("Label");
            label.transform.SetParent(panel.transform, false);
            RectTransform labelRt = label.AddComponent<RectTransform>();
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = new Vector2(8f, 0f);
            labelRt.offsetMax = new Vector2(-8f, 0f);
            Text text = label.AddComponent<Text>();
            text.text = "AGARRE";
            text.alignment = TextAnchor.MiddleLeft;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.color = Color.white;
            text.fontSize = 14;

            CanvasGroup cg = panel.AddComponent<CanvasGroup>();
            var uiType = FindType("NekoAscend.UI.ClingStaminaUI");
            if (uiType != null)
            {
                var ui = panel.AddComponent(uiType);
                SerializedObject so = new SerializedObject(ui);
                var fillProp = so.FindProperty("fillImage");
                if (fillProp != null) fillProp.objectReferenceValue = fillImg;
                var cgProp = so.FindProperty("canvasGroup");
                if (cgProp != null) cgProp.objectReferenceValue = cg;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static Sprite GetOrCreateBoxSprite()
        {
            const string path = "Assets/_Project/Art/Sprites/WhiteBox_16.png";
            Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (existing != null) return existing;

            // fallback: try to find any sprite
            string[] guids = AssetDatabase.FindAssets("t:Sprite", new[] { "Assets/_Project/Art/Sprites" });
            if (guids.Length > 0)
            {
                string p = AssetDatabase.GUIDToAssetPath(guids[0]);
                return AssetDatabase.LoadAssetAtPath<Sprite>(p);
            }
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
