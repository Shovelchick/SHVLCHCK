using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.Games.MarbleRun.Courses;

/// <summary>A course that is ready to be played and drawn.</summary>
/// <remarks>
/// X goes to the right from the left side of the first column, and Z toward the near end from the far side of the first row.
/// </remarks>
internal sealed class Course
{
    private Course(CourseFace[] faces, Vector3 start, float lowestHeight)
    {
        Faces = faces;
        Start = start;
        LowestHeight = lowestHeight;
    }

    /// <summary>Gets all triangles. The marble rolls on the same ones that are drawn.</summary>
    public IReadOnlyList<CourseFace> Faces { get; }

    /// <summary>Gets the place on the ground where the marble starts.</summary>
    public Vector3 Start { get; }

    /// <summary>Gets the height of the lowest ground.</summary>
    public float LowestHeight { get; }

    /// <summary>Reads a course from the game's data.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="fileName">Its file, such as <c>courses/test-course.json</c>.</param>
    public static Course Load(GameData data, string fileName)
    {
        return Create(data.Read(fileName, CourseFile.Format), fileName);
    }

    /// <summary>Makes a course from what its file says.</summary>
    /// <param name="file">The contents of the file.</param>
    /// <param name="fileName">The name of the file, for error messages.</param>
    public static Course Create(CourseFile file, string fileName)
    {
        TileGrid tiles = TileGrid.Read(file, fileName);
        Vector3 start = FindStart(file, tiles, fileName);
        WallGrid walls = WallGrid.Read(file, tiles, fileName);

        // The start is on a tile, so there is at least one.
        float lowestHeight = tiles.FindLowestHeight() ?? 0f;
        CellGrid cells = new(tiles, walls, file.TileSize, file.WallThickness, lowestHeight - file.GroundDepth);
        return new Course(CourseShapeBuilder.Build(cells), start, lowestHeight);
    }

    private static Vector3 FindStart(CourseFile file, TileGrid tiles, string fileName)
    {
        if (tiles.GetTile(file.Start.Column, file.Start.Row) is not { IsLevel: true } tile)
        {
            throw DataMistake.In(
                fileName,
                $"The start is in column {file.Start.Column} of row {file.Start.Row}, where the ground is not flat. "
                    + "Choose a tile that is only a number in 'ground'. Columns and rows are counted from 0.");
        }

        return new Vector3((file.Start.Column + 0.5f) * file.TileSize, tile.FarLeft, (file.Start.Row + 0.5f) * file.TileSize);
    }
}
