using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.MarbleRun.Tests.Courses;

public sealed class CourseTests
{
    [Fact]
    public void ANumberIsFlatGroundAndADotIsAGap()
    {
        Course course = CourseFiles.Create("0 2 .").Build();

        Assert.Equal(0f, FindGround(course, 1f, 1f));
        Assert.Equal(2f, FindGround(course, 3f, 1f));
        Assert.Null(FindGround(course, 5f, 1f));
        Assert.Null(FindGround(course, -1f, 1f));
    }

    /// <summary>The arrow points uphill. The first row is the far end, and Z points to the near end.</summary>
    [Theory]
    [InlineData("0^2", 1f, 0.5f, 1.5f)]
    [InlineData("0^2", 1f, 1.5f, 0.5f)]
    [InlineData("0v2", 1f, 0.5f, 0.5f)]
    [InlineData("0v2", 1f, 1.5f, 1.5f)]
    [InlineData("0<2", 0.5f, 1f, 1.5f)]
    [InlineData("0<2", 1.5f, 1f, 0.5f)]
    [InlineData("0>2", 0.5f, 1f, 0.5f)]
    [InlineData("0>2", 1.5f, 1f, 1.5f)]
    [InlineData("-3>-1", 1f, 0.9f, -2f)]
    public void ASlopeGoesUpWhereItsArrowPoints(string tile, float x, float z, float height)
    {
        Course course = CourseFiles.Create($"{tile} 0").WithStart(1, 0).Build();

        Assert.Equal(height, Assert.NotNull(FindGround(course, x, z)), 0.0001f);
    }

    [Fact]
    public void RowsGoFromTheFarEndToTheNearEnd()
    {
        Course course = CourseFiles.Create("5 5", " 1  2 ").WithStart(1, 1).Build();

        Assert.Equal(5f, FindGround(course, 1f, 1f));
        Assert.Equal(1f, FindGround(course, 1f, 3f));
        Assert.Equal(new Vector3(3f, 2f, 3f), course.Start);
        Assert.Equal(1f, course.LowestHeight);
    }

    [Fact]
    public void AWallStandsOnTheLineBetweenTheTiles()
    {
        Course course = CourseFiles.Create("0 1", "0 1").WithWall(1, 0, 1, 1, height: 0.5f).Build();

        // It rises above the higher one of its neighbors, on both halves of its thickness.
        Assert.Equal(1.5f, FindGround(course, 1.9f, 1f));
        Assert.Equal(1.5f, FindGround(course, 2.1f, 1f));
        Assert.Equal(0f, FindGround(course, 1.7f, 1f));
        Assert.Equal(1f, FindGround(course, 2.3f, 1f));

        // It ends half of its thickness behind the corner.
        Assert.Equal(1.5f, FindGround(course, 2.1f, 2.1f));
        Assert.Equal(1f, FindGround(course, 2.1f, 2.3f));
    }

    [Fact]
    public void AWallFollowsTheGround()
    {
        Course course = CourseFiles.Create("0 0>1 1>2 2").WithWall(0, 1, 4, 1).WithWall(2, 0, 2, 1).Build();

        for (float x = 2.05f; x < 5.9f; x += 0.1f)
        {
            // The other wall ends here, so the corner is flat.
            if (Math.Abs(x - 4f) > 0.2f)
            {
                Assert.Equal((x / 2f) - 1f + 1f, Assert.NotNull(FindGround(course, x, 1.9f)), 0.0001f);
                Assert.Equal((x / 2f) - 1f + 1f, Assert.NotNull(FindGround(course, x, 2.1f)), 0.0001f);
            }
        }

        Assert.Equal(2f, Assert.NotNull(FindGround(course, 4.05f, 1.95f)), 0.0001f);
    }

    /// <summary>
    /// The physics knows which edges are seams only when every edge is shared by whole triangles. The one place where the
    /// surface may end is the bottom of its sides.
    /// </summary>
    [Theory]
    [InlineData("0 0 0|0 0 0")]
    [InlineData("0 1 2|3 0 5")]
    [InlineData("0 . 0|. 0 .")]
    [InlineData("0 0>2 1|0^1 0v1 0")]
    [InlineData("0 0>3 1|1 0<2 1")]
    [InlineData("0 0^2 1 0v2|. 1^3 0<2 5")]
    public void TheSurfaceHasNoHoles(string ground)
    {
        CourseFile file = CourseFiles.Create(ground.Split('|'));

        AssertHasNoHoles(file);
        AssertHasNoHoles(file.WithWall(0, 0, 0, 1).WithWall(0, 0, 1, 0).WithWall(1, 0, 1, 1).WithWall(0, 1, 2, 1, height: 2.5f));
    }

    [Fact]
    public void RandomCoursesHaveNoHolesAndFaceOutward()
    {
        Random random = new(3);

        for (int number = 0; number < 300; number++)
        {
            CourseFile file = CreateRandomFile(random);
            Course course = AssertHasNoHoles(file);

            foreach (CourseFace face in course.Faces.Where(face => face.Part is CoursePart.LightTile or CoursePart.DarkTile))
            {
                Assert.True(FindNormal(face).Y > 0f, $"Course {number} has a tile that faces down.");
            }
        }
    }

    [Theory]
    [InlineData("0 0|0", "Row 1 of 'ground' has 1 tiles, but row 0 has 2.")]
    [InlineData("0 x", "The tile 'x' in column 1 of row 0 is not one.")]
    [InlineData("0 0^", "The tile '0^' in column 1 of row 0 is not one.")]
    [InlineData("0 2^2", "The slope '2^2' in column 1 of row 0 does not go up.")]
    [InlineData("0 2>1", "The slope '2>1' in column 1 of row 0 does not go up.")]
    [InlineData(". 0", "The start is in column 0 of row 0, where the ground is not flat.")]
    [InlineData("0>1 0", "The start is in column 0 of row 0, where the ground is not flat.")]
    public void AMistakeInTheGroundSaysWhereItIs(string ground, string message)
    {
        AssertIsMistake(CourseFiles.Create(ground.Split('|')), message);
    }

    [Fact]
    public void AMistakeInAWallSaysWhichOneItIs()
    {
        CourseFile file = CourseFiles.Create("0 0 .", "0 0 .").WithWall(0, 0, 0, 1);

        AssertIsMistake(file.WithWall(0, 0, 1, 1), "Wall 1 goes column 0, row 0 to column 1, row 1. The two corners must be");
        AssertIsMistake(file.WithWall(1, 1, 1, 1), "Wall 1 goes column 1, row 1 to column 1, row 1. The two corners must be");
        AssertIsMistake(file.WithWall(0, 0, 0, 3), "Wall 1 goes to column 0, row 3, but the last corner is column 3, row 2.");
        AssertIsMistake(file.WithWall(0, 1, 3, 1), "Wall 1 has only gaps on both sides at column 2, row 1.");
        AssertIsMistake(file with { WallThickness = 2f }, "Make 'wallThickness' smaller than 'tileSize'.");
        AssertIsMistake(file with { Ground = [] }, "'ground' has no rows.");
    }

    private static void AssertIsMistake(CourseFile file, string message)
    {
        ShvlchckException exception = Assert.Throws<ShvlchckException>(() => file.Build());

        Assert.StartsWith($"{DataMistake.ErrorCode}: {CourseFiles.FileName}: ", exception.Message);
        Assert.Contains(message, exception.Message);
    }

    private static Course AssertHasNoHoles(CourseFile file)
    {
        Course course = file.Build();
        float bottom = course.LowestHeight - file.GroundDepth;
        Dictionary<(Vector3 Start, Vector3 End), int> sides = [];

        foreach (CourseFace face in course.Faces)
        {
            foreach ((Vector3 start, Vector3 end) in new[] { (face.First, face.Second), (face.Second, face.Third), (face.Third, face.First) })
            {
                sides[(start, end)] = sides.GetValueOrDefault((start, end)) + 1;
            }
        }

        foreach (((Vector3 start, Vector3 end), int count) in sides)
        {
            bool isAtBottom = start.Y == bottom && end.Y == bottom;
            Assert.True(
                isAtBottom || sides.GetValueOrDefault((end, start)) == count,
                $"The edge from {start} to {end} is open in\n{string.Join('\n', file.Ground)}");
        }

        return course;
    }

    private static CourseFile CreateRandomFile(Random random)
    {
        const int Size = 5;
        string[] rows = new string[Size];

        for (int row = 0; row < Size; row++)
        {
            rows[row] = string.Join(' ', Enumerable.Range(0, Size).Select(column => CreateRandomTile(random, isStart: column + row == 0)));
        }

        CourseFile file = CourseFiles.Create(rows) with { HeightStep = 0.1f + random.NextSingle(), TileSize = 1f + random.NextSingle() };

        for (int wall = 0; wall < 6; wall++)
        {
            int line = random.Next(Size + 1);
            int start = random.Next(Size);
            int end = start + 1 + random.Next(Size - start);
            CourseFile withWall = random.Next(2) == 0
                ? file.WithWall(line, start, line, end, 0.1f + random.NextSingle())
                : file.WithWall(start, line, end, line, 0.1f + random.NextSingle());

            // Some of them would stand in the air. That is a mistake of its own, with its own test.
            if (Record.Exception(() => withWall.Build()) is null)
            {
                file = withWall;
            }
        }

        return file;
    }

    private static string CreateRandomTile(Random random, bool isStart)
    {
        int lower = random.Next(-2, 4);
        return random.Next(isStart ? 1 : 4) switch
        {
            0 => $"{lower}",
            1 => ".",
            _ => $"{lower}{"<>^v"[random.Next(4)]}{lower + 1 + random.Next(3)}",
        };
    }

    /// <summary>Finds the highest triangle that faces up at a place, or null when there is none.</summary>
    private static float? FindGround(Course course, float x, float z)
    {
        float? highest = null;

        foreach (CourseFace face in course.Faces)
        {
            Vector3 normal = FindNormal(face);
            Vector3 place = new(x, 0f, z);

            if (normal.Y > 0.0001f
                && IsLeftOf(face.First, face.Second, place)
                && IsLeftOf(face.Second, face.Third, place)
                && IsLeftOf(face.Third, face.First, place))
            {
                float height = face.First.Y - ((((x - face.First.X) * normal.X) + ((z - face.First.Z) * normal.Z)) / normal.Y);
                highest = Math.Max(highest ?? height, height);
            }
        }

        return highest;
    }

    private static bool IsLeftOf(Vector3 start, Vector3 end, Vector3 place)
    {
        return Vector3.Cross(end - start, place - start).Y >= 0f;
    }

    private static Vector3 FindNormal(CourseFace face)
    {
        return Vector3.Cross(face.Second - face.First, face.Third - face.First);
    }
}
