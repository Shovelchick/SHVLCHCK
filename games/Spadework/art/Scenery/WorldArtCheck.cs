using Shvlchck.Core;
using Shvlchck.Games.Spadework.Art.Files;
using Shvlchck.Games.Spadework.Art.Puppets;

namespace Shvlchck.Games.Spadework.Art.Scenery;

/// <summary>Finds the mistakes in the text files of the world that no schema can find.</summary>
internal static class WorldArtCheck
{
    /// <summary>The materials that the program itself uses for the tiles.</summary>
    private static readonly string[] TileMaterials = ["earth", "stone", "grass", "looseEarth", "pebble", "plank", "iron"];

    /// <exception cref="ShvlchckException">Thrown when there is a mistake. The message lists all of them.</exception>
    public static void ThrowIfWrong(WorldColorsFile colors, TilesArtFile tiles, DecorationsFile decorations, BackgroundFile background)
    {
        List<string> mistakes =
        [
            .. FindMistakesOfSizes(tiles),
            .. FindMistakesOfDecorations(decorations),
            .. FindMissingMaterials(colors, decorations, background),
        ];

        if (mistakes.Count > 0)
        {
            throw new ShvlchckException(MotionLibrary.ErrorCode, string.Join(Environment.NewLine, mistakes));
        }
    }

    private static IEnumerable<string> FindMistakesOfSizes(TilesArtFile tiles)
    {
        (string Name, int Value)[] sizes =
        [
            ("stoneWidth", tiles.Ground.StoneWidth),
            ("stoneHeight", tiles.Ground.StoneHeight),
            ("clodWidth", tiles.LooseEarth.ClodWidth),
            ("clodHeight", tiles.LooseEarth.ClodHeight),
            ("plankLength", tiles.Ledge.PlankLength),
        ];

        return sizes
            .Where(size => TilesArtFile.PatternSize % size.Value != 0)
            .Select(size => $"{TilesArtFile.FileName}: '{size.Name}' is {size.Value}, and the pattern would have a seam. Use 4, 8, 16, 32, 64 or 128.");
    }

    private static IEnumerable<string> FindMistakesOfDecorations(DecorationsFile file)
    {
        foreach ((string name, DecorationArt art) in file.Decorations)
        {
            if (art.Width % 2 != 0 || art.Height % 2 != 0 || art.InGround % 2 != 0)
            {
                yield return $"{DecorationsFile.FileName}: 'width', 'height' and 'inGround' of '{name}' must be even numbers.";
            }

            foreach (DecorationLayer layer in art.Layers)
            {
                int numbers = layer.Shape is DecorationShape.Balls or DecorationShape.Leaves ? 3 : 2;

                if (layer.Points.Any(point => point.Count != numbers))
                {
                    yield return $"{DecorationsFile.FileName}: Each point of the '{layer.Material}' in '{name}' needs {numbers} numbers.";
                }
            }
        }
    }

    private static IEnumerable<string> FindMissingMaterials(WorldColorsFile colors, DecorationsFile decorations, BackgroundFile background)
    {
        IEnumerable<string> names =
        [
            .. TileMaterials,
            .. decorations.Decorations.Values.SelectMany(art => art.Layers).Select(layer => layer.Material),
            .. background.Pictures.Values.SelectMany(GetMaterials),
        ];

        return names
            .Distinct()
            .Where(name => !colors.Materials.ContainsKey(name))
            .Select(name => $"{WorldColorsFile.FileName}: There is no material '{name}', but the pictures need it. Add it.");
    }

    private static IEnumerable<string> GetMaterials(BackgroundArt art)
    {
        return
        [
            .. art.Sky is SkyArt sky ? new[] { sky.Material } : [],
            .. art.Clouds.Select(cloud => cloud.Material),
            .. art.Ridges.Select(ridge => ridge.Material),
            .. art.Ridges.Where(ridge => ridge.Trees is not null).Select(ridge => ridge.Trees!.Material),
        ];
    }
}
