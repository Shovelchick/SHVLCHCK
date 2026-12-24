using System.Numerics;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.MarbleRun.Tests.Physics;

/// <summary>A ball must not feel the seams between the triangles of a surface, only its shape.</summary>
public sealed class SeamTests
{
    private static readonly SurfaceMaterial Material = Ground.CreateMaterial(friction: 0.8f, rollingResistance: 0.03f, bounciness: 0.5f);

    /// <summary>Made only once, because connecting so many triangles takes longer than the tests.</summary>
    private static readonly Surface ManyTiles = Ground.CreateFlat(48f, 96, Material);

    /// <summary>Along the tiles, diagonally through their corners, and in directions that meet the seams at other angles.</summary>
    public static TheoryData<float, float, float> HeadingsOffsetsAndSpeeds()
    {
        TheoryData<float, float, float> data = [];

        foreach (float degrees in new[] { 0f, 26.565f, 45f, 71f, 90f, 135f, 180f, 225f, 300f })
        {
            foreach (float offset in new[] { 0f, 0.13f })
            {
                foreach (float speed in new[] { 0.7f, 6f, 40f })
                {
                    data.Add(degrees, offset, speed);
                }
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(HeadingsOffsetsAndSpeeds))]
    public void ABallRollsOverSeamsExactlyAsOnOneLargeTile(float degrees, float offset, float speed)
    {
        Vector3 start = new(offset, Lab.Radius, offset / 2f);
        Lab many = new(ManyTiles, start);
        Lab one = new(CreateOneTriangle(), start);
        Vector3 velocity = CreateHeading(degrees) * speed;
        many.Roll(velocity, Vector3.UnitY);
        one.Roll(velocity, Vector3.UnitY);

        for (int step = 0; step < 60; step++)
        {
            many.Run(1);
            one.Run(1);

            Assert.Equal(Lab.Radius, many.Ball.Position.Y, 0.000001f);
            AssertSame(one.Ball.Position, many.Ball.Position, 0.00001f);
            AssertSame(one.Ball.Velocity, many.Ball.Velocity, 0.00001f);
            AssertSame(one.Ball.Spin, many.Ball.Spin, 0.00001f);
        }

        AssertSame(CreateHeading(degrees), Vector3.Normalize(many.Ball.Velocity), 0.00001f);
    }

    /// <summary>The same on a slope, where the corners of the tiles are rounded and the tiles are not perfectly flat to each other.</summary>
    [Theory]
    [InlineData(0f)]
    [InlineData(45f)]
    [InlineData(90f)]
    [InlineData(200f)]
    public void ABallRollsOverSeamsOfASlopeAsOnOneLargeTile(float degrees)
    {
        Vector2[] outline = [new(-31.3f, 7.1f), new(31.3f, -7.1f)];
        Lab many = CreateLab(Ground.Divide(outline, 77), 77);
        Lab one = CreateLab(outline, 1);

        for (int step = 0; step < 90; step++)
        {
            many.Run(1);
            one.Run(1);
            AssertSame(one.Ball.Position, many.Ball.Position, 0.0001f);
            AssertSame(one.Ball.Velocity, many.Ball.Velocity, 0.0001f);
        }

        Lab CreateLab(Vector2[] points, int tilesAcross)
        {
            Vector3 normal = Vector3.Normalize(new Vector3(7.1f, 31.3f, 0f));
            Lab lab = new(Ground.CreateFromOutline(points, 31.3f, tilesAcross, Material), normal * Lab.Radius);
            Vector3 heading = CreateHeading(degrees);
            lab.Roll((heading - (normal * Vector3.Dot(heading, normal))) * 6f, normal);
            return lab;
        }
    }

    public static TheoryData<string, float, float> ShapesHeadingsAndSpeeds()
    {
        TheoryData<string, float, float> data = [];

        foreach (string shape in Shapes.Keys)
        {
            foreach (float degrees in new[] { 0f, 13f, 45f, 90f, 180f, 211f })
            {
                foreach (float speed in new[] { 1f, 8f, 25f })
                {
                    data.Add(shape, degrees, speed);
                }
            }
        }

        return data;
    }

    /// <summary>
    /// Every push must point straight away from a triangle that the ball touches, or between the directions of several ones that
    /// meet there. A push in any other direction comes from a seam or from the wrong side of an edge.
    /// </summary>
    [Theory]
    [MemberData(nameof(ShapesHeadingsAndSpeeds))]
    public void NoPushPointsOutsideTheSurfacesUnderTheBall(string shape, float degrees, float speed)
    {
        (Surface surface, TriangleGeometry geometry) = Shapes[shape].Value;
        Lab lab = new(surface, new Vector3(-4f, 5f, 0.2f));
        int pushes = 0;
        lab.Run(60, CheckPushes);
        lab.Ball.Velocity = CreateHeading(degrees) * speed;
        lab.Run(120, CheckPushes);

        Assert.True(pushes > 0, "The ball never touched anything, so this shows nothing.");

        void CheckPushes()
        {
            foreach (Contact contact in lab.Ball.Contacts)
            {
                pushes++;
                Assert.True(
                    geometry.CanPush(contact.Place, contact.Normal),
                    $"The push {contact.Normal} at {contact.Place} belongs to no surface there. The ball is at {lab.Ball.Position}.");
            }
        }
    }

    /// <summary>A wall that is made of tiles does not slow down a ball that rolls along it, any more than a single one does.</summary>
    [Fact]
    public void ABallRollsAlongAWallOfTilesAsAlongOneLargeWall()
    {
        Lab many = CreateLab(tiles: 80);
        Lab one = CreateLab(tiles: 1);

        for (int step = 0; step < 120; step++)
        {
            many.Run(1);
            one.Run(1);
            AssertSame(one.Ball.Position, many.Ball.Position, 0.0001f);
            AssertSame(one.Ball.Velocity, many.Ball.Velocity, 0.0001f);
        }

        Assert.True(many.Ball.Position.Z < -4f, "The ball did not get far.");
        Assert.Contains(many.Ball.Contacts, contact => contact.Normal.X > 0.99f);

        Lab CreateLab(int tiles)
        {
            Vector2[] outline = Ground.Divide([new(0f, 5f), new(0.0001f, 0f), new(20f, 0f)], tiles);
            Lab lab = new(Ground.CreateFromOutline(outline, halfWidth: 20f, tiles, Material), new Vector3(Lab.Radius + 0.001f, Lab.Radius, 0f));
            lab.Ball.Push = new Vector3(-8f, 0f, -5f);
            return lab;
        }
    }

    [Fact]
    public void ABallOnASeamPushesAsItDoesBesideIt()
    {
        Lab onCorner = new(Ground.CreateFlat(4f, 8, Material), new Vector3(1f, Lab.Radius, 1f));
        Lab besideSeams = new(Ground.CreateFlat(4f, 8, Material), new Vector3(0.7f, Lab.Radius, 0.6f));

        onCorner.Run(1);
        besideSeams.Run(1);

        Assert.All(onCorner.Ball.Contacts, contact => Assert.Equal(Vector3.UnitY, contact.Normal));
        Assert.Equal(
            besideSeams.Ball.Contacts.Sum(contact => contact.Strength), onCorner.Ball.Contacts.Sum(contact => contact.Strength), 0.00001f);
    }

    /// <summary>
    /// All of them are divided into small tiles, so that the ball crosses many seams. The outline of most goes along X, so a
    /// heading of 0 degrees crosses the bends and 90 degrees goes along them.
    /// </summary>
    private static readonly Dictionary<string, Lazy<(Surface Surface, TriangleGeometry Geometry)>> Shapes = new()
    {
        ["flat"] = CreateShape(() => Ground.CreateFlat(30f, 60, Material)),
        ["crest"] = CreateShape(() => CreateOutline(new(-30f, 0f), new(-6f, 0f), new(0f, 2f), new(6f, 0f), new(30f, 0f))),
        ["gentle crest"] = CreateShape(() => CreateOutline(new(-30f, 0f), new(0f, 0.5f), new(30f, 0f))),
        ["valley"] = CreateShape(() => CreateOutline(new(-30f, 6f), new(0f, 0f), new(30f, 6f))),
        ["steep valley"] = CreateShape(() => CreateOutline(new(-7f, 6f), new(0f, 0f), new(7f, 6f))),
        ["bumps"] = CreateShape(() => CreateOutline([.. Enumerable.Range(-40, 81).Select(point => new Vector2(point * 0.7f, 0.12f * (point & 1)))])),
        ["wall"] = CreateShape(() => CreateOutline(new(-30f, 0f), new(0f, 0f), new(0.001f, 6f), new(30f, 6f))),
        ["step"] = CreateShape(() => CreateOutline(new(-30f, 0f), new(0f, 0f), new(0.001f, 0.2f), new(30f, 0.2f))),
        ["cliff"] = CreateShape(() => CreateOutline(new(-30f, 0f), new(0f, 0f), new(0.001f, -8f), new(30f, -8f))),
        ["end of the ground"] = CreateShape(() => Ground.CreateFlat(6f, 12, Material)),
        ["box"] = CreateShape(() => Ground.CreateBox(new Vector3(11f, 1f, 7f), 6, Material)),
    };

    private static Lazy<(Surface Surface, TriangleGeometry Geometry)> CreateShape(Func<Surface> create)
    {
        return new(() =>
        {
            Surface surface = create();
            return (surface, new TriangleGeometry(surface));
        });
    }

    private static Surface CreateOutline(params Vector2[] outline)
    {
        return Ground.CreateFromOutline(Ground.Divide(outline, 3), halfWidth: 30f, tilesAcross: 40, Material);
    }

    private static Surface CreateOneTriangle()
    {
        SurfaceBuilder builder = new();
        builder.AddTriangle(new Vector3(-300f, 0f, 300f), new Vector3(300f, 0f, 300f), new Vector3(0f, 0f, -300f), Material);
        return builder.Build();
    }

    private static Vector3 CreateHeading(float degrees)
    {
        (float sine, float cosine) = MathF.SinCos(float.DegreesToRadians(degrees));
        return new Vector3(cosine, 0f, -sine);
    }

    private static void AssertSame(Vector3 expected, Vector3 actual, float tolerance)
    {
        Assert.True(Vector3.Distance(expected, actual) <= tolerance, $"Expected {expected}, but it is {actual}.");
    }
}
