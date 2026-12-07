using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.U2D;

namespace Castlebound.Tests.PlayMode.Scale
{
    public class ScaleBaselineSmokePlayTests
    {
        [UnityTest]
        public IEnumerator MainPrototype_Loads_WithReadableCameraAndPlayer()
        {
            var load = SceneManager.LoadSceneAsync("MainPrototype", LoadSceneMode.Single);
            while (!load.isDone)
            {
                yield return null;
            }

            yield return null;

            var camera = Object.FindObjectOfType<Camera>();
            Assert.NotNull(camera, "Expected main camera in MainPrototype.");
            Assert.IsTrue(camera.orthographic, "Main camera should remain orthographic in scale baseline.");

            var pixelPerfect = camera.GetComponent<PixelPerfectCamera>();
            Assert.NotNull(pixelPerfect, "Main camera should include PixelPerfectCamera at runtime.");
            Assert.That(pixelPerfect.assetsPPU, Is.EqualTo(32));
            Assert.That(pixelPerfect.refResolutionX, Is.EqualTo(960));
            Assert.That(pixelPerfect.refResolutionY, Is.EqualTo(540));
            Assert.IsTrue(pixelPerfect.isActiveAndEnabled, "PixelPerfectCamera must control the runtime projection.");
            Assert.IsTrue(pixelPerfect.upscaleRT, "Scale baseline requires integer render-texture upscaling.");
            Assert.IsFalse(pixelPerfect.cropFrameX, "Wider displays should reveal additional world.");
            Assert.IsFalse(pixelPerfect.cropFrameY, "Taller displays should reveal additional world.");
            Assert.IsFalse(pixelPerfect.stretchFill, "Scale baseline must not stretch the rendered image.");
            Assert.IsNull(camera.targetTexture, "Installed Pixel Perfect Camera does not support a camera target texture.");

            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                // Without rendering, OnPreCull does not apply the adaptive projection.
                Assert.That(camera.orthographicSize, Is.EqualTo(8.4375f).Within(0.001f),
                    "Without a graphics device, the camera must retain its authored reference size.");
            }
            else
            {
                // UnityEngine.U2D Pixel Perfect Camera 5.1.0 uses Screen dimensions, not the
                // camera pixelRect, which it can change for its intermediate render texture.
                int screenWidth = Screen.width;
                int screenHeight = Screen.height;
                Assert.That(screenWidth, Is.GreaterThan(0));
                Assert.That(screenHeight, Is.GreaterThan(0));
                int zoom = Mathf.Max(1, Mathf.Min(
                    screenWidth / pixelPerfect.refResolutionX,
                    screenHeight / pixelPerfect.refResolutionY));
                // With cropping disabled and upscaleRT enabled, zoom > 1 uses an even-height
                // intermediate texture. At zoom == 1 the package uses the full screen height.
                int renderHeight = zoom > 1 ? screenHeight / zoom / 2 * 2 : screenHeight;
                float expectedOrthoSize = renderHeight / (2f * pixelPerfect.assetsPPU);
                Assert.That(camera.orthographicSize, Is.EqualTo(expectedOrthoSize).Within(0.001f),
                    $"Pixel-perfect projection at {screenWidth}x{screenHeight}, integer zoom {zoom}, " +
                    $"must show {renderHeight} art pixels vertically at {pixelPerfect.assetsPPU} PPU.");
            }


            var player = Object.FindObjectOfType<PlayerController>();
            Assert.NotNull(player, "Expected PlayerController in MainPrototype.");

            var playerSprites = player.GetComponentsInChildren<SpriteRenderer>(true);
            Assert.That(playerSprites.Length, Is.GreaterThan(0), "Player should have visible sprite renderers after scale migration.");
        }
    }
}
