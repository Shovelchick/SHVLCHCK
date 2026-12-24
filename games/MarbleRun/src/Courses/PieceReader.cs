using System.Numerics;
using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.Games.MarbleRun.Courses;

/// <summary>Reads everything that stands, lies or moves on the ground of a course, and finds the mistakes that no schema can.</summary>
/// <param name="file">The contents of the course's file.</param>
/// <param name="tiles">Its ground.</param>
/// <param name="fileName">The name of the file, for error messages.</param>
internal sealed class PieceReader(CourseFile file, TileGrid tiles, string fileName)
{
    /// <summary>A platform may be inside the ground by this much, because its thickness is not always an exact number.</summary>
    private const float SameHeight = 0.0005f;

    /// <summary>What stands on each tile that is taken already.</summary>
    private readonly Dictionary<GridPlace, string> takenTiles = [];

    /// <summary>The checkpoint or finish that covers each tile. Scenery may stand on such a tile, but nothing that is solid.</summary>
    private readonly Dictionary<GridPlace, string> zoneTiles = [];

    /// <returns>The place on the ground where the player's marble starts.</returns>
    public Vector3 ReadStart()
    {
        ThrowIfPit(file.Start, "The start");
        return TakeTile(file.Start, "The start");
    }

    /// <summary>Reads the finish. Read it before the pieces that stand on tiles.</summary>
    public Zone ReadFinish()
    {
        return ReadZone(file.Finish, "The finish");
    }

    /// <summary>Reads the checkpoints. Read them before the pieces that stand on tiles.</summary>
    public Zone[] ReadCheckpoints()
    {
        return [.. (file.Checkpoints ?? []).Select((checkpoint, index) => ReadZone(checkpoint, $"Checkpoint {index}"))];
    }

    public Bumper[] ReadBumpers()
    {
        return
        [
            .. (file.Bumpers ?? []).Select((bumper, index) =>
            {
                string name = $"Bumper {index}";
                ThrowIfTooLarge(bumper.Radius, name);
                ThrowIfPit(bumper.On, name);
                Vector3 place = TakeTile(bumper.On, name);
                ThrowIfInZone(bumper.On, name);
                return new Bumper(PieceShape.CreatePost(place, bumper.Radius, bumper.Height), bumper.Kick);
            }),
        ];
    }

    public LooseMarble[] ReadLooseMarbles()
    {
        return
        [
            .. (file.LooseMarbles ?? []).Select((marble, index) =>
            {
                string name = $"Loose marble {index}";
                ThrowIfTooLarge(marble.Radius, name);
                ThrowIfPit(marble.On, name);
                Vector3 place = TakeTile(marble.On, name);
                ThrowIfInZone(marble.On, name);
                return new LooseMarble(place + new Vector3(0f, marble.Radius, 0f), marble.Radius);
            }),
        ];
    }

    public Scenery[] ReadScenery()
    {
        return
        [
            .. (file.Scenery ?? []).Select(
                (scenery, index) => new Scenery(scenery.Kind, TakeTile(scenery.On, $"Scenery {index}"))),
        ];
    }

    public MovingPlatform[] ReadPlatforms()
    {
        return [.. (file.Platforms ?? []).Select((platform, index) => ReadPlatform(platform, $"Platform {index}"))];
    }

    private MovingPlatform ReadPlatform(PlatformEntry platform, string name)
    {
        if (platform.Path.Select(point => (point.Column, point.Row, point.Height)).Distinct().Count() < 2)
        {
            throw DataMistake.In(
                fileName,
                $"{name} never moves, because its 'path' does not have two different points. Add a point with another column, row "
                    + "or height.");
        }

        for (int index = 0; index < platform.Path.Count; index++)
        {
            CheckPoint(platform, platform.Path[index], $"Point {index} in the path of {name.ToLowerInvariant()}");
        }

        float width = platform.Columns * file.TileSize;
        float depth = platform.Rows * file.TileSize;
        IEnumerable<PlatformStop> stops = platform.Path.Select(point => new PlatformStop(
            new Vector3(
                (point.Column * file.TileSize) + (width / 2f),
                point.Height * file.HeightStep,
                (point.Row * file.TileSize) + (depth / 2f)),
            point.WaitSeconds,
            point.SecondsToNext));
        return new MovingPlatform(PieceShape.CreatePlatform(width, platform.Thickness, depth), new PlatformPath(stops));
    }

    private void CheckPoint(PlatformEntry platform, PathPoint point, string name)
    {
        if (point.Column + platform.Columns > tiles.Columns || point.Row + platform.Rows > tiles.Rows)
        {
            throw DataMistake.In(
                fileName,
                $"{name} is column {point.Column}, row {point.Row}. The platform covers {platform.Columns} by {platform.Rows} tiles, "
                    + $"so there it sticks out of the {tiles.Columns} columns and {tiles.Rows} rows of 'ground'. Choose a smaller "
                    + "column or row, or add gaps to 'ground'.");
        }

        float bottom = (point.Height * file.HeightStep) - platform.Thickness;

        for (int column = point.Column; column < point.Column + platform.Columns; column++)
        {
            for (int row = point.Row; row < point.Row + platform.Rows; row++)
            {
                if (tiles.GetTile(column, row) is Tile tile && tile.HighestCorner > bottom + SameHeight)
                {
                    throw DataMistake.In(
                        fileName,
                        $"{name} puts the platform inside the ground in column {column} of row {row}. Make that tile a gap, or "
                            + "choose a larger 'height' for the point.");
                }
            }
        }
    }

    /// <returns>The middle of the tile, on the ground.</returns>
    private Vector3 TakeTile(GridPlace place, string name)
    {
        if (tiles.GetTile(place.Column, place.Row) is not { IsLevel: true } tile)
        {
            throw DataMistake.In(
                fileName,
                $"{name} is in column {place.Column} of row {place.Row}, where the ground is not flat. "
                    + "Choose a tile that is only a number in 'ground'. Columns and rows are counted from 0.");
        }

        if (!takenTiles.TryAdd(place, name))
        {
            throw DataMistake.In(
                fileName,
                $"{name} is in column {place.Column} of row {place.Row}, and so is {takenTiles[place].ToLowerInvariant()}. "
                    + "Choose another tile for one of them.");
        }

        return new Vector3((place.Column + 0.5f) * file.TileSize, tile.FarLeft, (place.Row + 0.5f) * file.TileSize);
    }

    private Zone ReadZone(ZoneEntry zone, string name)
    {
        int columns = zone.Columns ?? 1;
        int rows = zone.Rows ?? 1;
        float? height = null;

        for (int column = zone.On.Column; column < zone.On.Column + columns; column++)
        {
            for (int row = zone.On.Row; row < zone.On.Row + rows; row++)
            {
                GridPlace place = new() { Column = column, Row = row };
                ThrowIfPit(place, name);

                if (tiles.GetTile(column, row) is not { IsLevel: true } tile || (height is float other && tile.FarLeft != other))
                {
                    throw DataMistake.In(
                        fileName,
                        $"{name} covers column {column} of row {row}, where the ground is not flat or not as high as beside it. "
                            + "Choose tiles that are the same number in 'ground', or make 'columns' or 'rows' smaller.");
                }

                height = tile.FarLeft;
                zoneTiles.TryAdd(place, name);
            }
        }

        // There is at least one tile, so the height is known.
        float ground = height.GetValueOrDefault();
        return new Zone(
            new Vector3(zone.On.Column * file.TileSize, ground, zone.On.Row * file.TileSize),
            new Vector3((zone.On.Column + columns) * file.TileSize, ground, (zone.On.Row + rows) * file.TileSize));
    }

    private void ThrowIfPit(GridPlace place, string name)
    {
        if (tiles.GetTile(place.Column, place.Row) is Tile tile && tile.HighestCorner <= file.PitHeight * file.HeightStep)
        {
            throw DataMistake.In(
                fileName,
                $"{name} is in column {place.Column} of row {place.Row}, which is in the pit. Choose a tile that is higher than "
                    + "'pitHeight'.");
        }
    }

    private void ThrowIfInZone(GridPlace place, string name)
    {
        if (zoneTiles.TryGetValue(place, out string? zone))
        {
            throw DataMistake.In(
                fileName,
                $"{name} is in column {place.Column} of row {place.Row}, which belongs to {zone.ToLowerInvariant()}. A marble that "
                    + "returns there needs the place, so choose another tile.");
        }
    }

    private void ThrowIfTooLarge(float radius, string name)
    {
        float largest = (file.TileSize - file.WallThickness) / 2f;

        if (radius > largest)
        {
            throw DataMistake.In(
                fileName,
                $"{name} has a radius of {radius}, but only {largest} fits on a tile with walls beside it. Make its 'radius' smaller.");
        }
    }
}
