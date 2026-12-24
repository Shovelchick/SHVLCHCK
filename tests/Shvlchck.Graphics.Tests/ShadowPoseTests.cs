using System.Numerics;
using Shvlchck.Graphics.Rendering;

namespace Shvlchck.Graphics.Tests;

public sealed class ShadowPoseTests
{
    private const int MapSize = 2048;

    private static readonly Light SlantedLight = new() { Direction = new Vector3(0.3f, -1f, -0.6f), ShadowDistance = 30f };

    [Fact]
    public void TheMapShowsTheBallAroundTheTarget()
    {
        Vector3 target = new(100f, 20f, -50f);
        ShadowPose pose = Create(SlantedLight, new Camera { Target = target });

        // One pixel of the map is 60 / 2048 units, and the ball can be half a pixel off.
        Assert.Equal(new Vector3(0f, 0f, 0.5f), Place(pose, target), IsWithin(0.001f));
        Assert.Equal(1f, Place(pose, target - (SlantedLight.Direction * 30f)).Z, tolerance: 0.001f);
        Assert.Equal(0f, Place(pose, target + (SlantedLight.Direction * 30f)).Z, tolerance: 0.001f);
        Assert.Equal(60f / MapSize, pose.PixelSize, tolerance: 0.00001f);
    }

    [Fact]
    public void ThingsCloserToTheLightHaveALargerDepth()
    {
        ShadowPose pose = Create(SlantedLight, new Camera());

        Assert.True(Place(pose, new Vector3(0f, 5f, 0f)).Z > Place(pose, Vector3.Zero).Z);
    }

    [Theory]
    [InlineData(CameraView.Flat)]
    [InlineData(CameraView.Perspective)]
    public void TurningTheCameraChangesNothing(CameraView view)
    {
        Camera camera = new() { View = view, Target = new Vector3(3f, 4f, 5f) };
        ShadowPose before = Create(SlantedLight, camera);

        camera.Rotation = Quaternion.CreateFromYawPitchRoll(1f, -0.7f, 0.2f);
        ShadowPose after = Create(SlantedLight, camera);

        Assert.Equal(before.WorldToShadow, after.WorldToShadow);
    }

    [Fact]
    public void MovingTheCameraKeepsEveryPointAtTheSamePlaceInItsPixel()
    {
        Vector3 point = new(1.234f, 0.5f, -2.345f);
        Vector2 expected = GetPlaceInPixel(Create(SlantedLight, new Camera()), point);

        for (int step = 1; step <= 50; step++)
        {
            Camera camera = new() { Target = new Vector3(0.0137f, 0.0071f, -0.0193f) * step };
            Vector2 actual = GetPlaceInPixel(Create(SlantedLight, camera), point);

            // The place wraps around at the edge of a pixel.
            Vector2 difference = Vector2.Abs(actual - expected);
            Assert.InRange(MathF.Min(difference.X, 1f - difference.X), 0f, 0.01f);
            Assert.InRange(MathF.Min(difference.Y, 1f - difference.Y), 0f, 0.01f);
        }
    }

    [Theory]
    [InlineData(0f, -1f, 0f)]
    [InlineData(0f, 1f, 0f)]
    [InlineData(1f, 0f, 0f)]
    [InlineData(0f, 0f, -1f)]
    [InlineData(0.001f, -1f, 0.001f)]
    public void EveryDirectionOfTheLightWorks(float x, float y, float z)
    {
        Light light = new() { Direction = new Vector3(x, y, z), ShadowDistance = 10f };

        Vector3 placed = Place(Create(light, new Camera()), light.Direction * 5f);

        Assert.Equal(new Vector3(0f, 0f, 0.25f), placed, IsWithin(0.001f));
    }

    [Fact]
    public void WithoutADistanceTheMapReachesTwoViewHeights()
    {
        ShadowPose pose = Create(new Light(), new Camera { ViewHeight = 8f });

        Assert.Equal(32f / MapSize, pose.PixelSize, tolerance: 0.00001f);
    }

    private static ShadowPose Create(Light light, Camera camera)
    {
        return new ShadowPose(new LightPose(light), new CameraPose(camera, aspectRatio: 1f), MapSize);
    }

    private static Vector3 Place(in ShadowPose pose, Vector3 position)
    {
        return Vector3.Transform(position, pose.WorldToShadow);
    }

    private static Vector2 GetPlaceInPixel(in ShadowPose pose, Vector3 position)
    {
        Vector3 placed = Place(pose, position);
        Vector2 pixel = new Vector2(placed.X, placed.Y) * (MapSize / 2f);
        return pixel - new Vector2(MathF.Floor(pixel.X), MathF.Floor(pixel.Y));
    }

    private static Func<Vector3, Vector3, bool> IsWithin(float distance)
    {
        return (expected, actual) => Vector3.Distance(expected, actual) <= distance;
    }
}
