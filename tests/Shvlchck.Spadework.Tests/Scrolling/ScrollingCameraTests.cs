using System.Numerics;
using Shvlchck.Games.Spadework.Scrolling;

namespace Shvlchck.Spadework.Tests.Scrolling;

/// <summary>Moves an imaginary character through an empty level and looks at what the camera does.</summary>
public sealed class ScrollingCameraTests
{
    private const int StepsPerSecond = 60;
    private const float RunSpeed = 7f;

    private static readonly Vector2 ViewSize = new(20f, 11.25f);
    private static readonly Vector2 LevelSize = new(160f, 34f);
    private static readonly Vector2 Start = new(80f, 15f);

    private static readonly ScrollingCameraSettings Settings = new()
    {
        WaitingArea = new WaitingArea { TilesWide = 2f, TilesUp = 3.75f, TilesDown = 0.5f },
        LookAhead = new LookAhead { Tiles = 3f, SecondsBehind = 0.4f },
        HeightAboveFeet = 1.5f,
        SecondsBehind = 0.15f,
        SecondsBehindInHeight = 0.3f,
        EdgeSpace = 3f,
    };

    [Fact]
    public void AtFirstTheCharacterIsInTheMiddle()
    {
        Assert.Equal(Start + new Vector2(0f, 1.5f), CreateCamera().Center);
    }

    [Fact]
    public void TheViewWaitsWhileTheCharacterMovesOnlyALittle()
    {
        ScrollingCamera camera = CreateCamera();
        Vector2 center = camera.Center;

        foreach (float distance in (float[])[0.5f, 1f, 0.3f, -0.4f, -1f, 0f])
        {
            camera.Step(Start + new Vector2(distance, 0f), isOnGround: true, ViewSize);
            Assert.Equal(center, camera.Center);
        }
    }

    [Theory]
    [InlineData(1f)]
    [InlineData(-1f)]
    public void TheViewGoesAheadOfARunningCharacter(float side)
    {
        ScrollingCamera camera = CreateCamera();

        Vector2 feet = Run(camera, Start, side, seconds: 3f);

        // The area is 1 tile behind the feet, the view is 3 tiles ahead of it, and stays behind by 0.15 seconds of 7 tiles.
        Assert.InRange((camera.Center.X - feet.X) * side, 0.85f, 1.05f);

        Stand(camera, feet, seconds: 2f);
        Assert.InRange((camera.Center.X - feet.X) * side, 1.99f, 2.01f);
    }

    /// <summary>A sudden change of the view's speed is what an eye sees as a jerk.</summary>
    [Fact]
    public void TurningAroundNeverJerksTheView()
    {
        ScrollingCamera camera = CreateCamera();
        float previousMovement = 0f;
        Vector2 feet = Start;

        for (int step = 0; step < 600; step++)
        {
            float side = step / 90 % 2 == 0 ? 1f : -1f;
            float centerBefore = camera.Center.X;
            feet.X += side * RunSpeed / StepsPerSecond;
            camera.Step(feet, isOnGround: true, ViewSize);

            float movement = camera.Center.X - centerBefore;
            Assert.InRange(Math.Abs(movement - previousMovement), 0f, 0.05f);
            previousMovement = movement;
        }
    }

    [Fact]
    public void AJumpDoesNotMoveTheView()
    {
        ScrollingCamera camera = CreateCamera();
        Vector2 center = camera.Center;

        for (int step = 0; step <= 42; step++)
        {
            float part = (step / 21f) - 1f;
            float height = 3.25f * (1f - (part * part));
            camera.Step(Start + new Vector2(0f, height), isOnGround: height == 0f, ViewSize);

            Assert.Equal(center, camera.Center);
        }
    }

    [Theory]
    [InlineData(1f)]
    [InlineData(-1f)]
    public void TheViewGoesSoftlyToGroundAtAnotherHeight(float change)
    {
        ScrollingCamera camera = CreateCamera();
        Vector2 feet = Start + new Vector2(0f, change);

        camera.Step(feet, isOnGround: true, ViewSize);
        Assert.InRange(Math.Abs(camera.Center.Y - (Start.Y + 1.5f)), 0f, 0.1f);

        Stand(camera, feet, seconds: 3f);
        Assert.InRange(camera.Center.Y, feet.Y + 1.49f, feet.Y + 1.51f);
    }

    [Theory]
    [InlineData(20f)]
    [InlineData(-20f)]
    public void InALongFallOrRiseTheCharacterStaysVisible(float speed)
    {
        ScrollingCamera camera = CreateCamera();
        Vector2 feet = Start;

        for (int step = 0; step < 30; step++)
        {
            feet.Y += speed / StepsPerSecond;
            camera.Step(feet, isOnGround: false, ViewSize);

            // The view is 11.25 tiles high, and 3 of them must stay between the feet and its edges.
            Assert.InRange(feet.Y - camera.Center.Y, -2.6251f, 2.6251f);
        }
    }

    [Fact]
    public void NothingBesideTheLevelIsEverShown()
    {
        ScrollingCamera camera = CreateCamera();
        Random random = new(7);
        Vector2 feet = Start;

        for (int step = 0; step < 5000; step++)
        {
            // The character goes far beyond every edge from time to time.
            feet += new Vector2(random.NextSingle() - 0.5f, random.NextSingle() - 0.5f) * 3f;
            feet = Vector2.Clamp(feet, new Vector2(-5f), LevelSize + new Vector2(5f));
            camera.Step(feet, isOnGround: random.Next(2) == 0, ViewSize);

            AssertIsInLevel(camera.Center, ViewSize);
            AssertIsInLevel(camera.GetCenter(random.NextSingle(), ViewSize), ViewSize);

            // The player can make the window larger between a step and a picture.
            Vector2 otherView = ViewSize * (1f + random.NextSingle());
            AssertIsInLevel(camera.GetCenter(1f, otherView), otherView);
        }
    }

    [Fact]
    public void AViewLargerThanTheLevelShowsItInTheMiddleAtTheBottom()
    {
        ScrollingCamera camera = new(Settings, new Vector2(12f, 8f), new Vector2(2f, 1f), StepsPerSecond);

        camera.Step(new Vector2(9f, 5f), isOnGround: true, ViewSize);

        Assert.Equal(new Vector2(6f, 5.625f), camera.Center);
        Assert.Equal(new Vector2(6f, 5.625f), camera.GetCenter(0.5f, ViewSize));
    }

    [Fact]
    public void APictureShowsThePlaceBetweenTwoSteps()
    {
        ScrollingCamera camera = CreateCamera();
        Run(camera, Start, side: 1f, seconds: 1f);
        Vector2 previous = camera.Center;
        Run(camera, Start + new Vector2(RunSpeed, 0f), side: 1f, seconds: 1f / StepsPerSecond);

        Assert.Equal(previous, camera.GetCenter(0f, ViewSize));
        Assert.Equal(Vector2.Lerp(previous, camera.Center, 0.25f), camera.GetCenter(0.25f, ViewSize));
        Assert.True(camera.Center.X > previous.X);
    }

    [Fact]
    public void AJumpToAnotherPlaceShowsItAtOnce()
    {
        ScrollingCamera camera = CreateCamera();
        Run(camera, Start, side: 1f, seconds: 1f);
        Vector2 place = new(40f, 20f);

        camera.JumpTo(place);

        Assert.Equal(place + new Vector2(0f, 1.5f), camera.GetCenter(0f, ViewSize));
        camera.Step(place, isOnGround: true, ViewSize);
        Assert.Equal(place + new Vector2(0f, 1.5f), camera.Center);
    }

    [Fact]
    public void APictureThatIsTooSmallForTheSpaceStillShowsTheCharacter()
    {
        ScrollingCamera camera = CreateCamera();

        camera.Step(Start, isOnGround: true, new Vector2(4f, 4f));

        Assert.Equal(Start, camera.Center);
    }

    private static ScrollingCamera CreateCamera()
    {
        return new ScrollingCamera(Settings, LevelSize, Start, StepsPerSecond);
    }

    private static Vector2 Run(ScrollingCamera camera, Vector2 feet, float side, float seconds)
    {
        for (int step = 0; step < (int)MathF.Round(seconds * StepsPerSecond); step++)
        {
            feet.X += side * RunSpeed / StepsPerSecond;
            camera.Step(feet, isOnGround: true, ViewSize);
        }

        return feet;
    }

    private static void Stand(ScrollingCamera camera, Vector2 feet, float seconds)
    {
        for (int step = 0; step < (int)MathF.Round(seconds * StepsPerSecond); step++)
        {
            camera.Step(feet, isOnGround: true, ViewSize);
        }
    }

    private static void AssertIsInLevel(Vector2 center, Vector2 viewSize)
    {
        const float Rounding = 0.0001f;
        Assert.InRange(center.X, (viewSize.X / 2f) - Rounding, LevelSize.X - (viewSize.X / 2f) + Rounding);
        Assert.InRange(center.Y, (viewSize.Y / 2f) - Rounding, LevelSize.Y - (viewSize.Y / 2f) + Rounding);
    }
}
