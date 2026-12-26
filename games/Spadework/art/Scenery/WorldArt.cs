using Shvlchck.Core;
using Shvlchck.Games.Spadework.Art.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Art.Scenery;

/// <summary>Everything around the hero.</summary>
/// <param name="Tiles">The tiles and decorations.</param>
/// <param name="Backgrounds">The pictures behind the level, by name.</param>
internal sealed record WorldArt(TileSheet Tiles, IReadOnlyDictionary<string, Image> Backgrounds)
{
    /// <summary>Draws everything that the text files describe.</summary>
    /// <param name="data">The folder with the text files.</param>
    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public static WorldArt Draw(GameData data)
    {
        WorldColorsFile colors = data.Read(WorldColorsFile.FileName, WorldColorsFile.Format);
        TilesArtFile tiles = data.Read(TilesArtFile.FileName, TilesArtFile.Format);
        DecorationsFile decorations = data.Read(DecorationsFile.FileName, DecorationsFile.Format);
        BackgroundFile background = data.Read(BackgroundFile.FileName, BackgroundFile.Format);
        WorldArtCheck.ThrowIfWrong(colors, tiles, decorations, background);

        return new WorldArt(
            TileSheet.Draw(tiles, decorations, colors),
            background.Pictures.ToDictionary(pair => pair.Key, pair => PaintBackground(pair.Value, colors)));
    }

    private static Image PaintBackground(BackgroundArt art, WorldColorsFile colors)
    {
        Image image = new(art.Width, art.Height);
        BackgroundPicture.Draw(art, new Shading(colors.Light)).Paint(image, 0, 0, colors.Materials);
        return image;
    }
}
