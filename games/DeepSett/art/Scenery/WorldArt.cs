using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Art.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Art.Scenery;

/// <summary>Everything around the people and animals.</summary>
/// <param name="Grounds">The ground, the water and the walls of each place.</param>
/// <param name="Things">Houses, trees and so on.</param>
internal sealed record WorldArt(GroundSheet Grounds, ThingSheet Things)
{
    /// <summary>Draws everything that the text files describe.</summary>
    /// <param name="data">The folder with the text files.</param>
    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public static WorldArt Draw(GameData data)
    {
        ColorsFile colors = data.Read(ColorsFile.FileName, ColorsFile.Format);
        GroundsFile grounds = data.Read(GroundsFile.FileName, GroundsFile.Format);
        ThingsFile things = data.Read(ThingsFile.FileName, ThingsFile.Format);
        WorldArtCheck.ThrowIfWrong(colors, grounds, things);
        return new WorldArt(GroundSheet.Draw(grounds, colors), ThingSheet.Draw(things, colors));
    }
}

/// <summary>Where a picture begins in the large picture, from its upper left corner.</summary>
internal readonly record struct SheetPlace(int X, int Y);

/// <summary>The ground that lies on the usual ground of a place.</summary>
/// <param name="Place">
/// Where its pictures are. Each one is as wide as five patterns, one for each <see cref="QuarterCase"/>, and they are below each other.
/// </param>
/// <param name="Pictures">How many there are until its movement begins again.</param>
internal sealed record LaidGroundPieces(SheetPlace Place, int Pictures);

/// <summary>The pieces of one place.</summary>
/// <param name="Ground">One pattern of the usual ground, which is larger than the others.</param>
/// <param name="Marks">The other grounds, by the mark of their tiles.</param>
/// <param name="WallTop">Five patterns, one for each <see cref="QuarterCase"/>.</param>
/// <param name="WallFront">Two fronts beside each other, each as wide as a pattern: one that goes on, and one with ends.</param>
internal sealed record PlacePieces(
    SheetPlace Ground, IReadOnlyDictionary<string, LaidGroundPieces> Marks, SheetPlace WallTop, SheetPlace WallFront);

/// <summary>All grounds and walls in one picture.</summary>
internal sealed record GroundSheet(Image Picture, IReadOnlyDictionary<string, PlacePieces> Places)
{
    private const int Size = GroundsFile.PatternSize;

    private static readonly QuarterCase[] Cases = Enum.GetValues<QuarterCase>();

    public static GroundSheet Draw(GroundsFile file, ColorsFile colors)
    {
        PictureAtlas atlas = new(Size * Cases.Length);
        Shading shading = new(colors.Light);

        // Every pattern gets its own seed, and a place that shares a pattern shares its pictures.
        string[] names = [.. file.Patterns.Keys.Order(StringComparer.Ordinal)];
        Dictionary<string, SheetPlace> plain = [];
        Dictionary<string, LaidGroundPieces> laid = [];
        Dictionary<string, PlacePieces> places = [];

        foreach ((string name, PlaceArt art) in file.Places)
        {
            SheetPlace ground = GetOrAdd(plain, art.Ground, () => AddGround(atlas, CreatePattern(art.Ground, GroundsFile.GroundSize)));
            Dictionary<string, LaidGroundPieces> marks = art.Marks.ToDictionary(
                mark => mark.Key,
                mark => GetOrAdd(laid, mark.Value, () => AddLaidGround(atlas, new LaidGround(file.Patterns[mark.Value], shading, GetSeed(mark.Value)))));
            WallMaterial wall = new(art.Wall, CreatePattern(art.Wall.Top), CreatePattern(art.Wall.Front), GetSeed(art.Wall.Front));
            places.Add(name, new PlacePieces(ground, marks, AddWallTop(atlas, wall), AddWallFront(atlas, wall)));
        }

        return new GroundSheet(atlas.Paint(colors.Materials), places);

        GroundPattern CreatePattern(string name, int size = Size)
        {
            return new GroundPattern(file.Patterns[name], shading, GetSeed(name), size);
        }

        int GetSeed(string name)
        {
            const int SeedsForEach = 100;
            return file.Seed + (Array.IndexOf(names, name) * SeedsForEach);
        }
    }

    private static T GetOrAdd<T>(Dictionary<string, T> known, string name, Func<T> add)
    {
        if (!known.TryGetValue(name, out T? pieces))
        {
            pieces = add();
            known.Add(name, pieces);
        }

        return pieces;
    }

    private static SheetPlace AddGround(PictureAtlas atlas, GroundPattern pattern)
    {
        const int GroundSize = GroundsFile.GroundSize;
        return Add(atlas, GroundSize, GroundSize, (x, y) => pattern.GetInk(x, GroundSize - 1 - y));
    }

    private static LaidGroundPieces AddLaidGround(PictureAtlas atlas, LaidGround ground)
    {
        SheetPlace place = Add(atlas, Size * Cases.Length, Size * ground.Pictures, (x, y) =>
            ground.GetInk(Cases[x / Size], x % Size, Size - 1 - (y % Size), y / Size));
        return new LaidGroundPieces(place, ground.Pictures);
    }

    private static SheetPlace AddWallTop(PictureAtlas atlas, WallMaterial wall)
    {
        return Add(atlas, Size * Cases.Length, Size, (x, y) => wall.GetTop(Cases[x / Size], x % Size, Size - 1 - y));
    }

    private static SheetPlace AddWallFront(PictureAtlas atlas, WallMaterial wall)
    {
        return Add(atlas, Size * 2, WallMaterial.FrontHeight, (x, y) => wall.GetFront(isEnd: x >= Size, x % Size, y));
    }

    private static SheetPlace Add(PictureAtlas atlas, int width, int height, Func<int, int, Ink?> findInk)
    {
        atlas.StartRow();
        (int x, int y) = atlas.Add(InkPicture.Draw(width, height, findInk));
        return new SheetPlace(x, y);
    }
}

/// <summary>All things in one picture.</summary>
/// <param name="Picture">The picture.</param>
/// <param name="Places">Where each thing is in it.</param>
/// <param name="Art">The sizes of the things.</param>
internal sealed record ThingSheet(Image Picture, IReadOnlyDictionary<string, SheetPlace> Places, IReadOnlyDictionary<string, ThingArt> Art)
{
    public static ThingSheet Draw(ThingsFile file, ColorsFile colors)
    {
        PictureAtlas atlas = new();
        Shading shading = new(colors.Light);
        Dictionary<string, SheetPlace> places = [];

        foreach ((string name, ThingArt art) in file.Things.OrderByDescending(pair => pair.Value.Height).ThenBy(pair => pair.Key, StringComparer.Ordinal))
        {
            (int x, int y) = atlas.Add(ThingPicture.Draw(art, shading, file.Seed));
            places.Add(name, new SheetPlace(x, y));
        }

        return new ThingSheet(atlas.Paint(colors.Materials), places, file.Things);
    }
}
