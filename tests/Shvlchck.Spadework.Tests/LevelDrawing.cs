using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Tests.Shared;
using Shvlchck.TileMaps;

namespace Shvlchck.Spadework.Tests;

/// <summary>Makes levels for tests from the drawings of <see cref="MapDrawing"/>, in which '%' is loose earth.</summary>
internal static class LevelDrawing
{
    private const char LooseEarth = '%';
    private const string LooseEarthMark = "loose-earth";

    /// <summary>Makes a level, in which nobody has a place to start.</summary>
    /// <param name="rows">The rows from the top to the bottom.</param>
    public static Level Read(params string[] rows)
    {
        TileShape[,] shapes = MapDrawing.ReadShapes([.. rows.Select(row => row.Replace(LooseEarth, '#'))]);
        TileMap map = new(shapes, FindLooseEarth(rows));
        return new Level("Drawing", map, Vector2.Zero, new MarkedTiles(map, LooseEarthMark), new LevelContents());
    }

    private static IReadOnlyList<TileMark> FindLooseEarth(string[] rows)
    {
        return
        [
            .. from row in Enumerable.Range(0, rows.Length)
               from column in Enumerable.Range(0, rows[0].Length)
               where rows[row][column] == LooseEarth
               select new TileMark(LooseEarthMark, column, rows.Length - 1 - row, new FilePlace(row + 1, column + 1)),
        ];
    }
}
