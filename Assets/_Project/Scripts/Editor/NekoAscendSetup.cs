using UnityEditor;
using UnityEngine;

namespace NekoAscend.Editor
{
    /// <summary>
    /// Configura el proyecto para Hito 1 (capas, tags, sorting layers, fisica 2D).
    /// Menu: NekoAscend/Setup/Aplicar configuración Hito 1
    /// </summary>
    public static class NekoAscendSetup
    {
        private static readonly string[] RequiredLayers =
        {
            "Ground",
            "ClingWall",
            "OneWay",
            "Player",
            "Enemy",
            "Hazard",
            "Pushable"
        };

        private static readonly string[] RequiredTags =
        {
            "Player",
            "MovingPlatform",
            "Checkpoint",
            "Collectible"
        };

        private static readonly string[] RequiredSortingLayers =
        {
            "Background",
            "Midground",
            "Ground",
            "Props",
            "Player",
            "Foreground",
            "FX",
            "UI"
        };

        [MenuItem("NekoAscend/Setup/Aplicar configuración Hito 1")]
        public static void ApplyHit1Setup()
        {
            AddTags();
            AddLayers();
            AddSortingLayers();
            ConfigurePhysics2D();
            CreateNoFrictionMaterial();

            AssetDatabase.SaveAssets();
            Debug.Log("[NekoAscend] Configuración de Hito 1 aplicada. Revisa Physics 2D, Tags/Layers y el material.");
        }

        private static void AddTags()
        {
            SerializedObject tagManager = OpenTagManager();
            SerializedProperty tagsProp = tagManager.FindProperty("tags");

            foreach (string tag in RequiredTags)
            {
                if (TagExists(tagsProp, tag))
                {
                    continue;
                }

                int index = tagsProp.arraySize;
                tagsProp.InsertArrayElementAtIndex(index);
                tagsProp.GetArrayElementAtIndex(index).stringValue = tag;
                Debug.Log($"[NekoAscend] Tag agregado: {tag}");
            }

            tagManager.ApplyModifiedProperties();
        }

        private static bool TagExists(SerializedProperty tagsProp, string tag)
        {
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag)
                {
                    return true;
                }
            }

            return false;
        }

        private static void AddLayers()
        {
            SerializedObject tagManager = OpenTagManager();
            SerializedProperty layersProp = tagManager.FindProperty("layers");

            foreach (string layerName in RequiredLayers)
            {
                if (LayerExists(layersProp, layerName))
                {
                    continue;
                }

                int slot = FindEmptyUserLayerSlot(layersProp);
                if (slot < 0)
                {
                    Debug.LogWarning($"[NekoAscend] No hay espacio libre para la layer: {layerName}");
                    continue;
                }

                layersProp.GetArrayElementAtIndex(slot).stringValue = layerName;
                Debug.Log($"[NekoAscend] Layer agregada en slot {slot}: {layerName}");
            }

            tagManager.ApplyModifiedProperties();
        }

        private static bool LayerExists(SerializedProperty layersProp, string layerName)
        {
            for (int i = 0; i < layersProp.arraySize; i++)
            {
                if (layersProp.GetArrayElementAtIndex(i).stringValue == layerName)
                {
                    return true;
                }
            }

            return false;
        }

        private static int FindEmptyUserLayerSlot(SerializedProperty layersProp)
        {
            // Slots 0-5 son builtin, 6-31 son de usuario.
            for (int i = 6; i < layersProp.arraySize; i++)
            {
                string value = layersProp.GetArrayElementAtIndex(i).stringValue;
                if (string.IsNullOrEmpty(value))
                {
                    return i;
                }
            }

            return -1;
        }

        private static void AddSortingLayers()
        {
            SerializedObject tagManager = OpenTagManager();
            SerializedProperty sortingLayersProp = tagManager.FindProperty("m_SortingLayers");

            foreach (string sortingLayer in RequiredSortingLayers)
            {
                if (SortingLayerExists(sortingLayersProp, sortingLayer))
                {
                    continue;
                }

                int index = sortingLayersProp.arraySize;
                sortingLayersProp.InsertArrayElementAtIndex(index);
                SerializedProperty element = sortingLayersProp.GetArrayElementAtIndex(index);
                element.FindPropertyRelative("name").stringValue = sortingLayer;
                element.FindPropertyRelative("uniqueID").intValue = GetNextSortingLayerId(sortingLayersProp, index);
                element.FindPropertyRelative("locked").boolValue = false;
                Debug.Log($"[NekoAscend] Sorting Layer agregada: {sortingLayer}");
            }

            tagManager.ApplyModifiedProperties();
        }

        private static bool SortingLayerExists(SerializedProperty sortingLayersProp, string name)
        {
            for (int i = 0; i < sortingLayersProp.arraySize; i++)
            {
                SerializedProperty element = sortingLayersProp.GetArrayElementAtIndex(i);
                if (element.FindPropertyRelative("name").stringValue == name)
                {
                    return true;
                }
            }

            return false;
        }

        private static int GetNextSortingLayerId(SerializedProperty sortingLayersProp, int currentCountIndex)
        {
            // Genera un id unico simple basado en el maximo existente + 1.
            int maxId = 0;
            for (int i = 0; i < sortingLayersProp.arraySize; i++)
            {
                if (i == currentCountIndex)
                {
                    continue;
                }

                int id = sortingLayersProp.GetArrayElementAtIndex(i).FindPropertyRelative("uniqueID").intValue;
                if (id > maxId)
                {
                    maxId = id;
                }
            }

            return maxId + 1;
        }

        private static void ConfigurePhysics2D()
        {
            Physics2D.gravity = new Vector2(0f, -9.81f);

            int player = LayerMask.NameToLayer("Player");
            int enemy = LayerMask.NameToLayer("Enemy");
            int ground = LayerMask.NameToLayer("Ground");

            if (player >= 0 && enemy >= 0)
            {
                Physics2D.IgnoreLayerCollision(player, enemy, false);
            }

            if (enemy >= 0 && ground >= 0)
            {
                // El perseguidor no colisiona con Ground (se mueve por script, kinematic/trigger).
                Physics2D.IgnoreLayerCollision(enemy, ground, true);
            }

            Debug.Log("[NekoAscend] Physics2D configurada (gravedad -9.81, Enemy-Ground ignorado).");
        }

        private static void CreateNoFrictionMaterial()
        {
            const string path = "Assets/_Project/Settings/PhysicsMaterials2D/PM2D_NoFriction.physicsMaterial2D";
            PhysicsMaterial2D existing = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
            if (existing != null)
            {
                existing.friction = 0f;
                existing.bounciness = 0f;
                EditorUtility.SetDirty(existing);
                Debug.Log("[NekoAscend] Material sin fricción ya existía; valores verificados.");
                return;
            }

            PhysicsMaterial2D material = new PhysicsMaterial2D("PM2D_NoFriction")
            {
                friction = 0f,
                bounciness = 0f
            };

            AssetDatabase.CreateAsset(material, path);
            Debug.Log($"[NekoAscend] Material creado: {path}");
        }

        private static SerializedObject OpenTagManager()
        {
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (assets == null || assets.Length == 0)
            {
                throw new System.Exception("No se pudo abrir ProjectSettings/TagManager.asset");
            }

            return new SerializedObject(assets[0]);
        }
    }
}
