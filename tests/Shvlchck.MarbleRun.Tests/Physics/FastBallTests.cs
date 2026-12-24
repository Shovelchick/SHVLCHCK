using System.Numerics;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.MarbleRun.Tests.Physics;

/// <summary>A fast ball must not fly through anything, however thin it is.</summary>
public sealed class FastBallTests
{
    /// <summary>Far thinner than anything in a course.</summary>
    private const float ThinnestPart = 0.001f;

    private static readonly SurfaceMaterial Dull = Ground.CreateMaterial();
    private static readonly SurfaceMaterial Bouncy = Ground.CreateMaterial(bounciness: 0.9f);

    /// <summary>At 400 units per second, a ball flies more than 13 times its own radius in a single step.</summary>
    [Theory]
    [InlineData(0.5f, 40f)]
    [InlineData(0.5f, 400f)]
    [InlineData(0.1f, 40f)]
    [InlineData(2f, 100f)]
    public void ABallNeverPassesThroughAThinFloor(float radius, float speed)
    {
        Surface[] floors =
        [
            Ground.CreateFlat(30f, 7, Dull),
            Ground.CreateFlat(30f, 7, Bouncy),
            Ground.CreateBox(new Vector3(60f, ThinnestPart, 60f), 5, Dull),
        ];

        foreach (Surface floor in floors)
        {
            foreach (Vector3 direction in CreateDirections())
            {
                Vector3 target = new(direction.X * 1.3f, 0f, direction.Z * 0.7f);
                Lab lab = new(floor, target - (direction * ((radius * 1.1f / -direction.Y) + 1f)), radius, speed);
                lab.Ball.Velocity = direction * speed;

                lab.Run(30, () => Assert.True(
                    lab.Ball.Position.Y >= radius - 0.001f || IsBeside(lab.Ball.Position, 30f),
                    $"The ball that flew in the direction {direction} is at {lab.Ball.Position}."));
            }
        }
    }

    [Theory]
    [InlineData(40f)]
    [InlineData(400f)]
    public void ABallNeverPassesThroughAThinWall(float speed)
    {
        foreach (SurfaceMaterial material in new[] { Dull, Bouncy })
        {
            SurfaceBuilder builder = new();
            Ground.AddBox(builder, Vector3.Zero, new Vector3(ThinnestPart, 60f, 60f), 5, material);
            Surface wall = builder.Build();

            foreach (Vector3 downward in CreateDirections())
            {
                Vector3 direction = new(-downward.Y, downward.X, downward.Z);
                Lab lab = new(wall, -direction * ((Lab.Radius * 1.1f / direction.X) + 1f), highestSpeed: speed);
                lab.Ball.Velocity = direction * speed;

                lab.Run(30, () => Assert.True(
                    lab.Ball.Position.X <= -Lab.Radius + 0.001f || IsBeside(lab.Ball.Position, 30f),
                    $"The ball that flew in the direction {direction} is at {lab.Ball.Position}."));
            }
        }
    }

    /// <summary>The ball hits a small plate from every side, and also its edges and corners. It must never overlap the plate.</summary>
    [Fact]
    public void ABallNeverOverlapsAThinPlate()
    {
        Surface plate = Ground.CreateBox(new Vector3(2f, ThinnestPart, 1.4f), 2, Dull);
        TriangleGeometry geometry = new(plate);
        Random random = new(7);

        for (int shot = 0; shot < 3000; shot++)
        {
            Vector3 target = new((random.NextSingle() * 2f) - 1f, 0f, (random.NextSingle() * 1.4f) - 0.7f);
            Vector3 direction = CreateRandomDirection(random);
            Lab lab = new(plate, target - (direction * 3f));
            lab.Ball.Velocity = direction * Lab.HighestSpeed;
            float side = MathF.Sign(-direction.Y);

            lab.Run(8, () =>
            {
                Vector3 position = lab.Ball.Position;
                Assert.True(geometry.GetDistance(position) >= Lab.Radius - 0.001f, $"Shot {shot}: the ball at {position} overlaps the plate.");
                Assert.True(
                    Math.Abs(position.X) > 1f || Math.Abs(position.Z) > 0.7f || MathF.Sign(position.Y) == side,
                    $"Shot {shot}: the ball at {position} went through the plate.");
            });
        }
    }

    /// <summary>Where a floor and two walls meet, all three have to stop the ball at once.</summary>
    [Theory]
    [InlineData(40f)]
    [InlineData(400f)]
    public void ABallNeverLeavesAClosedRoom(float speed)
    {
        const float HalfSize = 3f;
        Surface room = CreateRoom(HalfSize);
        Random random = new(11);

        for (int shot = 0; shot < 200; shot++)
        {
            Lab lab = new(room, new Vector3(0.1f, 0.2f, -0.3f), highestSpeed: speed);
            lab.Ball.Velocity = CreateRandomDirection(random) * speed;
            lab.Ball.Push = CreateRandomDirection(random) * 100f;

            lab.Run(90, () =>
            {
                Vector3 distance = Vector3.Abs(lab.Ball.Position);
                float farthest = Math.Max(distance.X, Math.Max(distance.Y, distance.Z));
                Assert.True(farthest <= HalfSize - Lab.Radius + 0.001f, $"Shot {shot}: the ball is at {lab.Ball.Position}.");
            });
        }
    }

    /// <summary>A ball that touches the ground in the middle of a step still goes the whole way of that step.</summary>
    [Fact]
    public void AFastBallLosesNoTimeWhenItLands()
    {
        Lab landing = new(Ground.CreateFlat(60f, 40, Ground.Frictionless), new Vector3(-20f, 0.7f, 0f));
        landing.Ball.Velocity = new Vector3(Lab.HighestSpeed * 0.9f, -3f, 0f);

        landing.Run(60);

        Assert.Equal(-20f + (Lab.HighestSpeed * 0.9f), landing.Ball.Position.X, 0.001f);
        Assert.Equal(Lab.Radius, landing.Ball.Position.Y, 0.00001f);
    }

    [Fact]
    public void ABallNeverGetsFasterThanItsHighestSpeed()
    {
        Lab lab = new(Ground.CreateFlat(1f, 1, Dull), new Vector3(0f, 50f, 0f), highestSpeed: 12f);
        lab.Ball.Push = new Vector3(5f, -30f, 9f);

        lab.Run(300, () => Assert.True(lab.Ball.Velocity.Length() <= 12.00001f));

        Assert.Equal(12f, lab.Ball.Velocity.Length(), 0.0001f);
    }

    private static bool IsBeside(Vector3 position, float halfSize)
    {
        return Math.Abs(position.X) > halfSize || Math.Abs(position.Y) > halfSize || Math.Abs(position.Z) > halfSize;
    }

    /// <summary>All of them go down, from almost level to straight down, and to all sides.</summary>
    private static IEnumerable<Vector3> CreateDirections()
    {
        foreach (float degreesDown in new[] { 2f, 5f, 15f, 30f, 45f, 60f, 75f, 89f, 90f })
        {
            for (float degreesAround = 0f; degreesAround < 360f; degreesAround += 22.5f)
            {
                (float down, float level) = MathF.SinCos(float.DegreesToRadians(degreesDown));
                (float sine, float cosine) = MathF.SinCos(float.DegreesToRadians(degreesAround));
                yield return new Vector3(level * cosine, -down, level * sine);
            }
        }
    }

    private static Vector3 CreateRandomDirection(Random random)
    {
        Vector3 direction;

        do
        {
            direction = new Vector3(random.NextSingle() - 0.5f, random.NextSingle() - 0.5f, random.NextSingle() - 0.5f) * 2f;
        }
        while (direction.Length() is < 0.1f or > 1f || Math.Abs(direction.Y) < 0.01f);

        return Vector3.Normalize(direction);
    }

    /// <summary>A box whose sides face inward.</summary>
    private static Surface CreateRoom(float halfSize)
    {
        SurfaceBuilder builder = new();

        foreach (SurfaceTriangle triangle in Ground.CreateBox(new Vector3(halfSize * 2f), 3, Bouncy).Triangles)
        {
            builder.AddTriangle(
                triangle.First.Start.ToVector3(), triangle.Third.Start.ToVector3(), triangle.Second.Start.ToVector3(), Bouncy);
        }

        return builder.Build();
    }
}
