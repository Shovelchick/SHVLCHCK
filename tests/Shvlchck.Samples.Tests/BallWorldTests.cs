using System.Numerics;
using Shvlchck.Samples.Tests.Guide;

namespace Shvlchck.Samples.Tests;

/// <summary>The guide's examples for the physics do what the guide says.</summary>
public sealed class BallWorldTests
{
    private const float StepSeconds = 1f / 60f;

    [Fact]
    public void TheBallFallsOnTheFloorAndLiesStill()
    {
        BallWorld world = new();

        Step(world, 300);

        Assert.Equal(world.Ball.Radius, world.Ball.Position.Y, 0.0001f);
        Assert.Equal(0f, world.Ball.Velocity.Length(), 0.0001f);
        Assert.All(world.Ball.Contacts, contact => Assert.Equal(Vector3.UnitY, contact.Normal));
        Assert.NotEmpty(world.Ball.Contacts);
    }

    [Fact]
    public void TheBallRollsDownTheSlope()
    {
        BallWorld world = new();
        world.Ball.PlaceAt(new Vector3(7f, 2f, 0f));

        Step(world, 90);

        Assert.True(world.Ball.Position.X < 5f, $"The ball is at {world.Ball.Position}.");
        Assert.True(world.Ball.Velocity.X < -2f, $"The ball moves with {world.Ball.Velocity}.");
    }

    [Fact]
    public void ThePlatformCarriesTheBall()
    {
        BallWorld world = new();
        world.Ball.PlaceAt(world.Platform.Position + new Vector3(0f, 0.25f + world.Ball.Radius, 0f));

        // Three seconds there and three back.
        Step(world, 180);
        Assert.Equal(-18f, world.Platform.Position.X, 0.001f);
        Assert.Equal(-18f, world.Ball.Position.X, 0.01f);

        Step(world, 180);
        Assert.Equal(-12f, world.Platform.Position.X, 0.001f);
        Assert.Equal(-12f, world.Ball.Position.X, 0.01f);
    }

    [Fact]
    public void TheGoalNoticesTheBallOnceAndTheBallComesBackAfterItsFall()
    {
        BallWorld world = new();

        for (int step = 0; step < 600 && world.GoalCount == 0; step++)
        {
            world.Step(Vector3.UnitX, StepSeconds);
        }

        Assert.Equal(1, world.GoalCount);
        Assert.True(world.Ball.Position.X > 9f);

        Step(world, 300);
        Assert.Equal(1, world.GoalCount);
        Assert.InRange(world.Ball.Position.X, -1f, 1f);
    }

    private static void Step(BallWorld world, int steps)
    {
        for (int step = 0; step < steps; step++)
        {
            world.Step(Vector3.Zero, StepSeconds);
        }
    }
}
