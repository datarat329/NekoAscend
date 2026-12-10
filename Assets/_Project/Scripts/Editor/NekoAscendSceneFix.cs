using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NekoAscend.Editor
{
    public static class NekoAscendSceneFix
    {
        [MenuItem("NekoAscend/Setup/Fix Sandbox Camera y Player")]
        public static void FixSandbox()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (scene.name != "Sandbox")
            {
                // intenta abrir sandbox
                string path = "Assets/_Project/Scenes/Sandbox.unity";
                if (System.IO.File.Exists(path))
                {
                    scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                }
            }

            // Desactivar Cinemachine para evitar que mueva la camara mientras arreglamos
            var brainType = FindType("Unity.Cinemachine.CinemachineBrain");
            if (brainType != null)
            {
                var brains = Object.FindObjectsByType(brainType, FindObjectsSortMode.None);
                foreach (var b in brains)
                {
                    ((Behaviour)b).enabled = false;
                }
            }

            // Camara
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                cam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
            }

            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.043f, 0.043f, 0.118f, 1f); // #0B0B1E

            // Pixel Perfect
            var ppType = FindType("UnityEngine.U2D.PixelPerfectCamera");
            if (ppType != null)
            {
                var pp = cam.GetComponent(ppType);
                if (pp == null) pp = cam.gameObject.AddComponent(ppType);
                SerializedObject so = new SerializedObject(pp);
                SetInt(so, "m_AssetsPPU", 16);
                SetInt(so, "m_RefResolutionX", 320);
                SetInt(so, "m_RefResolutionY", 180);
                SetBool(so, "m_CropFrameX", false);
                SetBool(so, "m_CropFrameY", false);
                SetBool(so, "m_GridSnapping", false);
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // Asegurar suelo
            GameObject ground = GameObject.Find("Ground_Test");
            if (ground == null)
            {
                ground = new GameObject("Ground_Test");
                ground.transform.position = new Vector3(0f, -2f, 0f);
                ground.transform.localScale = new Vector3(20f, 1f, 1f);
                int groundLayer = LayerMask.NameToLayer("Ground");
                if (groundLayer >= 0) ground.layer = groundLayer;
                var sr = ground.AddComponent<SpriteRenderer>();
                sr.color = new Color(0.23f, 0.18f, 0.56f, 1f);
                var col = ground.AddComponent<BoxCollider2D>();
                col.size = Vector2.one;
            }

            // Asegurar player
            GameObject player = GameObject.Find("Player");
            if (player == null)
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Player/Player.prefab");
                if (prefab != null)
                {
                    player = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                    player.transform.position = new Vector3(0f, 0f, 0f);
                }
            }

            if (player != null)
            {
                // Simple follow para no depender de Cinemachine ahora
                var followType = FindType("NekoAscend.Common.SimpleCameraFollow");
                if (followType != null)
                {
                    var follow = cam.GetComponent(followType);
                    if (follow == null) follow = cam.gameObject.AddComponent(followType);
                    SerializedObject soFollow = new SerializedObject(follow);
                    var targetProp = soFollow.FindProperty("target");
                    if (targetProp != null) targetProp.objectReferenceValue = player.transform;
                    var offsetProp = soFollow.FindProperty("offset");
                    if (offsetProp != null) offsetProp.vector3Value = new Vector3(0f, 1f, -10f);
                    soFollow.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            // Desactivar CM camera object para que no interfiera
            GameObject cm = GameObject.Find("CM_PlayerCam");
            if (cm != null)
            {
                cm.SetActive(false);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[NekoAscend] Fix aplicado. Camara fija en Z=-10, Cinemachine desactivado temporalmente, SimpleCameraFollow activo.");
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

        private static void SetInt(SerializedObject so, string prop, int value)
        {
            var p = so.FindProperty(prop);
            if (p != null) p.intValue = value;
        }

        private static void SetBool(SerializedObject so, string prop, bool value)
        {
            var p = so.FindProperty(prop);
            if (p != null) p.boolValue = value;
        }
    }
}
