using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>Which edges and corners of a tile show, because its neighbors do not go on there.</summary>
/// <param name="Top">The upper edge.</param>
/// <param name="Bottom">The lower edge.</param>
/// <param name="Left">The wall at the left.</param>
/// <param name="Right">The wall at the right.</param>
/// <param name="TopLeftEnd">The place where the upper edge ends at the left wall.</param>
/// <param name="TopRightEnd">The place where the upper edge ends at the right wall.</param>
/// <param name="UpperLeftCorner">The corner where only the tile between the neighbors above and to the left is missing.</param>
/// <param name="UpperRightCorner">The same at the upper right.</param>
/// <param name="LowerLeftCorner">The same at the lower left.</param>
/// <param name="LowerRightCorner">The same at the lower right.</param>
internal readonly record struct TileEdges(
    bool Top,
    bool Bottom,
    bool Left,
    bool Right,
    bool TopLeftEnd,
    bool TopRightEnd,
    bool UpperLeftCorner,
    bool UpperRightCorner,
    bool LowerLeftCorner,
    bool LowerRightCorner)
{
    private const int Full = Subpixels.PerTile;

    /// <summary>Finds the edges from the neighbors as they are now, so a tile that is dug away changes those around it.</summary>
    public static TileEdges Find(Terrain terrain, int column, int row)
    {
        return terrain.GetMaterial(column, row) switch
        {
            TileMaterial.Ground => FindOfGround(terrain, column, row),
            TileMaterial.LooseEarth => FindOfLooseEarth(terrain, column, row),
            TileMaterial.Ledge => FindOfLedge(terrain, column, row),
            _ => default,
        };
    }

    /// <summary>Hard ground goes on wherever the neighbor is as high at the side that they share. Loose earth counts too.</summary>
    private static TileEdges FindOfGround(Terrain terrain, int column, int row)
    {
        TileShape shape = terrain.GetShape(column, row);
        TileSurface surface = TileSurface.Of(shape);

        // On a slope in the tile above, the upper edge belongs to that slope.
        bool top = surface.IsSlope || terrain.GetMaterial(column, row + 1) is TileMaterial.Air or TileMaterial.Ledge;
        bool bottom = terrain.GetShape(column, row - 1) != TileShape.Solid;
        bool left = surface.LeftHeight == Full && terrain.GetRightHeight(column - 1, row) != Full;
        bool right = surface.RightHeight == Full && terrain.GetLeftHeight(column + 1, row) != Full;

        return new TileEdges(
            top,
            bottom,
            left,
            right,
            TopLeftEnd: left && !surface.IsSlope && terrain.GetLeftHeight(column, row + 1) == 0,
            TopRightEnd: right && !surface.IsSlope && terrain.GetRightHeight(column, row + 1) == 0,
            UpperLeftCorner: surface.LeftHeight == Full && !left
                && terrain.GetLeftHeight(column, row + 1) == Full && terrain.GetRightHeight(column - 1, row + 1) != Full,
            UpperRightCorner: surface.RightHeight == Full && !right
                && terrain.GetRightHeight(column, row + 1) == Full && terrain.GetLeftHeight(column + 1, row + 1) != Full,
            LowerLeftCorner: surface.LeftHeight > 0 && !left && !bottom && terrain.GetRightHeight(column - 1, row - 1) != Full,
            LowerRightCorner: surface.RightHeight > 0 && !right && !bottom && terrain.GetLeftHeight(column + 1, row - 1) != Full);
    }

    /// <summary>Loose earth has an edge around it everywhere, also toward hard ground, so that its shape is always clear.</summary>
    private static TileEdges FindOfLooseEarth(Terrain terrain, int column, int row)
    {
        bool top = !IsLoose(0, 1);
        bool bottom = !IsLoose(0, -1);
        bool left = !IsLoose(-1, 0);
        bool right = !IsLoose(1, 0);

        return new TileEdges(
            top,
            bottom,
            left,
            right,
            TopLeftEnd: top && left,
            TopRightEnd: top && right,
            UpperLeftCorner: !top && !left && !IsLoose(-1, 1),
            UpperRightCorner: !top && !right && !IsLoose(1, 1),
            LowerLeftCorner: !bottom && !left && !IsLoose(-1, -1),
            LowerRightCorner: !bottom && !right && !IsLoose(1, -1));

        bool IsLoose(int stepX, int stepY)
        {
            return terrain.GetMaterial(column + stepX, row + stepY) == TileMaterial.LooseEarth;
        }
    }

    /// <summary>A ledge ends where it neither goes on nor touches a wall.</summary>
    private static TileEdges FindOfLedge(Terrain terrain, int column, int row)
    {
        return default(TileEdges) with
        {
            Left = terrain.GetMaterial(column - 1, row) != TileMaterial.Ledge && terrain.GetRightHeight(column - 1, row) != Full,
            Right = terrain.GetMaterial(column + 1, row) != TileMaterial.Ledge && terrain.GetLeftHeight(column + 1, row) != Full,
        };
    }
}
