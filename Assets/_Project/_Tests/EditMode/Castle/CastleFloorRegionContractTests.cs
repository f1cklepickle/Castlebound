using System.Linq;
using Castlebound.Gameplay.AI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace Castlebound.Tests.Castle
{
    public class CastleFloorRegionContractTests
    {
        private const string MainPrototypeScenePath = "Assets/_Project/Scenes/MainPrototype.unity";
        private const string FloorTilemapName = "CastleFloorTilemap";

        [Test]
        public void MainPrototype_FloorTrackerUsesOneEnabledTilemapTrigger()
        {
            Scene scene = default;
            try
            {
                scene = EditorSceneManager.OpenScene(MainPrototypeScenePath, OpenSceneMode.Additive);
                Assert.IsTrue(scene.isLoaded, "MainPrototype scene failed to load.");

                var floor = scene.GetRootGameObjects()
                    .SelectMany(root => root.GetComponentsInChildren<Tilemap>())
                    .Single(tilemap => tilemap.name == FloorTilemapName);
                var tracker = floor.GetComponent<CastleRegionTracker>();
                Assert.NotNull(tracker);
                Assert.IsTrue(tracker.enabled);

                var collider = tracker.GetComponents<Collider2D>().Single();
                Assert.IsInstanceOf<TilemapCollider2D>(collider);
                Assert.IsTrue(collider.enabled);
                Assert.IsTrue(collider.isTrigger);
            }
            finally
            {
                if (scene.IsValid() && scene.isLoaded)
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
            }
        }
    }
}
