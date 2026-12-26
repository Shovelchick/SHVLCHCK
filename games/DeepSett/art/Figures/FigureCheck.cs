using Shvlchck.Games.DeepSett.Art.Files;

namespace Shvlchck.Games.DeepSett.Art.Figures;

/// <summary>Finds the mistakes in a figure that no schema can find.</summary>
/// <param name="file">The figure.</param>
/// <param name="colors">The colors.</param>
internal sealed class FigureCheck(FigureFile file, ColorsFile colors)
{
    private readonly HashSet<string> partNames = [.. file.Parts.SelectMany(Figure.GetNames)];

    /// <returns>Everything that is wrong, and how to correct it.</returns>
    public IEnumerable<string> FindMistakes()
    {
        return
        [
            .. FindMistakesInOrder(),
            .. file.Parts.SelectMany(part => FindMistakes(part).Select(mistake => $"The part '{part.Name}': {mistake}")),
            .. file.Motions.SelectMany(motion => FindMistakes(motion.Value).Select(mistake => $"The movement '{motion.Key}': {mistake}")),
        ];
    }

    private IEnumerable<string> FindMistakesInOrder()
    {
        Dictionary<string, FigurePart> before = [];

        foreach (FigurePart part in file.Parts)
        {
            if (part.Parent is string parentName)
            {
                if (!before.TryGetValue(parentName, out FigurePart? parent))
                {
                    yield return $"The part '{part.Name}' belongs to '{parentName}', which must come before it in 'parts'.";
                }
                else if (parent.IsPair == true && part.IsPair != true)
                {
                    yield return $"The part '{part.Name}' belongs to the pair '{parentName}', so it must be a pair too.";
                }
            }

            if (!before.TryAdd(part.Name, part))
            {
                yield return $"Two parts are named '{part.Name}'. Give each one its own name.";
            }
        }
    }

    private IEnumerable<string> FindMistakes(FigurePart part)
    {
        if (part.At.Count != 3)
        {
            yield return "'at' needs three numbers: forward, up and to its right.";
        }

        if (part.Limb is FigureLimb limb)
        {
            FigurePart? end = file.Parts.FirstOrDefault(other => other.Name == limb.To);

            if (end is null || (end.IsPair == true && part.IsPair != true))
            {
                yield return $"Its limb ends at '{limb.To}', which is not a part, or which is a pair while this is not one. {ListParts()}";
            }

            if (limb.Thickness.Count != 2)
            {
                yield return "'thickness' needs two numbers, for the upper and the lower half.";
            }
        }

        IEnumerable<string?> materials =
        [
            part.Limb?.Material, part.Limb?.LowerMaterial,
            .. (part.Shape?.Layers ?? []).Select(layer => layer.Material),
            .. (part.Shape?.Pixels ?? []).Select(pixels => pixels.Material),
        ];

        foreach (string? material in materials.Distinct().Where(name => name is not null && !colors.Materials.ContainsKey(name)))
        {
            yield return $"There is no material '{material}'. The materials are {string.Join(", ", colors.Materials.Keys)}.";
        }
    }

    private IEnumerable<string> FindMistakes(FigureMotion motion)
    {
        if (MotionTimingCheck.FindMistake(motion, [.. file.Motions.Keys]) is string mistake)
        {
            yield return mistake;
        }

        if (motion.EyesClosed?.Any(times => times.Count != 2 || times[0] > times[1]) == true)
        {
            yield return "'eyesClosed' needs the first and the last picture of each time, such as [[4, 6]].";
        }

        foreach ((string name, FigureTrack track) in motion.Moves)
        {
            if (!partNames.Contains(name))
            {
                yield return $"There is no part '{name}'. {ListParts()}";
            }
            else if (FindMistake(track, motion) is string wrong)
            {
                yield return $"The part '{name}': {wrong}";
            }
        }
    }

    private static string? FindMistake(FigureTrack track, FigureMotion motion)
    {
        if (track.Keys is null == track.Like is null)
        {
            return "It needs either 'keys' or 'like', and not both.";
        }

        if (track.Like is string like && (!motion.Moves.TryGetValue(like, out FigureTrack? other) || other.Keys is null))
        {
            return $"It moves like '{like}', which has no keys of its own in this movement.";
        }

        if (track.FramesLater is not null && !motion.Repeats)
        {
            return "'framesLater' works only in a movement that repeats.";
        }

        if (track.Keys is null)
        {
            return null;
        }

        return track.Keys.Count == 0 ? "It has no keys. Add at least one, or remove the part."
            : track.Keys.Zip(track.Keys.Skip(1)).Any(pair => pair.Second.At <= pair.First.At) ? "Its keys must be in their order."
            : track.Keys.Any(key => key.Move is { Count: not 3 }) ? "'move' needs three numbers: forward, up and to its right."
            : null;
    }

    private string ListParts()
    {
        return $"The parts are {string.Join(", ", partNames)}.";
    }
}
