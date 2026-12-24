using System.Numerics;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.MarbleRun.Tests.Physics;

/// <summary>A ball between a platform and something else never gets inside either of them, and is never shot away.</summary>
public sealed class SqueezeTests
{
    private const float DeepestOverlap = 0.002f;

    /// <summary>The ball has no way out, so the platform has to wait. When it goes back, the ball is free again.</summary>
    [Theory]
    [InlineData(1f, 0f)]
    [InlineData(1f, 1f)]
    [InlineData(4f, 0.5f)]
    [InlineData(30f, 1f)]
    public void APlatformWaitsForABallThatItPressesAgainstAWall(float speed, float bounciness)
    {
        SurfaceMaterial material = Ground.CreateMaterial(rollingResistance: 0.05f, bounciness: bounciness);
        Lab lab = CreateLabWithWall(material, new Vector3(0f, Lab.Radius, 0f));
        MovingSurface platform = new(Ground.CreateBox(new Vector3(1f, 2f, 6f), 2, material), new Vector3(-3f, 1f, 0f));
        lab.World.Add(platform);

        for (int step = 0; step < 300; step++)
        {
            MoveOn(platform, speed * Lab.StepSeconds);
            lab.Run(1);
            AssertIsBetween(lab.Ball, platform, step);
            Assert.True(lab.Ball.Velocity.Length() <= (2f * speed) + 0.5f, $"Step {step}: the ball moves with {lab.Ball.Velocity}.");
        }

        // The wall is at 2, and there is just enough room left for the ball.
        Assert.Equal(0.5f, platform.Position.X, 0.01f);
        Assert.Equal(0f, platform.MovedShare);
        Assert.True(lab.Ball.Velocity.Length() < 0.01f, $"The ball moves with {lab.Ball.Velocity}.");

        for (int step = 0; step < 60; step++)
        {
            MoveOn(platform, -Lab.StepSeconds);
            lab.Run(1);
            AssertIsBetween(lab.Ball, platform, step);
            Assert.Equal(1f, platform.MovedShare);
            Assert.True(lab.Ball.Velocity.Length() < 1.1f, $"Step {step}: the ball moves with {lab.Ball.Velocity}.");
        }
    }

    [Fact]
    public void APlatformThatComesDownWaitsAboveABall()
    {
        SurfaceMaterial material = Ground.CreateMaterial(rollingResistance: 0.05f);
        Lab lab = new(Ground.CreateFlat(20f, 4, material), new Vector3(0.2f, Lab.Radius, 0.3f));
        MovingSurface platform = new(Ground.CreateBox(new Vector3(4f, 0.5f, 4f), 2, material), new Vector3(0f, 3f, 0f));
        lab.World.Add(platform);
        float goal = 3f;

        for (int step = 0; step < 240; step++)
        {
            platform.MoveTo(new Vector3(0f, goal - 0.02f, 0f));
            lab.Run(1);
            goal -= 0.02f * platform.MovedShare;
            Assert.True(lab.Ball.Position.Y > Lab.Radius - DeepestOverlap, $"Step {step}: the ball is at {lab.Ball.Position}.");
            Assert.True(platform.Position.Y - 0.25f > lab.Ball.Position.Y + Lab.Radius - DeepestOverlap, $"Step {step}: the ball overlaps the platform.");
        }

        Assert.Equal(1.25f, platform.Position.Y, 0.01f);

        // The player can still roll out of there.
        lab.Ball.Push = new Vector3(10f, 0f, 0f);
        lab.Run(120);
        Assert.True(lab.Ball.Position.X > 3f, $"The ball is still at {lab.Ball.Position}.");
    }

    /// <summary>A platform that waits for one ball must not shake off another one that lies on it.</summary>
    [Fact]
    public void ABallOnAPlatformThatHasToWaitKeepsItsPlace()
    {
        SurfaceMaterial material = Ground.CreateMaterial(rollingResistance: 0.05f);
        Lab lab = CreateLabWithWall(material, new Vector3(0f, Lab.Radius, 0f));
        MovingSurface platform = new(Ground.CreateBox(new Vector3(2f, 1f, 6f), 2, material), new Vector3(-3f, 0.5f, 0f));
        lab.World.Add(platform);
        Ball passenger = new(Lab.Radius, Lab.HighestSpeed);
        passenger.Place(new Vector3(-3.2f, 1f + Lab.Radius, 0.5f));
        lab.World.Add(passenger);

        for (int step = 0; step < 900; step++)
        {
            // It is slow enough for the friction to hold its passenger when it stops at once.
            MoveOn(platform, Math.Min(step * 0.001f, 0.004f));
            lab.Run(1);
            float place = passenger.Position.X - platform.Position.X;
            Assert.True(Math.Abs(place + 0.2f) < 0.25f, $"Step {step}: the passenger is at {place} on the platform.");
        }

        Assert.Equal(0f, platform.MovedShare);
        Assert.True(passenger.Velocity.Length() < 0.01f, $"The passenger still moves with {passenger.Velocity}.");
    }

    [Fact]
    public void ARowOfBallsStopsAPlatformToo()
    {
        SurfaceMaterial material = Ground.CreateMaterial(rollingResistance: 0.05f);
        Lab lab = CreateLabWithWall(material, new Vector3(-1f, Lab.Radius, 0f));

        foreach (float x in new[] { 0.1f, 1.2f })
        {
            Ball ball = new(Lab.Radius, Lab.HighestSpeed);
            ball.Place(new Vector3(x, Lab.Radius, 0f));
            lab.World.Add(ball);
        }

        MovingSurface platform = new(Ground.CreateBox(new Vector3(1f, 2f, 6f), 2, material), new Vector3(-4f, 1f, 0f));
        lab.World.Add(platform);

        for (int step = 0; step < 300; step++)
        {
            MoveOn(platform, 0.03f);
            lab.Run(1);

            for (int index = 0; index < lab.World.Balls.Count; index++)
            {
                AssertIsBetween(lab.World.Balls[index], platform, step);
                float gap = index == 0 ? 1f : Vector3.Distance(lab.World.Balls[index].Position, lab.World.Balls[index - 1].Position);
                Assert.True(gap > 1f - DeepestOverlap, $"Step {step}: ball {index} overlaps another one.");
            }
        }

        // Three balls that touch each other fit between the wall and the platform.
        Assert.InRange(platform.Position.X, -1.51f, -1f);
        Assert.Equal(0f, platform.MovedShare);
    }

    /// <summary>
    /// Platforms of all shapes come from everywhere, slowly and fast, while balls lie or roll beside walls and in corners. Most
    /// of these squeezes are not straight, so the balls can slip out, and must not become much faster than what pushes them.
    /// </summary>
    [Fact]
    public void NoSqueezeEverEndsInAnImpossiblePlaceOrSpeed()
    {
        int waits = 0;

        Parallel.For(0, 600, run =>
        {
            Random random = new(run);

            // A ball that bounces to and fro between a wall and a platform that comes closer really gets faster with each bounce,
            // up to the speed of the platform divided by (1 - bounciness).
            float bounciness = random.NextSingle() * 0.7f;
            SurfaceMaterial material = Ground.CreateMaterial(random.NextSingle(), random.NextSingle() * 0.1f, bounciness);
            Surface corner = CreateCorner(material);
            TriangleGeometry cornerGeometry = new(corner);
            Vector3 size = new(0.1f + (random.NextSingle() * 3f), 0.1f + (random.NextSingle() * 2f), 0.1f + (random.NextSingle() * 3f));
            Surface shape = Ground.CreateBox(size, 1, material);
            TriangleGeometry shapeGeometry = new(shape);
            PhysicsWorld world = new()
            {
                Gravity = new Vector3(0f, -Lab.Gravity, 0f), BallBounciness = random.NextSingle(), BallFriction = random.NextSingle(),
            };
            world.Add(corner);

            for (int index = 0; index <= run % 3; index++)
            {
                Ball ball = new(0.3f + (random.NextSingle() * 0.4f), Lab.HighestSpeed);
                ball.Place(new Vector3(-0.75f - (index * 1.5f), ball.Radius + 0.001f, -0.75f - (random.NextSingle() * 2f)));
                world.Add(ball);
            }

            Vector3 goal = new(-0.5f - (random.NextSingle() * 2f), random.NextSingle() * 1.5f, -0.5f - (random.NextSingle() * 2f));
            Vector3 way = goal - new Vector3(-7f, 0.2f + (random.NextSingle() * 5f), -7f * random.NextSingle());
            float speed = 0.5f + (random.NextSingle() * 7.5f);
            MovingSurface platform = new(shape, goal - way);
            world.Add(platform);
            float share = 0f;

            for (int step = 0; step < 240; step++)
            {
                // To the goal and back again.
                float nextShare = share + (speed * Lab.StepSeconds / way.Length());
                platform.MoveTo(goal - (way * Math.Abs(1f - nextShare)));
                world.Step(Lab.StepSeconds);
                share += (nextShare - share) * platform.MovedShare;

                if (platform.MovedShare < 1f)
                {
                    Interlocked.Increment(ref waits);
                }

                foreach (Ball ball in world.Balls)
                {
                    string name = $"Run {run}, step {step}: the ball at {ball.Position}";
                    float toCorner = cornerGeometry.GetDistance(ball.Position);
                    float toPlatform = shapeGeometry.GetDistance(ball.Position - platform.Position);
                    Assert.True(toCorner >= ball.Radius - 0.005f, $"{name} with radius {ball.Radius} is only {toCorner} from the walls.");
                    Assert.True(toPlatform >= ball.Radius - 0.005f, $"{name} with radius {ball.Radius} is only {toPlatform} from the platform.");
                    Assert.True(ball.Velocity.Length() < (4f * speed) + 5f, $"{name} moves with {ball.Velocity}, and the platform with {speed}.");
                }
            }
        });

        Assert.True(waits > 400, $"The platforms waited only {waits} times, so there were few real squeezes.");
    }

    private static void MoveOn(MovingSurface platform, float way)
    {
        platform.MoveTo(platform.Position + new Vector3(way, 0f, 0f));
    }

    private static void AssertIsBetween(Ball ball, MovingSurface platform, int step)
    {
        Assert.True(ball.Position.X < 1.5f + DeepestOverlap, $"Step {step}: the ball at {ball.Position} is inside the wall.");
        Assert.True(ball.Position.Y > Lab.Radius - DeepestOverlap, $"Step {step}: the ball at {ball.Position} is inside the ground.");
        float front = platform.Position.X + (platform.Shape.Triangles.ToArray().Max(triangle => (float)triangle.Bounds.Highest.X));
        Assert.True(
            ball.Position.X - ball.Radius > front - DeepestOverlap, $"Step {step}: the ball at {ball.Position} is inside the platform at {platform.Position}.");
    }

    /// <summary>A flat ground, and a wall whose front is at 2.</summary>
    private static Lab CreateLabWithWall(SurfaceMaterial material, Vector3 ballPosition)
    {
        SurfaceBuilder builder = new();
        Ground.AddBox(builder, new Vector3(0f, -1f, 0f), new Vector3(60f, 2f, 60f), 4, material);
        Ground.AddBox(builder, new Vector3(3f, 2f, 0f), new Vector3(2f, 6f, 60f), 4, material);
        return new Lab(builder.Build(), ballPosition);
    }

    /// <summary>A ground and two walls that meet at the middle of the world. The room is where X and Z are below 0.</summary>
    private static Surface CreateCorner(SurfaceMaterial material)
    {
        SurfaceBuilder builder = new();
        Ground.AddBox(builder, new Vector3(0f, -1f, 0f), new Vector3(80f, 2f, 80f), 4, material);
        Ground.AddBox(builder, new Vector3(1f, 10f, 0f), new Vector3(2f, 24f, 80f), 4, material);
        Ground.AddBox(builder, new Vector3(0f, 10f, 1f), new Vector3(80f, 24f, 2f), 4, material);
        return builder.Build();
    }
}
