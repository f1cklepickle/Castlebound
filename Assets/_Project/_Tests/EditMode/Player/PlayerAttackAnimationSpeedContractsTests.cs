using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Castlebound.Tests.Player
{
    public class PlayerAttackAnimationSpeedContractsTests
    {
        private const string Art = "Assets/_Project/Art/Knight_Assets/";
        private const string Animations = "Assets/_Project/Animations/Player/";

        [TestCase("Player.png", 1)]
        [TestCase("Player-chain-attack-01-Sheet.png", 6)]
        public void ImportedSprites_UseCenteredFullCells(string file, int count)
        {
            var path = Art + file;
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            Assert.NotNull(importer);
            Assert.AreEqual(FilterMode.Point, importer.filterMode);
            Assert.AreEqual(TextureImporterCompression.Uncompressed, importer.textureCompression);
            Assert.IsFalse(importer.mipmapEnabled);
            var sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().OrderBy(s => s.rect.x).ToArray();
            Assert.AreEqual(count, sprites.Length);
            for (int i = 0; i < count; i++)
            {
                Assert.AreEqual(new Rect(i * 128, 0, 128, 128), sprites[i].rect);
                Assert.AreEqual(new Vector2(64, 64), sprites[i].pivot);
                Assert.AreEqual(32f, sprites[i].pixelsPerUnit);
            }
        }

        [Test]
        public void Prefab_IdleMatchesFirstPoseOfClockDrivenAttack()
        {
            const string prefabPath = "Assets/_Project/Prefabs/Player.prefab";
            var player = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(Animations + "Player_Attack_01.anim");
            Assert.NotNull(clip);
            var sample = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                var body = sample.GetComponent<SpriteRenderer>();
                var hand = sample.transform.Find("HandSocket");
                // Make a missing clip binding fail even when the prefab already has the right pose.
                body.sprite = null;
                hand.localPosition = Vector3.one;
                hand.localRotation = Quaternion.identity;
                clip.SampleAnimation(sample, 0f);

                var idleHand = player.transform.Find("HandSocket");
                Assert.NotNull(body.sprite);
                Assert.AreSame(body.sprite, player.GetComponent<SpriteRenderer>().sprite);
                Assert.That(Vector3.Distance(idleHand.localPosition, hand.localPosition), Is.LessThan(0.00001f));
                Assert.That(Quaternion.Angle(idleHand.localRotation, hand.localRotation), Is.LessThan(0.01f));
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(sample);
            }

            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(Animations + "Player.controller");
            Assert.AreEqual(controller, player.GetComponent<Animator>().runtimeAnimatorController);
            Assert.NotNull(player.GetComponent<PlayerAttackAnimationDriver>());
            var machine = controller.layers[0].stateMachine;
            var attack = machine.states.Single(s => s.state.name == "Knight_Attack").state;
            Assert.IsFalse(attack.speedParameterActive);
            Assert.IsTrue(attack.timeParameterActive);
            Assert.AreEqual("AttackProgress", attack.timeParameter);
            Assert.IsTrue(controller.parameters.Any(p => p.name == attack.timeParameter &&
                p.type == AnimatorControllerParameterType.Float));
            Assert.AreEqual(0f, machine.defaultState.transitions.Single().duration);
            Assert.AreSame(clip, attack.motion);
        }

        [Test]
        public void PlayerGroup_UsesBodyOrderAndKeepsIdleWeaponBehind()
        {
            var player = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Player.prefab");
            var body = player.GetComponent<SpriteRenderer>();
            var group = player.GetComponent<UnityEngine.Rendering.SortingGroup>();
            var weapon = player.transform.Find("HandSocket/WeaponHandSprite").GetComponent<SpriteRenderer>();
            Assert.NotNull(group);
            Assert.IsTrue(group.enabled);
            Assert.AreEqual(body.sortingLayerID, group.sortingLayerID);
            Assert.AreEqual(body.sortingLayerID, weapon.sortingLayerID);
            Assert.AreEqual(3, group.sortingOrder);
            Assert.AreEqual(3, body.sortingOrder);
            Assert.AreEqual(2, weapon.sortingOrder);
        }

        [Test]
        public void Attack01_StepsWeaponInFrontOnlyForFramesTwoThroughFour()
        {
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(Animations + "Player_Attack_01.anim");
            var binding = AnimationUtility.GetCurveBindings(clip).Single(b =>
                b.path == "HandSocket/WeaponHandSprite" && b.type == typeof(SpriteRenderer)
                && b.propertyName == "m_SortingOrder");
            var curve = AnimationUtility.GetEditorCurve(clip, binding);
            CollectionAssert.AreEqual(new[] { 0f, 0.1f, 0.4f }, curve.keys.Select(k => k.time));
            CollectionAssert.AreEqual(new[] { 2f, 4f, 2f }, curve.keys.Select(k => k.value));
            Assert.AreEqual(2f, curve.Evaluate(0.099f));
            Assert.AreEqual(4f, curve.Evaluate(0.399f));
            Assert.AreEqual(2f, curve.Evaluate(0.599f));
        }

        [Test]
        public void Clip_HoldsSixMatchingSpriteAndGripPosesThroughRecovery()
        {
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(Animations + "Player_Attack_01.anim");
            Assert.NotNull(clip);
            Assert.That(clip.length, Is.EqualTo(0.6f).Within(0.0001f));
            Assert.IsFalse(clip.isLooping);
            Assert.IsEmpty(clip.events);
            var body = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
            Assert.AreEqual("", body.path);
            Assert.AreEqual("m_Sprite", body.propertyName);
            var keys = AnimationUtility.GetObjectReferenceCurve(clip, body);
            Assert.AreEqual(6, keys.Length);
            var sockets = AnimationUtility.GetCurveBindings(clip);
            foreach (string property in new[] { "m_LocalPosition.x", "m_LocalPosition.y", "localEulerAnglesRaw.z" })
            {
                var binding = sockets.Single(b => b.path == "HandSocket" && b.propertyName == property);
                var curve = AnimationUtility.GetEditorCurve(clip, binding);
                Assert.AreEqual(6, curve.length);
                for (int i = 0; i < 6; i++)
                    Assert.That(curve[i].time, Is.EqualTo(i / 10f).Within(0.0001f));
            }

            for (int i = 0; i < 6; i++)
            {
                Assert.That(keys[i].time, Is.EqualTo(i / 10f).Within(0.0001f));
                Assert.AreEqual(Art + "Player-chain-attack-01-Sheet.png", AssetDatabase.GetAssetPath(keys[i].value));
                Assert.AreEqual(i * 128, ((Sprite)keys[i].value).rect.x);
            }
        }
    }
}
