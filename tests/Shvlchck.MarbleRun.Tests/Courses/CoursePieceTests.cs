using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.MarbleRun.Tests.Courses;

/// <summary>Bumpers, platforms and loose marbles in a course file.</summary>
public sealed class CoursePieceTests
{
    /// <summary>One flat tile, a gap of two tiles, and three more flat ones. A height of 1 is 1 unit.</summary>
    private static readonly CourseFile File = CourseFiles.Create("0 . . 1 1 0>1");

    /// <summary>Every course of the game is read here, so a mistake in one is found before anybody plays it.</summary>
    [Fact]
    public void EveryCourseOfTheGameCanBePlayed()
    {
        using GameData data = GameData.Open(typeof(MarbleRunGame).Assembly);
        FeelFile feel = data.Read(FeelFile.FileName, FeelFile.Format);
        string[] names = [.. data.FileNames.Where(name => name.StartsWith("courses/", StringComparison.Ordinal))];

        Assert.NotEmpty(names);
        Assert.All(names, name => Assert.Equal(0, new CourseRun(Course.Load(data, name), feel).FallCount));
    }

    [Fact]
    public void TheCoursesOfTheGameUseEveryKindOfPiece()
    {
        using GameData data = GameData.Open(typeof(MarbleRunGame).Assembly);
        RulesFile rules = data.Read(RulesFile.FileName, RulesFile.Format);
        Course[] courses = [.. rules.Courses.Select(name => Course.Load(data, name))];

        Assert.Equal(3, courses.Length);
        Assert.Contains(courses, course => course.Checkpoints.Count > 0);
        Assert.Contains(courses, course => course.Bumpers.Count > 0);
        Assert.Contains(courses, course => course.Platforms.Count > 0);
        Assert.Contains(courses, course => course.LooseMarbles.Count > 0);
        Assert.Contains(courses, course => course.Scenery.Count > 0);
        Assert.Contains(courses, course => course.PitHeight is not null);
    }

    [Fact]
    public void ACourseCanDoWithoutPieces()
    {
        Course course = File.Build();

        Assert.Empty(course.Bumpers);
        Assert.Empty(course.Platforms);
        Assert.Empty(course.LooseMarbles);
    }

    [Fact]
    public void PiecesStandInTheMiddleOfTheirTile()
    {
        Course course = File.WithBumper(3, 0, radius: 0.6f, kick: 7f).WithLooseMarble(4, 0, radius: 0.4f).Build();

        Bumper bumper = Assert.Single(course.Bumpers);
        Assert.Equal(7f, bumper.Kick);
        Assert.All(bumper.Faces, face => Assert.Equal(CoursePart.Bumper, face.Part));
        Vector3[] corners = [.. FindCorners(bumper.Faces)];
        Assert.Equal(1f, corners.Min(corner => corner.Y));
        Assert.Equal(2f, corners.Max(corner => corner.Y));
        Assert.All(
            corners.Where(corner => corner.Y == 1f),
            corner => Assert.Equal(0.6f, Vector3.Distance(new Vector3(7f, 1f, 1f), corner), 0.0001f));

        LooseMarble marble = Assert.Single(course.LooseMarbles);
        Assert.Equal(new Vector3(9f, 1.4f, 1f), marble.Place);
        Assert.Equal(0.4f, marble.Radius);
    }

    /// <summary>The middle of its top is what moves along the path, so the same height as the ground means exactly the same height.</summary>
    [Fact]
    public void APlatformIsLevelWithGroundOfTheSameHeight()
    {
        Course course = File.WithPlatform(CourseFiles.CreatePoint(1, 0, 0), CourseFiles.CreatePoint(2, 0, -2)).Build();

        MovingPlatform platform = Assert.Single(course.Platforms);
        Assert.Equal(new Vector3(3f, 0f, 1f), platform.Path.Start);
        Vector3[] corners = [.. FindCorners(platform.Faces)];
        Assert.Equal(new Vector3(-1f, -0.5f, -1f), corners.Aggregate(Vector3.Min));
        Assert.Equal(new Vector3(1f, 0f, 1f), corners.Aggregate(Vector3.Max));

        // A marble that is carried down there must not count as fallen.
        Assert.Equal(-2f, course.LowestHeight);
    }

    /// <summary>A marble touches only the front of a triangle.</summary>
    [Fact]
    public void AllTrianglesOfPiecesFaceOutward()
    {
        Course course = File.WithBumper(3, 0).WithPlatform(CourseFiles.CreatePoint(1, 0, 0), CourseFiles.CreatePoint(2, 0, 0)).Build();

        AssertFaceOutward(course.Bumpers[0].Faces, new Vector3(7f, 1.5f, 1f));
        AssertFaceOutward(course.Platforms[0].Faces, new Vector3(0f, -0.25f, 0f));

        static void AssertFaceOutward(IReadOnlyList<CourseFace> faces, Vector3 middle)
        {
            Assert.All(faces, face =>
            {
                Vector3 normal = Vector3.Cross(face.Second - face.First, face.Third - face.First);
                Assert.True(Vector3.Dot(normal, face.First - middle) > 0f, $"{face} faces inward.");
            });
        }
    }

    [Fact]
    public void APlatformNeedsTwoDifferentPoints()
    {
        const string Message = "Platform 0 never moves, because its 'path' does not have two different points. Add a point";

        AssertIsMistake(File.WithPlatform(), Message);
        AssertIsMistake(File.WithPlatform(CourseFiles.CreatePoint(1, 0, 0)), Message);
        AssertIsMistake(
            File.WithPlatform(CourseFiles.CreatePoint(1, 0, 0), CourseFiles.CreatePoint(1, 0, 0, waitSeconds: 5f)), Message);
    }

    [Fact]
    public void APlatformMustStayInsideTheGridAndOutsideTheGround()
    {
        PathPoint start = CourseFiles.CreatePoint(1, 0, 0);
        CourseFile valid = File.WithPlatform(start, CourseFiles.CreatePoint(2, 0, 0));

        AssertIsMistake(
            valid.WithPlatform(start, CourseFiles.CreatePoint(6, 0, 0)),
            "Point 1 in the path of platform 1 is column 6, row 0. The platform covers 1 by 1 tiles, so there it sticks out of the "
                + "6 columns and 1 rows of 'ground'.");
        AssertIsMistake(
            File.WithPlatform(start, CourseFiles.CreatePoint(3, 0, 1)),
            "Point 1 in the path of platform 0 puts the platform inside the ground in column 3 of row 0. Make that tile a gap, or");
        AssertIsMistake(File.WithPlatform(start, CourseFiles.CreatePoint(5, 0, 1)), "inside the ground in column 5 of row 0.");

        // High enough above the ground it may be.
        Assert.Single(File.WithPlatform(start, CourseFiles.CreatePoint(3, 0, 2)).Build().Platforms);
    }

    [Theory]
    [InlineData(1, "where the ground is not flat. Choose a tile that is only a number in 'ground'.")]
    [InlineData(5, "where the ground is not flat. Choose a tile that is only a number in 'ground'.")]
    [InlineData(9, "where the ground is not flat. Choose a tile that is only a number in 'ground'.")]
    [InlineData(0, "and so is the start. Choose another tile for one of them.")]
    public void PiecesNeedAFlatTileOfTheirOwn(int column, string message)
    {
        AssertIsMistake(File.WithBumper(column, 0), $"Bumper 0 is in column {column} of row 0, {message}");
        AssertIsMistake(File.WithLooseMarble(column, 0), $"Loose marble 0 is in column {column} of row 0, {message}");
    }

    [Fact]
    public void TwoPiecesCannotShareATile()
    {
        AssertIsMistake(File.WithLooseMarble(3, 0).WithLooseMarble(3, 0), "Loose marble 1 is in column 3 of row 0, and so is loose marble 0.");
        AssertIsMistake(File.WithBumper(4, 0).WithLooseMarble(4, 0), "and so is");
    }

    /// <summary>A tile is 2 units wide, and a wall 0.4 units thick.</summary>
    [Fact]
    public void PiecesMustFitOnATile()
    {
        AssertIsMistake(File.WithBumper(3, 0, radius: 0.9f), "Bumper 0 has a radius of 0.9, but only 0.8 fits on a tile with walls beside it.");
        AssertIsMistake(File.WithLooseMarble(3, 0, radius: 1f), "Loose marble 0 has a radius of 1, but only 0.8 fits");
    }

    private static IEnumerable<Vector3> FindCorners(IEnumerable<CourseFace> faces)
    {
        return faces.SelectMany(face => new[] { face.First, face.Second, face.Third });
    }

    private static void AssertIsMistake(CourseFile file, string message)
    {
        ShvlchckException exception = Assert.Throws<ShvlchckException>(() => file.Build());

        Assert.StartsWith($"{DataMistake.ErrorCode}: {CourseFiles.FileName}: ", exception.Message);
        Assert.Contains(message, exception.Message);
    }
}
