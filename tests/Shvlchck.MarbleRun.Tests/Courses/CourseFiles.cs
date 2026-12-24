using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.MarbleRun.Tests.Courses;

/// <summary>Makes small courses for tests. A tile is 2 units wide, and a height of 1 is 1 unit.</summary>
internal static class CourseFiles
{
    public const string FileName = "courses/test.json";

    public static CourseFile Create(params string[] ground)
    {
        return new CourseFile
        {
            Name = "Test",
            Seconds = 60f,
            TileSize = 2f,
            HeightStep = 1f,
            GroundDepth = 3f,
            Ground = ground,
            Start = CreatePlace(0, 0),

            // Where the finish is changes nothing until the rules of an attempt look at it. A test of those gives its own.
            Finish = new ZoneEntry { On = FindFlatTile(ground) },
            WallThickness = 0.4f,
            Walls = [],
        };
    }

    public static CourseFile WithStart(this CourseFile course, int column, int row)
    {
        return course with { Start = CreatePlace(column, row) };
    }

    public static CourseFile WithFinish(this CourseFile course, int column, int row, int columns = 1, int rows = 1)
    {
        return course with { Finish = new ZoneEntry { On = CreatePlace(column, row), Columns = columns, Rows = rows } };
    }

    public static CourseFile WithCheckpoint(this CourseFile course, int column, int row, int columns = 1, int rows = 1)
    {
        ZoneEntry checkpoint = new() { On = CreatePlace(column, row), Columns = columns, Rows = rows };
        return course with { Checkpoints = [.. course.Checkpoints ?? [], checkpoint] };
    }

    public static CourseFile WithPit(this CourseFile course, int height)
    {
        return course with { PitHeight = height };
    }

    public static CourseFile WithWall(this CourseFile course, int fromColumn, int fromRow, int toColumn, int toRow, float height = 1f)
    {
        WallLine wall = new() { From = CreatePlace(fromColumn, fromRow), To = CreatePlace(toColumn, toRow), Height = height };
        return course with { Walls = [.. course.Walls, wall] };
    }

    public static CourseFile WithBumper(this CourseFile course, int column, int row, float radius = 0.5f, float kick = 10f)
    {
        BumperEntry bumper = new() { On = CreatePlace(column, row), Radius = radius, Height = 1f, Kick = kick };
        return course with { Bumpers = [.. course.Bumpers ?? [], bumper] };
    }

    public static CourseFile WithLooseMarble(this CourseFile course, int column, int row, float radius = 0.5f)
    {
        LooseMarbleEntry marble = new() { On = CreatePlace(column, row), Radius = radius };
        return course with { LooseMarbles = [.. course.LooseMarbles ?? [], marble] };
    }

    public static CourseFile WithScenery(this CourseFile course, int column, int row, string kind)
    {
        SceneryEntry scenery = new() { On = CreatePlace(column, row), Kind = kind };
        return course with { Scenery = [.. course.Scenery ?? [], scenery] };
    }

    /// <summary>Adds a platform that covers one tile and is 0.5 units thick.</summary>
    public static CourseFile WithPlatform(this CourseFile course, params PathPoint[] path)
    {
        PlatformEntry platform = new() { Columns = 1, Rows = 1, Thickness = 0.5f, Path = path };
        return course with { Platforms = [.. course.Platforms ?? [], platform] };
    }

    public static PathPoint CreatePoint(int column, int row, int height, float waitSeconds = 1f, float secondsToNext = 2f)
    {
        return new PathPoint
        {
            Column = column, Row = row, Height = height, WaitSeconds = waitSeconds, SecondsToNext = secondsToNext,
        };
    }

    public static Course Build(this CourseFile course)
    {
        return Course.Create(course, FileName);
    }

    /// <summary>Finds a tile that is only a number. A course needs one for its start anyway.</summary>
    private static GridPlace FindFlatTile(string[] ground)
    {
        for (int row = 0; row < ground.Length; row++)
        {
            string[] tiles = ground[row].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int column = Array.FindIndex(tiles, tile => int.TryParse(tile, out _));

            if (column >= 0)
            {
                return CreatePlace(column, row);
            }
        }

        return CreatePlace(0, 0);
    }

    private static GridPlace CreatePlace(int column, int row)
    {
        return new GridPlace { Column = column, Row = row };
    }
}
