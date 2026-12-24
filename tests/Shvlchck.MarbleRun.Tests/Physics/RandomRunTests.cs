using System.Numerics;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.MarbleRun.Tests.Physics;

/// <summary>Thousands of short runs over random grounds find what nobody thought of.</summary>
public sealed class RandomRunTests
{
    private const int GroundCount = 200;
    private const int RunsPerGround = 20;
    private const int StepsPerRun = 90;

    /// <summary>
    /// How far a ball may be inside a surface, for a radius of 0.5. It happens only for a moment, when something presses the ball
    /// hard into a narrow place between several surfaces. Nobody can see so little.
    /// </summary>
    private const float DeepestOverlap = 0.005f;

    [Fact]
    public void NoRunEverEndsUpInAnImpossiblePlace()
    {
        Parallel.For(0, GroundCount, groundNumber =>
        {
            Random random = new(groundNumber);
            Surface ground = CreateRandomGround(random);
            TriangleGeometry geometry = new(ground);

            for (int run = 0; run < RunsPerGround; run++)
            {
                Lab lab = CreateRandomLab(ground, random);
                string name = $"Ground {groundNumber}, run {run}";

                for (int step = 0; step < StepsPerRun; step++)
                {
                    if (step % 15 == 0)
                    {
                        lab.Ball.Push = CreateRandomVector(random, 40f);
                    }

                    lab.Run(1);
                    AssertIsPossible(lab.Ball, geometry, $"{name}, step {step}");
                }
            }
        });
    }

    /// <summary>Nothing pushes the ball here, so everything it does has to come from its height and its speed at the start.</summary>
    [Fact]
    public void NoRunEverGainsEnergyFromNothing()
    {
        Parallel.For(0, GroundCount, groundNumber =>
        {
            Random random = new(groundNumber);
            Surface ground = CreateRandomGround(random);

            for (int run = 0; run < RunsPerGround; run++)
            {
                Lab lab = CreateRandomLab(ground, random);
                float energy = lab.Energy;

                for (int step = 0; step < StepsPerRun; step++)
                {
                    lab.Run(1);
                    Assert.True(
                        lab.Energy <= energy + 0.01f,
                        $"Ground {groundNumber}, run {run}, step {step}: the energy rose from {energy} to {lab.Energy}.");
                    energy = lab.Energy;
                }
            }
        });
    }

    private static void AssertIsPossible(Ball ball, TriangleGeometry geometry, string name)
    {
        Vector3 position = ball.Position;
        Assert.True(float.IsFinite(position.LengthSquared()) && float.IsFinite(ball.Spin.LengthSquared()), $"{name}: a number got lost.");
        Assert.True(ball.Velocity.Length() <= Lab.HighestSpeed + 0.0001f, $"{name}: the speed is {ball.Velocity.Length()}.");
        Assert.Equal(1f, ball.Rotation.Length(), 0.00001f);
        Assert.False(geometry.IsBelowGround(position), $"{name}: the ball at {position} is below the ground.");
        float distance = geometry.GetDistance(position);
        Assert.True(distance >= ball.Radius - DeepestOverlap, $"{name}: the ball at {position} is only {distance} from the ground.");
    }

    private static Lab CreateRandomLab(Surface ground, Random random)
    {
        Vector3 start = new((random.NextSingle() - 0.5f) * 8f, 9f, (random.NextSingle() - 0.5f) * 8f);
        Lab lab = new(ground, start);
        lab.Ball.Velocity = CreateRandomVector(random, Lab.HighestSpeed);
        lab.Ball.Spin = CreateRandomVector(random, 60f);
        return lab;
    }

    /// <summary>Hills and holes, from gentle to very steep, with some boxes that stick out of them and high walls all around.</summary>
    private static Surface CreateRandomGround(Random random)
    {
        const int Tiles = 12;
        float steepness = random.NextSingle() * 3f;
        SurfaceMaterial material = Ground.CreateMaterial(random.NextSingle(), random.NextSingle() * 0.2f, random.NextSingle());
        float[] heights = [.. Enumerable.Range(0, (Tiles + 1) * (Tiles + 1)).Select(_ => (random.NextSingle() - 0.5f) * steepness)];
        float[] lines = Ground.CreateLines(-7f, 7f, Tiles);
        SurfaceBuilder builder = new();
        Ground.AddGrid(builder, lines, lines, (column, row) => heights[(column * (Tiles + 1)) + row], material);

        foreach (Vector3 side in new[] { Vector3.UnitX, -Vector3.UnitX, Vector3.UnitZ, -Vector3.UnitZ })
        {
            Ground.AddBox(builder, (side * 7f) + new Vector3(0f, 25f, 0f), new Vector3(1f, 60f, 1f) + (Vector3.Abs(new(side.Z, 0f, side.X)) * 14f), 2, material);
        }

        for (int box = random.Next(5); box > 0; box--)
        {
            Vector3 center = new((random.NextSingle() - 0.5f) * 12f, -2f, (random.NextSingle() - 0.5f) * 12f);
            Vector3 size = new(0.05f + (random.NextSingle() * 3f), 3f + (random.NextSingle() * 6f), 0.05f + (random.NextSingle() * 3f));
            Ground.AddBox(builder, center, size, 1 + random.Next(3), material);
        }

        return builder.Build();
    }

    private static Vector3 CreateRandomVector(Random random, float longest)
    {
        Vector3 vector = new(random.NextSingle() - 0.5f, random.NextSingle() - 0.5f, random.NextSingle() - 0.5f);
        return vector * (longest * 2f / MathF.Sqrt(3f));
    }
}
