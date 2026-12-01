using System.Collections.Generic;
using System.Reflection;
using Castlebound.Gameplay.AI;
using NUnit.Framework;
using UnityEngine;

public class EnemyMovementDecisionTests
{
    private readonly List<GameObject> objects = new List<GameObject>();
    private readonly List<EnemyController2D> fixtureEnemies = new List<EnemyController2D>();
    private static List<EnemyController2D> EnemyRegistry =>
        (List<EnemyController2D>)typeof(EnemyController2D)
            .GetField("All", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
    private EnemyController2D owner;
    private EnemyLocomotion locomotion;
    private EnemyEngagement engagement;
    private Transform player;

    [SetUp]
    public void SetUp()
    {
        var target = Create("DecisionPlayer"); target.tag = "Player";
        target.transform.position = Vector2.right * 4f; player = target.transform;
        owner = Enemy("DecisionEnemy", Vector2.zero);
        locomotion = owner.GetComponent<EnemyLocomotion>();
        engagement = owner.GetComponent<EnemyEngagement>();
    }

    [TearDown]
    public void TearDown()
    {
        try
        {
            // Remove only actors created by this fixture, even after partial setup.
            var registry = EnemyRegistry;
            foreach (var enemy in fixtureEnemies) registry.Remove(enemy);
        }
        finally
        {
            fixtureEnemies.Clear();
            for (int i = objects.Count - 1; i >= 0; i--)
                if (objects[i] != null) Object.DestroyImmediate(objects[i]);
            objects.Clear();
        }
    }

    [Test]
    public void NormalChase_RequestsAuthoredVelocityAndTargetFacing_WithoutApplyingMovement()
    {
        Vector2 before = owner.GetComponent<Rigidbody2D>().position;
        Compute(4f, null, out var radial, out var tangent, out var bypassing, out _);
        Assert.That(radial, Is.EqualTo(Vector2.right * 3f));
        Assert.That(tangent, Is.EqualTo(Vector2.zero));
        Assert.IsFalse(bypassing);
        Assert.That(locomotion.CurrentState, Is.EqualTo(EnemyController2D.State.CHASE));
        Assert.That(owner.GetComponent<Rigidbody2D>().position, Is.EqualTo(before));
        Assert.That(owner.Target, Is.SameAs(player));
    }

    [Test]
    public void SettledMeleeHold_ProducesNoMotionDespiteUnequalGaps()
    {
        Compute(0.1f, null, out var radial, out var tangent, out var bypassing, out _, unequalGaps: true);
        Assert.That(locomotion.CurrentState, Is.EqualTo(EnemyController2D.State.HOLD));
        Assert.That(radial, Is.EqualTo(Vector2.zero));
        Assert.That(tangent, Is.EqualTo(Vector2.zero));
        Assert.IsFalse(bypassing);
    }

    [Test]
    public void ExplicitChase_OverridesBaseHold_AndRetainsRequest()
    {
        locomotion.RequestChase();
        Compute(0.1f, null, out var radial, out var tangent, out var bypassing, out _);
        Assert.That(locomotion.CurrentState, Is.EqualTo(EnemyController2D.State.CHASE));
        Assert.IsTrue(locomotion.IsChaseRequested);
        Assert.That(radial, Is.EqualTo(Vector2.right * 3f));
        Assert.That(tangent, Is.EqualTo(Vector2.zero));
        Assert.IsFalse(bypassing);
    }

    [Test]
    public void PredictiveChase_ClearSpace_PreservesSpeedAndTargetFacing()
    {
        owner.GetComponent<EnemySurroundEligibility>().AvoidanceGroup = PredictiveAvoidanceGroup.SmallMelee;
        Assert.IsTrue(locomotion.CanUsePredictiveChase(owner, player));
        Compute(4f, null, out var radial, out var tangent, out var bypassing, out _);
        Assert.That(radial, Is.EqualTo(Vector2.right * 3f));
        Assert.That(tangent, Is.EqualTo(Vector2.zero));
        Assert.IsFalse(bypassing);
        Assert.IsFalse(locomotion.HasChaseApproachTarget);
    }

    [Test]
    public void LegacyBypass_BlockedApproach_ReturnsWaypointFacingAndBoundedVelocity()
    {
        Enemy("SettledNeighbor", Vector2.right);
        Compute(2f, null, out var radial, out var tangent, out var bypassing, out var point);
        Assert.IsTrue(bypassing);
        Assert.IsTrue(locomotion.HasChaseApproachTarget);
        Assert.That(Mathf.Abs(point.y), Is.GreaterThan(0.001f));
        Assert.That(radial.magnitude, Is.LessThanOrEqualTo(3.00001f));
        Assert.That(tangent, Is.EqualTo(Vector2.zero));
        Assert.That(owner.Target, Is.SameAs(player));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void PredictiveApplication_Eligible_ReplacesRadialAndClearsTangent(bool compatibilityApi)
    {
        owner.GetComponent<EnemySurroundEligibility>().AvoidanceGroup = PredictiveAvoidanceGroup.SmallMelee;
        Vector2 radial = Vector2.down * 7f, tangent = Vector2.up * 2f;
        ApplyPredictive(compatibilityApi, ref radial, ref tangent);
        Assert.That(radial, Is.EqualTo(Vector2.right * 3f));
        Assert.That(tangent, Is.EqualTo(Vector2.zero));
        Assert.That(owner.Target, Is.SameAs(player));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void PredictiveApplication_EligibilityLostAfterCheck_PreservesInputVectors(bool compatibilityApi)
    {
        owner.GetComponent<EnemySurroundEligibility>().AvoidanceGroup = PredictiveAvoidanceGroup.SmallMelee;
        Assert.IsTrue(locomotion.CanUsePredictiveChase(owner, player));
        locomotion.SetMovementState(EnemyController2D.State.HOLD);
        Assert.IsFalse(locomotion.CanUsePredictiveChase(owner, player));
        Vector2 radial = Vector2.down * 7f, tangent = Vector2.up * 2f;
        ApplyPredictive(compatibilityApi, ref radial, ref tangent);
        Assert.That(radial, Is.EqualTo(Vector2.down * 7f));
        Assert.That(tangent, Is.EqualTo(Vector2.up * 2f));
        Assert.That(locomotion.CurrentState, Is.EqualTo(EnemyController2D.State.HOLD));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void PredictiveApplication_OnlyEligibleEntryClearsLegacyApproachAndTurn(bool compatibilityApi)
    {
        var blocker = Enemy("LegacyBlocker", Vector2.right);
        Compute(2f, null, out _, out _, out var bypassing, out _);
        Assert.IsTrue(bypassing);
        Assert.IsTrue(locomotion.HasChaseApproachTarget);
        Assert.IsTrue(locomotion.IsChaseApproachTurning);
        Vector2 radial = Vector2.down, tangent = Vector2.up;
        ApplyPredictive(compatibilityApi, ref radial, ref tangent);
        Assert.That(radial, Is.EqualTo(Vector2.down));
        Assert.That(tangent, Is.EqualTo(Vector2.up));
        Assert.IsTrue(locomotion.HasChaseApproachTarget);
        Assert.IsTrue(locomotion.IsChaseApproachTurning);

        // Remove the threat without resetting the owner's retained bypass/turn state.
        blocker.gameObject.SetActive(false);
        owner.GetComponent<EnemySurroundEligibility>().AvoidanceGroup = PredictiveAvoidanceGroup.SmallMelee;
        ApplyPredictive(compatibilityApi, ref radial, ref tangent);
        Assert.IsFalse(locomotion.HasChaseApproachTarget);
        Assert.IsFalse(locomotion.IsChaseApproachTurning);
        Assert.That(radial, Is.EqualTo(Vector2.right * 3f));
        Assert.That(tangent, Is.EqualTo(Vector2.zero));
    }

    [Test]
    public void ExplicitChase_RechecksPredictiveEligibilityAfterBaseHold_AndReturnsTargetFacing()
    {
        owner.GetComponent<EnemySurroundEligibility>().AvoidanceGroup = PredictiveAvoidanceGroup.SmallMelee;
        locomotion.RequestChase();
        // The supplied near-target surface distance makes base movement enter HOLD.
        // The explicit request must then restore CHASE before predictive path selection.
        Compute(0.1f, null, out var radial, out var tangent, out var bypassing, out _);
        Assert.That(locomotion.CurrentState, Is.EqualTo(EnemyController2D.State.CHASE));
        Assert.IsTrue(locomotion.IsChaseRequested);
        Assert.IsTrue(locomotion.CanUsePredictiveChase(owner, player));
        Assert.IsFalse(bypassing, "Predictive fallback must retain selected-target facing.");
        Assert.That(radial, Is.EqualTo(Vector2.right * 3f));
        Assert.That(tangent, Is.EqualTo(Vector2.zero));
        Assert.IsFalse(locomotion.HasChaseApproachTarget);
    }

    private void ApplyPredictive(bool compatibilityApi, ref Vector2 radial, ref Vector2 tangent)
    {
        if (compatibilityApi)
            locomotion.ApplyPredictiveChase(owner, player, 3f, ref radial, ref tangent);
        else
            EnemyMovementDecision.ApplyPredictiveChase(owner, player, locomotion, 3f, ref radial, ref tangent);
    }

    private void Compute(float surfaceDistance, EnemyNavigationChase navigation,
        out Vector2 radial, out Vector2 tangent, out bool bypassing, out Vector2 approachPoint, bool unequalGaps = false)
    {
        EnemyMovementDecision.Compute(owner, locomotion, engagement, navigation,
            owner.GetComponent<EnemyApproachSpread>(), owner.GetComponent<EnemySurroundEligibility>(),
            Vector2.zero, player, player, null, player, surfaceDistance,
            0.3f, 3f, 0.8f, 2.5f, 8, 0.01f, unequalGaps ? 0.2f : 0f, unequalGaps ? 1f : 0f,
            Vector2.zero, Vector2.zero, false, Vector2.up, unequalGaps ? 2 : 1, 0.02f,
            out radial, out tangent, out bypassing, out approachPoint);
    }

    private GameObject Create(string name)
    {
        var go = new GameObject(name); objects.Add(go); return go;
    }

    private EnemyController2D Enemy(string name, Vector2 position)
    {
        var go = Create(name); go.transform.position = position;
        var body = go.AddComponent<Rigidbody2D>(); body.gravityScale = 0f; body.position = position;
        go.AddComponent<CircleCollider2D>().radius = 0.87684506f;
        go.AddComponent<Health>().ConfigureMaxHealth(10, true);
        go.AddComponent<EnemySurroundEligibility>();
        var spread = go.AddComponent<EnemyApproachSpread>();
        var sensorObject = Create(name + "Sensor"); sensorObject.transform.SetParent(go.transform, false);
        sensorObject.AddComponent<CircleCollider2D>().radius = 0.2f;
        sensorObject.AddComponent<EnemySeparationCollider>();
        var controller = go.AddComponent<EnemyController2D>();
        fixtureEnemies.Add(controller);
        // Awake does not initialize this runtime-only reference in EditMode.
        typeof(EnemyController2D).GetField("approachSpread", BindingFlags.Instance | BindingFlags.NonPublic)
            .SetValue(controller, spread);
        Assert.That(controller.ApproachSeparationRadius, Is.EqualTo(spread.NeighborSeparationRadius));
        Assert.That(controller.ApproachSeparationRadius, Is.GreaterThan(0f), "Fixture must enable legacy bypass range.");
        controller.Debug_SetupRefs(player); controller.Debug_SetBarrierTargeting(false);
        controller.Debug_SetTargetDecision(player, player, EnemyTargetType.Player);
        // Direct registry access follows the existing EditMode fixture pattern.
        // Compute receives its stable bias explicitly, so no OnEnable initialization is needed.
        var registry = EnemyRegistry;
        if (!registry.Contains(controller)) registry.Add(controller);
        Physics2D.SyncTransforms();
        return controller;
    }
}
