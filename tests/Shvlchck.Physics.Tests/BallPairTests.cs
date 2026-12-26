using System.Numerics;

namespace Shvlchck.Physics.Tests;

/// <summary>Balls push each other as solid balls do, and never gain speed from nothing.</summary>
public sealed class BallPairTests
{
    private static readonly SurfaceMaterial Material = Ground.CreateMaterial(rollingResistance: 0.02f, bounciness: 0.6f);

    /// <summary>The well-known formula for two balls that meet head on.</summary>
    [Theory]
    [InlineData(0.5f, 0.5f, 1f)]
    [InlineData(0.5f, 0.5f, 0.5f)]
    [InlineData(0.5f, 0.5f, 0f)]
    [InlineData(1f, 0.5f, 0.8f)]
    [InlineData(0.3f, 0.9f, 1f)]
    public void TwoBallsThatMeetShareTheirSpeedAsTheFormulaSays(float leftRadius, float rightRadius, float bounciness)
    {
        PhysicsWorld world = new() { Gravity = Vector3.Zero, BallBounciness = bounciness, BallFriction = 0.5f };
        Ball left = AddBall(world, leftRadius, new Vector3(-3f, 0f, 0f), new Vector3(6f, 0f, 0f));
        Ball right = AddBall(world, rightRadius, new Vector3(3f, 0f, 0f), new Vector3(-2f, 0f, 0f));
        (float leftMass, float rightMass) = (MathF.Pow(leftRadius, 3f), MathF.Pow(rightRadius, 3f));
        float common = ((leftMass * 6f) - (rightMass * 2f)) / (leftMass + rightMass);

        Run(world, 60);

        Assert.Equal(common - (rightMass / (leftMass + rightMass) * bounciness * 8f), left.Velocity.X, 0.0001f);
        Assert.Equal(common + (leftMass / (leftMass + rightMass) * bounciness * 8f), right.Velocity.X, 0.0001f);
        Assert.Equal((Vector3.Zero, Vector3.Zero), (left.Spin, right.Spin));
    }

    /// <summary>A hit in the last ball of a row has to get through all of them at once.</summary>
    [Fact]
    public void AHitGoesThroughARowOfBalls()
    {
        PhysicsWorld world = new() { Gravity = Vector3.Zero, BallBounciness = 0f };
        Ball[] row = [.. Enumerable.Range(0, 6).Select(index => AddBall(world, 0.5f, new Vector3(index, 0f, 0f), Vector3.Zero))];
        Ball fast = AddBall(world, 0.5f, new Vector3(-3f, 0f, 0f), new Vector3(14f, 0f, 0f));

        Run(world, 30);

        // Nothing bounces, so in the end all seven share the speed.
        Assert.All([fast, .. row], ball => Assert.Equal(2f, ball.Velocity.X, 0.001f));
        AssertDoNotOverlap(world, 0.0002f, "In the end");
    }

    /// <summary>Two balls that graze each other also make each other spin, and what they have together stays the same.</summary>
    [Fact]
    public void NothingIsLostOrGainedInAGrazingHitWithoutBounceLoss()
    {
        PhysicsWorld world = new() { Gravity = Vector3.Zero, BallBounciness = 1f, BallFriction = 0f };
        Ball left = AddBall(world, 0.5f, new Vector3(-3f, 0.2f, 0.4f), new Vector3(9f, 0f, 0f));
        Ball right = AddBall(world, 0.8f, new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, 0f));
        (Vector3 momentum, float energy) = (FindMomentum(world), FindEnergy(world));

        Run(world, 60);

        Assert.True(right.Velocity.Length() > 1f, "The balls never met.");
        Assert.True(Vector3.Distance(momentum, FindMomentum(world)) < 0.0001f);
        Assert.Equal(energy, FindEnergy(world), 0.0001f);
        Assert.True(left.Velocity.Y > 0f && right.Velocity.Y < 0f);
    }

    [Fact]
    public void ABallThatSpinsMakesTheOtherOneSpin()
    {
        PhysicsWorld world = new() { Gravity = Vector3.Zero, BallBounciness = 0.5f, BallFriction = 0.4f };
        Ball left = AddBall(world, 0.5f, new Vector3(-2f, 0f, 0f), new Vector3(5f, 0f, 0f));
        Ball right = AddBall(world, 0.5f, new Vector3(0f, 0f, 0f), Vector3.Zero);
        left.Spin = new Vector3(0f, 10f, 0f);
        (Vector3 momentum, float energy) = (FindMomentum(world), FindEnergy(world));

        Run(world, 60);

        // Like two gears, they turn in opposite directions, and move sideways away from each other.
        Assert.True(right.Spin.Y < -0.5f && left.Spin.Y < 10f, $"They spin with {left.Spin} and {right.Spin}.");
        Assert.True(left.Velocity.Z * right.Velocity.Z < 0f);
        Assert.True(Vector3.Distance(momentum, FindMomentum(world)) < 0.0001f);
        Assert.True(FindEnergy(world) < energy);
    }

    /// <summary>A crowd of balls of all sizes in a bowl. Nothing pushes them, so all of their energy is there from the start.</summary>
    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(0.7f, 0.3f)]
    [InlineData(1f, 0f)]
    [InlineData(1f, 1f)]
    public void ACrowdNeverGainsEnergyFromNothing(float bounciness, float friction)
    {
        Parallel.For(0, 20, run =>
        {
            Random random = new(run);
            PhysicsWorld world = CreateBowl(bounciness, friction);

            for (int index = 0; index < 12; index++)
            {
                Vector3 place = new((index % 3 * 2f) - 2f, 4f + (index / 6 * 2f), (index % 6 / 3 * 2f) - 1f);
                Vector3 velocity = new(random.NextSingle() - 0.5f, random.NextSingle() - 0.5f, random.NextSingle() - 0.5f);
                AddBall(world, 0.25f + (random.NextSingle() * 0.7f), place, velocity * 25f);
            }

            float energy = FindEnergy(world);

            for (int step = 0; step < 240; step++)
            {
                world.Step(Lab.StepSeconds);
                float newEnergy = FindEnergy(world);
                Assert.True(newEnergy <= energy + (0.0005f * energy), $"Run {run}, step {step}: the energy rose from {energy} to {newEnergy}.");
                energy = newEnergy;
                AssertDoNotOverlap(world, 0.02f, $"Run {run}, step {step}");
            }
        });
    }

    [Fact]
    public void BallsInAHeapComeToRest()
    {
        PhysicsWorld world = CreateBowl(bounciness: 0.5f, friction: 0.3f);

        for (int index = 0; index < 8; index++)
        {
            AddBall(world, 0.5f, new Vector3(index % 2 * 0.3f, 2f + (index * 1.2f), index % 3 * 0.2f), Vector3.Zero);
        }

        Run(world, 600);
        Vector3[] places = [.. world.Balls.Select(ball => ball.Position)];
        Run(world, 60);

        for (int index = 0; index < places.Length; index++)
        {
            float distance = Vector3.Distance(places[index], world.Balls[index].Position);
            Assert.True(distance < 0.001f, $"Ball {index} still moved by {distance}.");
        }

        AssertDoNotOverlap(world, 0.001f, "In the end");
    }

    /// <summary>A very fast ball must neither fly through another one nor push it through a wall.</summary>
    [Theory]
    [InlineData(40f)]
    [InlineData(400f)]
    public void AFastBallPushesNoOtherOneThroughAWall(float speed)
    {
        SurfaceBuilder builder = new();
        Ground.AddBox(builder, new Vector3(2f, 0f, 0f), new Vector3(0.001f, 60f, 60f), 5, Material);
        Surface wall = builder.Build();

        Parallel.For(0, 300, shot =>
        {
            Random random = new(shot);
            PhysicsWorld world = new() { Gravity = Vector3.Zero, BallBounciness = 0.8f, BallFriction = 0.2f };
            world.Add(wall);
            float smallRadius = 0.1f + (random.NextSingle() * 0.6f);
            Ball small = AddBall(world, smallRadius, new Vector3(2f - smallRadius - (random.NextSingle() * 0.3f) - 0.001f, 0f, 0f), Vector3.Zero, speed);
            Vector3 aim = new(0f, (random.NextSingle() - 0.5f) * 0.4f, (random.NextSingle() - 0.5f) * 0.4f);
            Ball fast = AddBall(world, 0.5f, new Vector3(-4f, 0f, 0f) + aim, new Vector3(speed, 0f, 0f), speed);

            for (int step = 0; step < 30; step++)
            {
                world.Step(Lab.StepSeconds);
                Assert.True(
                    small.Position.X < 2f - smallRadius + 0.005f && fast.Position.X < 1.505f,
                    $"Shot {shot}, step {step}: the balls are at {small.Position} and {fast.Position}.");
                AssertDoNotOverlap(world, 0.005f, $"Shot {shot}, step {step}");
            }
        });
    }

    /// <summary>A game may put a ball where another one lies. They have to get apart without being shot away.</summary>
    [Theory]
    [InlineData(0f)]
    [InlineData(0.3f)]
    public void TwoBallsInTheSamePlaceMoveApart(float distance)
    {
        PhysicsWorld world = new() { Gravity = new Vector3(0f, -Lab.Gravity, 0f) };
        world.Add(Ground.CreateFlat(20f, 4, Material));
        AddBall(world, 0.5f, new Vector3(0f, 0.5f, 0f), Vector3.Zero);
        AddBall(world, 0.5f, new Vector3(distance, 0.5f, 0f), Vector3.Zero);

        Run(world, 60);

        AssertDoNotOverlap(world, 0.001f, "In the end");
        Assert.All(world.Balls, ball =>
        {
            Assert.InRange(ball.Position.Y, 0.499f, 1.6f);
            Assert.True(ball.Velocity.Length() < 3f, $"A ball moves with {ball.Velocity}.");
        });
    }

    /// <summary>A ball that rolls alone must not depend on what others do far away.</summary>
    [Fact]
    public void ABallRollsAsIfTheOthersFarAwayWereNotThere()
    {
        Lab alone = CreateLab();
        Lab withOthers = CreateLab();

        for (int index = 0; index < 5; index++)
        {
            AddBall(withOthers.World, 0.5f, new Vector3(-15f + (index * 1.1f), 0.5f, 15f), new Vector3(3f, 2f, 0f));
        }

        for (int step = 0; step < 120; step++)
        {
            alone.Run(1);
            withOthers.Run(1);
            Assert.Equal(alone.Ball.ExactPosition, withOthers.Ball.ExactPosition);
        }

        static Lab CreateLab()
        {
            Lab lab = new(Ground.CreateFlat(20f, 9, Material), new Vector3(0f, 2f, 0f));
            lab.Ball.Velocity = new Vector3(3f, 0f, 1f);
            return lab;
        }
    }

    [Fact]
    public void AContactSaysWhichBallPushed()
    {
        PhysicsWorld world = new() { Gravity = Vector3.Zero, BallBounciness = 0f };
        Ball left = AddBall(world, 0.5f, new Vector3(-0.5f, 0f, 0f), new Vector3(1f, 0f, 0f));
        Ball right = AddBall(world, 0.5f, new Vector3(0.5f, 0f, 0f), Vector3.Zero);

        Run(world, 1);

        Contact onLeft = left.Contacts[0];
        Contact onRight = right.Contacts[0];
        Assert.Equal((right, null, -Vector3.UnitX), (onLeft.OtherBall, onLeft.Surface, onLeft.Normal));
        Assert.Equal((left, null, Vector3.UnitX), (onRight.OtherBall, onRight.Surface, onRight.Normal));
        Assert.Equal(0.5f, onRight.Strength, 0.0001f);
        Assert.Equal(Vector3.Zero, onRight.Position);
    }

    private static PhysicsWorld CreateBowl(float bounciness, float friction)
    {
        float[] lines = Ground.CreateLines(-12f, 12f, 12);
        SurfaceMaterial material = Ground.CreateMaterial(friction, 0.02f * friction, bounciness);
        PhysicsWorld world = new()
        {
            Gravity = new Vector3(0f, -Lab.Gravity, 0f), BallBounciness = bounciness, BallFriction = friction,
        };
        world.Add(Ground.CreateGrid(
            lines, lines, (column, row) => ((lines[column] * lines[column]) + (lines[row] * lines[row])) * 0.1f, material));
        return world;
    }

    private static Ball AddBall(PhysicsWorld world, float radius, Vector3 place, Vector3 velocity, float highestSpeed = Lab.HighestSpeed)
    {
        Ball ball = new(radius, highestSpeed);
        ball.PlaceAt(place);
        ball.Velocity = velocity;
        world.Add(ball);
        return ball;
    }

    private static void Run(PhysicsWorld world, int steps)
    {
        for (int step = 0; step < steps; step++)
        {
            world.Step(Lab.StepSeconds);
        }
    }

    private static float FindMass(Ball ball)
    {
        return ball.Radius * ball.Radius * ball.Radius;
    }

    private static Vector3 FindMomentum(PhysicsWorld world)
    {
        return world.Balls.Aggregate(Vector3.Zero, (sum, ball) => sum + (ball.Velocity * FindMass(ball)));
    }

    /// <summary>The energy of height, movement and spin of all balls.</summary>
    private static float FindEnergy(PhysicsWorld world)
    {
        return world.Balls.Sum(ball => FindMass(ball) * ((-world.Gravity.Y * ball.Position.Y)
            + (0.5f * (ball.Velocity.LengthSquared() + (0.4f * ball.Radius * ball.Radius * ball.Spin.LengthSquared())))));
    }

    private static void AssertDoNotOverlap(PhysicsWorld world, float deepest, string name)
    {
        for (int first = 0; first < world.Balls.Count; first++)
        {
            for (int second = first + 1; second < world.Balls.Count; second++)
            {
                (Ball left, Ball right) = (world.Balls[first], world.Balls[second]);
                float gap = Vector3.Distance(left.Position, right.Position) - left.Radius - right.Radius;
                Assert.True(gap >= -deepest, $"{name}: balls {first} and {second} are {-gap} inside each other.");
            }
        }
    }
}
