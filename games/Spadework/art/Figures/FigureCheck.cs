using Shvlchck.Games.Spadework.Art.Files;

namespace Shvlchck.Games.Spadework.Art.Figures;

/// <summary>Finds the mistakes in a figure that no schema can find.</summary>
/// <param name="file">The figure.</param>
/// <param name="colors">The colors.</param>
internal sealed class FigureCheck(FigureFile file, ColorsFile colors)
{
    private readonly HashSet<string> partNames = [.. file.Parts.Select(part => part.Name)];

    /// <returns>What is wrong and how to correct it, or null.</returns>
    public string? FindMistake()
    {
        return FindMistakeInParts()
            ?? file.Motions
                .Select(pair => FindMistake(pair.Value) is string mistake ? $"The movement '{pair.Key}': {mistake}" : null)
                .FirstOrDefault(mistake => mistake is not null);
    }

    private string? FindMistakeInParts()
    {
        HashSet<string> before = [];

        foreach (FigurePart part in file.Parts)
        {
            if (!before.Add(part.Name))
            {
                return $"Two parts are named '{part.Name}'. Give each one its own name.";
            }

            // A parent can come later in the list, because the order says only what covers what. So a circle has to be looked for.
            if (FindMistakeInParents(part) is string mistake)
            {
                return mistake;
            }

            if (part.Layers.Select(FindMistake).FirstOrDefault(found => found is not null) is string wrongLayer)
            {
                return $"The part '{part.Name}': {wrongLayer}";
            }
        }

        return null;
    }

    private string? FindMistakeInParents(FigurePart part)
    {
        string? parent = part.Parent;

        for (int count = 0; parent is not null; count++)
        {
            if (!partNames.Contains(parent))
            {
                return $"The part '{part.Name}' belongs to '{parent}', which is not there. {ListParts()}";
            }

            if (count > file.Parts.Count)
            {
                return $"The part '{part.Name}' belongs to itself by way of its parents. Remove one 'parent'.";
            }

            parent = file.Parts.First(candidate => candidate.Name == parent).Parent;
        }

        return null;
    }

    private string? FindMistake(FigureLayer layer)
    {
        if (!colors.Materials.ContainsKey(layer.Material))
        {
            return $"There is no material '{layer.Material}'. The materials are {string.Join(", ", colors.Materials.Keys)}.";
        }

        if (layer.Points.Any(point => point.Count != 2))
        {
            return "Each point needs two numbers, such as [3, 4].";
        }

        return layer.Shape switch
        {
            FigureShape.Round when layer.Points.Count != 2 || layer.Points[1].Any(radius => radius <= 0f) =>
                "A 'round' shape needs two points: its middle, and how far it reaches to the side and up, which is more than 0.",
            FigureShape.Round => null,
            _ when layer.Tone is null => "Only a 'round' shape gets its tones from the light. Add 'tone'.",
            FigureShape.Area when layer.Points.Count < 3 => "An 'area' needs at least three points.",
            FigureShape.Line when layer.Points.Count < 2 || layer.Thickness is null => "A 'line' needs at least two points and 'thickness'.",
            FigureShape.Pixels when layer.Points.Count < 1 => "'pixels' need at least one point.",
            _ => null,
        };
    }

    private string? FindMistake(FigureMotion motion)
    {
        string? unknown = motion.Moves.Keys.Concat(motion.Shows ?? []).FirstOrDefault(name => !partNames.Contains(name));

        return MotionTimingCheck.FindMistake(motion, [.. file.Motions.Keys])
            ?? (unknown is null ? null : $"There is no part '{unknown}'. {ListParts()}")
            ?? motion.Moves
                .Select(pair => FindMistake(pair.Value, motion) is string mistake ? $"The part '{pair.Key}': {mistake}" : null)
                .FirstOrDefault(mistake => mistake is not null);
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
            : null;
    }

    private string ListParts()
    {
        return $"The parts are {string.Join(", ", partNames)}.";
    }
}
