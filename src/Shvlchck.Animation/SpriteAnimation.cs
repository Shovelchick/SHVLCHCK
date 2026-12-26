namespace Shvlchck.Animation;

/// <summary>One animation of an <see cref="AnimationSheet"/>: which frames it shows, and when.</summary>
public sealed class SpriteAnimation
{
    private readonly AnimationEntry entry;

    internal SpriteAnimation(string name, AnimationEntry entry)
    {
        this.entry = entry;
        Name = name;
    }

    /// <summary>Gets its name in the sheet.</summary>
    public string Name { get; }

    /// <summary>Gets how many frames it has.</summary>
    public int FrameCount => entry.Cells.Count;

    /// <summary>Gets whether it begins again after the last frame.</summary>
    public bool Repeats => entry.Repeats;

    /// <summary>Gets how many frames are shown in a second, or null when they follow the distance.</summary>
    public float? FramesPerSecond => entry.FramesPerSecond;

    /// <summary>Gets how many frames are shown for each unit of distance, or null when they follow the time.</summary>
    public float? FramesPerUnit => entry.FramesPerUnit;

    /// <summary>Gets the speed at which it is usually seen, which is 0 when the frames follow the time.</summary>
    public float UsualUnitsPerSecond => entry.UsualUnitsPerSecond ?? 0f;

    internal NextEntry? Next => entry.Next;

    internal IReadOnlyList<MomentEntry> Moments => entry.Moments;

    /// <summary>Gives the place of a frame in the picture, for <see cref="AnimationPicture.CreateSprite"/>.</summary>
    /// <param name="frame">The frame. The first one is 0.</param>
    /// <returns>The place, counted from 0 at the top left, row by row.</returns>
    public int GetCell(int frame)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(frame);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(frame, FrameCount);
        return entry.Cells[frame];
    }

    /// <summary>Gives the names of the moments that a frame has.</summary>
    /// <param name="frame">The frame. The first one is 0.</param>
    /// <returns>The names, in the order of the file.</returns>
    public IReadOnlyList<string> GetMoments(int frame)
    {
        return [.. entry.Moments.Where(moment => moment.Frame == frame).Select(moment => moment.Name)];
    }

    /// <summary>Finds the first frame with a moment.</summary>
    /// <param name="moment">The name of the moment.</param>
    /// <param name="startingAt">The frame to begin with. In an animation that repeats, the search goes on from the first frame.</param>
    /// <returns>The frame, or null when there is none.</returns>
    public int? FindFrame(string moment, int startingAt = 0)
    {
        int? firstOfAll = null;
        int? firstFromStart = null;

        // The game asks for this while it runs, and going through the list with foreach would make garbage.
        for (int index = 0; index < entry.Moments.Count; index++)
        {
            MomentEntry candidate = entry.Moments[index];

            if (candidate.Name != moment)
            {
                continue;
            }

            firstOfAll = Math.Min(firstOfAll ?? candidate.Frame, candidate.Frame);

            if (candidate.Frame >= startingAt)
            {
                firstFromStart = Math.Min(firstFromStart ?? candidate.Frame, candidate.Frame);
            }
        }

        return firstFromStart ?? (Repeats ? firstOfAll : null);
    }

    /// <summary>Finds which of some moments came last, such as which foot is in front.</summary>
    /// <param name="frame">The frame until which to look. In an animation that repeats, the search goes on from the last frame.</param>
    /// <param name="names">The names of the moments.</param>
    /// <returns>The name of the moment, or null when none of them came.</returns>
    public string? FindLastMoment(int frame, params ReadOnlySpan<string> names)
    {
        MomentEntry? lastOfAll = null;
        MomentEntry? lastUntilFrame = null;

        for (int index = 0; index < entry.Moments.Count; index++)
        {
            MomentEntry candidate = entry.Moments[index];

            if (!names.Contains(candidate.Name))
            {
                continue;
            }

            // Of two moments at the same frame, the later one in the file counts.
            if (lastOfAll is null || candidate.Frame >= lastOfAll.Frame)
            {
                lastOfAll = candidate;
            }

            if (candidate.Frame <= frame && (lastUntilFrame is null || candidate.Frame >= lastUntilFrame.Frame))
            {
                lastUntilFrame = candidate;
            }
        }

        return (lastUntilFrame ?? (Repeats ? lastOfAll : null))?.Name;
    }
}
