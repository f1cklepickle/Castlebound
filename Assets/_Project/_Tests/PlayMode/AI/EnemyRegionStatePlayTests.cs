using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Castlebound.Gameplay.AI;

namespace Castlebound.Tests.PlayMode.AI
{
    public class EnemyRegionStatePlayTests
    {
        [Test]
        public void DuplicateCannotReplaceOrOutliveTheFirstAuthority()
        {
            var root = new GameObject("Authority");
            var duplicate = new GameObject("Duplicate");
            var changes = new System.Collections.Generic.List<CastleRegionTracker>();
            CastleRegionTracker.InstanceChanged += changes.Add;
            try
            {
                var first = root.AddComponent<CastleRegionTracker>();
                LogAssert.Expect(LogType.Warning, "Multiple CastleRegionTracker instances found. Using the first one.");
                var rejected = duplicate.AddComponent<CastleRegionTracker>();
                Assert.AreSame(first, CastleRegionTracker.Instance);
                CollectionAssert.AreEqual(new[] { first }, changes);
                var player = root.AddComponent<BoxCollider2D>();
                root.tag = "Player";
                int entries = 0;
                rejected.OnPlayerEntered += () => entries++;
                rejected.SendMessage("OnTriggerEnter2D", player);
                Assert.Zero(entries);
                Object.DestroyImmediate(first);
                Assert.IsNull(CastleRegionTracker.Instance);
                rejected.SendMessage("OnTriggerEnter2D", player);
                Assert.IsFalse(rejected.PlayerInside);
                Assert.IsNull(CastleRegionTracker.Instance);
                var replacement = root.AddComponent<CastleRegionTracker>();
                Object.DestroyImmediate(rejected);
                Assert.AreSame(replacement, CastleRegionTracker.Instance);
                CollectionAssert.AreEqual(new[] { first, null, replacement }, changes);
            }
            finally
            {
                CastleRegionTracker.InstanceChanged -= changes.Add;
                Object.DestroyImmediate(duplicate);
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void DisabledAdapterIgnoresNewAuthorityUntilEnabled()
        {
            var root = new GameObject("Region");
            var enemy = new GameObject("Enemy", typeof(Rigidbody2D), typeof(EnemyRegionState));
            try
            {
                var state = enemy.GetComponent<EnemyRegionState>();
                state.enabled = false;
                var region = root.AddComponent<CastleRegionTracker>();
                region.Debug_SetPlayerInsideForTests(true);
                region.Debug_SetEnemyInsideForTests(enemy.GetComponent<EnemyController2D>(), true);
                Assert.IsFalse(state.PlayerInside || state.EnemyInside);
                state.enabled = true;
                Assert.IsTrue(state.PlayerInside && state.EnemyInside);
            }
            finally
            {
                Object.DestroyImmediate(enemy);
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void RebindingInvalidatesOnlyChangedTargetDecisions() => CheckTargetCache(false);

        [Test]
        public void AuthorityLossClearsSnapshotAndFollowsReplacement() => CheckTargetCache(true);

        private static void CheckTargetCache(bool replaceTracker)
        {
            var root = new GameObject("Region");
            var player = new GameObject("Player");
            var barrier = new GameObject("Barrier", typeof(BarrierHealth));
            var enemy = new GameObject("Enemy", typeof(Rigidbody2D));
            try
            {
                var region = root.AddComponent<CastleRegionTracker>();
                region.Debug_SetPlayerInsideForTests(true);
                var state = enemy.AddComponent<EnemyRegionState>();
                var targeting = enemy.GetComponent<EnemyTargeting>();
                targeting.Debug_Setup(player.transform, barrier.transform);
                void Refresh() => targeting.Refresh(Vector2.zero, state.PlayerInside, state.EnemyInside);
                Refresh();
                Assert.AreSame(barrier.transform, targeting.AttackTarget);

                if (replaceTracker)
                {
                    Object.DestroyImmediate(region);
                    Assert.IsFalse(state.PlayerInside);
                    Refresh();
                    Assert.AreSame(player.transform, targeting.AttackTarget);

                    region = root.AddComponent<CastleRegionTracker>();
                    region.Debug_SetPlayerInsideForTests(true);
                    Refresh();
                    Assert.AreSame(barrier.transform, targeting.AttackTarget);
                    return;
                }

                int revision = targeting.TargetRevision;
                state.enabled = false;
                state.enabled = true;
                Refresh();
                Assert.AreEqual(revision, targeting.TargetRevision);

                state.enabled = false;
                region.Debug_SetPlayerInsideForTests(false);
                state.enabled = true;
                Assert.IsFalse(state.PlayerInside);
                Refresh();
                Assert.AreSame(player.transform, targeting.AttackTarget);
                Assert.AreEqual(revision + 1, targeting.TargetRevision);
            }
            finally
            {
                Object.DestroyImmediate(enemy);
                Object.DestroyImmediate(barrier);
                Object.DestroyImmediate(player);
                Object.DestroyImmediate(root);
            }
        }

        [UnityTest]
        public IEnumerator UpdatesInsideState_WhenCrossingRegionTrigger()
        {
            var regionGO = new GameObject("CastleRegion");
            var regionCollider = regionGO.AddComponent<BoxCollider2D>();
            regionCollider.isTrigger = true;
            regionCollider.size = new Vector2(4f, 4f);
            regionGO.AddComponent<CastleRegionTracker>();

            var player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = Vector3.zero;

            var enemy = new GameObject("Enemy");
            var rb = enemy.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            enemy.AddComponent<BoxCollider2D>();
            enemy.AddComponent<EnemyController2D>();
            var state = enemy.AddComponent<EnemyRegionState>();

            enemy.transform.position = new Vector2(10f, 0f);
            yield return new WaitForFixedUpdate();

            Assert.IsFalse(state.EnemyInside, "Enemy should start outside the region.");

            enemy.transform.position = Vector2.zero;
            yield return new WaitForFixedUpdate();
            yield return null;

            Assert.IsTrue(state.EnemyInside, "Enemy should be marked inside after entering region.");

            enemy.transform.position = new Vector2(10f, 0f);
            yield return new WaitForFixedUpdate();
            yield return null;

            Assert.IsFalse(state.EnemyInside, "Enemy should be marked outside after exiting region.");

            Object.DestroyImmediate(regionGO);
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(enemy);
        }
    }
}
