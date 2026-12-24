using System.Numerics;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.MarbleRun.Tests.Physics;

/// <summary>A ball at rest stays where it is, wherever it lies.</summary>
public sealed class RestTests
{
    /// <summary>
    /// How much rounding may add up to in 20 seconds. The ball would need more than ten years to move by one unit this way.
    /// </summary>
    private const float Rounding = 0.00000001f;

    private static readonly SurfaceMaterial Material = Ground.CreateMaterial(rollingResistance: 0.05f, bounciness: 0.5f);

    private static readonly Dictionary<string, (Vector2[] Outline, Vector2 Place)> Places = new()
    {
        ["on a seam"] = ([new(-5f, 0f), new(0f, 0f), new(5f, 0f)], new(0f, Lab.Radius)),
        ["on top of a crest"] = ([new(-5f, -2f), new(0f, 0f), new(5f, -2f)], new(0f, Lab.Radius)),
        ["at the edge of a cliff"] = ([new(-5f, 0f), new(0f, 0f), new(0.01f, -9f)], new(-0.001f, Lab.Radius)),
        ["just beyond the edge of a cliff"] = ([new(-5f, 0f), new(0f, 0f), new(0.01f, -9f)], new(0.004f, Lab.Radius)),
        ["beside a wall"] = ([new(-5f, 0f), new(0f, 0f), new(0.01f, 9f)], new(-Lab.Radius, Lab.Radius)),
        ["in a valley"] = ([new(-3f, 3f), new(0f, 0f), new(3f, 3f)], new(0f, Lab.Radius * MathF.Sqrt(2f))),
        ["in a very narrow valley"] = ([new(-1f, 9f), new(0f, 0f), new(1f, 9f)], new(0f, Lab.Radius * MathF.Sqrt(82f))),
    };

    public static TheoryData<string> PlaceNames => [.. Places.Keys];

    [Theory]
    [MemberData(nameof(PlaceNames))]
    public void ABallAtRestNeverMoves(string placeName)
    {
        (Vector2[] outline, Vector2 place) = Places[placeName];
        Lab lab = new(Ground.CreateFromOutline(outline, halfWidth: 6f, tilesAcross: 12, Material), new Vector3(place, 1f));
        lab.Run(60);
        Vector3 position = lab.Ball.Position;
        Quaternion rotation = lab.Ball.Rotation;

        lab.Run(1200);

        Assert.Equal(place.X, position.X, 0.001f);
        Assert.Equal(place.Y, position.Y, 0.001f);
        Assert.True(Vector3.Distance(position, lab.Ball.Position) < Rounding, $"The ball moved to {lab.Ball.Position}.");
        Assert.True((rotation - lab.Ball.Rotation).Length() < Rounding, $"The ball turned to {lab.Ball.Rotation}.");
        Assert.True(lab.Ball.Velocity.Length() < Rounding, $"The ball still moves with {lab.Ball.Velocity}.");
        Assert.NotEmpty(lab.Ball.Contacts);
    }

    /// <summary>Whatever a ball did before, it lies still in the end and does not tremble.</summary>
    [Fact]
    public void ABallThatFallsIntoABowlComesToRest()
    {
        float[] lines = Ground.CreateLines(-6f, 6f, 12);
        Surface bowl = Ground.CreateGrid(
            lines, lines, (column, row) => ((lines[column] * lines[column]) + (lines[row] * lines[row])) * 0.1f, Material);

        for (int run = 0; run < 8; run++)
        {
            Lab lab = new(bowl, new Vector3(-3f + (run * 0.8f), 5f, 2f - (run * 0.4f)));
            lab.Run(1200);
            Vector3 position = lab.Ball.Position;

            lab.Run(120);

            Assert.True(Vector3.Distance(position, lab.Ball.Position) < 0.00001f, $"Run {run}: the ball still moves with {lab.Ball.Velocity}.");
        }
    }

    /// <summary>A push presses the ball deep into a narrow valley. When it ends, nothing may shoot the ball out.</summary>
    [Fact]
    public void ABallThatWasPressedIntoANarrowValleyDoesNotJumpOut()
    {
        Vector2[] outline = [new(-1f, 9f), new(0f, 0f), new(1f, 9f)];
        Lab lab = new(Ground.CreateFromOutline(outline, halfWidth: 6f, tilesAcross: 12, Material), new Vector3(0f, 6f, 0f));
        lab.Ball.Push = new Vector3(30f, -500f, 0f);
        lab.Run(60);
        float height = lab.Ball.Position.Y;
        lab.Ball.Push = Vector3.Zero;

        lab.Run(60, () => Assert.Equal(height, lab.Ball.Position.Y, 0.001f));
    }
}
