using System.IO;
using System.Linq;
using System.Reflection;
using Castlebound.Gameplay.AI;
using Castlebound.Gameplay.Input;
using Castlebound.Gameplay.Castle;
using Castlebound.Gameplay.World.Placement;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace Castlebound.Tests.World.Placement
{
    public class BearTrapPlacementPrototypeTests
    {
        private const string BearTrapDefinitionPath = "Assets/_Project/Placeables/Defense/Placeable_Defense_BearTrap.asset";
        private const string BearTrapPrefabPath = "Assets/_Project/Prefabs/BearTrap.prefab";
        private const string BearTrapSpriteSheetPath = "Assets/_Project/Art/Defense/BearTrap/BearTrap.png";
        private const string MainPrototypeScenePath = "Assets/_Project/Scenes/MainPrototype.unity";
        private const string PlacementControllerSourcePath = "Assets/_Project/Scripts/_Project.Gameplay/World/Placement/WorldPlaceablePlacementController.cs";

        [Test]
        public void BearTrapDefinition_IsDefenseOutsideGroundOneByOne()
        {
            var definition = AssetDatabase.LoadAssetAtPath<PlaceableObjectDefinition>(BearTrapDefinitionPath);

            Assert.NotNull(definition, "Bear trap placeable definition must exist.");
            Assert.IsTrue(definition.IsValid, "Bear trap definition should be fully authored.");
            Assert.That(definition.Id, Is.EqualTo("defense.bear_trap"));
            Assert.That(definition.DisplayName, Is.EqualTo("Bear Trap"));
            Assert.That(definition.Category, Is.EqualTo(PlaceableObjectCategory.Defense));
            Assert.That(definition.PlacementSurface, Is.EqualTo(PlaceablePlacementSurface.OutsideGround));
            Assert.That(definition.Footprint, Is.EqualTo(GridFootprint.OneByOne));
        }

        [Test]
        public void BearTrapPlacementRules_AcceptsOutsideGroundAndRejectsOccupiedOrWrongSurface()
        {
            var definition = CreateBearTrapDefinition();
            var occupancy = new CastleOccupancyMap();
            var position = new Vector2(2f, -4f);

            try
            {
                Assert.IsTrue(WorldPlaceablePlacementRules.CanPlaceAt(
                    definition,
                    position,
                    PlaceablePlacementSurface.OutsideGround,
                    occupancy));

                Assert.IsFalse(WorldPlaceablePlacementRules.CanPlaceAt(
                    definition,
                    position,
                    PlaceablePlacementSurface.CastleWall,
                    occupancy));

                occupancy.Occupy(position, definition.Footprint);

                Assert.IsFalse(WorldPlaceablePlacementRules.CanPlaceAt(
                    definition,
                    position,
                    PlaceablePlacementSurface.OutsideGround,
                    occupancy));
            }
            finally
            {
                Object.DestroyImmediate(definition.Prefab);
                Object.DestroyImmediate(definition);
            }
        }

        [Test]
        public void SnapToGrid_RoundsPointerWorldPositionToOneByOneGrid()
        {
            var snapped = WorldPlaceablePlacementRules.SnapToGrid(new Vector2(2.49f, -4.51f));

            Assert.That(snapped, Is.EqualTo(new Vector2(2f, -5f)));
        }

        [Test]
        public void BearTrapPrefab_UsesReplaceableSpriteOrAnimatorVisualContract()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(BearTrapPrefabPath);
            var spriteSheet = AssetDatabase.LoadAssetAtPath<Texture2D>(BearTrapSpriteSheetPath);
            var sprites = AssetDatabase.LoadAllAssetRepresentationsAtPath(BearTrapSpriteSheetPath)
                .OfType<Sprite>()
                .ToArray();

            Assert.NotNull(prefab, "Bear trap prefab must exist.");
            Assert.NotNull(spriteSheet, "Bear trap authored sprite sheet must exist.");
            Assert.That(sprites.Select(sprite => sprite.name), Is.EquivalentTo(new[] { "BearTrap_Open", "BearTrap_Close", "BearTrap_Closed" }));
            var trapRenderer = prefab.GetComponentInChildren<SpriteRenderer>(true);
            Assert.NotNull(trapRenderer, "Bear trap prefab should expose a SpriteRenderer for placeholder art.");
            Assert.That(trapRenderer.sortingOrder, Is.LessThan(1), "Bear trap visual should render under enemies so triggered enemies remain visible.");

            var visualState = prefab.GetComponent<BearTrapVisualState>();
            Assert.NotNull(visualState, "Bear trap prefab should include BearTrapVisualState so closed art or animation can be swapped later.");
            Assert.NotNull(visualState.OpenSprite, "Bear trap visual state should reference the current placeholder/open sprite.");
            Assert.NotNull(visualState.ClosedSprite, "Bear trap visual state should reference the authored closed sprite.");
            Assert.That(visualState.OpenSprite.name, Is.EqualTo("BearTrap_Open"));
            Assert.That(visualState.ClosedSprite.name, Is.EqualTo("BearTrap_Closed"));
            Assert.That(visualState.CloseAnimationFrameCount, Is.EqualTo(3), "Bear trap visual state should play open, close, and closed frames.");

            var trigger = prefab.GetComponent<BearTrapTrigger>();
            Assert.NotNull(trigger, "Bear trap prefab should include BearTrapTrigger for runtime trigger behavior.");
            Assert.That(trigger.Damage, Is.EqualTo(2));
            Assert.That(trigger.HoldDurationSeconds, Is.EqualTo(5f));
            Assert.That(trigger.WaveLifetime, Is.EqualTo(1));
            Assert.IsTrue(trigger.DisappearAfterWaveEnd, "Bear trap prefab should delete expired traps at wave end.");
        }

        [Test]
        public void MainPrototype_HasBearTrapPlacementPrototypeController()
        {
            Scene scene = default;
            try
            {
                scene = EditorSceneManager.OpenScene(MainPrototypeScenePath, OpenSceneMode.Additive);
                Assert.IsTrue(scene.isLoaded, "MainPrototype scene failed to load.");

                var roots = scene.GetRootGameObjects();
                var controller = roots.SelectMany(root => root.GetComponentsInChildren<WorldPlaceablePlacementController>())
                    .Single();
                var tracker = roots.SelectMany(root => root.GetComponentsInChildren<CastleRegionTracker>()).Single();
                var floor = tracker.GetComponent<TilemapCollider2D>();
                Assert.That(tracker.name, Is.EqualTo("CastleFloorTilemap"));
                Assert.NotNull(floor);

                Assert.That(controller.name, Is.EqualTo("BearTrapPlacementPrototype"));
                Assert.NotNull(controller.DefaultPlaceable, "MainPrototype should reference the bear trap definition.");
                Assert.That(controller.DefaultPlaceable.Id, Is.EqualTo("defense.bear_trap"));

                var serializedController = new SerializedObject(controller);
                Assert.AreSame(
                    floor,
                    serializedController.FindProperty("castleRegionCollider").objectReferenceValue,
                    "Placement must reference the exact painted floor collider used by the region tracker.");
                Assert.That(
                    serializedController.FindProperty("placementBlockingLayers").intValue,
                    Is.EqualTo(LayerMask.GetMask("Walls", "Barriers")),
                    "MainPrototype placement controller should reject blocking wall and barrier colliders.");
            }
            finally
            {
                if (scene.IsValid() && scene.isLoaded)
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
            }
        }

        [Test]
        public void PlacementController_DoesNotCreateStandaloneBearTrapButton()
        {
            var source = File.ReadAllText(PlacementControllerSourcePath);

            StringAssert.DoesNotContain("BearTrapPlaceButton", source);
            StringAssert.DoesNotContain("EnsureSelectButton", source);
        }

        [Test]
        public void PlacementController_DoesNotBlockPreviewOnGlobalUiHitTests()
        {
            var source = File.ReadAllText(PlacementControllerSourcePath);

            StringAssert.DoesNotContain("IsPointerOverGameObject", source);
        }

        [Test]
        public void PlacementPreview_UsesSelectedBearTrapOpenSpriteBeforePlaceholder()
        {
            var controllerObject = new GameObject("PlacementController");
            var controller = controllerObject.AddComponent<WorldPlaceablePlacementController>();
            var definition = CreateBearTrapDefinition();
            var placeholder = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 1f, 1f), Vector2.one * 0.5f);
            var openSprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 1f, 1f), Vector2.one * 0.5f);
            openSprite.name = "BearTrap_Open";
            definition.Prefab.AddComponent<SpriteRenderer>();
            var visualState = definition.Prefab.AddComponent<BearTrapVisualState>();
            visualState.OpenSprite = openSprite;

            try
            {
                SetPrivateField(controller, "placeholderPreviewSprite", placeholder);

                Assert.IsTrue(controller.BeginPlacement(definition));

                Assert.AreSame(openSprite, InvokeResolvePreviewSprite(controller));
            }
            finally
            {
                Object.DestroyImmediate(definition.Prefab);
                Object.DestroyImmediate(definition);
                Object.DestroyImmediate(controllerObject);
                Object.DestroyImmediate(placeholder);
                Object.DestroyImmediate(openSprite);
            }
        }

        [Test]
        public void PlacementRules_ResolveCastleRegionAsCastleFloor()
        {
            var regionObject = new GameObject("TestFloor");
            var region = regionObject.AddComponent<BoxCollider2D>();
            region.size = new Vector2(4f, 4f);

            try
            {
                Assert.That(
                    WorldPlaceablePlacementRules.ResolveAvailableSurface(
                        Vector2.zero,
                        GridFootprint.OneByOne,
                        region),
                    Is.EqualTo(PlaceablePlacementSurface.CastleFloor));

                Assert.That(
                    WorldPlaceablePlacementRules.ResolveAvailableSurface(
                        new Vector2(5f, 0f),
                        GridFootprint.OneByOne,
                        region),
                    Is.EqualTo(PlaceablePlacementSurface.OutsideGround));
            }
            finally
            {
                Object.DestroyImmediate(regionObject);
            }
        }

        [Test]
        public void EmptyFloorTilemap_HasNoAvailableSurface()
        {
            var floor = new GameObject("EmptyFloor", typeof(Tilemap), typeof(TilemapCollider2D));
            try
            {
                var collider = floor.GetComponent<TilemapCollider2D>();
                Assert.IsTrue(collider.isActiveAndEnabled);
                Assert.IsNull(WorldPlaceablePlacementRules.ResolveAvailableSurface(
                    Vector2.zero, GridFootprint.OneByOne, collider));
            }
            finally
            {
                Object.DestroyImmediate(floor);
            }
        }

        [TestCase(false, TestName = "UnassignedFloor_InvalidatesPreviewAndRejectsConfirmation")]
        [TestCase(true, TestName = "DisabledFloor_InvalidatesPreviewAndRejectsConfirmation")]
        public void MissingRegion_InvalidatesPreviewAndRejectsConfirmation(bool disabledFloor)
        {
            var root = new GameObject("PlacementController");
            var controller = root.AddComponent<WorldPlaceablePlacementController>();
            var definition = CreateBearTrapDefinition();
            try
            {
                if (disabledFloor)
                {
                    BindTestFloor(controller).enabled = false;
                }

                var preview = new GameObject("Preview").AddComponent<SpriteRenderer>();
                preview.transform.SetParent(root.transform);
                SetPrivateField(controller, "previewRenderer", preview);
                SetPrivateField(controller, "invalidPreviewColor", Color.red);
                Assert.IsTrue(controller.BeginPlacement(definition));

                var anchor = new Vector2(4f, -2f);
                controller.LockPlacementTarget(anchor);
                Assert.IsTrue(preview.gameObject.activeInHierarchy);
                Assert.That(preview.color, Is.EqualTo(Color.red));
                Assert.IsFalse(controller.CanPlaceSelectedAt(anchor));
                Assert.IsFalse(controller.ConfirmPlacement());
                Assert.That(CountPlacedTraps(root.transform), Is.Zero);
            }
            finally
            {
                Object.DestroyImmediate(definition.Prefab);
                Object.DestroyImmediate(definition);
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void ConfirmPlacement_PlacesLockedTrapAndKeepsPlacementActiveForNextTrap()
        {
            var controllerObject = new GameObject("PlacementController");
            var controller = controllerObject.AddComponent<WorldPlaceablePlacementController>();
            BindTestFloor(controller);
            var definition = CreateBearTrapDefinition();

            try
            {
                Assert.IsTrue(controller.BeginPlacement(definition));

                controller.LockPlacementTarget(new Vector2(4f, -2f));
                Assert.IsTrue(controller.HasLockedTarget);
                Assert.IsTrue(controller.ConfirmPlacement());

                Assert.IsTrue(controller.IsPlacementActive, "Placement should remain active after one trap is placed.");
                Assert.IsFalse(controller.HasLockedTarget, "Placed trap should clear the lock so another target can be selected.");
                Assert.That(CountPlacedTraps(controllerObject.transform), Is.EqualTo(1));

                controller.LockPlacementTarget(new Vector2(5f, -2f));
                Assert.IsTrue(controller.ConfirmPlacement());
                Assert.That(CountPlacedTraps(controllerObject.transform), Is.EqualTo(2));
            }
            finally
            {
                Object.DestroyImmediate(definition.Prefab);
                Object.DestroyImmediate(definition);
                Object.DestroyImmediate(controllerObject);
            }
        }

        [Test]
        public void ConfirmPlacement_RejectsOccupiedCellUntilReleased()
        {
            var controllerObject = new GameObject("PlacementController");
            var controller = controllerObject.AddComponent<WorldPlaceablePlacementController>();
            BindTestFloor(controller);
            var definition = CreateBearTrapDefinition();
            var position = new Vector2(4f, -2f);

            try
            {
                Assert.IsTrue(controller.BeginPlacement(definition));

                controller.LockPlacementTarget(position);
                Assert.IsTrue(controller.ConfirmPlacement());
                Assert.IsFalse(controller.CanPlaceSelectedAt(position), "Placed trap should reserve its occupied cell while alive.");

                controller.LockPlacementTarget(position);
                Assert.IsFalse(controller.ConfirmPlacement());
                Assert.IsTrue(controller.IsPlacementActive);
                Assert.IsTrue(controller.HasLockedTarget, "Rejected placement should keep the locked cell for player correction.");
                Assert.That(CountPlacedTraps(controllerObject.transform), Is.EqualTo(1));

                var placedTrap = FindPlacedTrap(controllerObject.transform);
                Assert.NotNull(placedTrap, "Expected placed Bear Trap instance under the placement controller.");
                var lease = placedTrap.GetComponent<PlaceableOccupancyLease>();
                Assert.NotNull(lease, "Placed trap should carry an occupancy lease.");
                lease.ReleaseNow();
                Object.DestroyImmediate(placedTrap.gameObject);

                Assert.IsTrue(controller.CanPlaceSelectedAt(position));
                Assert.IsTrue(controller.ConfirmPlacement(), "The locked cell should accept a replacement trap.");
            }
            finally
            {
                Object.DestroyImmediate(definition.Prefab);
                Object.DestroyImmediate(definition);
                Object.DestroyImmediate(controllerObject);
            }
        }

        [Test]
        public void ConfirmPlacement_RejectsLockedCellInsideCastleRegion()
        {
            var controllerObject = new GameObject("PlacementController");
            var controller = controllerObject.AddComponent<WorldPlaceablePlacementController>();
            var definition = CreateBearTrapDefinition();

            try
            {
                BindTestFloor(controller);

                Assert.IsTrue(controller.BeginPlacement(definition));
                controller.LockPlacementTarget(Vector2.zero);

                Assert.IsFalse(controller.CanPlaceSelectedAt(Vector2.zero));
                Assert.IsFalse(controller.ConfirmPlacement());
                Assert.That(CountPlacedTraps(controllerObject.transform), Is.EqualTo(0));

                controller.LockPlacementTarget(new Vector2(5f, 0f));

                Assert.IsTrue(controller.CanPlaceSelectedAt(new Vector2(5f, 0f)));
                Assert.IsTrue(controller.ConfirmPlacement());
                Assert.That(CountPlacedTraps(controllerObject.transform), Is.EqualTo(1));
            }
            finally
            {
                Object.DestroyImmediate(definition.Prefab);
                Object.DestroyImmediate(definition);
                Object.DestroyImmediate(controllerObject);
            }
        }

        [Test]
        [TestCase("Walls")]
        [TestCase("Barriers")]
        public void ConfirmPlacement_RejectsLockedCellOnBlockingLayer(string layerName)
        {
            var blockerObject = new GameObject($"{layerName}Blocker");
            var blocker = blockerObject.AddComponent<BoxCollider2D>();
            blocker.size = Vector2.one;
            var layer = LayerMask.NameToLayer(layerName);
            Assert.That(layer, Is.Not.EqualTo(-1), $"Project must define the {layerName} layer.");
            blockerObject.layer = layer;
            var controllerObject = new GameObject("PlacementController");
            var controller = controllerObject.AddComponent<WorldPlaceablePlacementController>();
            var definition = CreateBearTrapDefinition();

            try
            {
                BindTestFloor(controller).offset = new Vector2(-4f, 4f);
                SetPrivateField(controller, "placementBlockingLayers", (LayerMask)LayerMask.GetMask("Walls", "Barriers"));

                Assert.IsTrue(controller.BeginPlacement(definition));
                controller.LockPlacementTarget(Vector2.zero);

                Assert.IsFalse(controller.CanPlaceSelectedAt(Vector2.zero));
                Assert.IsFalse(controller.ConfirmPlacement());
                Assert.That(CountPlacedTraps(controllerObject.transform), Is.EqualTo(0));

                controller.LockPlacementTarget(new Vector2(3f, 0f));

                Assert.IsTrue(controller.CanPlaceSelectedAt(new Vector2(3f, 0f)));
                Assert.IsTrue(controller.ConfirmPlacement());
                Assert.That(CountPlacedTraps(controllerObject.transform), Is.EqualTo(1));
            }
            finally
            {
                Object.DestroyImmediate(definition.Prefab);
                Object.DestroyImmediate(definition);
                Object.DestroyImmediate(controllerObject);
                Object.DestroyImmediate(blockerObject);
            }
        }

        [Test]
        public void CancelPlacement_ClearsSelectionAndInvokesCallback()
        {
            var controllerObject = new GameObject("PlacementController");
            var controller = controllerObject.AddComponent<WorldPlaceablePlacementController>();
            var definition = CreateBearTrapDefinition();
            var canceled = false;

            try
            {
                Assert.IsTrue(controller.BeginPlacement(definition, () => canceled = true));
                controller.LockPlacementTarget(new Vector2(4f, -2f));

                controller.CancelPlacement();

                Assert.IsFalse(controller.IsPlacementActive);
                Assert.IsFalse(controller.HasLockedTarget);
                Assert.IsTrue(canceled);
            }
            finally
            {
                Object.DestroyImmediate(definition.Prefab);
                Object.DestroyImmediate(definition);
                Object.DestroyImmediate(controllerObject);
            }
        }

        [Test]
        public void CancelPlacement_ReleasesActiveTouchAttackState()
        {
            var aimObject = new GameObject("TouchAimAttackZone");
            var aimZone = aimObject.AddComponent<TouchAimAttackZone>();
            var controllerObject = new GameObject("PlacementController");
            var controller = controllerObject.AddComponent<WorldPlaceablePlacementController>();
            var definition = CreateBearTrapDefinition();

            try
            {
                aimZone.AttackDeadzone = 10f;
                aimZone.SimulatePointerDown(Vector2.zero);
                aimZone.SimulateAimInput(new Vector2(100f, 0f));
                Assert.IsTrue(aimZone.IsFiring, "Precondition: touch attack should be active.");

                Assert.IsTrue(controller.BeginPlacement(definition));
                controller.CancelPlacement();

                Assert.IsFalse(aimZone.IsFiring);
                Assert.That(aimZone.FacingDirection, Is.EqualTo(Vector2.zero));
            }
            finally
            {
                Object.DestroyImmediate(definition.Prefab);
                Object.DestroyImmediate(definition);
                Object.DestroyImmediate(controllerObject);
                Object.DestroyImmediate(aimObject);
            }
        }

        [Test]
        public void CancelPlacement_ReleasesHeldPcFireState()
        {
            var fireObject = new GameObject("PlayerFireInputController");
            var fireInput = fireObject.AddComponent<PlayerFireInputController>();
            var controllerObject = new GameObject("PlacementController");
            var controller = controllerObject.AddComponent<WorldPlaceablePlacementController>();
            var definition = CreateBearTrapDefinition();

            try
            {
                fireInput.OnFirePressedStateChanged(true);
                Assert.IsTrue(fireInput.IsFireHeld, "Precondition: PC fire should be held.");

                Assert.IsTrue(controller.BeginPlacement(definition));
                controller.CancelPlacement();

                Assert.IsFalse(fireInput.IsFireHeld);
            }
            finally
            {
                Object.DestroyImmediate(definition.Prefab);
                Object.DestroyImmediate(definition);
                Object.DestroyImmediate(controllerObject);
                Object.DestroyImmediate(fireObject);
            }
        }

        [Test]
        public void CancelPlacement_ResetsActivePcAttackLoop()
        {
            var playerObject = new GameObject("Player");
            var fireInput = playerObject.AddComponent<PlayerFireInputController>();
            var attackLoop = playerObject.AddComponent<PlayerAttackLoop>();
            playerObject.AddComponent<PlayerController>();
            var controllerObject = new GameObject("PlacementController");
            var controller = controllerObject.AddComponent<WorldPlaceablePlacementController>();
            var definition = CreateBearTrapDefinition();

            try
            {
                fireInput.OnFirePressedStateChanged(true);
                attackLoop.Tick(0f, 1.5f, true);
                Assert.IsTrue(attackLoop.IsSwingActive, "Precondition: PC fire click should have started an attack swing.");

                Assert.IsTrue(controller.BeginPlacement(definition));
                controller.CancelPlacement();

                Assert.IsFalse(fireInput.IsFireHeld);
                Assert.IsFalse(attackLoop.IsSwingActive);
            }
            finally
            {
                Object.DestroyImmediate(definition.Prefab);
                Object.DestroyImmediate(definition);
                Object.DestroyImmediate(controllerObject);
                Object.DestroyImmediate(playerObject);
            }
        }

        private static BoxCollider2D BindTestFloor(WorldPlaceablePlacementController controller)
        {
            var floor = new GameObject("TestFloor");
            floor.transform.SetParent(controller.transform);
            var region = floor.AddComponent<BoxCollider2D>();
            region.isTrigger = true;
            region.size = new Vector2(4f, 4f);
            SetPrivateField(controller, "castleRegionCollider", region);
            return region;
        }

        private static PlaceableObjectDefinition CreateBearTrapDefinition()
        {
            var definition = ScriptableObject.CreateInstance<PlaceableObjectDefinition>();
            definition.Id = "defense.bear_trap";
            definition.DisplayName = "Bear Trap";
            definition.Category = PlaceableObjectCategory.Defense;
            definition.PlacementSurface = PlaceablePlacementSurface.OutsideGround;
            definition.SetFootprint(GridFootprint.OneByOne);
            definition.Prefab = new GameObject("BearTrapPrefab");
            return definition;
        }

        private static int CountPlacedTraps(Transform root)
        {
            var count = 0;
            foreach (Transform child in root)
            {
                if (child.name == "Bear Trap")
                {
                    count++;
                }
            }

            return count;
        }

        private static Transform FindPlacedTrap(Transform root)
        {
            foreach (Transform child in root)
            {
                if (child.name == "Bear Trap")
                {
                    return child;
                }
            }

            return null;
        }

        private static Sprite InvokeResolvePreviewSprite(WorldPlaceablePlacementController controller)
        {
            var method = typeof(WorldPlaceablePlacementController).GetMethod(
                "ResolvePreviewSprite",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(method, "Expected private ResolvePreviewSprite method.");
            return (Sprite)method.Invoke(controller, null);
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(field, $"Expected private field '{fieldName}' to exist.");
            field.SetValue(target, value);
        }
    }
}
