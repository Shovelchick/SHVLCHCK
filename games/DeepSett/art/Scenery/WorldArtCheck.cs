using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Art.Files;
using Shvlchck.Games.DeepSett.Art.Puppets;

namespace Shvlchck.Games.DeepSett.Art.Scenery;

/// <summary>Finds the mistakes in the text files of the world that no schema can find.</summary>
internal static class WorldArtCheck
{
    /// <exception cref="ShvlchckException">Thrown when there is a mistake. The message lists all of them.</exception>
    public static void ThrowIfWrong(ColorsFile colors, GroundsFile grounds, ThingsFile things)
    {
        List<string> mistakes =
        [
            .. grounds.Patterns.SelectMany(pattern => FindMistakes(pattern.Key, pattern.Value)),
            .. grounds.Places.SelectMany(place => FindMistakes(place.Key, place.Value, grounds)),
            .. things.Things.SelectMany(thing => FindMistakes(thing.Key, thing.Value)),
            .. FindMissingMaterials(colors, grounds, things),
        ];

        if (mistakes.Count > 0)
        {
            throw new ShvlchckException(MotionLibrary.ErrorCode, string.Join(Environment.NewLine, mistakes));
        }
    }

    private static IEnumerable<string> FindMistakes(string name, GroundArt art)
    {
        (string Name, int Value)[] sizes =
            [("spotSize", art.SpotSize), ("cells.width", art.Cells?.Width ?? 1), ("cells.height", art.Cells?.Height ?? 1)];

        foreach ((string sizeName, int value) in sizes.Where(size => GroundsFile.PatternSize % size.Value != 0))
        {
            yield return $"{GroundsFile.FileName}: '{sizeName}' of '{name}' is {value}, and the pattern would have a seam. Use 4, 8, 16, 32 or 64.";
        }

        if (art.Stamps.Any(stamp => stamp.Rows.Count == 0 || stamp.Rows.Any(row => row.Length != stamp.Rows[0].Length || row.Length == 0)))
        {
            yield return $"{GroundsFile.FileName}: All 'rows' of a stamp of '{name}' must have the same number of letters. Fill them up with dots.";
        }
    }

    private static IEnumerable<string> FindMistakes(string name, PlaceArt art, GroundsFile file)
    {
        IEnumerable<string> patterns = [art.Ground, .. art.Marks.Values, art.Wall.Top, art.Wall.Front];

        foreach (string pattern in patterns.Distinct().Where(pattern => !file.Patterns.ContainsKey(pattern)))
        {
            yield return $"{GroundsFile.FileName}: The place '{name}' needs the pattern '{pattern}', which is not in 'patterns'. The patterns are "
                + $"{string.Join(", ", file.Patterns.Keys)}.";
        }

        foreach (string pattern in art.Marks.Values.Where(pattern => file.Patterns.TryGetValue(pattern, out GroundArt? ground) && ground.Edge is null))
        {
            yield return $"{GroundsFile.FileName}: The pattern '{pattern}' lies on the ground of '{name}', so it needs an 'edge'.";
        }

        string[] missing = [.. file.Places.Values.SelectMany(place => place.Marks.Keys).Distinct().Except(art.Marks.Keys)];

        if (missing.Length > 0)
        {
            yield return $"{GroundsFile.FileName}: Every place needs the same marks, and '{name}' has no {string.Join(", ", missing)}.";
        }
    }

    private static IEnumerable<string> FindMistakes(string name, ThingArt art)
    {
        if (art.Width % 2 != 0)
        {
            yield return $"{ThingsFile.FileName}: 'width' of '{name}' must be an even number, so that the thing stands on whole pixels.";
        }

        if (art.Shadow is { Count: not 4 })
        {
            yield return $"{ThingsFile.FileName}: 'shadow' of '{name}' needs four numbers.";
        }

        foreach (ThingLayer layer in art.Layers)
        {
            int numbers = layer.Shape switch
            {
                ThingShape.Balls => 4,
                ThingShape.Leaves => 3,
                _ => 2,
            };

            if (layer.Points.Count == 0 || layer.Points.Any(point => point.Count != numbers))
            {
                yield return $"{ThingsFile.FileName}: The '{layer.Material}' in '{name}' needs points with {numbers} numbers each.";
            }

            if (layer.Shape == ThingShape.Letters && layer.Rows is null)
            {
                yield return $"{ThingsFile.FileName}: The letters of the '{layer.Material}' in '{name}' need 'rows'.";
            }
        }
    }

    private static IEnumerable<string> FindMissingMaterials(ColorsFile colors, GroundsFile grounds, ThingsFile things)
    {
        IEnumerable<string?> names =
        [
            ThingPicture.ShadowMaterial,
            .. grounds.Patterns.Values.SelectMany(art => new[] { art.Material, art.Cells?.Material, art.Edge?.Bank?.Material }),
            .. grounds.Patterns.Values.SelectMany(art => art.Stamps).SelectMany(stamp => new[] { stamp.Material, stamp.OtherMaterial }),
            .. grounds.Places.Values.Select(place => place.Wall.Fringe?.Material),
            .. things.Things.Values.SelectMany(thing => thing.Layers).Select(layer => layer.Material),
        ];

        return names
            .Where(name => name is not null && !colors.Materials.ContainsKey(name))
            .Distinct()
            .Select(name => $"{ColorsFile.FileName}: There is no material '{name}', but the pictures need it. Add it.");
    }
}
