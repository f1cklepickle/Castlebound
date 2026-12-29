using Castlebound.Gameplay.AI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class EnemyRegionStateTests
{
    [Test]
    public void UpdatesState_FromTrackerEvents()
    {
        var root = new GameObject("RegionTracker");
        var enemy = new GameObject("Enemy", typeof(Rigidbody2D), typeof(EnemyRegionState));
        try
        {
            var tracker = root.AddComponent<CastleRegionTracker>();
            tracker.Debug_ForceInstanceForTests();
            var controller = enemy.GetComponent<EnemyController2D>();
            var state = enemy.GetComponent<EnemyRegionState>();
            state.Debug_EnsureBound();

            tracker.Debug_SetEnemyInsideForTests(controller, true);
            tracker.Debug_SetPlayerInsideForTests(true);
            Assert.IsTrue(state.EnemyInside);
            Assert.IsTrue(state.PlayerInside);

            tracker.Debug_SetEnemyInsideForTests(controller, false);
            tracker.Debug_SetPlayerInsideForTests(false);
            Assert.IsFalse(state.EnemyInside);
            Assert.IsFalse(state.PlayerInside);
        }
        finally
        {
            Object.DestroyImmediate(enemy);
            Object.DestroyImmediate(root);
        }
    }

    [Test]
    public void DefaultsOutside_WhenTrackerMissing()
    {
        var enemy = new GameObject("Enemy", typeof(Rigidbody2D), typeof(EnemyRegionState));
        try
        {
            EnemyRegionState.Debug_ResetMissingRegionWarning();
            LogAssert.Expect(LogType.Warning, "[EnemyRegionState] CastleRegionTracker.Instance is missing; treating enemy/player as outside.");
            var state = enemy.GetComponent<EnemyRegionState>();
            state.Debug_EnsureBound();
            Assert.IsFalse(state.EnemyInside);
            Assert.IsFalse(state.PlayerInside);
        }
        finally
        {
            Object.DestroyImmediate(enemy);
        }
    }
}
