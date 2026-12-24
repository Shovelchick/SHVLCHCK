using System.Numerics;
using Shvlchck.Games.MarbleRun.Courses;

namespace Shvlchck.MarbleRun.Tests.Courses;

public sealed class PlatformPathTests
{
    private static readonly Vector3 First = new(1f, 0f, 3f);
    private static readonly Vector3 Second = new(5f, 2f, 3f);
    private static readonly PlatformPath Path = new([new PlatformStop(First, 1f, 2f), new PlatformStop(Second, 0.5f, 4f)]);

    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(0.99f, 0f)]
    [InlineData(2f, 0.5f)]
    [InlineData(3f, 1f)]
    [InlineData(3.49f, 1f)]
    [InlineData(5.5f, 0.5f)]
    [InlineData(7.5f, 0f)]
    public void APlatformWaitsAtItsStopsAndMovesBetweenThem(float time, float share)
    {
        Assert.Equal(7.5f, Path.TotalSeconds);
        Assert.True(Vector3.Distance(Vector3.Lerp(First, Second, share), Path.GetPlace(time)) < 0.0001f, $"It is at {Path.GetPlace(time)}.");
    }

    /// <summary>A sudden start or stop would shake off the marble.</summary>
    [Fact]
    public void ItStartsAndStopsGently()
    {
        const float StepSeconds = 1f / 60f;
        float time = 0f;
        Vector3 velocity = Vector3.Zero;

        // More than twice around, also over the end of the timetable.
        for (int step = 0; step < 1000; step++)
        {
            float newTime = Path.Advance(time, StepSeconds);
            Vector3 newVelocity = (Path.GetPlace(newTime) - Path.GetPlace(time)) / StepSeconds;
            Assert.True(Vector3.Distance(velocity, newVelocity) < 0.13f, $"Step {step}: from {velocity} to {newVelocity}.");
            time = newTime;
            velocity = newVelocity;
        }
    }

    [Fact]
    public void AfterTheLastStopItGoesBackToTheFirstOne()
    {
        Assert.Equal(0.5f, Path.Advance(7f, 1f), 0.0001f);
        Assert.Equal(First, Path.GetPlace(Path.TotalSeconds));
        Assert.Equal(First, Path.Start);
        Assert.Equal(0f, Path.LowestHeight);
    }
}
