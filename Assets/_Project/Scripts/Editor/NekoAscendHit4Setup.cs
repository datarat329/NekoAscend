using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;

namespace NekoAscend.Editor
{
    public static class NekoAscendHit4Setup
    {
        private const string AnimFolder = "Assets/_Project/Art/Animations/Cat2";
        private const string ControllerPath = "Assets/_Project/Art/Animations/Cat2/AC_NovaCat2.controller";

        [MenuItem("NekoAscend/Setup/Hito 4 - Crear Animator y asignar a Player")]
        public static void SetupHit4()
        {
            EnsureFolder(AnimFolder);

            AnimationClip idle = CreateClip("Nova_Idle", LoadSprites("Assets/_Project/Art/Sprites/4 Cat 2/Idle.png"), 8f, true);
            AnimationClip walk = CreateClip("Nova_Walk", LoadSprites("Assets/_Project/Art/Sprites/4 Cat 2/Walk.png"), 10f, true);
            AnimationClip jump = CreateClip("Nova_Jump", Take(LoadSprites("Assets/_Project/Art/Sprites/4 Cat 2/Walk.png"), 0, 1), 1f, false);
            AnimationClip fall = CreateClip("Nova_Fall", Take(LoadSprites("Assets/_Project/Art/Sprites/4 Cat 2/Walk.png"), 2, 1), 1f, false);
            AnimationClip crouch = CreateClip("Nova_Crouch", Take(LoadSprites("Assets/_Project/Art/Sprites/4 Cat 2/Idle.png"), 0, 1), 1f, true);
            AnimationClip slide = CreateClip("Nova_Slide", Take(LoadSprites("Assets/_Project/Art/Sprites/4 Cat 2/Attack.png"), 0, 2), 10f, true);
            AnimationClip wallSlide = CreateClip("Nova_WallSlide", Take(LoadSprites("Assets/_Project/Art/Sprites/4 Cat 2/Idle.png"), 1, 1), 1f, true);
            AnimationClip wallCling = CreateClip("Nova_WallCling", Take(LoadSprites("Assets/_Project/Art/Sprites/4 Cat 2/Idle.png"), 2, 1), 1f, true);
            AnimationClip hurt = CreateClip("Nova_Hurt", LoadSprites("Assets/_Project/Art/Sprites/4 Cat 2/Hurt.png"), 8f, false);
            AnimationClip death = CreateClip("Nova_Death", LoadSprites("Assets/_Project/Art/Sprites/4 Cat 2/Death.png"), 8f, false);

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("YVelocity", AnimatorControllerParameterType.Float);
            controller.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Crouching", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Sprinting", AnimatorControllerParameterType.Bool);
            controller.AddParameter("WallSliding", AnimatorControllerParameterType.Bool);
            controller.AddParameter("WallClinging", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Jump", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("DoubleJump", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("WallJump", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Hurt", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Die", AnimatorControllerParameterType.Trigger);

            var root = controller.layers[0].stateMachine;
            var stIdle = root.AddState("Idle"); stIdle.motion = idle;
            var stWalk = root.AddState("Run"); stWalk.motion = walk;
            var stJump = root.AddState("Jump"); stJump.motion = jump;
            var stFall = root.AddState("Fall"); stFall.motion = fall;
            var stCrouch = root.AddState("Crouch"); stCrouch.motion = crouch;
            var stSlide = root.AddState("Slide"); stSlide.motion = slide;
            var stWallSlide = root.AddState("WallSlide"); stWallSlide.motion = wallSlide;
            var stWallCling = root.AddState("WallCling"); stWallCling.motion = wallCling;
            var stHurt = root.AddState("Hurt"); stHurt.motion = hurt;
            var stDeath = root.AddState("Death"); stDeath.motion = death;
            root.defaultState = stIdle;

            // Idle <-> Run
            var t1 = stIdle.AddTransition(stWalk); t1.hasExitTime = false; t1.duration = 0.05f; t1.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
            var t2 = stWalk.AddTransition(stIdle); t2.hasExitTime = false; t2.duration = 0.05f; t2.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");

            // AnyState -> Jump / DoubleJump / WallJump
            AddAnyTrigger(root, stJump, "Jump");
            AddAnyTrigger(root, stJump, "DoubleJump");
            AddAnyTrigger(root, stJump, "WallJump");

            // Jump -> Fall
            var jf = stJump.AddTransition(stFall); jf.hasExitTime = false; jf.duration = 0.05f; jf.AddCondition(AnimatorConditionMode.Less, -0.1f, "YVelocity");

            // Fall -> Idle (grounded)
            var fi = stFall.AddTransition(stIdle); fi.hasExitTime = false; fi.duration = 0.05f; fi.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");

            // Any -> Fall when not grounded and falling
            var anyFall = root.AddAnyStateTransition(stFall);
            anyFall.hasExitTime = false; anyFall.duration = 0.05f;
            anyFall.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
            anyFall.AddCondition(AnimatorConditionMode.Less, -0.1f, "YVelocity");

            // Crouch
            var ic = stIdle.AddTransition(stCrouch); ic.hasExitTime = false; ic.duration = 0.05f; ic.AddCondition(AnimatorConditionMode.If, 0f, "Crouching");
            var rc = stWalk.AddTransition(stCrouch); rc.hasExitTime = false; rc.duration = 0.05f; rc.AddCondition(AnimatorConditionMode.If, 0f, "Crouching");
            var ci = stCrouch.AddTransition(stIdle); ci.hasExitTime = false; ci.duration = 0.05f; ci.AddCondition(AnimatorConditionMode.IfNot, 0f, "Crouching");

            // WallSlide
            var anyWS = root.AddAnyStateTransition(stWallSlide); anyWS.hasExitTime = false; anyWS.duration = 0.05f; anyWS.AddCondition(AnimatorConditionMode.If, 0f, "WallSliding");
            var wsFall = stWallSlide.AddTransition(stFall); wsFall.hasExitTime = false; wsFall.duration = 0.05f; wsFall.AddCondition(AnimatorConditionMode.IfNot, 0f, "WallSliding");

            // WallCling
            var anyWC = root.AddAnyStateTransition(stWallCling); anyWC.hasExitTime = false; anyWC.duration = 0.05f; anyWC.AddCondition(AnimatorConditionMode.If, 0f, "WallClinging");
            var wcFall = stWallCling.AddTransition(stFall); wcFall.hasExitTime = false; wcFall.duration = 0.05f; wcFall.AddCondition(AnimatorConditionMode.IfNot, 0f, "WallClinging");

            // Hurt / Death
            AddAnyTrigger(root, stHurt, "Hurt");
            var hurtIdle = stHurt.AddTransition(stIdle); hurtIdle.hasExitTime = true; hurtIdle.exitTime = 0.9f; hurtIdle.duration = 0.05f;
            AddAnyTrigger(root, stDeath, "Die");

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();

            AssignToPlayer(controller);
            Debug.Log("[NekoAscend] Hito 4: Animator Controller creado y asignado al Player.");
        }

        private static void AddAnyTrigger(AnimatorStateMachine root, AnimatorState target, string trigger)
        {
            var t = root.AddAnyStateTransition(target);
            t.hasExitTime = false;
            t.duration = 0.05f;
            t.canTransitionToSelf = true;
            t.AddCondition(AnimatorConditionMode.If, 0f, trigger);
        }

        private static AnimationClip CreateClip(string name, Sprite[] sprites, float fps, bool loop)
        {
            string path = AnimFolder + "/" + name + ".anim";
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip == null)
            {
                clip = new AnimationClip();
                AssetDatabase.CreateAsset(clip, path);
            }

            clip.frameRate = fps;
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            if (sprites != null && sprites.Length > 0)
            {
                var binding = new EditorCurveBinding
                {
                    type = typeof(SpriteRenderer),
                    path = "",
                    propertyName = "m_Sprite"
                };
                var keys = new ObjectReferenceKeyframe[sprites.Length];
                float interval = 1f / fps;
                for (int i = 0; i < sprites.Length; i++)
                {
                    keys[i] = new ObjectReferenceKeyframe { time = i * interval, value = sprites[i] };
                }
                AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
            }

            EditorUtility.SetDirty(clip);
            return clip;
        }

        private static Sprite[] LoadSprites(string assetPath)
        {
            return AssetDatabase.LoadAllAssetsAtPath(assetPath).OfType<Sprite>().OrderBy(s => s.name).ToArray();
        }

        private static Sprite[] Take(Sprite[] sprites, int start, int count)
        {
            if (sprites == null || sprites.Length == 0) return sprites;
            return sprites.Skip(start).Take(count).ToArray();
        }

        private static void AssignToPlayer(AnimatorController controller)
        {
            string prefabPath = "Assets/_Project/Prefabs/Player/Player.prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab != null)
            {
                Animator anim = prefab.GetComponent<Animator>();
                if (anim == null) anim = prefab.AddComponent<Animator>();
                anim.runtimeAnimatorController = controller;
                var bridgeType = FindType("NekoAscend.Player.PlayerAnimatorBridge");
                if (bridgeType != null && prefab.GetComponent(bridgeType) == null) prefab.AddComponent(bridgeType);
                PrefabUtility.SavePrefabAsset(prefab);
            }

            GameObject scenePlayer = GameObject.Find("Player");
            if (scenePlayer != null)
            {
                Animator anim = scenePlayer.GetComponent<Animator>();
                if (anim == null) anim = scenePlayer.AddComponent<Animator>();
                anim.runtimeAnimatorController = controller;
                var bridgeType = FindType("NekoAscend.Player.PlayerAnimatorBridge");
                if (bridgeType != null && scenePlayer.GetComponent(bridgeType) == null) scenePlayer.AddComponent(bridgeType);
                // asignar refs bridge
                var bridge = scenePlayer.GetComponent(bridgeType);
                if (bridge != null)
                {
                    SerializedObject so = new SerializedObject(bridge);
                    SetRef(so, "animator", anim);
                    SetRef(so, "movement", scenePlayer.GetComponent(FindType("NekoAscend.Player.PlayerMovement")));
                    SetRef(so, "body", scenePlayer.GetComponent<Rigidbody2D>());
                    SetRef(so, "sensors", scenePlayer.GetComponent(FindType("NekoAscend.Player.PlayerCollisionSensors")));
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
                var move = scenePlayer.GetComponent(FindType("NekoAscend.Player.PlayerMovement"));
                if (move != null)
                {
                    SerializedObject soM = new SerializedObject(move);
                    var p = soM.FindProperty("animatorBridge");
                    if (p != null && bridge != null) { p.objectReferenceValue = bridge; soM.ApplyModifiedPropertiesWithoutUndo(); }
                }
            }
        }

        private static void SetRef(SerializedObject so, string prop, Object value)
        {
            var p = so.FindProperty(prop);
            if (p != null && value != null) p.objectReferenceValue = value;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string[] parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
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
