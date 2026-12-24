using System.Numerics;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Games.MarbleRun.Physics;
using Shvlchck.MarbleRun.Tests.Courses;

namespace Shvlchck.MarbleRun.Tests;

/// <summary>How the pieces of a course behave in the game, on small courses made for it.</summary>
public sealed class CourseRunTests
{
    private const float StepSeconds = 1f / 60f;

    /// <summary>The platform waits for 1 second, needs 2 to the other side, and the same back again.</summary>
    [Fact]
    public void APlatformCarriesTheMarbleOverAGapAndBack()
    {
        CourseRun run = CreateRunWithPlatform();
        Run(run, 170, Vector3.Zero);
        RollTo(run, x: 3f);
        MovingSurface platform = Assert.Single(run.Platforms);

        // It turns around twice and stops four times.
        for (int step = 0; step < 720; step++)
        {
            run.Step(Vector3.Zero, StepSeconds);
            float distance = Vector3.Distance(platform.Position + new Vector3(0f, 0.5f, 0f), run.Marble.Position);
            Assert.True(distance < 0.6f, $"Step {step}: the marble at {run.Marble.Position} left the platform at {platform.Position}.");
        }

        Assert.Equal(0, run.FallCount);
    }

    /// <summary>On a platform that moves, the player can roll as well as on the ground.</summary>
    [Fact]
    public void ThePushOnAPlatformIsAsStrongAsOnTheGround()
    {
        CourseRun run = CreateRunWithPlatform(FeelFiles.Normal with { FastestPushedSpeed = 1f });
        run.Marble.Place(new Vector3(3f, 0.5f, 1f));

        // In the middle of its way, the platform is faster than the player could ever push the marble.
        Run(run, 105, Vector3.Zero);
        Assert.True(run.Marble.Velocity.X > 1.2f, $"The marble moves only with {run.Marble.Velocity}.");
        float place = run.Marble.Position.X - run.Platforms[0].Position.X;
        Run(run, 15, Vector3.UnitX);

        Assert.True(run.Marble.Position.X - run.Platforms[0].Position.X > place + 0.1f, "The marble did not get ahead on the platform.");
    }

    [Fact]
    public void ABumperPushesTheMarbleAway()
    {
        CourseRun run = new(CourseFiles.Create("0 0 0").WithBumper(1, 0, kick: 9f).Build(), FeelFiles.Normal);
        float fastestBack = 0f;

        for (int step = 0; step < 60; step++)
        {
            run.Step(Vector3.UnitX, StepSeconds);
            fastestBack = Math.Min(fastestBack, run.Marble.Velocity.X);
        }

        Assert.InRange(fastestBack, -9.1f, -8.5f);
    }

    [Fact]
    public void TheMarblePushesALooseMarble()
    {
        CourseRun run = new(CourseFiles.Create("0 0 0 0 0 0").WithLooseMarble(2, 0).Build(), FeelFiles.Normal);
        Ball loose = Assert.Single(run.LooseMarbles);

        Run(run, 80, Vector3.UnitX);

        Assert.True(loose.Position.X > 5.5f, $"The loose marble is still at {loose.Position}.");
        Assert.True(loose.Position.X - run.Marble.Position.X > 0.99f, "The marbles are inside each other.");
    }

    [Fact]
    public void ALooseMarbleThatFallsOffReturnsToItsPlace()
    {
        CourseRun run = new(CourseFiles.Create("0 0 0 0").WithLooseMarble(2, 0).Build(), FeelFiles.Normal);
        Ball loose = run.LooseMarbles[0];
        Vector3 place = loose.Position;
        loose.Velocity = new Vector3(8f, 0f, 0f);
        float lowest = 0f;

        for (int step = 0; step < 240; step++)
        {
            run.Step(Vector3.Zero, StepSeconds);
            lowest = Math.Min(lowest, loose.Position.Y);
        }

        Assert.True(lowest < -4f, $"The loose marble never fell deeper than {lowest}.");
        Assert.Equal(place, loose.Position);
        Assert.Equal(0, run.FallCount);
    }

    /// <summary>It would be put into the marble that is there, so it falls on until the place is free.</summary>
    [Fact]
    public void ALooseMarbleDoesNotReturnIntoTheMarble()
    {
        CourseRun run = new(CourseFiles.Create("0 0 0 0").WithLooseMarble(2, 0).Build(), FeelFiles.Normal);
        Ball loose = run.LooseMarbles[0];
        Vector3 place = loose.Position;
        loose.Velocity = new Vector3(8f, 0f, 0f);
        Run(run, 30, Vector3.Zero);
        run.Marble.Place(place);

        Run(run, 200, Vector3.Zero);
        Assert.Equal(place, run.Marble.Position);
        Assert.True(loose.Position.Y < -5f, $"The loose marble is at {loose.Position}.");

        run.Marble.Place(place - new Vector3(3f, 0f, 0f));
        Run(run, 1, Vector3.Zero);
        Assert.Equal(place, loose.Position);
    }

    /// <summary>A fall is no new beginning: only the marble returns, and a loose marble only when it lies in the way.</summary>
    [Fact]
    public void AFallReturnsOnlyTheMarble()
    {
        CourseFile file = CourseFiles.Create("0 0 0 0", ". . . .").WithLooseMarble(1, 0).WithLooseMarble(2, 0)
            .WithPlatform(CourseFiles.CreatePoint(1, 1, 0), CourseFiles.CreatePoint(2, 1, 0));
        CourseRun run = new(file.Build(), FeelFiles.Normal);
        Vector3 start = run.Marble.Position;
        Vector3 firstPlace = run.LooseMarbles[0].Position;
        Vector3 movedPlace = new(6.5f, 0.5f, 1f);
        run.LooseMarbles[0].Place(start + new Vector3(0.6f, 0f, 0f));
        run.LooseMarbles[1].Place(movedPlace);
        run.Marble.Place(new Vector3(1f, -3f, 5f));

        while (!run.Step(Vector3.Zero, StepSeconds))
        {
            Assert.Equal(0, run.FallCount);
        }

        Assert.Equal(1, run.FallCount);
        Assert.Equal(start, run.Marble.Position);
        Assert.Equal(firstPlace, run.LooseMarbles[0].Position);
        Assert.Equal(movedPlace, run.LooseMarbles[1].Position);
        Run(run, 90, Vector3.Zero);
        Assert.NotEqual(3f, run.Platforms[0].Position.X);
    }

    [Fact]
    public void ARestartPutsEverythingBack()
    {
        CourseRun run = CreateRunWithPlatform();
        CourseRun newRun = CreateRunWithPlatform();
        Run(run, 200, Vector3.UnitX);

        run.Restart();

        for (int step = 0; step < 300; step++)
        {
            run.Step(Vector3.UnitX * 0.3f, StepSeconds);
            newRun.Step(Vector3.UnitX * 0.3f, StepSeconds);
            Assert.Equal(newRun.Marble.Position, run.Marble.Position);
            Assert.Equal(newRun.LooseMarbles[0].Position, run.LooseMarbles[0].Position);
            Assert.Equal(newRun.Platforms[0].Position, run.Platforms[0].Position);
        }
    }

    /// <summary>A platform that waited for a marble must not jump or hurry to where it would be without that.</summary>
    [Fact]
    public void ThePlatformsTimetableWaitsWithIt()
    {
        // It comes down on the marble, which lies on the ground and cannot get away.
        CourseFile file = CourseFiles.Create("0 0", "0 0")
            .WithPlatform(CourseFiles.CreatePoint(0, 0, 4, waitSeconds: 0f), CourseFiles.CreatePoint(0, 0, 1, waitSeconds: 0f));
        CourseRun run = new(file.Build(), FeelFiles.Normal);
        MovingSurface platform = run.Platforms[0];
        Run(run, 240, Vector3.Zero);
        Assert.Equal(1.5f, platform.Position.Y, 0.01f);
        Assert.Equal(0f, platform.MovedShare);

        float before = platform.Position.Y;
        run.Marble.Place(new Vector3(3f, 0.5f, 3f));

        for (int step = 0; step < 240; step++)
        {
            run.Step(Vector3.Zero, StepSeconds);
            Assert.True(Math.Abs(platform.Position.Y - before) < 0.05f, $"Step {step}: from {before} to {platform.Position.Y}.");
            before = platform.Position.Y;
        }
    }

    private static CourseRun CreateRunWithPlatform(FeelFile? feel = null)
    {
        CourseFile file = CourseFiles.Create("0 . . 1 1 1").WithLooseMarble(4, 0)
            .WithPlatform(CourseFiles.CreatePoint(1, 0, 0), CourseFiles.CreatePoint(2, 0, 1));
        return new CourseRun(file.Build(), feel ?? FeelFiles.Normal);
    }

    private static void Run(CourseRun run, int steps, Vector3 direction)
    {
        for (int step = 0; step < steps; step++)
        {
            run.Step(direction, StepSeconds);
        }
    }

    /// <summary>Waits until the platform is at its first stop, and then rolls there and stops.</summary>
    private static void RollTo(CourseRun run, float x)
    {
        while (Vector3.Distance(run.Platforms[0].Position, new Vector3(x, 0f, 1f)) > 0.001f)
        {
            run.Step(Vector3.Zero, StepSeconds);
        }

        for (int step = 0; step < 58; step++)
        {
            float wantedSpeed = (x - run.Marble.Position.X) * 6f;
            run.Step(new Vector3(Math.Clamp(wantedSpeed - run.Marble.Velocity.X, -1f, 1f), 0f, 0f), StepSeconds);
        }
    }
}
