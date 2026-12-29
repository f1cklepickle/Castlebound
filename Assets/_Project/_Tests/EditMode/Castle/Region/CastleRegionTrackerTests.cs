using Castlebound.Gameplay.AI;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

public class CastleRegionTrackerTests
{
    [Test]
    public void RepeatedContactsPublishOnlyEffectivePlayerAndEnemyTransitions()
    {
        var root = new GameObject("RegionTracker");
        var player = new GameObject("Player") { tag = "Player" };
        var enemy = new GameObject("Enemy");
        try
        {
            var tracker = root.AddComponent<CastleRegionTracker>();
            tracker.Debug_ForceInstanceForTests();
            var playerCollider = player.AddComponent<BoxCollider2D>();
            var enemyCollider = enemy.AddComponent<BoxCollider2D>();
            var controller = enemy.AddComponent<EnemyController2D>();
            int playerEntries = 0, playerExits = 0, enemyEntries = 0, enemyExits = 0;
            tracker.OnPlayerEntered += () => playerEntries++;
            tracker.OnPlayerExited += () => playerExits++;
            tracker.OnEnemyEntered += actor => { Assert.AreSame(controller, actor); enemyEntries++; };
            tracker.OnEnemyExited += actor => { Assert.AreSame(controller, actor); enemyExits++; };

            var enter = typeof(CastleRegionTracker).GetMethod("OnTriggerEnter2D", BindingFlags.Instance | BindingFlags.NonPublic);
            var exit = typeof(CastleRegionTracker).GetMethod("OnTriggerExit2D", BindingFlags.Instance | BindingFlags.NonPublic);
            // Replay the same physics message to exercise duplicate and late notifications.
            for (int i = 0; i < 2; i++)
            {
                enter.Invoke(tracker, new object[] { playerCollider });
                enter.Invoke(tracker, new object[] { enemyCollider });
            }
            Assert.IsTrue(tracker.PlayerInside);
            Assert.IsTrue(tracker.EnemyInside(controller));
            Assert.AreEqual((1, 1), (playerEntries, enemyEntries));

            for (int i = 0; i < 2; i++)
            {
                exit.Invoke(tracker, new object[] { playerCollider });
                exit.Invoke(tracker, new object[] { enemyCollider });
            }
            Assert.IsFalse(tracker.PlayerInside);
            Assert.IsFalse(tracker.EnemyInside(controller));
            Assert.AreEqual((1, 1), (playerExits, enemyExits));

            enter.Invoke(tracker, new object[] { enemyCollider });
            tracker.ReconcileEnemyOutsideAfterBarrierRepair(controller);
            exit.Invoke(tracker, new object[] { enemyCollider });
            Assert.AreEqual(2, enemyExits, "A late physics exit cannot repeat a repair exit.");
        }
        finally
        {
            Object.DestroyImmediate(enemy);
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(root);
        }
    }
}
