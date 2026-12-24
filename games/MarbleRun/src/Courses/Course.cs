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
    private Course()
    {
    }

    /// <summary>Gets the name that the screen shows.</summary>
    public required string Name { get; init; }

    /// <summary>Gets how many seconds the player has.</summary>
    public required float Seconds { get; init; }

    /// <summary>Gets where the course ends.</summary>
    public required Zone Finish { get; init; }

    /// <summary>Gets the places to return to, in the order in which the player comes to them.</summary>
    public required IReadOnlyList<Zone> Checkpoints { get; init; }

    /// <summary>Gets the height of the highest pit, or null when the course has none.</summary>
    public required float? PitHeight { get; init; }

    /// <summary>Gets all triangles of the ground and the walls. The marble rolls on the same ones that are drawn.</summary>
    public required IReadOnlyList<CourseFace> Faces { get; init; }

    public required IReadOnlyList<Bumper> Bumpers { get; init; }

    public required IReadOnlyList<MovingPlatform> Platforms { get; init; }

    public required IReadOnlyList<LooseMarble> LooseMarbles { get; init; }

    public required IReadOnlyList<Scenery> Scenery { get; init; }

    /// <summary>Gets the place on the ground where the marble starts.</summary>
    public required Vector3 Start { get; init; }

    /// <summary>Gets the height of the lowest ground, or of the lowest place of a platform when that is lower.</summary>
    public required float LowestHeight { get; init; }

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
        PieceReader pieces = new(file, tiles, fileName);
        Vector3 start = pieces.ReadStart();
        WallGrid walls = WallGrid.Read(file, tiles, fileName);

        // The start is on a tile, so there is at least one.
        float lowestGround = tiles.FindLowestHeight() ?? 0f;
        float? pitHeight = file.PitHeight * file.HeightStep;
        CellGrid cells = new(tiles, walls, file.TileSize, file.WallThickness, lowestGround - file.GroundDepth, pitHeight);
        Zone finish = pieces.ReadFinish();
        Zone[] checkpoints = pieces.ReadCheckpoints();
        MovingPlatform[] platforms = pieces.ReadPlatforms();
        return new Course
        {
            Name = file.Name,
            Seconds = file.Seconds,
            Finish = finish,
            Checkpoints = checkpoints,
            PitHeight = pitHeight,
            Faces = CourseShapeBuilder.Build(cells),
            Bumpers = pieces.ReadBumpers(),
            Platforms = platforms,
            LooseMarbles = pieces.ReadLooseMarbles(),
            Scenery = pieces.ReadScenery(),
            Start = start,
            LowestHeight = platforms.Aggregate(lowestGround, (lowest, platform) => Math.Min(lowest, platform.Path.LowestHeight)),
        };
    }
}
