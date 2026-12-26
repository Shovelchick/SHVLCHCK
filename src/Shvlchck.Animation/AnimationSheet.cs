using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Animation;

/// <summary>One picture with many frames, and all animations that show them. Both come from a file in the game's data.</summary>
/// <remarks>
/// The format of the file is <c>schemas/animations.schema.json</c>. Any number of <see cref="AnimationPlayer"/> can play the same
/// sheet, each at another place in it.
/// </remarks>
public sealed class AnimationSheet
{
    private readonly Dictionary<string, SpriteAnimation> animations;

    /// <param name="entry">The animations. <see cref="FindMistake(AnimationSheetEntry, int, int)"/> must have found nothing wrong with them.</param>
    /// <param name="picture">The picture with all frames.</param>
    internal AnimationSheet(AnimationSheetEntry entry, Image picture)
    {
        Entry = entry;
        Picture = picture;
        animations = entry.Animations.ToDictionary(pair => pair.Key, pair => new SpriteAnimation(pair.Key, pair.Value));
        Names = [.. animations.Keys.Order(StringComparer.Ordinal)];
    }

    /// <summary>Gets the names of the animations in alphabetical order.</summary>
    public IReadOnlyList<string> Names { get; }

    /// <summary>
    /// Gets the picture with all frames, such as for making a copy of it in another color. <see cref="AnimationPicture"/> draws it, so most
    /// games never need this.
    /// </summary>
    public Image Picture { get; }

    internal static DataFormat<AnimationSheetEntry> Format { get; } = new(
        "animations", version: 1, "The animations of one picture.", AnimationJson.Default.AnimationSheetEntry);

    internal AnimationSheetEntry Entry { get; }

    /// <summary>Gets an animation.</summary>
    /// <param name="name">Its name.</param>
    /// <exception cref="ArgumentException">Thrown when there is no animation with this name.</exception>
    public SpriteAnimation this[string name] => animations.TryGetValue(name, out SpriteAnimation? animation)
        ? animation
        : throw new ArgumentException($"There is no animation '{name}'. The animations are {string.Join(", ", Names)}.", nameof(name));

    /// <summary>Reads a file with animations and its picture, and checks them together.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="fileName">The file, such as <c>animations/hero.json</c>.</param>
    /// <param name="neededNames">
    /// The animations that the game plays. Name all of them here, so that a missing one is found right away and not in the middle
    /// of the game.
    /// </param>
    /// <returns>The animations.</returns>
    /// <exception cref="ShvlchckException">Thrown when the file or the picture is missing or has a mistake.</exception>
    public static AnimationSheet Load(GameData data, string fileName, params IReadOnlyList<string> neededNames)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(neededNames);
        AnimationSheetEntry entry = data.Read(fileName, Format);
        Image picture = Image.Load(data, entry.Picture);

        string? mistake = FindMissing(entry, neededNames) ?? FindMistake(entry, picture.Width, picture.Height);
        return mistake is null
            ? new AnimationSheet(entry, picture)
            : throw new ShvlchckException(AnimationErrorCodes.WrongAnimations, $"{fileName}: {mistake}");
    }

    /// <summary>Says whether there is an animation with a name.</summary>
    /// <param name="name">The name.</param>
    /// <returns>Whether there is.</returns>
    public bool Contains(string name)
    {
        return animations.ContainsKey(name);
    }

    /// <summary>Finds a mistake that no schema can find.</summary>
    /// <param name="entry">The animations.</param>
    /// <param name="pictureWidth">The width of the picture in pixels.</param>
    /// <param name="pictureHeight">The height of the picture in pixels.</param>
    /// <returns>What is wrong and how to correct it, or null.</returns>
    internal static string? FindMistake(AnimationSheetEntry entry, int pictureWidth, int pictureHeight)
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

    private static string? FindMissing(AnimationSheetEntry entry, IReadOnlyList<string> neededNames)
    {
        return neededNames.FirstOrDefault(name => !entry.Animations.ContainsKey(name)) is string missing
            ? $"The game needs an animation '{missing}'. It needs all of these: {string.Join(", ", neededNames)}."
            : null;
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
