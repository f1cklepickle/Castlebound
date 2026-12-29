using System.Collections;
using Castlebound.Gameplay.Inventory;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Castlebound.Tests.PlayMode.Player
{
    public class PlayerAttack01PlayTests
    {
        private PlayerController player;
        private PlayerAttackLoop loop;
        private PlayerFireInputController fire;
        private InventoryState inventory;
        private BoxCollider2D trigger;
        private SpriteRenderer body;
        private SpriteRenderer weapon;
        private Transform hand;
        private Sprite idleSprite;
        private Vector3 idlePosition;
        private Quaternion idleRotation;
        private UnityEngine.Rendering.SortingGroup group;
        private readonly WaitForFixedUpdate step = new WaitForFixedUpdate();

        [UnitySetUp]
        public IEnumerator LoadPlayer()
        {
            yield return SceneManager.LoadSceneAsync("MainPrototype");
            yield return null;
            player = Object.FindObjectOfType<PlayerController>();
            body = player.GetComponent<SpriteRenderer>();
            hand = player.transform.Find("HandSocket");
            weapon = hand.Find("WeaponHandSprite").GetComponent<SpriteRenderer>();
            group = player.GetComponent<UnityEngine.Rendering.SortingGroup>();
            idleSprite = body.sprite;
            idlePosition = hand.localPosition;
            idleRotation = hand.localRotation;
            Assert.AreEqual("Player_Attack_01_1", idleSprite.name);
            loop = player.GetComponent<PlayerAttackLoop>();
            fire = player.GetComponent<PlayerFireInputController>();
            fire.Configure(null, () => true);
            inventory = player.GetComponent<InventoryStateComponent>().State;
            trigger = player.hitboxObject.GetComponent<BoxCollider2D>();
            // Allow the initial facing rotation to settle before placing a stationary target.
            for (int i = 0; i < 15; i++)
                yield return step;
            AssertIdle();
        }

        private void AssertFirstPose()
        {
            Assert.AreSame(idleSprite, body.sprite);
            Assert.That(Vector3.Distance(idlePosition, hand.localPosition), Is.LessThan(0.00001f));
            Assert.That(Quaternion.Angle(idleRotation, hand.localRotation), Is.LessThan(0.01f));
            Assert.AreEqual(2, weapon.sortingOrder);
            Assert.AreEqual(3, group.sortingOrder);
            Assert.IsFalse(trigger.enabled);
        }

        private void AssertIdle()
        {
            Assert.IsFalse(loop.IsSwingActive);
            Assert.IsTrue(player.animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Knight_Idle"));
            AssertFirstPose();
        }

        private void Equip(string id)
        {
            inventory.TrySetWeaponAtSlot(inventory.ActiveWeaponSlotIndex, id, out _);
        }

        private Health Target()
        {
            var target = new GameObject("Attack 01 target") { tag = "Enemy", layer = LayerMask.NameToLayer("Enemies") };
            target.transform.position = trigger.transform.position;
            target.AddComponent<CircleCollider2D>().isTrigger = true;
            var health = target.AddComponent<Health>();
            health.ConfigureMaxHealth(30, true);
            return health;
        }

        [UnityTest]
        public IEnumerator IronClub_OnlyFrameFiveHits() => CheckSwing("weapon_iron_club", 1.425f, 6, new Vector2(30.5f, 31.5f));

        [UnityTest]
        public IEnumerator Dagger_OnlyFrameFiveHits() => CheckSwing("weapon_rusty_dagger", 2.7f, 4, new Vector2(51.5f, 52.5f));

        private IEnumerator CheckSwing(string id, float rate, int damage, Vector2 tipPixel)
        {
            Equip(id);
            Assert.IsTrue(weapon.enabled && weapon.sprite != null);
            AssertIdle();
            var enemy = Target();
            fire.OnFirePressedStateChanged(true);
            int last = 0;
            int activeSteps = 0;
            for (int tick = 0; tick < 50; tick++)
            {
                yield return step;
                if (tick == 0)
                    fire.OnFirePressedStateChanged(false);
                if (!loop.IsSwingActive)
                    break;

                Assert.That(loop.CurrentAttackRate, Is.EqualTo(rate).Within(0.0001f));
                int frame = 1 + Mathf.FloorToInt(loop.NormalizedSwingProgress * 6f);
                if (frame != last)
                {
                    Assert.AreEqual(last + 1, frame);
                    last = frame;
                }
                Assert.AreEqual("Player_Attack_01_" + frame, body.sprite.name, "Pose at " + loop.NormalizedSwingProgress);
                if (frame == 1)
                    AssertFirstPose();
                Assert.AreEqual(3, group.sortingOrder);
                Assert.AreEqual(body.sortingLayerID, group.sortingLayerID);
                Assert.AreEqual(3, body.sortingOrder);
                Assert.AreEqual(frame >= 2 && frame <= 4 ? 4 : 2, weapon.sortingOrder, "Weapon on frame " + frame);
                Assert.AreEqual(frame == 5, trigger.enabled, "Trigger on frame " + frame);
                if (frame == 5)
                {
                    activeSteps++;
                    // Sample a visible pixel at the striking end in sprite space, relative to the grip pivot.
                    var tip = (tipPixel - weapon.sprite.pivot) / weapon.sprite.pixelsPerUnit;
                    Assert.IsTrue(trigger.OverlapPoint(weapon.transform.TransformPoint(tip)), "Tip outside strike volume");
                    Assert.IsTrue(trigger.OverlapPoint(weapon.transform.position), "Grip outside strike volume");
                }
                Assert.AreEqual(frame < 5 ? 30 : 30 - damage, enemy.Current, "Health on frame " + frame);
            }

            Assert.AreEqual(6, last);
            Assert.GreaterOrEqual(activeSteps, 3);
            Assert.AreEqual(1, loop.CompletedSwingCount);
            AssertIdle();
            Object.Destroy(enemy.gameObject);
        }

        [UnityTest]
        public IEnumerator DashDuringWindup_RestoresWeaponBehindBody()
        {
            Equip("weapon_iron_club");
            fire.OnFirePressedStateChanged(true);
            for (int i = 0; i < 20 && loop.NormalizedSwingProgress < 0.35f; i++)
                yield return step;

            Assert.AreEqual("Player_Attack_01_3", body.sprite.name);
            Assert.AreEqual(4, weapon.sortingOrder);
            Assert.IsTrue(player.TryStartDash());
            yield return step;
            AssertIdle();
        }

        [UnityTest]
        public IEnumerator HeldSwap_KeepsFirstDamageAndRate_ThenDashClosesSecondStrike()
        {
            Equip("weapon_iron_club");
            var enemy = Target();
            fire.OnFirePressedStateChanged(true);
            yield return step;
            inventory.TrySetWeaponAtSlot(1 - inventory.ActiveWeaponSlotIndex, "weapon_rusty_dagger", out _);
            inventory.SetActiveWeaponSlot(1 - inventory.ActiveWeaponSlotIndex);
            for (int i = 0; i < 60 && enemy.Current > 20; i++)
            {
                yield return step;
                Assert.IsTrue(loop.IsSwingActive);
                if (loop.StartedSwingCount == 1)
                {
                    Assert.That(loop.CurrentAttackRate, Is.EqualTo(1.425f).Within(0.0001f));
                    if (loop.IsHitWindowOpen)
                        Assert.AreEqual(24, enemy.Current);
                }
                else
                    Assert.IsTrue(player.animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Knight_Attack"));
            }

            Assert.AreEqual(2, loop.StartedSwingCount);
            Assert.That(loop.CurrentAttackRate, Is.EqualTo(2.7f).Within(0.0001f));
            Assert.AreEqual(20, enemy.Current);
            Assert.IsTrue(trigger.enabled);
            Assert.IsTrue(player.TryStartDash());
            Assert.IsFalse(trigger.enabled || fire.IsFireHeld || loop.IsSwingActive);
            yield return step;
            AssertIdle();
            Object.Destroy(enemy.gameObject);
        }

        [UnityTest]
        public IEnumerator FirstRecoveryTick_DisablesTriggerBeforeNewContact()
        {
            Equip("weapon_rusty_dagger");
            fire.OnFirePressedStateChanged(true);
            yield return step;
            fire.OnFirePressedStateChanged(false);
            for (int i = 0; i < 50 && !loop.IsHitWindowOpen; i++)
                yield return step;

            Assert.IsTrue(trigger.enabled && loop.IsHitWindowOpen);
            // Introduce the target between the final strike simulation and the first recovery simulation.
            float frameEnd = loop.CurrentSwingDuration * 5f / 6f;
            for (int i = 0; i < 10 && (loop.NormalizedSwingProgress * loop.CurrentSwingDuration
                 + Time.fixedDeltaTime) < frameEnd; i++)
                yield return step;
            Assert.IsTrue(trigger.enabled);

            var late = Target();
            yield return step;
            Assert.IsTrue(loop.IsSwingActive && !loop.IsHitWindowOpen);
            Assert.AreEqual(30, late.Current, "New contact on the first recovery tick took damage.");
            Assert.IsFalse(trigger.enabled);
            Object.Destroy(late.gameObject);
        }
    }
}
