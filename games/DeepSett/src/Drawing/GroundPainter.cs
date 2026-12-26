using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Draws the ground and the walls of one area.</summary>
/// <remarks>
/// The patterns are several tiles large, so the eye does not find the tiles. Where a ground or a wall ends, each quarter of a tile gets
/// the pattern for its edges.
/// </remarks>
internal sealed class GroundPainter : IDisposable
{
    private const int QuartersPerTile = 2;

    private static readonly int CaseCount = Enum.GetValues<QuarterCase>().Length;

    private readonly Area area;
    private readonly PlacePictures place;
    private readonly WorldPicture picture;
    private readonly GroundLayout layout;
    private readonly int patternTiles;
    private readonly int groundTiles;
    private readonly int tileSize;
    private readonly int patternSize;
    private readonly int quarterSize;

    /// <param name="data">The game's data.</param>
    /// <param name="file">Where everything is in the picture.</param>
    /// <param name="area">The area.</param>
    /// <param name="pixelsPerTile">How many pixels a tile is wide and high.</param>
    /// <param name="graphics">The graphics card.</param>
    /// <exception cref="ShvlchckException">Thrown when the picture has a mistake.</exception>
    public GroundPainter(GameData data, GroundsFile file, Area area, int pixelsPerTile, GraphicsDevice graphics)
    {
        this.area = area;
        place = file.Places[area.Place];
        layout = new GroundLayout(area, [.. place.Marks.Keys]);
        patternTiles = file.PatternTiles;
        groundTiles = file.GroundTiles;
        tileSize = pixelsPerTile;
        patternSize = patternTiles * tileSize;
        quarterSize = tileSize / QuartersPerTile;
        picture = new WorldPicture(data, GroundsFile.FileName, file.Picture, file.PixelsPerTile, pixelsPerTile, graphics);
        CheckRegions();
    }

    /// <summary>Draws the ground of the tiles that a picture shows.</summary>
    /// <param name="frame">The frame. It already uses the camera.</param>
    /// <param name="visible">The tiles.</param>
    /// <param name="waterPicture">Which picture of moving water shows. It can be any number.</param>
    public void DrawGround(Frame frame, TileRange visible, int waterPicture)
    {
        for (int column = visible.FirstColumn; column <= visible.LastColumn; column++)
        {
            for (int row = visible.FirstRow; row <= visible.LastRow; row++)
            {
                if (area.Map.Contains(column, row))
                {
                    picture.Draw(frame, FindTile(place.Ground.X, place.Ground.Y, column, row, groundTiles), new Vector2(column, row), DrawLayer.Ground);
                    DrawLaidGround(frame, column, row, waterPicture);
                }
            }
        }
    }

    /// <summary>Says whether a wall shows at a tile, which is also so outside of the area.</summary>
    public bool IsWall(int column, int row)
    {
        return layout.IsWall(column, row);
    }

    /// <summary>Draws the front of a wall, and its upper side one tile higher.</summary>
    public void DrawWall(Frame frame, int column, int row)
    {
        // The upper side of a wall in front of it covers the front, but its edges are uneven, and the front shows beside them.
        bool isFrontVisible = !(layout.IsWall(column - 1, row - 1) && layout.IsWall(column, row - 1) && layout.IsWall(column + 1, row - 1));

        for (int half = 0; isFrontVisible && half < QuartersPerTile; half++)
        {
            int side = half == 0 ? -1 : 1;
            int pattern = layout.IsWall(column + side, row) ? 0 : 1;
            int x = place.WallFront.X + (pattern * patternSize) + (((Repeat(column, patternTiles) * QuartersPerTile) + half) * quarterSize);
            PixelRegion region = new(x, place.WallFront.Y, quarterSize, tileSize);
            picture.Draw(frame, region, new Vector2(column + (half * 0.5f), row), DrawLayer.Standing);
        }

        for (int index = 0; index < TileQuarter.All.Count; index++)
        {
            TileQuarter quarter = TileQuarter.All[index];
            QuarterCase edges = layout.FindCaseOfWall(column, row, quarter);
            DrawQuarter(frame, place.WallTop.X, place.WallTop.Y, edges, column, row, quarter, new Vector2(column, row + 1f), DrawLayer.Standing);
        }
    }

    public void Dispose()
    {
        picture.Dispose();
    }

    private void DrawLaidGround(Frame frame, int column, int row, int waterPicture)
    {
        if (layout.GetGround(column, row) is not string ground)
        {
            return;
        }

        LaidGroundPictures pictures = place.Marks[ground];
        int y = pictures.Y + (waterPicture % pictures.Pictures * patternSize);

        for (int index = 0; index < TileQuarter.All.Count; index++)
        {
            TileQuarter quarter = TileQuarter.All[index];
            QuarterCase edges = layout.FindCaseOfGround(ground, column, row, quarter);
            DrawQuarter(frame, pictures.X, y, edges, column, row, quarter, new Vector2(column, row), DrawLayer.Ground);
        }
    }

    /// <param name="frame">The frame.</param>
    /// <param name="x">Where the five patterns begin in the picture.</param>
    /// <param name="y">The same from the upper edge.</param>
    /// <param name="edges">Which of the patterns.</param>
    /// <param name="column">The tile, which decides which part of the pattern shows.</param>
    /// <param name="row">The row of the tile.</param>
    /// <param name="quarter">The quarter of the tile.</param>
    /// <param name="lowerLeft">Where the lower left corner of the whole tile is drawn.</param>
    /// <param name="layer">What it covers.</param>
    private void DrawQuarter(
        Frame frame, int x, int y, QuarterCase edges, int column, int row, TileQuarter quarter, Vector2 lowerLeft, int layer)
    {
        PixelRegion tile = FindTile(x + ((int)edges * patternSize), y, column, row, patternTiles);
        PixelRegion region = new(
            tile.X + (quarter.IsRight ? quarterSize : 0), tile.Y + (quarter.IsUpper ? 0 : quarterSize), quarterSize, quarterSize);
        Vector2 inTile = new(quarter.IsRight ? 0.5f : 0f, quarter.IsUpper ? 0.5f : 0f);
        picture.Draw(frame, region, lowerLeft + inTile, layer);
    }

    /// <summary>Finds the part of a pattern that a tile shows. Rows count up, and pixels down.</summary>
    private PixelRegion FindTile(int x, int y, int column, int row, int tilesOfPattern)
    {
        int tilesDown = tilesOfPattern - 1 - Repeat(row, tilesOfPattern);
        return new PixelRegion(x + (Repeat(column, tilesOfPattern) * tileSize), y + (tilesDown * tileSize), tileSize, tileSize);
    }

    private static int Repeat(int place, int length)
    {
        int rest = place % length;
        return rest < 0 ? rest + length : rest;
    }

    private void CheckRegions()
    {
        int width = CaseCount * patternSize;
        picture.Check("ground", new PixelRegion(place.Ground.X, place.Ground.Y, groundTiles * tileSize, groundTiles * tileSize));
        picture.Check("wallTop", new PixelRegion(place.WallTop.X, place.WallTop.Y, width, patternSize));
        picture.Check("wallFront", new PixelRegion(place.WallFront.X, place.WallFront.Y, 2 * patternSize, tileSize));

        foreach ((string mark, LaidGroundPictures ground) in place.Marks)
        {
            picture.Check(mark, new PixelRegion(ground.X, ground.Y, width, ground.Pictures * patternSize));
        }
    }
}
