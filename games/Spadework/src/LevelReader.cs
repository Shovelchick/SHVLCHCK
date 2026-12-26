using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Creatures;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.Spadework;

/// <summary>Finds everything that the marks of a map mean, and the mistakes in it.</summary>
/// <param name="entry">What the file says.</param>
/// <param name="file">The contents of the same file, to find the line and column of a mistake.</param>
/// <param name="map">The map of the file, which is known to be right.</param>
/// <param name="rules">How everything works. The hero and the creatures need room.</param>
/// <param name="needsExit">Whether a map without an exit is a mistake. Tests draw small rooms without one.</param>
internal sealed class LevelReader(LevelFile entry, byte[] file, TileMap map, RoomRules rules, bool needsExit = true)
{
    /// <summary>How often the way of something that moves is looked at, for each tile of it.</summary>
    private const int LooksPerTile = 8;

    /// <summary>The way of a bee is a curve, and this many places on it are enough to see all tiles that it passes.</summary>
    private const int LooksPerRound = 720;

    /// <summary>One wrong mark in the legend can make a hundred mistakes. The first ones are enough to see that.</summary>
    private const int MostListedMistakes = 20;

    private readonly MarkedTiles looseEarth = new(map, LevelMark.OfLooseEarth);
    private readonly List<MapMistake> mistakes = [];

    private IReadOnlyDictionary<string, PlatformEntry> PlatformEntries { get; } =
        entry.Platforms ?? new Dictionary<string, PlatformEntry>();

    /// <summary>Reads the level.</summary>
    /// <param name="foundMistakes">Everything that is wrong, in reading order.</param>
    /// <returns>The level, or null when there are mistakes.</returns>
    public Level? Read(out IReadOnlyList<MapMistake> foundMistakes)
    {
        CheckPlatformNames();

        foreach (TileMark mark in map.Marks)
        {
            CheckMark(mark);
        }

        TileMark? start = FindOnlyOne(LevelMark.Start);
        TileMark? goldenEgg = FindOnlyOne(LevelMark.GoldenEgg, LevelMark.BuriedGoldenEgg);
        TileMark? exit = FindOnlyOne(LevelMark.Exit);

        if (start is null)
        {
            AddMissingMark("start", LevelMark.Start);
        }

        if (needsExit && exit is null)
        {
            AddMissingMark("exit", LevelMark.Exit);
        }

        LevelContents contents = new()
        {
            Seeds = FindPlaces(LevelMark.Seed, LevelMark.BuriedSeed),
            GoldenEgg = GetPlace(goldenEgg),
            Spikes = FindPlaces(LevelMark.Spikes),
            Checkpoints = FindPlaces(LevelMark.Checkpoint),
            Exit = GetPlace(exit),
            Platforms = [.. FindPlatforms()],
            Creatures = [.. map.Marks
                .Where(mark => LevelMark.Creatures.ContainsKey(mark.Name))
                .Select(mark => new CreaturePlace(LevelMark.Creatures[mark.Name], mark.BottomCenter))],
        };

        foundMistakes = [.. mistakes
            .OrderBy(mistake => mistake.Place.Line)
            .ThenBy(mistake => mistake.Place.Column)
            .Take(MostListedMistakes)];
        return mistakes.Count == 0 ? new Level(entry.Name, map, start!.BottomCenter, looseEarth, contents) : null;
    }

    private void AddMissingMark(string what, string mark)
    {
        mistakes.Add(new MapMistake(
            JsonPlaceFinder.FindValue(file, $"{LevelFile.MapPath}.rows"),
            $"The map has no {what}. Give an empty tile of the legend the mark '{mark}', and draw it once."));
    }

    private static Vector2? GetPlace(TileMark? mark)
    {
        return mark?.BottomCenter;
    }

    private void CheckPlatformNames()
    {
        foreach (string name in PlatformEntries.Keys)
        {
            string? message = LevelMark.OfLooseEarth.Contains(name) || LevelMark.OfEmptyTiles.Contains(name)
                ? $"A platform cannot be named '{name}', because this mark already means something else. Choose another name."
                : map.Marks.All(mark => mark.Name != name)
                ? $"The map does not have the platform '{name}'. Give an empty tile of the legend the mark '{name}', and draw it as often "
                    + "side by side as the platform is wide."
                : null;

            if (message is not null)
            {
                mistakes.Add(new MapMistake(JsonPlaceFinder.FindName(file, LevelFile.PlatformsPath, name), message));
            }
        }
    }

    private void CheckMark(TileMark mark)
    {
        if (LevelMark.OfLooseEarth.Contains(mark.Name))
        {
            AddIf(
                map.GetShape(mark.Column, mark.Row) != TileShape.Solid,
                mark,
                $"The mark '{mark.Name}' is only for tiles with the shape 'solid', because the shovel digs whole tiles.");
        }
        else if (LevelMark.OfEmptyTiles.Contains(mark.Name) || PlatformEntries.ContainsKey(mark.Name))
        {
            CheckMarkInAir(mark);
        }
        else
        {
            IEnumerable<string> known = [.. LevelMark.OfLooseEarth, .. LevelMark.OfEmptyTiles, .. PlatformEntries.Keys];
            mistakes.Add(new MapMistake(
                mark.Place,
                $"The game does not know the mark '{mark.Name}'. Use one of {string.Join(", ", known.Order(StringComparer.Ordinal))}, "
                    + "add a platform with this name to 'platforms', or leave the mark out."));
        }
    }

    private void CheckMarkInAir(TileMark mark)
    {
        if (map.GetShape(mark.Column, mark.Row) != TileShape.Empty)
        {
            AddIf(true, mark, $"The mark '{mark.Name}' is only for tiles with the shape 'empty'.");
            return;
        }

        bool isOnHardGround = map.GetShape(mark.Column, mark.Row - 1) == TileShape.Solid && !looseEarth.Contains(mark.Column, mark.Row - 1);
        AddIf(
            LevelMark.OnHardGround.Contains(mark.Name) && !isOnHardGround,
            mark,
            $"The mark '{mark.Name}' needs a tile with the shape 'solid' below it that is no loose earth, so that it always has ground.");

        if (mark.Name is LevelMark.Start or LevelMark.Checkpoint or LevelMark.Exit)
        {
            CharacterSize size = rules.Feel.Size;
            AddIf(
                !TileBox.Fits(map, size.TilesWide, size.TilesHigh, mark.BottomCenter),
                mark,
                $"The character has no room at the {mark.Name}. It is {size.TilesWide} tiles wide and {size.TilesHigh} "
                    + $"tiles high, so the {mark.Name} and the tiles above it must be empty.");
        }
        else if (LevelMark.Creatures.TryGetValue(mark.Name, out CreatureKind kind))
        {
            CheckCreature(mark, kind);
        }
    }

    private void CheckCreature(TileMark mark, CreatureKind kind)
    {
        if (kind == CreatureKind.Bee)
        {
            BeeRules bee = rules.Creatures.Bee;
            AddIf(
                !HasRoomToFly(mark.BottomCenter, bee),
                mark,
                $"The bee needs air for its whole way. It flies {bee.TilesToEachSide} tiles to each side and {bee.TilesUpAndDown} tiles up "
                    + "and down.");
            return;
        }

        TouchSize size = kind == CreatureKind.Beetle ? rules.Creatures.Beetle.Size : rules.Creatures.Frog.Size;
        AddIf(
            map.GetShape(mark.Column, mark.Row - 1) == TileShape.Empty,
            mark,
            $"The {mark.Name} has no ground. Put it into the tile above the ground.");
        AddIf(
            !TileBox.Fits(map, size.TilesWide, size.TilesHigh, mark.BottomCenter),
            mark,
            $"The {mark.Name} has no room here. It is {size.TilesWide} tiles wide and {size.TilesHigh} tiles high.");
    }

    private bool HasRoomToFly(Vector2 home, BeeRules bee)
    {
        return Enumerable.Range(0, LooksPerRound)
            .Select(look => TouchArea.At(home + Bee.FindShift(bee, (float)look / LooksPerRound), bee.Size))
            .All(IsAir);
    }

    /// <summary>Finds a tile that the level can have only once.</summary>
    private TileMark? FindOnlyOne(params IReadOnlyList<string> names)
    {
        List<TileMark> found = [.. map.Marks.Where(mark => names.Contains(mark.Name))];

        foreach (TileMark mark in found.Skip(1))
        {
            mistakes.Add(new MapMistake(
                mark.Place,
                $"The map can have only one '{names[0]}', and it is already in {found[0].Place}. "
                    + "Remove one of them."));
        }

        return found.FirstOrDefault();
    }

    /// <summary>Finds all places with a mark, from the left to the right.</summary>
    private Vector2[] FindPlaces(params IReadOnlyList<string> names)
    {
        return [.. map.Marks.Where(mark => names.Contains(mark.Name)).Select(mark => mark.BottomCenter).OrderBy(place => place.X).ThenBy(place => place.Y)];
    }

    /// <summary>Tiles side by side with the name of a platform are one platform. The same name can be in the map more than once.</summary>
    private IEnumerable<PlatformRoute> FindPlatforms()
    {
        foreach (TileMark mark in map.Marks.Where(mark => PlatformEntries.ContainsKey(mark.Name)))
        {
            if (HasMark(mark.Column - 1, mark))
            {
                continue;
            }

            int width = 1;

            while (HasMark(mark.Column + width, mark))
            {
                width++;
            }

            PlatformEntry platform = PlatformEntries[mark.Name];
            PlatformRoute route = new(
                new Vector2(mark.Column, mark.Row + 1),
                width,
                new Vector2(platform.TilesRight, platform.TilesUp),
                platform.SecondsOneWay,
                platform.SecondsWaiting);
            AddIf(
                !HasRoomToMove(route),
                mark,
                $"The platform '{mark.Name}' needs air for its whole way and must stay in the map. It is {width} tiles wide and goes "
                    + $"{platform.TilesRight} tiles to the right and {platform.TilesUp} tiles up.");
            yield return route;
        }
    }

    private bool HasMark(int column, TileMark like)
    {
        return map.Marks.Any(mark => mark.Column == column && mark.Row == like.Row && mark.Name == like.Name);
    }

    private bool HasRoomToMove(PlatformRoute route)
    {
        int looks = Math.Max(1, (int)MathF.Ceiling(route.Way.Length() * LooksPerTile));
        return Enumerable.Range(0, looks + 1)
            .Select(look => route.UpperLeft + (route.Way * look / looks))
            .All(upperLeft => IsAir(new TouchArea(upperLeft.X, upperLeft.Y - 1f, upperLeft.X + route.TilesWide, upperLeft.Y)));
    }

    /// <summary>Says whether an area is in the map and has nothing in it.</summary>
    private bool IsAir(TouchArea area)
    {
        if (area.Left < 0f || area.Bottom < 0f || area.Right > map.Columns || area.Top > map.Rows)
        {
            return false;
        }

        for (int column = (int)MathF.Floor(area.Left); column < area.Right; column++)
        {
            for (int row = (int)MathF.Floor(area.Bottom); row < area.Top; row++)
            {
                if (map.GetShape(column, row) != TileShape.Empty)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private void AddIf(bool isMistake, TileMark mark, string message)
    {
        if (isMistake)
        {
            mistakes.Add(new MapMistake(mark.Place, message));
        }
    }
}
