using NUnit.Framework;
using UnityEngine;

namespace Castlebound.Tests.Player
{
    public class PlayerAttackWindowTests
    {
        private GameObject root;
        private PlayerAttackLoop loop;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("PlayerAttackLoop");
            loop = root.AddComponent<PlayerAttackLoop>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
        }

        [TestCase(1.425f)]
        [TestCase(2.7f)]
        public void Attack01_OnlyFifthOfSixFramesIsActive(float rate)
        {
            float frame = 1f / rate / 6f;
            loop.Tick(0f, rate, true);
            Assert.That(loop.CurrentWindupDuration, Is.EqualTo(4 * frame).Within(1e-6f));
            Assert.That(loop.CurrentActiveDuration, Is.EqualTo(frame).Within(1e-6f));
            loop.Tick(4 * frame - 0.001f, rate, false);
            Assert.IsFalse(loop.IsHitWindowOpen);
            loop.Tick(0.001f, rate, false);
            Assert.IsTrue(loop.IsHitWindowOpen);
            loop.Tick(frame, rate, false);
            Assert.IsFalse(loop.IsHitWindowOpen);
            Assert.IsTrue(loop.IsSwingActive);
        }

        [Test]
        public void HitWindow_OpensDuringActivePhase()
        {
            loop.Tick(0f, 1f, true);

            loop.Tick(loop.CurrentWindupDuration * 0.9f, 1f, true);
            Assert.IsFalse(loop.IsHitWindowOpen, "Hit window should not open during windup.");

            loop.Tick(loop.CurrentWindupDuration * 0.2f, 1f, true);
            Assert.IsTrue(loop.IsHitWindowOpen, "Hit window should open when entering active phase.");
        }

        [Test]
        public void HitWindow_ClosesAtActivePhaseEnd()
        {
            loop.Tick(0f, 1f, true);
            loop.Tick(loop.CurrentWindupDuration + (loop.CurrentActiveDuration * 0.5f), 1f, true);
            Assert.IsTrue(loop.IsHitWindowOpen, "Hit window should be open mid-active phase.");

            loop.Tick(loop.CurrentActiveDuration, 1f, true);
            Assert.IsFalse(loop.IsHitWindowOpen, "Hit window should close after active phase ends.");
        }

        [Test]
        public void HitWindow_DoesNotOpenOutsideActivePhase()
        {
            loop.Tick(0f, 1f, false);
            Assert.IsFalse(loop.IsHitWindowOpen, "Hit window should be closed while idle.");

            loop.Tick(0f, 1f, true);
            loop.Tick(loop.CurrentWindupDuration + loop.CurrentActiveDuration + 0.001f, 1f, true);
            Assert.IsFalse(loop.IsHitWindowOpen, "Hit window should be closed in recovery.");
        }
    }
}
