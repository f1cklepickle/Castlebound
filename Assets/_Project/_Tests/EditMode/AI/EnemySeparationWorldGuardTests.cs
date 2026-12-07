using Castlebound.Gameplay.AI;
using NUnit.Framework;
using UnityEngine;

namespace Castlebound.Tests.AI
{
    public class EnemySeparationWorldGuardTests
    {
        [Test]
        public void SubmissionAndApplication_RecordSeparateOrdinarySteps()
        {
            var actor = new GameObject("TraceBody");
            try
            {
                actor.AddComponent<Rigidbody2D>();
                var sensor = actor.AddComponent<EnemySeparationCollider>();
                var navigation = actor.AddComponent<EnemyNavigationChase>();
                Vector2 submitted = Vector2.right * 0.04f;
                Vector2 resolved = submitted * 0.5f;
                Assert.That(sensor.DebugSubmissionTime, Is.Null);
                Assert.That(sensor.DebugApplicationTime, Is.Null);
                sensor.Submit(submitted, null, Time.fixedDeltaTime);
                var step = sensor.Snapshot(Time.fixedDeltaTime);
                step.Displacement = resolved;
                step.External = Vector2.up;
                sensor.Apply(step, false);

                Assert.That(sensor.DebugSubmissionTime, Is.EqualTo(Time.fixedTimeAsDouble));
                Assert.That(sensor.DebugRequestedStep, Is.EqualTo(submitted));
                Assert.That(sensor.DebugApplicationTime, Is.EqualTo(Time.fixedTimeAsDouble));
                Assert.That(sensor.DebugAppliedStep, Is.EqualTo(resolved));
                Assert.That(navigation.DebugLastGuardTime, Is.Null);
            }
            finally { Object.DestroyImmediate(actor); }
        }

        [TestCase(0f)] [TestCase(2200f)]
        public void InwardRecovery_PreservesSignedWallGap_AndAllowsEscape(float coordinate)
        {
            var actor = new GameObject("GuardBody");
            var wall = new GameObject("GuardWall");
            try
            {
                actor.layer = LayerMask.NameToLayer("Enemies");
                wall.layer = LayerMask.NameToLayer("Walls");
                actor.transform.position = new Vector2(coordinate, coordinate);
                wall.transform.position = actor.transform.position + Vector3.left * 1.09f;
                var body = actor.AddComponent<Rigidbody2D>(); body.gravityScale = 0f;
                var circle = actor.AddComponent<CircleCollider2D>(); circle.radius = 0.87684506f;
                var box = wall.AddComponent<BoxCollider2D>(); box.size = new Vector2(0.4f, 4f);
                Physics2D.SyncTransforms();
                float gap = circle.Distance(box).distance;
                Assert.That(gap, Is.GreaterThanOrEqualTo(-0.002f));
                var guard = new EnemySeparationWorldGuard(circle);
                Vector2 inward = guard.Constrain(Vector2.left * 0.06f);
                Assert.That(inward.magnitude, Is.LessThanOrEqualTo(Mathf.Max(0f, gap - Physics2D.defaultContactOffset) + 0.00001f));
                Assert.That(guard.Constrain(Vector2.right * 0.06f).x, Is.EqualTo(0.06f).Within(0.00001f));
            }
            finally { Object.DestroyImmediate(actor); Object.DestroyImmediate(wall); Physics2D.SyncTransforms(); }
        }
    }
}
