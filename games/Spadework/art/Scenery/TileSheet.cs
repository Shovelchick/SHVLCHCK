using Shvlchck.Core;
using Shvlchck.Games.Spadework.Art.Drawing;
using Shvlchck.Games.Spadework.Art.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Art.Scenery;

/// <summary>A small picture in the large one, and where it belongs on a tile.</summary>
/// <param name="X">How far its first version is from the left of the large picture.</param>
/// <param name="Y">How far its versions are from the top of the large picture.</param>
/// <param name="Width">The width of one version.</param>
/// <param name="Height">The height of one version.</param>
/// <param name="Left">How far its left side is from the left side of the tile.</param>
/// <param name="Top">How far its upper side is above the lower side of the tile.</param>
/// <param name="Columns">How many versions stand side by side. Tiles beside each other show one after the other.</param>
/// <param name="Rows">How many versions stand above each other.</param>
internal sealed record TilePiece(int X, int Y, int Width, int Height, int Left, int Top, int Columns, int Rows);

/// <summary>The pieces of one kind of ground.</summary>
/// <param name="Bodies">The whole tile, for each shape that it can have.</param>
/// <param name="Tops">The upper edges, for each shape.</param>
/// <param name="Bottoms">The lower edges, for each shape.</param>
/// <param name="Edges">The walls and corners, by name.</param>
internal sealed record TileMaterialPieces(
    IReadOnlyDictionary<string, TilePiece> Bodies,
    IReadOnlyDictionary<string, TilePiece> Tops,
    IReadOnlyDictionary<string, TilePiece> Bottoms,
    IReadOnlyDictionary<string, TilePiece> Edges);

/// <summary>All tiles and decorations in one picture.</summary>
/// <param name="Picture">The picture.</param>
/// <param name="Materials">The pieces of each kind of ground, by its name.</param>
/// <param name="Decorations">The piece of each decoration, by its name.</param>
/// <param name="DecorationArt">The sizes of the decorations.</param>
internal sealed record TileSheet(
    Image Picture,
    IReadOnlyDictionary<string, TileMaterialPieces> Materials,
    IReadOnlyDictionary<string, TilePiece> Decorations,
    IReadOnlyDictionary<string, DecorationArt> DecorationArt)
{
    private const int TileSize = GroundShape.TileSize;

    /// <summary>After how many tiles the pattern of the ground repeats.</summary>
    private const int Versions = TilesArtFile.PatternSize / TileSize;

    /// <summary>The room for blades of grass above the ground, in pixels.</summary>
    private const int RoomAbove = 8;

    /// <summary>How far an upper edge can reach down, in pixels. On a slope that is partly in the tile below.</summary>
    private const int EdgeDepth = 24;

    /// <summary>How far walls and lower edges can reach inside, in pixels.</summary>
    private const int WallDepth = 8;

    /// <summary>How far grass can hang over an edge, in pixels.</summary>
    private const int Overhang = 4;

    /// <summary>How far the piece at the end of an upper edge covers the ground.</summary>
    private const int OverhangInside = 4;

    /// <summary>Draws everything that the text files describe.</summary>
    /// <param name="tiles">The shapes in the ground.</param>
    /// <param name="decorations">The decorations.</param>
    /// <param name="colors">The colors and the light.</param>
    public static TileSheet Draw(TilesArtFile tiles, DecorationsFile decorations, WorldColorsFile colors)
    {
        PictureAtlas atlas = new();
        Shading shading = new(colors.Light);

        Dictionary<string, TileMaterialPieces> materials = new()
        {
            ["ground"] = AddMaterial(atlas, new GroundMaterial(tiles.Ground, shading, tiles.Seed), GroundShape.All),
            ["looseEarth"] = AddMaterial(atlas, new LooseEarthMaterial(tiles.LooseEarth, shading, tiles.Seed + 50), [GroundShape.Solid]),
            ["ledge"] = AddMaterial(atlas, new LedgeMaterial(tiles.Ledge, tiles.Seed + 100), [GroundShape.Solid with { Name = "ledge" }]),
        };

        atlas.StartRow();
        Dictionary<string, TilePiece> pieces = [];

        foreach ((string name, DecorationArt art) in decorations.Decorations.OrderByDescending(pair => pair.Value.Height).ThenBy(pair => pair.Key, StringComparer.Ordinal))
        {
            (int x, int y) = atlas.Add(DecorationPicture.Draw(art, shading, tiles.Seed));

            // Counted from the ground tile that it stands on, or from the ceiling tile that it hangs from.
            int top = art.Hangs ? art.InGround : TileSize + art.Height - art.InGround;
            pieces.Add(name, new TilePiece(x, y, art.Width, art.Height, ((art.TilesWide * TileSize) - art.Width) / 2, top, 1, 1));
        }

        return new TileSheet(atlas.Paint(colors.Materials), materials, pieces, decorations.Decorations);
    }

    private static TileMaterialPieces AddMaterial(PictureAtlas atlas, ITileMaterial material, IReadOnlyList<GroundShape> shapes)
    {
        atlas.StartRow();
        IReadOnlyDictionary<string, TilePiece> bodies = AddForEachShape(shapes, shape => AddBody(atlas, material, shape));
        atlas.StartRow();
        IReadOnlyDictionary<string, TilePiece> tops = AddForEachShape(shapes, shape => AddTop(atlas, material, shape));
        atlas.StartRow();
        IReadOnlyDictionary<string, TilePiece> bottoms = AddForEachShape(shapes, shape => AddBottom(atlas, material, shape));
        atlas.StartRow();

        return new TileMaterialPieces(bodies, tops, bottoms, LeaveOutEmpty(new Dictionary<string, TilePiece?>
        {
            ["left"] = AddSide(atlas, material, isRight: false),
            ["right"] = AddSide(atlas, material, isRight: true),
            ["topLeftEnd"] = AddTopEnd(atlas, material, isRight: false),
            ["topRightEnd"] = AddTopEnd(atlas, material, isRight: true),
            ["upperLeftCorner"] = AddInnerCorner(atlas, material, isRight: false, isUpper: true),
            ["upperRightCorner"] = AddInnerCorner(atlas, material, isRight: true, isUpper: true),
            ["lowerLeftCorner"] = AddInnerCorner(atlas, material, isRight: false, isUpper: false),
            ["lowerRightCorner"] = AddInnerCorner(atlas, material, isRight: true, isUpper: false),
        }));
    }

    private static IReadOnlyDictionary<string, TilePiece> AddForEachShape(IReadOnlyList<GroundShape> shapes, Func<GroundShape, TilePiece?> add)
    {
        return LeaveOutEmpty(shapes.ToDictionary(shape => shape.Name, add));
    }

    private static IReadOnlyDictionary<string, TilePiece> LeaveOutEmpty(IReadOnlyDictionary<string, TilePiece?> pieces)
    {
        return pieces.Where(pair => pair.Value is not null).ToDictionary(pair => pair.Key, pair => pair.Value!);
    }

    private static TilePiece? AddBody(PictureAtlas atlas, ITileMaterial material, GroundShape shape)
    {
        const int Size = TileSize * Versions;
        return Add(atlas, TileSize, TileSize, left: 0, top: TileSize, Versions, Versions, (x, y) =>
        {
            int fromBottom = Size - 1 - y;
            return fromBottom % TileSize < shape.GetHeight(x % TileSize) ? material.GetBody(x, fromBottom) : null;
        });
    }

    private static TilePiece? AddTop(PictureAtlas atlas, ITileMaterial material, GroundShape shape)
    {
        int lowestGround = Math.Min(shape.LeftHeight, shape.RightHeight);
        int height = RoomAbove + TileSize - lowestGround + EdgeDepth;
        return Add(atlas, TileSize, height, left: 0, TileSize + RoomAbove, Versions, rows: 1, (x, y) =>
        {
            int highestPixel = RoomAbove + TileSize - shape.GetHeight(x % TileSize);
            return material.GetTop(x, y - highestPixel);
        });
    }

    private static TilePiece? AddBottom(PictureAtlas atlas, ITileMaterial material, GroundShape shape)
    {
        return Add(atlas, TileSize, WallDepth, left: 0, top: WallDepth, Versions, rows: 1, (x, y) =>
        {
            int fromBottom = WallDepth - 1 - y;
            return fromBottom < shape.GetHeight(x % TileSize) ? material.GetBottom(x, fromBottom) : null;
        });
    }

    private static TilePiece? AddSide(PictureAtlas atlas, ITileMaterial material, bool isRight)
    {
        const int Size = TileSize * Versions;
        return Add(atlas, WallDepth, TileSize, isRight ? TileSize - WallDepth : 0, TileSize, columns: 1, Versions, (x, y) =>
            material.GetSide(Size - 1 - y, isRight ? WallDepth - 1 - x : x, isRight));
    }

    private static TilePiece? AddTopEnd(PictureAtlas atlas, ITileMaterial material, bool isRight)
    {
        const int Width = Overhang + OverhangInside;
        return Add(atlas, Width, EdgeDepth, isRight ? TileSize - OverhangInside : -Overhang, TileSize, columns: 1, rows: 1, (x, y) =>
            material.GetTopEnd((isRight ? Width - 1 - x : x) - Overhang, y));
    }

    private static TilePiece? AddInnerCorner(PictureAtlas atlas, ITileMaterial material, bool isRight, bool isUpper)
    {
        return Add(
            atlas,
            WallDepth,
            WallDepth,
            isRight ? TileSize - WallDepth : 0,
            isUpper ? TileSize : WallDepth,
            columns: 1,
            rows: 1,
            (x, y) => material.GetInnerCorner(isRight ? WallDepth - 1 - x : x, isUpper ? y : WallDepth - 1 - y));
    }

    /// <summary>Draws all versions of a piece as one picture, in which they stand as they do in a level.</summary>
    /// <returns>The piece, or null when the material has nothing to show there.</returns>
    private static TilePiece? Add(
        PictureAtlas atlas, int width, int height, int left, int top, int columns, int rows, Func<int, int, Ink?> findInk)
    {
        InkPicture picture = InkPicture.Draw(width * columns, height * rows, findInk);

        if (picture.IsEmpty)
        {
            return null;
        }

        (int x, int y) = atlas.Add(picture);
        return new TilePiece(x, y, width, height, left, top, columns, rows);
    }
}
