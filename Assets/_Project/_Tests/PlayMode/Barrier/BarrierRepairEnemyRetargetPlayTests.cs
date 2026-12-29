using System.Collections;
using Castlebound.Gameplay.AI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Castlebound.Tests.Gate
{
    public class BarrierRepairEnemyRetargetPlayTests
    {
        [UnityTest]
        public IEnumerator Repair_WhenEnemyIsExpelled_ReconcilesRegionAndRetargetsBarrier()
            => CheckExpulsion(true);

        [UnityTest]
        public IEnumerator RepairExpulsion_WhenEnemyWasNeverRegisteredInside_StillRetargetsBarrier()
            => CheckExpulsion(false);

        private static IEnumerator CheckExpulsion(bool registeredInside)
        {
            var root = new GameObject("CastleRegion");
            var player = new GameObject("Player") { tag = "Player" };
            var gate = new GameObject("Barrier", typeof(BoxCollider2D), typeof(SpriteRenderer));
            var enemy = new GameObject("Enemy") { tag = "Enemy", layer = LayerMask.NameToLayer("Enemies") };
            try
            {
                var region = root.AddComponent<CastleRegionTracker>();
                region.Debug_SetPlayerInsideForTests(true);
                var anchor = new GameObject("ApproachAnchor").transform;
                anchor.SetParent(gate.transform);
                anchor.position = Vector2.right;
                gate.AddComponent<EnemyBarrierHoldBehavior>().Debug_SetAnchor(anchor);
                var health = gate.AddComponent<BarrierHealth>();
                health.TakeDamage(health.MaxHealth);

                var body = enemy.AddComponent<Rigidbody2D>();
                body.gravityScale = 0;
                body.position = new Vector2(0.5f, 0f);
                enemy.AddComponent<CircleCollider2D>().radius = 0.4f;
                var controller = enemy.AddComponent<EnemyController2D>();
                var state = enemy.AddComponent<EnemyRegionState>();
                controller.Debug_SetupRefs(player.transform, gate.transform);
                if (registeredInside)
                    region.Debug_SetEnemyInsideForTests(controller, true);
                int exits = 0;
                region.OnEnemyExited += actor => { if (actor == controller) exits++; };
                Physics2D.SyncTransforms();
                // Consume Start's initial retarget before testing repair invalidation.
                yield return null;
                Assert.AreEqual(registeredInside, state.EnemyInside);
                Assert.AreSame(player.transform, controller.Debug_SelectTarget(state.PlayerInside, state.EnemyInside));
                Assert.IsTrue(health.Repair());
                Assert.Greater(body.position.x, 0.89f, "The real repair overlap must expel the enemy.");
                yield return new WaitForFixedUpdate();
                Assert.IsFalse(region.EnemyInside(controller));
                Assert.IsFalse(state.EnemyInside);
                Assert.AreSame(gate.transform, controller.Target);
                Assert.AreEqual(registeredInside ? 1 : 0, exits);
            }
            finally
            {
                Object.DestroyImmediate(enemy);
                Object.DestroyImmediate(gate);
                Object.DestroyImmediate(player);
                Object.DestroyImmediate(root);
            }
        }
    }
}
