using System.Numerics;

namespace Shvlchck.Games.Spadework.Art.Scenery;

/// <summary>A place in a pattern of cells.</summary>
/// <param name="Cell">The number of the cell, for giving each one its own look.</param>
/// <param name="FromEdge">About how many pixels the place is away from the next cell.</param>
/// <param name="FromCenter">The way from the middle of the cell, where 1 is about its edge. Y goes up.</param>
internal readonly record struct CellPlace(int Cell, float FromEdge, Vector2 FromCenter);

/// <summary>Divides an area into uneven cells, such as stones or clods. The pattern repeats in both directions without a seam.</summary>
/// <param name="size">The width and height after which it repeats, in pixels.</param>
/// <param name="cellWidth">The usual width of a cell. The size must be a multiple of it.</param>
/// <param name="cellHeight">The usual height of a cell. The size must be a multiple of it.</param>
/// <param name="seed">Another seed gives another pattern.</param>
internal sealed class CellPattern(int size, int cellWidth, int cellHeight, int seed)
{
    /// <summary>How far the middle of a cell can be from the middle of its box, where 1 is the whole box.</summary>
    private const float Unevenness = 0.8f;

    private readonly int columns = size / cellWidth;
    private readonly int rows = size / cellHeight;

    /// <summary>Finds the cell at the middle of a pixel. Y goes up.</summary>
    public CellPlace Find(int x, int y)
    {
        Vector2 place = new(x + 0.5f, y + 0.5f);
        int column = (int)MathF.Floor(place.X / cellWidth);
        int row = (int)MathF.Floor(place.Y / cellHeight);
        float nearest = float.MaxValue;
        float second = float.MaxValue;
        CellPlace found = default;

        for (int nearRow = row - 2; nearRow <= row + 2; nearRow++)
        {
            for (int nearColumn = column - 2; nearColumn <= column + 2; nearColumn++)
            {
                int cell = (Noise.Repeat(nearRow, rows) * columns) + Noise.Repeat(nearColumn, columns);
                Vector2 way = place - GetCenter(nearColumn, nearRow, cell);
                Vector2 share = way / new Vector2(cellWidth, cellHeight);
                float distance = share.Length();

                if (distance < nearest)
                {
                    second = nearest;
                    nearest = distance;
                    found = new CellPlace(cell, 0f, share * 2f);
                }
                else if (distance < second)
                {
                    second = distance;
                }
            }
        }

        return found with { FromEdge = (second - nearest) * MathF.Min(cellWidth, cellHeight) };
    }

    private Vector2 GetCenter(int column, int row, int cell)
    {
        float shiftX = (Noise.Get(cell, 1, seed) - 0.5f) * Unevenness;
        float shiftY = (Noise.Get(cell, 2, seed) - 0.5f) * Unevenness;
        return new Vector2((column + 0.5f + shiftX) * cellWidth, (row + 0.5f + shiftY) * cellHeight);
    }
}
