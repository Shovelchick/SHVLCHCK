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
            TileSize = 2f,
            HeightStep = 1f,
            GroundDepth = 3f,
            Ground = ground,
            Start = CreatePlace(0, 0),
            WallThickness = 0.4f,
            Walls = [],
        };
    }

    public static CourseFile WithStart(this CourseFile course, int column, int row)
    {
        return course with { Start = CreatePlace(column, row) };
    }

    public static CourseFile WithWall(this CourseFile course, int fromColumn, int fromRow, int toColumn, int toRow, float height = 1f)
    {
        WallLine wall = new() { From = CreatePlace(fromColumn, fromRow), To = CreatePlace(toColumn, toRow), Height = height };
        return course with { Walls = [.. course.Walls, wall] };
    }

    public static Course Build(this CourseFile course)
    {
        return Course.Create(course, FileName);
    }

    private static GridPlace CreatePlace(int column, int row)
    {
        return new GridPlace { Column = column, Row = row };
    }
}
