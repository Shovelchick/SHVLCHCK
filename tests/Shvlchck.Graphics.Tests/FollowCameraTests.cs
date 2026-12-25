using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics.Tests;

public sealed class FollowCameraTests
{
    private const float StepSeconds = 1f / 60f;

    private static readonly ScreenSize Screen = new(1280, 720);
    private static readonly Vector3 Target = new(3f, 1f, -5f);

    /// <summary>However the camera is turned, a push up has to move something straight up on the screen.</summary>
    [Theory]
    [InlineData(0f, 50f)]
    [InlineData(45f, 50f)]
    [InlineData(-45f, 30f)]
    [InlineData(90f, 60f)]
    [InlineData(180f, 45f)]
    [InlineData(-123f, 90f)]
    [InlineData(17f, 10f)]
    public void UpAndRightAreUpAndRightOnTheScreen(float degreesAround, float degreesDown)
    {
        FollowCamera camera = new(CreateSettings() with { DegreesAround = degreesAround, DegreesDown = degreesDown }, Target);

        Vector2 up = FindMovementOnScreen(camera, camera.UpOnScreen);
        Vector2 right = FindMovementOnScreen(camera, camera.RightOnScreen);

        Assert.True(up.Y < -0.5f, $"Up moves by {up}.");
        Assert.Equal(0f, up.X, 0.01f);
        Assert.True(right.X > 0.5f, $"Right moves by {right}.");
        Assert.Equal(0f, right.Y, 0.05f);
        Assert.Equal((1f, 1f), (MathF.Round(camera.UpOnScreen.Length(), 5), MathF.Round(camera.RightOnScreen.Length(), 5)));
        Assert.Equal((0f, 0f), (camera.UpOnScreen.Y, camera.RightOnScreen.Y));
    }

    [Fact]
    public void TheTargetIsInTheMiddleAtTheRightDistance()
    {
        FollowCamera camera = new(CreateSettings() with { DegreesDown = 90f, Distance = 20f, DegreesOfView = 60f }, Target);

        // Straight down from 20 units away, 60 degrees show 2 * 20 * tan(30 degrees) units from top to bottom.
        float halfHeight = 20f * MathF.Tan(MathF.PI / 6f);
        Vector2 middle = Assert.NotNull(camera.GetCamera(1f).WorldToScreen(Target, Screen));
        Vector2 top = Assert.NotNull(camera.GetCamera(1f).WorldToScreen(Target + (camera.UpOnScreen * halfHeight), Screen));

        Assert.Equal((640f, 360f), (middle.X, middle.Y), IsNear);
        Assert.Equal((640f, 0f), (top.X, top.Y), IsNear);
    }

    [Fact]
    public void TheCameraMakesUpTwoThirdsOfTheWayInItsTime()
    {
        FollowCamera camera = new(CreateSettings() with { SecondsBehind = 0.5f, SecondsBehindInHeight = 2f }, Vector3.Zero);

        for (int step = 0; step < 30; step++)
        {
            camera.Follow(new Vector3(10f, 10f, -10f), StepSeconds);
        }

        Assert.InRange(camera.Target.X, 6f, 6.7f);
        Assert.Equal(-camera.Target.X, camera.Target.Z);
        Assert.InRange(camera.Target.Y, 2f, 2.5f);
    }

    [Fact]
    public void WithoutDelayTheCameraStaysExactlyOnTheTarget()
    {
        FollowCamera camera = new(CreateSettings() with { SecondsBehind = 0f, SecondsBehindInHeight = 0f }, Vector3.Zero);

        camera.Follow(Target, StepSeconds);

        Assert.Equal(Target, camera.Target);
    }

    [Fact]
    public void ThePictureMovesSmoothlyBetweenTwoStepsButNotDuringAJump()
    {
        FollowCamera camera = new(CreateSettings() with { SecondsBehind = 0f, SecondsBehindInHeight = 0f }, Vector3.Zero);

        camera.Follow(new Vector3(2f, 0f, 0f), StepSeconds);
        Assert.Equal(new Vector3(0.5f, 0f, 0f), camera.GetCamera(0.25f).Target);

        camera.JumpTo(Target);
        Assert.Equal(Target, camera.GetCamera(0.25f).Target);
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(-1f)]
    [InlineData(float.NaN)]
    public void TimeThatMakesNoSenseIsAMistake(float seconds)
    {
        FollowCamera camera = new(CreateSettings(), Target);

        Assert.Throws<ArgumentOutOfRangeException>(() => camera.Follow(Vector3.Zero, seconds));
        Assert.Equal(Target, camera.Target);
    }

    /// <summary>The camera would look at nothing from then on, and the whole picture would be empty.</summary>
    [Fact]
    public void ALostNumberIsFoundWhereItEnters()
    {
        FollowCamera camera = new(CreateSettings(), Target);
        Vector3 lost = new(0f, float.NaN, 0f);

        Assert.Throws<ArgumentException>(() => camera.Follow(lost, StepSeconds));
        Assert.Throws<ArgumentException>(() => camera.JumpTo(lost));
        Assert.Throws<ArgumentException>(() => new FollowCamera(CreateSettings(), lost));
        Assert.Throws<ArgumentOutOfRangeException>(() => new FollowCamera(CreateSettings() with { SecondsBehind = -1f }, Target));
        Assert.Throws<ArgumentOutOfRangeException>(() => new FollowCamera(CreateSettings() with { SecondsBehindInHeight = -1f }, Target));
    }

    private static FollowCameraSettings CreateSettings()
    {
        return new FollowCameraSettings
        {
            DegreesDown = 50f,
            DegreesAround = 0f,
            Distance = 20f,
            DegreesOfView = 40f,
            SecondsBehind = 0.1f,
            SecondsBehindInHeight = 0.1f,
        };
    }

    /// <summary>Moves a thing a little from the middle of the picture, and finds how many pixels that is.</summary>
    private static Vector2 FindMovementOnScreen(FollowCamera camera, Vector3 direction)
    {
        Camera view = camera.GetCamera(1f);
        return Assert.NotNull(view.WorldToScreen(Target + (direction * 0.1f), Screen)) - Assert.NotNull(view.WorldToScreen(Target, Screen));
    }

    private static bool IsNear((float X, float Y) expected, (float X, float Y) actual)
    {
        return Math.Abs(expected.X - actual.X) < 0.01f && Math.Abs(expected.Y - actual.Y) < 0.01f;
    }
}
