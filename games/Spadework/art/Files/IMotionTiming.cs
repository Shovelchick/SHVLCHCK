namespace Shvlchck.Games.Spadework.Art.Files;

/// <summary>What every movement has, whether a person or a small figure moves.</summary>
internal interface IMotionTiming
{
    int Frames { get; }

    int? FramesPerSecond { get; }

    float? PixelsPerFrame { get; }

    float? PixelsPerSecond { get; }

    bool Repeats { get; }

    NextMotion? Next { get; }

    IReadOnlyList<Moment> Moments { get; }
}

/// <summary>Finds the mistakes in the times of a movement that no schema can find.</summary>
internal static class MotionTimingCheck
{
    /// <returns>What is wrong and how to correct it, or null.</returns>
    public static string? FindMistake(IMotionTiming motion, IReadOnlyCollection<string> knownNames)
    {
        return FindMistakeInSpeed(motion) ?? FindUnknownName(motion.Next?.Motion, knownNames) ?? FindLateMoment(motion);
    }

    /// <summary>Checks the name of another movement.</summary>
    /// <param name="name">The name, or null when there is none.</param>
    /// <param name="knownNames">All movements.</param>
    public static string? FindUnknownName(string? name, IReadOnlyCollection<string> knownNames)
    {
        return name is null || knownNames.Contains(name)
            ? null
            : $"There is no movement '{name}'. The movements are {string.Join(", ", knownNames)}.";
    }

    private static string? FindMistakeInSpeed(IMotionTiming motion)
    {
        if (motion.FramesPerSecond is null == motion.PixelsPerFrame is null)
        {
            return "It needs either 'framesPerSecond' or 'pixelsPerFrame', and not both.";
        }

        return motion.PixelsPerFrame is null == motion.PixelsPerSecond is null
            ? null
            : "'pixelsPerFrame' and 'pixelsPerSecond' belong together. Name both, or neither.";
    }

    private static string? FindLateMoment(IMotionTiming motion)
    {
        return motion.Moments.FirstOrDefault(moment => moment.Frame >= motion.Frames) is Moment late
            ? $"The moment '{late.Name}' is at picture {late.Frame}, but the last one is {motion.Frames - 1}."
            : null;
    }
}
