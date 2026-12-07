#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using Castlebound.Gameplay.AI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class EnemyMovementDecisionPlayTests
{
    private readonly List<GameObject> objects = new List<GameObject>();
    private readonly List<StaticNavigationRuntime> paused = new List<StaticNavigationRuntime>();
    private readonly Vector2 origin = new Vector2(3000f, 3000f);

    [SetUp]
    public void SetUp()
    {
        foreach (var service in Object.FindObjectsOfType<StaticNavigationRuntime>())
            if (service.enabled) { paused.Add(service); service.enabled = false; }
    }

    [TearDown]
    public void TearDown()
    {
        for (int i = objects.Count - 1; i >= 0; i--)
            if (objects[i] != null) Object.DestroyImmediate(objects[i]);
        objects.Clear();
        foreach (var service in paused) if (service != null) service.enabled = true;
        paused.Clear(); Physics2D.SyncTransforms();
    }

    [UnityTest] public IEnumerator NavigationEnabled_ClearChase_AppliesOneBoundedForwardMove()
        => Chase(1);
    [UnityTest] public IEnumerator NavigationMissing_UsesPredictiveFallbackAndTargetFacing()
        => Chase(0);
    [UnityTest] public IEnumerator NavigationUninitialized_UsesPredictiveFallbackAndTargetFacing()
        => Chase(2);

    private IEnumerator Chase(int runtimeMode)
    {
        if (runtimeMode == 1)
        {
            var grid = Create("DecisionGrid").AddComponent<Grid>(); grid.transform.position = origin;
            var runtime = grid.gameObject.AddComponent<StaticNavigationRuntime>();
            runtime.Initialize(grid, new BoundsInt(-64, -64, 0, 128, 128, 1));
        }
        else if (runtimeMode == 2) Create("UninitializedNavigation").AddComponent<StaticNavigationRuntime>();

        var target = Create("DecisionPlayer"); target.tag = "Player";
        target.layer = LayerMask.NameToLayer("Player"); target.transform.position = origin + Vector2.right * 8f;
        target.AddComponent<CircleCollider2D>().radius = 0.5f;
        var go = Create("DecisionMelee"); go.SetActive(false); go.tag = "Enemy";
        go.layer = LayerMask.NameToLayer("Enemies"); go.transform.position = origin;
        var body = go.AddComponent<Rigidbody2D>(); body.gravityScale = 0f;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        var circle = go.AddComponent<CircleCollider2D>(); circle.radius = 0.87684506f;
        circle.excludeLayers = 1 << go.layer; circle.layerOverridePriority = 2;
        go.AddComponent<Health>().ConfigureMaxHealth(10, true);
        go.AddComponent<EnemySurroundEligibility>().AvoidanceGroup = PredictiveAvoidanceGroup.SmallMelee;
        go.AddComponent<EnemyApproachSpread>();
        var child = new GameObject("EnemySeparation"); child.layer = go.layer;
        child.transform.SetParent(go.transform, false);
        var sensorCircle = child.AddComponent<CircleCollider2D>(); sensorCircle.radius = 0.2f;
        sensorCircle.isTrigger = true; sensorCircle.includeLayers = 1 << go.layer;
        sensorCircle.excludeLayers = ~(1 << go.layer);
        var sensor = child.AddComponent<EnemySeparationCollider>();
        var navigation = go.AddComponent<EnemyNavigationChase>();
        var controller = go.AddComponent<EnemyController2D>(); controller.Speed = 3f;
        go.SetActive(true);
        controller.Debug_SetBarrierTargeting(false); controller.Debug_SetupRefs(target.transform);
        controller.Debug_SetTargetDecision(target.transform, target.transform, EnemyTargetType.Player);
        Physics2D.SyncTransforms();

        for (int tick = 0; tick < 3; tick++)
        {
            Vector2 before = body.position;
            yield return new WaitForFixedUpdate();
            Vector2 applied = body.position - before;
            Assert.That(applied.x, Is.EqualTo(3f * Time.fixedDeltaTime).Within(0.005f));
            Assert.That(Mathf.Abs(applied.y), Is.LessThan(0.005f));
            Assert.That(sensor.DebugMovesLastStep, Is.EqualTo(1));
            Assert.That(controller.Target, Is.SameAs(target.transform));
            Assert.That(go.GetComponent<EnemyLocomotion>().CurrentState, Is.EqualTo(EnemyController2D.State.CHASE));
            Assert.That(go.GetComponent<EnemyFacing>().AimDirection.x, Is.GreaterThan(0f));
            Assert.That(navigation.GuardMovement, Is.EqualTo(runtimeMode == 1));
        }
    }

    private GameObject Create(string name)
    {
        var go = new GameObject(name); objects.Add(go); return go;
    }
}
#endif
