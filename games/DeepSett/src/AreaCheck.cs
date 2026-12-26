using Shvlchck.Games.DeepSett.Files;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.DeepSett;

/// <summary>Finds mistakes in an area that no schema can find.</summary>
/// <param name="file">The file of the area.</param>
/// <param name="map">Its tiles.</param>
/// <param name="pictures">Everything that can be in an area.</param>
internal sealed class AreaCheck(AreaFile file, TileMap map, AreaPictures pictures)
{
    private readonly Dictionary<(int Column, int Row), string> marks = map.Marks.ToDictionary(mark => (mark.Column, mark.Row), mark => mark.Name);

    /// <summary>Says what is wrong and how to correct it. It is empty when everything is right.</summary>
    public IReadOnlyList<string> FindMistakes()
    {
        if (!pictures.Grounds.Places.TryGetValue(file.Place, out PlacePictures? place))
        {
            return [$"There is no place '{file.Place}' in {GroundsFile.FileName}. The places are {ListNames(pictures.Grounds.Places.Keys)}."];
        }

        return [.. FindUnknownMarks(place), .. FindTilesOfSideView(), .. FindWrongShapes(place), .. FindWrongCovers(), .. FindWrongStart()];
    }

    private IEnumerable<string> FindUnknownMarks(PlacePictures place)
    {
        string[] others = [AreaMark.Start, AreaMark.Covered, AreaMark.Honeyguide];
        HashSet<string> known =
            [.. others, .. AreaMark.Enemies.Keys, .. place.Marks.Keys, .. pictures.Things.Things.Keys, .. pictures.Villagers];

        return map.Marks
            .Where(mark => !known.Contains(mark.Name))
            .DistinctBy(mark => mark.Name)
            .Select(mark => $"{mark.Place}: No picture is known for the mark '{mark.Name}'. Correct it in the legend. The grounds of the place "
                + $"'{file.Place}' are {ListNames(place.Marks.Keys)}. The things are in {ThingsFile.FileName}, the villagers are "
                + $"{ListNames(pictures.Villagers)}, and the animals are {ListNames([.. AreaMark.Enemies.Keys, AreaMark.Honeyguide])}.");
    }

    /// <summary>A slope or a ledge would stop her at places that nobody can see from above.</summary>
    private IEnumerable<string> FindTilesOfSideView()
    {
        return file.Map.Legend
            .Where(tile => tile.Value.Shape is not (TileShape.Empty or TileShape.Solid))
            .Select(tile => $"The tile '{tile.Key}' of the legend is a slope or a ledge. Seen from above, use only 'empty' and 'solid'.");
    }

    /// <summary>Whoever looks at the picture must be able to say where she can walk.</summary>
    private IEnumerable<string> FindWrongShapes(PlacePictures place)
    {
        return map.Marks
            .DistinctBy(mark => mark.Name)
            .Select(mark => (Mark: mark, Shape: map.GetShape(mark.Column, mark.Row), Needed: FindNeededShape(mark.Name, place)))
            .Where(tile => tile.Shape is TileShape.Empty or TileShape.Solid && tile.Needed is not null && tile.Shape != tile.Needed.Value.Shape)
            .Select(tile =>
                $"{tile.Mark.Place}: The mark '{tile.Mark.Name}' is {tile.Needed!.Value.Meaning}, so its tile must have the shape "
                    + $"'{(tile.Needed.Value.Shape == TileShape.Empty ? "empty" : "solid")}'.");
    }

    private (TileShape Shape, string Meaning)? FindNeededShape(string mark, PlacePictures place)
    {
        if (AreaMark.Enemies.ContainsKey(mark))
        {
            return (TileShape.Empty, "where an enemy lives");
        }

        if (pictures.Things.Things.TryGetValue(mark, out ThingEntry? thing))
        {
            return thing.IsFlat ? (TileShape.Empty, "a thing that lies flat") : (TileShape.Solid, "a thing that stands there");
        }

        return mark switch
        {
            AreaMark.Start => (TileShape.Empty, "where the hero starts"),
            AreaMark.Honeyguide => (TileShape.Empty, "where a bird sits"),
            AreaMark.Water => (TileShape.Solid, "water"),
            AreaMark.Covered => (TileShape.Solid, "a part of a thing"),
            _ when place.Marks.ContainsKey(mark) => (TileShape.Empty, "ground to walk on"),
            _ when pictures.Villagers.Contains(mark) => (TileShape.Solid, "a villager"),
            _ => null,
        };
    }

    /// <summary>A house must be solid where it shows, and nothing may be solid where nothing shows.</summary>
    private IEnumerable<string> FindWrongCovers()
    {
        HashSet<(int Column, int Row)> covered = [];

        foreach (TileMark mark in map.Marks)
        {
            if (!pictures.Things.Things.TryGetValue(mark.Name, out ThingEntry? thing))
            {
                continue;
            }

            (int Column, int Row)[] others = [.. ListOtherTiles(mark, thing)];
            covered.UnionWith(others);

            if (others.Any(tile => marks.GetValueOrDefault(tile) != AreaMark.Covered))
            {
                yield return $"{mark.Place}: The thing '{mark.Name}' covers {thing.TilesWide} x {thing.TilesDeep} tiles. Put its mark on the lower left "
                    + $"one, and tiles with the mark '{AreaMark.Covered}' on all others.";
            }
        }

        if (map.Marks.FirstOrDefault(mark => mark.Name == AreaMark.Covered && !covered.Contains((mark.Column, mark.Row))) is TileMark alone)
        {
            yield return $"{alone.Place}: The tile in column {alone.Column + 1} from the left and row {alone.Row + 1} from the bottom has the mark "
                + $"'{AreaMark.Covered}', but no thing covers it. Remove it, or put the thing where it belongs.";
        }
    }

    private static IEnumerable<(int Column, int Row)> ListOtherTiles(TileMark mark, ThingEntry thing)
    {
        return Enumerable.Range(0, thing.TilesWide)
            .SelectMany(right => Enumerable.Range(0, thing.TilesDeep).Select(back => (mark.Column + right, mark.Row + back)))
            .Skip(1);
    }

    private IEnumerable<string> FindWrongStart()
    {
        int starts = map.Marks.Count(mark => mark.Name == AreaMark.Start);

        if (starts != 1)
        {
            yield return $"The map has {starts} tiles with the mark '{AreaMark.Start}', but it needs exactly one.";
        }
    }

    private static string ListNames(IEnumerable<string> names)
    {
        return string.Join(", ", names.Order(StringComparer.Ordinal));
    }
}
