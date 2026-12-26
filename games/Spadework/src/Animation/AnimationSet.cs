using System.Collections.Immutable;

namespace Shvlchck.Games.Spadework.Animation;

/// <summary>All animations that belong to one picture.</summary>
internal sealed class AnimationSet
{
    private readonly Dictionary<string, SpriteAnimation> animations;

    /// <param name="entry">The animations. <see cref="FindMistake"/> must have found nothing wrong with them.</param>
    public AnimationSet(AnimationSheetEntry entry)
    {
        animations = entry.Animations.ToDictionary(pair => pair.Key, pair => new SpriteAnimation(pair.Key, pair.Value));
        Names = [.. animations.Keys.Order(StringComparer.Ordinal)];
    }

    /// <summary>Gets the names in alphabetical order.</summary>
    public ImmutableArray<string> Names { get; }

    /// <exception cref="ArgumentException">Thrown when there is no animation with this name.</exception>
    public SpriteAnimation this[string name] => animations.TryGetValue(name, out SpriteAnimation? animation)
        ? animation
        : throw new ArgumentException($"There is no animation '{name}'. The animations are {string.Join(", ", Names)}.", nameof(name));

    public bool Contains(string name)
    {
        return animations.ContainsKey(name);
    }

    /// <summary>Finds a mistake that no schema can find.</summary>
    /// <param name="entry">The animations.</param>
    /// <param name="pictureWidth">The width of the picture in pixels.</param>
    /// <param name="pictureHeight">The height of the picture in pixels.</param>
    /// <returns>What is wrong and how to correct it, or null.</returns>
    public static string? FindMistake(AnimationSheetEntry entry, int pictureWidth, int pictureHeight)
    {
        if (pictureWidth % entry.Frame.Width != 0 || pictureHeight % entry.Frame.Height != 0)
        {
            return $"The picture has {pictureWidth} x {pictureHeight} pixels, which are not whole frames of "
                + $"{entry.Frame.Width} x {entry.Frame.Height}. Correct 'frame' or the picture.";
        }

        int cellCount = pictureWidth / entry.Frame.Width * (pictureHeight / entry.Frame.Height);

        return entry.Animations
            .Select(pair => FindMistake(pair.Value, entry, cellCount) is string mistake ? $"The animation '{pair.Key}': {mistake}" : null)
            .FirstOrDefault(mistake => mistake is not null);
    }

    private static string? FindMistake(AnimationEntry animation, AnimationSheetEntry sheet, int cellCount)
    {
        if (animation.FramesPerSecond is null == animation.FramesPerUnit is null)
        {
            return "It needs either 'framesPerSecond' or 'framesPerUnit', and not both.";
        }

        if (animation.Cells.Count == 0)
        {
            return "It has no frames. Add at least one number to 'cells'.";
        }

        if (animation.Cells.Any(cell => cell < 0 || cell >= cellCount))
        {
            int wrongCell = animation.Cells.First(cell => cell < 0 || cell >= cellCount);
            return $"The picture has no cell {wrongCell}. Its cells are 0 to {cellCount - 1}.";
        }

        if (animation.Moments.FirstOrDefault(moment => moment.Frame >= animation.Cells.Count) is MomentEntry late)
        {
            return $"The moment '{late.Name}' is at frame {late.Frame}, but the last frame is {animation.Cells.Count - 1}.";
        }

        return FindMistakeInNext(animation, sheet);
    }

    private static string? FindMistakeInNext(AnimationEntry animation, AnimationSheetEntry sheet)
    {
        if (animation.Next is not NextEntry next)
        {
            return null;
        }

        if (animation.Repeats)
        {
            return "It repeats, so nothing can come after it. Remove 'next', or set 'repeats' to false.";
        }

        if (!sheet.Animations.TryGetValue(next.Animation, out AnimationEntry? following))
        {
            return $"There is no animation '{next.Animation}' to go on with. The animations are {string.Join(", ", sheet.Animations.Keys)}.";
        }

        return next.Frame >= following.Cells.Count
            ? $"It goes on with frame {next.Frame} of '{next.Animation}', but the last frame there is {following.Cells.Count - 1}."
            : null;
    }
}
