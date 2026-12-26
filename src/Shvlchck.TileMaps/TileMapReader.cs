using Shvlchck.Core;

namespace Shvlchck.TileMaps;

/// <summary>Makes a map from what a data file says, and finds the mistakes that no schema can.</summary>
internal sealed class TileMapReader
{
    /// <summary>A larger map is nearly always a mistake, and would need much memory.</summary>
    public const int MostTilesInARow = 1000;

    /// <summary>A legend with one wrong character can make a hundred mistakes. The first ones are enough to see that.</summary>
    public const int MostListedMistakes = 20;

    private const int Half = Subpixels.PerTile / 2;

    private readonly TileMapEntry entry;
    private readonly byte[] file;
    private readonly string path;
    private readonly List<TileMapMistake> mistakes = [];

    private TileMapReader(TileMapEntry entry, byte[] file, string path)
    {
        this.entry = entry;
        this.file = file;
        this.path = path;
    }

    /// <summary>Reads a map.</summary>
    /// <param name="entry">What the file says.</param>
    /// <param name="file">The contents of the same file, to find the line and column of a mistake.</param>
    /// <param name="path">The name of the property that has the map, such as <c>map</c>.</param>
    /// <param name="mistakes">Everything that is wrong with the map, in reading order.</param>
    /// <returns>The map, or null when there are mistakes.</returns>
    public static TileMap? Read(TileMapEntry entry, byte[] file, string path, out IReadOnlyList<TileMapMistake> mistakes)
    {
        TileMapReader reader = new(entry, file, path);
        reader.CheckLegend();
        reader.CheckSize();
        reader.CheckCharacters();

        // The shapes can be compared with their neighbors only when every character has one.
        TileMap? map = reader.mistakes.Count == 0 ? reader.CreateMap() : null;

        if (map is not null)
        {
            reader.CheckHalfHeights(map);
        }

        mistakes = [.. reader.mistakes.OrderBy(mistake => mistake.Place.Line).ThenBy(mistake => mistake.Place.Column)];
        return mistakes.Count == 0 ? map : null;
    }

    private void CheckLegend()
    {
        foreach (string name in entry.Legend.Keys.Where(name => !IsAllowedInDrawing(name)))
        {
            mistakes.Add(new TileMapMistake(
                JsonPlaceFinder.FindName(file, $"{path}.legend", name),
                $"'{name}' cannot be in the legend. Use exactly one character that a US keyboard has, but not a space, a double "
                    + "quote or a backslash, because those are hard to see or move the drawing out of line."));
        }
    }

    private static bool IsAllowedInDrawing(string name)
    {
        return name.Length == 1 && name[0] is > ' ' and <= '~' and not ('"' or '\\');
    }

    private void CheckSize()
    {
        if (entry.Rows.Count == 0 || entry.Rows[0].Length == 0)
        {
            mistakes.Add(new TileMapMistake(
                JsonPlaceFinder.FindValue(file, $"{path}.rows"),
                "The map has no tiles. Write one text for each row of tiles, such as \"..##..\"."));
            return;
        }

        if (entry.Rows.Count > MostTilesInARow || entry.Rows[0].Length > MostTilesInARow)
        {
            mistakes.Add(new TileMapMistake(
                JsonPlaceFinder.FindValue(file, $"{path}.rows"),
                $"The map has {entry.Rows[0].Length} columns and {entry.Rows.Count} rows, but at most {MostTilesInARow} of each are "
                    + "allowed. Make it smaller."));
        }

        CheckRowLengths(entry.Rows[0].Length);
    }

    private void CheckRowLengths(int expectedLength)
    {
        for (int index = 1; index < entry.Rows.Count; index++)
        {
            int length = entry.Rows[index].Length;

            if (length != expectedLength)
            {
                mistakes.Add(new TileMapMistake(
                    JsonPlaceFinder.FindCharacter(file, $"{path}.rows", index, Math.Min(length, expectedLength)),
                    $"This row has {length} tiles, but the first one has {expectedLength}. "
                        + (length < expectedLength ? "Add what is missing." : "Remove what is too much, or make the other rows longer.")));
            }
        }
    }

    private void CheckCharacters()
    {
        for (int index = 0; index < entry.Rows.Count; index++)
        {
            for (int column = 0; column < entry.Rows[index].Length; column++)
            {
                if (mistakes.Count < MostListedMistakes && !entry.Legend.ContainsKey(entry.Rows[index][column].ToString()))
                {
                    mistakes.Add(new TileMapMistake(
                        FindTile(column, index),
                        $"The legend does not explain '{entry.Rows[index][column]}'. Use one of its characters, which are "
                            + $"{string.Join(' ', entry.Legend.Keys)}, or add this one to it."));
                }
            }
        }
    }

    private TileMap CreateMap()
    {
        int rows = entry.Rows.Count;
        TileShape[,] shapes = new TileShape[entry.Rows[0].Length, rows];
        List<TileMark> marks = [];

        for (int index = 0; index < rows; index++)
        {
            // The drawing begins at the top, and the rows of a map are counted from the bottom.
            int row = rows - 1 - index;

            for (int column = 0; column < shapes.GetLength(0); column++)
            {
                TileEntry tile = entry.Legend[entry.Rows[index][column].ToString()];
                shapes[column, row] = tile.Shape;

                if (tile.Mark is string mark)
                {
                    marks.Add(new TileMark(mark, column, row, FindTile(column, index)));
                }
            }
        }

        return new TileMap(shapes, marks);
    }

    /// <summary>
    /// A gentle slope is half as high as a tile in its middle. Without the other half beside it, there would be a step of half a
    /// tile, which nobody draws on purpose.
    /// </summary>
    private void CheckHalfHeights(TileMap map)
    {
        for (int row = 0; row < map.Rows; row++)
        {
            for (int column = 0; column < map.Columns; column++)
            {
                TileSurface surface = TileSurface.Of(map.GetShape(column, row));
                bool isMissingLeft = surface.LeftHeight == Half && TileSurface.Of(map.GetShape(column - 1, row)).RightHeight != Half;
                bool isMissingRight = surface.RightHeight == Half && TileSurface.Of(map.GetShape(column + 1, row)).LeftHeight != Half;

                if (mistakes.Count < MostListedMistakes && (isMissingLeft || isMissingRight))
                {
                    int index = map.Rows - 1 - row;
                    mistakes.Add(new TileMapMistake(
                        FindTile(column, index),
                        $"This half of a gentle slope, '{entry.Rows[index][column]}', needs another half "
                            + $"{(isMissingLeft ? "to the left" : "to the right")} of it. A gentle slope is two tiles long."));
                }
            }
        }
    }

    private FilePlace FindTile(int column, int index)
    {
        return JsonPlaceFinder.FindCharacter(file, $"{path}.rows", index, column);
    }
}
