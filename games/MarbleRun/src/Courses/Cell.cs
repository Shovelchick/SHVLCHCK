using System.Numerics;

namespace Shvlchck.Games.MarbleRun.Courses;

/// <summary>A rectangle of the course, seen from above, that belongs to one tile or one wall, or is a gap.</summary>
/// <param name="Part">What is there, or null for a gap.</param>
/// <param name="Heights">The heights of its corners. In a gap, this is where the sides of the ground end.</param>
internal readonly record struct Cell(CoursePart? Part, Tile Heights);

/// <summary>
/// A part of a row or column of tiles. A tile is only cut where walls stand on its borders, so that each part belongs to the
/// tile or to a wall as a whole.
/// </summary>
/// <param name="Tile">The number of the column or row of tiles.</param>
/// <param name="StartShare">Where on the tile it starts, from 0 to 1.</param>
/// <param name="EndShare">Where on the tile it ends, from 0 to 1.</param>
/// <param name="Start">Where in the world it starts.</param>
/// <param name="End">Where in the world it ends.</param>
/// <param name="WallLine">The line that is less than half a wall away, or null.</param>
internal readonly record struct CellSpan(int Tile, float StartShare, float EndShare, float Start, float End, int? WallLine)
{
    /// <summary>Cuts all rows or all columns of a course into spans.</summary>
    /// <param name="tileCount">How many tiles there are in this direction.</param>
    /// <param name="tileSize">The size of a tile.</param>
    /// <param name="halfWall">Half of the thickness of a wall.</param>
    /// <param name="usesLine">Tells whether walls stand on the line with this number.</param>
    public static CellSpan[] Create(int tileCount, float tileSize, float halfWall, Func<int, bool> usesLine)
    {
        List<CellSpan> spans = [];
        float wallShare = halfWall / tileSize;

        // One more at both ends, because half of a wall on the outline stands outside the grid.
        for (int tile = -1; tile <= tileCount; tile++)
        {
            bool hasWallAtStart = tile >= 0 && usesLine(tile);
            bool hasWallAtEnd = tile < tileCount && usesLine(tile + 1);
            float start = tile * tileSize;
            float end = (tile + 1) * tileSize;

            if (hasWallAtStart)
            {
                spans.Add(new CellSpan(tile, 0f, wallShare, start, start + halfWall, WallLine: tile));
            }

            if (tile >= 0 && tile < tileCount)
            {
                spans.Add(new CellSpan(
                    tile,
                    hasWallAtStart ? wallShare : 0f,
                    hasWallAtEnd ? 1f - wallShare : 1f,
                    hasWallAtStart ? start + halfWall : start,
                    hasWallAtEnd ? end - halfWall : end,
                    WallLine: null));
            }

            if (hasWallAtEnd)
            {
                spans.Add(new CellSpan(tile, 1f - wallShare, 1f, end - halfWall, end, WallLine: tile + 1));
            }
        }

        return [.. spans];
    }
}
