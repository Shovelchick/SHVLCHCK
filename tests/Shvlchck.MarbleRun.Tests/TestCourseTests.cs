using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.MarbleRun.Tests;

/// <summary>Rolls over a course with one of each piece and fixed numbers, the way a player would.</summary>
public sealed class TestCourseTests : IDisposable
{
    private const float StepSeconds = 1f / 60f;

    private readonly GameData data = GameData.OpenFolder(TestData.Folder);
    private readonly CourseRun run;

    public TestCourseTests()
    {
        run = new CourseRun(
            Course.Load(data, "courses/test-course.json"), data.Read(FeelFile.FileName, FeelFile.Format));
    }

    public void Dispose()
    {
        data.Dispose();
    }

    /// <summary>Over the crest, through the valley, up the ramp, down on the other side, over the gap and back to the start.</summary>
    [Fact]
    public void APlayerCanRollAroundTheWholeCourse()
    {
        Vector2[] places = [new(3f, 9f), new(3f, 3f), new(15f, 3f), new(15f, 11f), new(15f, 17f), new(9f, 21f), new(3f, 21f)];
        float highest = 0f;
        float lowest = 0f;
        int stepsInAir = 0;

        foreach (Vector2 place in places)
        {
            RollTo(place, afterStep: () =>
            {
                highest = Math.Max(highest, run.Marble.Position.Y);
                lowest = Math.Min(lowest, run.Marble.Position.Y);
                stepsInAir += run.TouchesGround ? 0 : 1;
            });
        }

        Assert.Equal(0, run.FallCount);
        Assert.True(highest > 1.9f, $"The marble was never higher than {highest}, so it was not on the platform.");
        Assert.True(lowest < 0.2f, $"The marble was never lower than {lowest}, so it was not in the valley.");
        Assert.True(stepsInAir > 5, "The marble never flew over the gap.");
    }

    /// <summary>Everything at once: the contacts and the walls of the course, with a push that changes all the time.</summary>
    [Fact]
    public void NobodyCanGetThroughTheWallsOrGetStuck()
    {
        Random random = new(5);
        Vector3 direction = Vector3.Zero;

        for (int step = 0; step < 20000; step++)
        {
            if (step % 40 == 0)
            {
                float angle = random.NextSingle() * MathF.Tau;
                direction = new Vector3(MathF.Cos(angle), 0f, MathF.Sin(angle));
            }

            run.Step(direction, StepSeconds);
            Vector3 place = run.Marble.Position;
            Assert.True(float.IsFinite(place.LengthSquared()));

            // The left side and the far side have walls all the way, and nothing makes the marble jump as high as they are.
            Assert.True(place.X > 0.6f && place.Z > 0.6f, $"Step {step}: the marble is at {place}.");
        }

        Assert.True(run.FallCount > 0, "The marble never fell, so it did not get around much.");
    }

    /// <summary>
    /// .NET itself now and then takes some memory on the thread of a test, at a step that differs from run to run. So one of a
    /// few tries has to be free of it. Garbage that a step makes would be in every try.
    /// </summary>
    [Fact]
    public void AStepMakesNoGarbage()
    {
        for (int step = 0; step < 300; step++)
        {
            run.Step(-Vector3.UnitZ, StepSeconds);
        }

        long fewestBytes = long.MaxValue;

        for (int attempt = 0; attempt < 5 && fewestBytes > 0; attempt++)
        {
            long before = GC.GetAllocatedBytesForCurrentThread();

            for (int step = 0; step < 100; step++)
            {
                run.Step(Vector3.UnitZ * 0.5f, StepSeconds);
            }

            fewestBytes = Math.Min(fewestBytes, GC.GetAllocatedBytesForCurrentThread() - before);
        }

        Assert.Equal(0, fewestBytes);
    }

    /// <summary>Pushes toward a place until the marble is near it. It brakes when it is too fast to turn there.</summary>
    private void RollTo(Vector2 place, Action afterStep)
    {
        for (int step = 0; step < 1200; step++)
        {
            Ball marble = run.Marble;
            Vector3 way = new(place.X - marble.Position.X, 0f, place.Y - marble.Position.Z);

            if (way.Length() < 1f)
            {
                return;
            }

            Vector3 wantedVelocity = Vector3.Normalize(way) * 8f;
            Vector3 change = (wantedVelocity - marble.Velocity) with { Y = 0f };
            run.Step(change / Math.Max(change.Length(), 1f), StepSeconds);
            afterStep();
        }

        Assert.Fail($"The marble did not get to {place}. It is at {run.Marble.Position}, after {run.FallCount} falls.");
    }
}
