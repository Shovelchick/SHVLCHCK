using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics.Tests;

public sealed class CameraTests
{
    private const float PixelTolerance = 0.01f;

    private static readonly ScreenSize Screen = new(1600, 800);

    [Theory]
    [InlineData(CameraView.Flat)]
    [InlineData(CameraView.Perspective)]
    public void TheTargetIsInTheMiddle(CameraView view)
    {
        Camera camera = CreateTiltedCamera(view);

        AssertNear(new Vector2(800f, 400f), camera.WorldToScreen(camera.Target, Screen));
    }

    [Theory]
    [InlineData(CameraView.Flat)]
    [InlineData(CameraView.Perspective)]
    public void TheViewHeightReachesFromTheBottomToTheTop(CameraView view)
    {
        Camera camera = new() { View = view, ViewHeight = 8f };

        AssertNear(new Vector2(800f, 0f), camera.WorldToScreen(new Vector3(0f, 4f, 0f), Screen));
        AssertNear(new Vector2(800f, 800f), camera.WorldToScreen(new Vector3(0f, -4f, 0f), Screen));

        // The screen is twice as wide as high, so 8 units fit on each side of the middle.
        AssertNear(new Vector2(1600f, 400f), camera.WorldToScreen(new Vector3(8f, 0f, 0f), Screen));
        AssertNear(new Vector2(0f, 400f), camera.WorldToScreen(new Vector3(-8f, 0f, 0f), Screen));
    }

    [Theory]
    [InlineData(CameraView.Flat)]
    [InlineData(CameraView.Perspective)]
    public void ANarrowScreenShowsMoreHeightSoThatTheMinimumWidthFits(CameraView view)
    {
        Camera camera = new() { View = view, ViewHeight = 8f, MinimumViewWidth = 12f };
        ScreenSize narrow = new(600, 1200);

        AssertNear(new Vector2(0f, 600f), camera.WorldToScreen(new Vector3(-6f, 0f, 0f), narrow));
        AssertNear(new Vector2(600f, 600f), camera.WorldToScreen(new Vector3(6f, 0f, 0f), narrow));

        // Twice as high as wide, so 24 units fit from the bottom to the top.
        AssertNear(new Vector2(300f, 0f), camera.WorldToScreen(new Vector3(0f, 12f, 0f), narrow));

        Vector3 corner = camera.ScreenToWorld(Vector2.Zero, narrow)!.Value;
        Assert.InRange(Vector3.Distance(new Vector3(-6f, 12f, 0f), corner), 0f, 0.001f);
    }

    [Theory]
    [InlineData(CameraView.Flat)]
    [InlineData(CameraView.Perspective)]
    public void AMinimumWidthThatFitsAnywayChangesNothing(CameraView view)
    {
        Camera usual = new() { View = view, ViewHeight = 8f };
        Camera withMinimum = new() { View = view, ViewHeight = 8f, MinimumViewWidth = 12f };
        Vector3 point = new(3f, 2f, -1f);

        Assert.Equal(usual.WorldToScreen(point, Screen), withMinimum.WorldToScreen(point, Screen));
    }

    [Fact]
    public void OnlyAPerspectiveViewShrinksFarThings()
    {
        Vector3 farPoint = new(4f, 0f, -20f);
        Vector3 nearPoint = new(4f, 0f, 4f);
        Camera flat = new();
        Camera perspective = new() { View = CameraView.Perspective };

        Assert.Equal(flat.WorldToScreen(farPoint, Screen), flat.WorldToScreen(nearPoint, Screen));
        Assert.True(perspective.WorldToScreen(farPoint, Screen)!.Value.X < flat.WorldToScreen(farPoint, Screen)!.Value.X);
        Assert.True(perspective.WorldToScreen(nearPoint, Screen)!.Value.X > flat.WorldToScreen(nearPoint, Screen)!.Value.X);
    }

    [Theory]
    [InlineData(CameraView.Flat, 0f)]
    [InlineData(CameraView.Flat, -3f)]
    [InlineData(CameraView.Perspective, 0f)]
    [InlineData(CameraView.Perspective, -3f)]
    public void AScreenPositionLeadsBackToTheSamePoint(CameraView view, float z)
    {
        Camera camera = CreateTiltedCamera(view);
        Vector3 point = new(1.5f, 2.5f, z);

        Vector2 screenPosition = camera.WorldToScreen(point, Screen)!.Value;
        Vector3 found = camera.ScreenToWorld(screenPosition, Screen, z)!.Value;

        Assert.InRange(Vector3.Distance(point, found), 0f, 0.001f);
        Assert.Equal(z, found.Z);
    }

    [Fact]
    public void PointsBehindAPerspectiveCameraAreNotOnTheScreen()
    {
        Camera camera = new() { View = CameraView.Perspective };

        Assert.Null(camera.WorldToScreen(new Vector3(0f, 0f, 1000f), Screen));
    }

    [Fact]
    public void NothingIsFoundWhereTheViewNeverReachesTheGivenZ()
    {
        // Looking along the X direction, every visible point has a different Z, and one row of pixels has only one.
        Camera sideways = new() { Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathF.PI / 2f) };
        Camera perspective = new() { View = CameraView.Perspective };

        Assert.Null(sideways.ScreenToWorld(new Vector2(100f, 100f), Screen));
        Assert.Null(perspective.ScreenToWorld(new Vector2(100f, 100f), Screen, z: 1000f));
    }

    [Fact]
    public void AnEmptyScreenIsRejected()
    {
        Camera camera = new();

        Assert.Throws<ArgumentException>(() => camera.WorldToScreen(Vector3.Zero, new ScreenSize(0, 100)));
        Assert.Throws<ArgumentException>(() => camera.ScreenToWorld(Vector2.Zero, default));
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(-1f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void AnImpossibleViewHeightIsRejected(float height)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Camera { ViewHeight = height });
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(-1f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void AnImpossibleMinimumViewWidthIsRejected(float width)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Camera { MinimumViewWidth = width });
    }

    [Fact]
    public void TheMinimumViewWidthCanBeRemovedAgain()
    {
        Camera camera = new() { MinimumViewWidth = 12f };

        camera.MinimumViewWidth = null;

        Assert.Equal(
            new Camera().WorldToScreen(Vector3.One, new ScreenSize(100, 800)),
            camera.WorldToScreen(Vector3.One, new ScreenSize(100, 800)));
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(45f)]
    [InlineData(float.NaN)]
    public void AnImpossibleFieldOfViewIsRejected(float angle)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Camera { FieldOfView = angle });
    }

    [Fact]
    public void OtherImpossibleValuesAreRejected()
    {
        Assert.Throws<ArgumentException>(() => new Camera { Target = new Vector3(0f, float.NaN, 0f) });
        Assert.Throws<ArgumentException>(() => new Camera { Rotation = default });
        Assert.Throws<ArgumentOutOfRangeException>(() => new Camera { View = (CameraView)7 });
    }

    private static Camera CreateTiltedCamera(CameraView view)
    {
        return new Camera
        {
            View = view,
            Target = new Vector3(1f, 2f, -1f),
            ViewHeight = 9f,
            Rotation = Quaternion.CreateFromYawPitchRoll(0.4f, -0.3f, 0.1f),
        };
    }

    private static void AssertNear(Vector2 expected, Vector2? actual)
    {
        Assert.NotNull(actual);
        Assert.InRange(Vector2.Distance(expected, actual.Value), 0f, PixelTolerance);
    }
}
