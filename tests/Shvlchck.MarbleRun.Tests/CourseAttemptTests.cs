using System.Numerics;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.MarbleRun.Tests.Courses;

namespace Shvlchck.MarbleRun.Tests;

/// <summary>The clock, the checkpoints, the finish and falling, on small courses made for it. A tile is 2 units wide.</summary>
public sealed class CourseAttemptTests
{
    private const float StepSeconds = 1f / 60f;

    /// <summary>Twelve tiles in a row without walls, with two checkpoints and the finish.</summary>
    private static readonly CourseFile Road = CourseFiles.Create("0 0 0 0 0 0 0 0 0 0 0 0")
        .WithCheckpoint(3, 0)
        .WithCheckpoint(6, 0)
        .WithFinish(9, 0);

    [Fact]
    public void TheClockStartsWithTheFirstPush()
    {
        CourseAttempt attempt = CreateAttempt(Road);

        Run(attempt, 120, Vector3.Zero);
        Assert.Equal((AttemptState.Ready, 60d), (attempt.State, attempt.SecondsLeft));

        Run(attempt, 1, Vector3.UnitX);
        Run(attempt, 59, Vector3.Zero);
        Assert.Equal(AttemptState.Running, attempt.State);
        Assert.Equal(59d, attempt.SecondsLeft, 0.001);
    }

    [Fact]
    public void AMarbleThatFallsReturnsToTheLastCheckpointAndTheClockGoesOn()
    {
        CourseAttempt attempt = CreateAttempt(Road);
        RunUntil(attempt, Vector3.UnitX, () => attempt.CheckpointsReached == 1);
        double secondsAtCheckpoint = attempt.SecondsLeft;

        // Over the near edge.
        RunUntil(attempt, Vector3.UnitZ, () => attempt.Run.FallCount == 1);

        Assert.Equal(new Vector3(7f, 0.5f, 1f), attempt.Run.Marble.Position);
        Assert.Equal(Vector3.Zero, attempt.Run.Marble.Velocity);
        Assert.Equal((AttemptState.Running, 1), (attempt.State, attempt.CheckpointsReached));
        Assert.True(attempt.SecondsLeft < secondsAtCheckpoint - 0.5, $"{attempt.SecondsLeft} of {secondsAtCheckpoint} seconds are left.");
    }

    [Fact]
    public void AMarbleThatFallsBeforeAnyCheckpointReturnsToTheStart()
    {
        CourseAttempt attempt = CreateAttempt(Road);
        Vector3 start = attempt.Run.Marble.Position;

        RunUntil(attempt, Vector3.UnitZ, () => attempt.Run.FallCount == 1);

        Assert.Equal(start, attempt.Run.Marble.Position);
        Assert.Equal(attempt.Course.Start, attempt.ReturnPlace);
    }

    /// <summary>Rolling back over an earlier checkpoint never costs progress.</summary>
    [Fact]
    public void OnlyACheckpointThatIsFartherOnCounts()
    {
        CourseAttempt attempt = CreateAttempt(Road);

        PlaceAndStep(attempt, column: 6);
        Assert.Equal(2, attempt.CheckpointsReached);
        Assert.Equal(0d, attempt.SecondsSinceCheckpoint);

        PlaceAndStep(attempt, column: 3);
        Assert.Equal(2, attempt.CheckpointsReached);
        Assert.Equal(new Vector3(13f, 0f, 1f), attempt.ReturnPlace);
    }

    [Fact]
    public void AMarbleThatIsFarAboveACheckpointDoesNotReachIt()
    {
        CourseAttempt attempt = CreateAttempt(Road);

        attempt.Run.Marble.PlaceAt(new Vector3(7f, 5f, 1f));
        Run(attempt, 1, Vector3.Zero);

        Assert.Equal(0, attempt.CheckpointsReached);
    }

    [Fact]
    public void TheFinishStopsTheClockAndBringsTheMarbleToRest()
    {
        CourseAttempt attempt = CreateAttempt(Road);
        RunUntil(attempt, Vector3.UnitX, () => attempt.State == AttemptState.Finished);
        double secondsLeft = attempt.SecondsLeft;

        // The player still pushes, but the marble brakes.
        Run(attempt, 120, Vector3.UnitX);

        Assert.Equal((AttemptState.Finished, secondsLeft), (attempt.State, attempt.SecondsLeft));
        Assert.True(attempt.IsOver);
        Assert.True(attempt.Run.Marble.Velocity.Length() < 0.2f, $"The marble still moves with {attempt.Run.Marble.Velocity}.");
        Assert.Equal(0, attempt.Run.FallCount);
    }

    [Fact]
    public void TheCourseIsLostWhenTheTimeRunsOut()
    {
        CourseAttempt attempt = CreateAttempt(Road with { Seconds = 2f });
        Run(attempt, 1, Vector3.UnitX * 0.1f);
        Run(attempt, 118, Vector3.Zero);
        Assert.Equal(AttemptState.Running, attempt.State);

        Run(attempt, 1, Vector3.Zero);

        Assert.Equal((AttemptState.Lost, 0d), (attempt.State, attempt.SecondsLeft));
        Run(attempt, 120, Vector3.UnitX);
        Assert.True(attempt.Run.Marble.Velocity.Length() < 0.2f, $"The marble still moves with {attempt.Run.Marble.Velocity}.");
    }

    [Fact]
    public void TheFinishDoesNotCountAfterTheTimeRanOut()
    {
        CourseAttempt attempt = CreateAttempt(Road with { Seconds = 1f });
        Run(attempt, 60, Vector3.UnitX * 0.1f);

        PlaceAndStep(attempt, column: 9);

        Assert.Equal(AttemptState.Lost, attempt.State);
    }

    [Fact]
    public void TheFinishCountsInTheLastStep()
    {
        CourseAttempt attempt = CreateAttempt(Road with { Seconds = 1f });
        Run(attempt, 59, Vector3.UnitX * 0.1f);
        Assert.Equal(AttemptState.Running, attempt.State);

        PlaceAndStep(attempt, column: 9);

        Assert.Equal(AttemptState.Finished, attempt.State);
    }

    [Fact]
    public void ARestartGivesAllTheTimeBackAndForgetsTheCheckpoints()
    {
        CourseAttempt attempt = CreateAttempt(Road);
        Vector3 start = attempt.Run.Marble.Position;
        RunUntil(attempt, Vector3.UnitX, () => attempt.CheckpointsReached == 1);

        attempt.Restart();
        Run(attempt, 1, Vector3.Zero);

        Assert.Equal((AttemptState.Ready, 60d, 0), (attempt.State, attempt.SecondsLeft, attempt.CheckpointsReached));
        Assert.Null(attempt.SecondsSinceCheckpoint);
        Assert.Equal(start, attempt.Run.Marble.Position);
    }

    /// <summary>The marble returns before it reaches the bottom of the pit, so it never rolls around down there.</summary>
    [Fact]
    public void AMarbleThatFallsIntoAPitReturnsBeforeItTouchesIt()
    {
        CourseAttempt attempt = CreateAttempt(CourseFiles.Create("0 0 0", "-4 -4 -4").WithPit(-4).WithFinish(2, 0));
        float lowest = 0f;

        for (int step = 0; step < 600 && attempt.Run.FallCount == 0; step++)
        {
            attempt.Step(Vector3.UnitZ, StepSeconds);
            lowest = Math.Min(lowest, attempt.Run.Marble.Position.Y - attempt.Run.Marble.Radius);
        }

        Assert.True(attempt.Run.FallCount == 1, $"The marble is at {attempt.Run.Marble.Position}, lowest {lowest}.");
        Assert.InRange(lowest, -3.9f, -2f);
    }

    private static CourseAttempt CreateAttempt(CourseFile file)
    {
        return new CourseAttempt(file.Build(), FeelFiles.Normal, zoneHeight: 3f);
    }

    /// <summary>Puts the marble in the middle of a tile of the road, and lets the game notice it.</summary>
    private static void PlaceAndStep(CourseAttempt attempt, int column)
    {
        attempt.Run.Marble.PlaceAt(new Vector3((column * 2f) + 1f, 0.5f, 1f));
        attempt.Step(Vector3.Zero, StepSeconds);
    }

    private static void Run(CourseAttempt attempt, int steps, Vector3 direction)
    {
        for (int step = 0; step < steps; step++)
        {
            attempt.Step(direction, StepSeconds);
        }
    }

    private static void RunUntil(CourseAttempt attempt, Vector3 direction, Func<bool> isDone)
    {
        for (int step = 0; step < 600 && !isDone(); step++)
        {
            attempt.Step(direction, StepSeconds);
        }

        Assert.True(isDone(), $"It did not happen. The marble is at {attempt.Run.Marble.Position}.");
    }
}
