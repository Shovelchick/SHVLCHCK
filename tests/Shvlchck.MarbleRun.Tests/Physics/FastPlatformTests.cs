using System.Numerics;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.MarbleRun.Tests.Physics;

/// <summary>A fast ball must not pass through a platform, however thin it is and wherever it moves.</summary>
public sealed class FastPlatformTests
{
    /// <summary>Far thinner than a course file allows.</summary>
    private const float Thinnest = 0.001f;

    private const float HalfSize = 30f;

    /// <summary>The platform stands still, moves toward the ball, flees from it, or slides sideways.</summary>
    [Theory]
    [InlineData(40f, 0f, 0f)]
    [InlineData(40f, 0f, 40f)]
    [InlineData(40f, 0f, -30f)]
    [InlineData(40f, 25f, 10f)]
    [InlineData(400f, 0f, 200f)]
    [InlineData(0.01f, 0f, 40f)]
    public void ABallNeverPassesThroughAThinPlatform(float ballSpeed, float platformSpeedX, float platformSpeedY)
    {
        Vector3 platformVelocity = new(platformSpeedX, platformSpeedY, 0f);
        Surface[] shapes =
        [
            Ground.CreateBox(new Vector3(2f * HalfSize, Thinnest, 2f * HalfSize), 4, Ground.CreateMaterial()),
            Ground.CreateBox(new Vector3(2f * HalfSize, Thinnest, 2f * HalfSize), 4, Ground.CreateMaterial(bounciness: 0.9f)),
        ];

        Parallel.ForEach(CreateDirections(), direction =>
        {
            foreach (Surface shape in shapes)
            {
                MovingSurface platform = new(shape, Vector3.Zero);
                PhysicsWorld world = new() { Gravity = new Vector3(0f, -Lab.Gravity, 0f) };
                Ball ball = new(Lab.Radius, Math.Max(400f, ballSpeed));
                ball.Place(new Vector3(0f, 3.1f, 0f) - (direction * 0.3f));
                ball.Velocity = direction * ballSpeed;
                world.Add(platform);
                world.Add(ball);
                bool hasTouched = false;

                for (int step = 1; step <= 60; step++)
                {
                    platform.MoveTo(platformVelocity * (step * Lab.StepSeconds));
                    world.Step(Lab.StepSeconds);
                    hasTouched |= ball.Contacts.Count > 0;
                    Vector3 place = ball.Position - platform.Position;
                    Assert.True(
                        place.Y >= Lab.Radius - 0.001f || Math.Max(Math.Abs(place.X), Math.Abs(place.Z)) > HalfSize,
                        $"Direction {direction}, step {step}: the ball is at {place} from the platform.");
                }

                Assert.True(hasTouched || direction.Y > -0.6f || platformSpeedY < 0f, "The ball never touched the platform.");
            }
        });
    }

    /// <summary>A small platform is also hit at its sides, edges and corners. The ball may never overlap it.</summary>
    [Fact]
    public void ABallNeverOverlapsASmallPlatformThatMovesTowardIt()
    {
        Surface shape = Ground.CreateBox(new Vector3(2f, Thinnest, 1.4f), 2, Ground.CreateMaterial(bounciness: 0.3f));
        TriangleGeometry geometry = new(shape);

        Parallel.For(0, 3000, shot =>
        {
            Random random = new(shot);
            Vector3 platformDirection = CreateRandomDirection(random);
            Vector3 ballDirection = CreateRandomDirection(random);
            Vector3 aim = new((random.NextSingle() * 2f) - 1f, 0f, (random.NextSingle() * 1.4f) - 0.7f);
            MovingSurface platform = new(shape, -platformDirection * 2f);
            PhysicsWorld world = new();
            Ball ball = new(Lab.Radius, Lab.HighestSpeed);

            // Both reach the middle of the world after a twentieth of a second.
            ball.Place(aim - (ballDirection * 2f));

            if (geometry.GetDistance(ball.Position - platform.Position) < Lab.Radius + 0.01f)
            {
                return;
            }

            ball.Velocity = ballDirection * Lab.HighestSpeed;
            world.Add(platform);
            world.Add(ball);

            for (int step = 1; step <= 8; step++)
            {
                platform.MoveTo(platformDirection * ((step * Lab.HighestSpeed * Lab.StepSeconds) - 2f));
                world.Step(Lab.StepSeconds);
                Vector3 place = ball.Position - platform.Position;
                Assert.True(
                    geometry.GetDistance(place) >= Lab.Radius - 0.001f,
                    $"Shot {shot}, step {step}: the ball is only {geometry.GetDistance(place)} from the platform.");
            }
        });
    }

    /// <summary>All of them go down, from almost level to straight down, and to all sides.</summary>
    private static IEnumerable<Vector3> CreateDirections()
    {
        foreach (float degreesDown in new[] { 5f, 30f, 60f, 85f, 90f })
        {
            for (float degreesAround = 0f; degreesAround < 360f; degreesAround += 30f)
            {
                (float down, float level) = MathF.SinCos(float.DegreesToRadians(degreesDown));
                (float sine, float cosine) = MathF.SinCos(float.DegreesToRadians(degreesAround));
                yield return new Vector3(level * cosine, -down, level * sine);
            }
        }
    }

    private static Vector3 CreateRandomDirection(Random random)
    {
        return Vector3.Normalize(new Vector3(random.NextSingle() - 0.5f, random.NextSingle() - 0.5f, random.NextSingle() - 0.5f));
    }
}
