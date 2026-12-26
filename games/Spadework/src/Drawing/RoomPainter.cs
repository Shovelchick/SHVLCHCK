using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>
/// Draws the tiles of a level that are in view, with their edges and decorations. Dispose it when the look changes, which frees its
/// picture.
/// </summary>
internal sealed class RoomPainter : IDisposable
{
    private readonly SpriteSheet sheet;
    private readonly int pixelsPerTile;
    private readonly TileMaterialPieces ground;
    private readonly TileMaterialPieces looseEarth;
    private readonly TileMaterialPieces ledge;
    private readonly DecorationChooser decorations;
    private readonly int decorationReach;

    /// <param name="pictures">The pieces and their picture.</param>
    /// <param name="look">How often each decoration grows.</param>
    /// <param name="graphics">Makes the picture.</param>
    public RoomPainter(TilePicturesFile pictures, DecorationsLook look, GraphicsDevice graphics)
    {
        pixelsPerTile = pictures.Entry.PixelsPerTile;
        sheet = new SpriteSheet(graphics.CreateTexture(pictures.Picture, TextureFilter.Pixelated), pixelsPerTile);
        ground = new TileMaterialPieces(pictures.Entry.Ground);
        looseEarth = new TileMaterialPieces(pictures.Entry.LooseEarth);
        ledge = new TileMaterialPieces(pictures.Entry.Ledge);
        decorations = new DecorationChooser(look, pictures.Entry);
        decorationReach = FindReach(pictures.Entry);
    }

    /// <summary>Finds the tiles that the picture shows. A level can have many thousands, and only a few hundred are in view.</summary>
    /// <param name="camera">The camera of the picture.</param>
    /// <param name="screen">The size of the picture.</param>
    /// <returns>The tiles. Some can be outside the level when the picture is larger than it.</returns>
    public static TileRange FindVisibleTiles(Camera camera, ScreenSize screen)
    {
        // The camera looks straight at the tiles, so both corners of the picture are somewhere on their plane.
        Vector3 lowerLeft = camera.ScreenToWorld(new Vector2(0f, screen.Height), screen)!.Value;
        Vector3 upperRight = camera.ScreenToWorld(new Vector2(screen.Width, 0f), screen)!.Value;
        return TileRange.Find(new Vector2(lowerLeft.X, lowerLeft.Y), new Vector2(upperRight.X, upperRight.Y));
    }

    /// <param name="frame">The picture on the screen.</param>
    /// <param name="camera">The camera of the picture.</param>
    /// <param name="level">The level as it was at the start.</param>
    /// <param name="map">Its ground as it is now.</param>
    public void Draw(Frame frame, Camera camera, Level level, TileMap map)
    {
        Terrain start = new(level);
        Terrain terrain = new(map, level.LooseEarth);
        TileRange visible = FindVisibleTiles(camera, frame.ScreenSize);

        // Edges reach a little into the next tile. Decorations reach farther, and a tree would appear all at once without this.
        TileRange tiles = visible.Grow(1);
        TileRange decorated = visible.Grow(decorationReach);

        for (int row = tiles.FirstRow; row <= tiles.LastRow; row++)
        {
            for (int column = tiles.FirstColumn; column <= tiles.LastColumn; column++)
            {
                DrawTile(frame, terrain, start, column, row);
            }
        }

        for (int row = decorated.FirstRow; row <= decorated.LastRow; row++)
        {
            for (int column = decorated.FirstColumn; column <= decorated.LastColumn; column++)
            {
                // Digging makes room, but a tree must not appear in it at once.
                DrawDecoration(frame, start, column, row);
            }
        }
    }

    public void Dispose()
    {
        sheet.Texture.Dispose();
    }

    private void DrawTile(Frame frame, Terrain terrain, Terrain start, int column, int row)
    {
        TileMaterial material = terrain.GetMaterial(column, row);

        if (material == TileMaterial.Air)
        {
            return;
        }

        TileMaterialPieces pieces = material switch
        {
            TileMaterial.LooseEarth => looseEarth,
            TileMaterial.Ledge => ledge,
            _ => ground,
        };

        DrawPiece(frame, pieces.GetBody(terrain.GetShape(column, row)), column, row, DrawLayer.Tiles);

        // Grass does not grow at once where the earth above hard ground was dug away.
        bool isFreshlyBare = material == TileMaterial.Ground && start.GetMaterial(column, row + 1) == TileMaterial.LooseEarth;
        DrawEdges(frame, pieces, terrain, column, row, isFreshlyBare);
    }

    private void DrawDecoration(Frame frame, Terrain terrain, int column, int row)
    {
        if (decorations.Find(terrain, column, row) is PlacedDecoration decoration)
        {
            DrawPiece(
                frame, decoration.Entry.Piece, column, row, DrawLayer.Decorations, decoration.Shift, isMirrored: decoration.IsMirrored);
        }
    }

    private void DrawEdges(Frame frame, TileMaterialPieces pieces, Terrain terrain, int column, int row, bool isFreshlyBare)
    {
        TileShape shape = terrain.GetShape(column, row);
        TileMaterialEntry entry = pieces.Entry;
        TileEdges edges = TileEdges.Find(terrain, column, row);

        DrawIf(edges.UpperLeftCorner, entry.UpperLeftCorner);
        DrawIf(edges.UpperRightCorner, entry.UpperRightCorner);
        DrawIf(edges.LowerLeftCorner, entry.LowerLeftCorner);
        DrawIf(edges.LowerRightCorner, entry.LowerRightCorner);
        DrawIf(edges.Bottom, pieces.GetBottom(shape));
        DrawIf(edges.Left, entry.Left);
        DrawIf(edges.Right, entry.Right);

        if (isFreshlyBare)
        {
            return;
        }

        if (edges.Top)
        {
            // At the low end of a slope the edge reaches into the tile below, but only when there is ground.
            DrawPiece(frame, pieces.GetTop(shape), column, row, DrawLayer.TileEdges, endsAtTile: edges.Bottom);
        }

        // These hang over the walls.
        DrawIf(edges.TopLeftEnd, entry.TopLeftEnd);
        DrawIf(edges.TopRightEnd, entry.TopRightEnd);

        void DrawIf(bool isVisible, TilePieceEntry? piece)
        {
            if (isVisible)
            {
                DrawPiece(frame, piece, column, row, DrawLayer.TileEdges);
            }
        }
    }

    /// <param name="frame">The picture on the screen.</param>
    /// <param name="piece">The piece, or null when there is nothing to draw.</param>
    /// <param name="column">The tile.</param>
    /// <param name="row">The row of the tile.</param>
    /// <param name="layer">What covers what.</param>
    /// <param name="shift">How many pixels the piece is moved to the right.</param>
    /// <param name="endsAtTile">Whether the part below the tile is left out.</param>
    /// <param name="isMirrored">Whether left and right change places.</param>
    private void DrawPiece(
        Frame frame, TilePieceEntry? piece, int column, int row, int layer, int shift = 0, bool endsAtTile = false, bool isMirrored = false)
    {
        if (piece is null)
        {
            return;
        }

        int height = endsAtTile ? Math.Min(piece.Height, piece.Top) : piece.Height;

        // The versions stand in the picture as in the level, so the lowest one belongs to row 0.
        int versionX = Repeat(column, piece.Columns);
        int versionY = piece.Rows - 1 - Repeat(row, piece.Rows);
        Vector2 size = new Vector2(piece.Width, height) / pixelsPerTile;
        Vector2 upperLeft = new Vector2(column, row) + (new Vector2(piece.Left + shift, piece.Top) / pixelsPerTile);

        frame.Draw(new Sprite(sheet)
        {
            Region = new PixelRegion(piece.X + (versionX * piece.Width), piece.Y + (versionY * piece.Height), piece.Width, height),
            Position = new Vector3(upperLeft.X + (size.X / 2f), upperLeft.Y - (size.Y / 2f), 0f),
            Size = isMirrored ? size with { X = -size.X } : size,
            Layer = layer,
        });
    }

    /// <summary>Finds how many tiles the largest decoration reaches away from its first tile.</summary>
    private static int FindReach(TilePicturesEntry pictures)
    {
        int mostPixels = pictures.Decorations.Values
            .Select(decoration => Math.Max(decoration.Piece.Width, decoration.Piece.Height))
            .DefaultIfEmpty()
            .Max();
        return (mostPixels / pictures.PixelsPerTile) + 1;
    }

    /// <summary>Gives the rest of a division, which is never below 0, because tiles outside the level count from below 0.</summary>
    private static int Repeat(int value, int length)
    {
        int rest = value % length;
        return rest < 0 ? rest + length : rest;
    }
}
