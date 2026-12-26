namespace Shvlchck.Games.Spadework.Animation;

/// <summary>One animation of a set.</summary>
/// <param name="name">Its name in the set.</param>
/// <param name="entry">Its frames and times.</param>
internal sealed class SpriteAnimation(string name, AnimationEntry entry)
{
    public string Name { get; } = name;

    public int FrameCount => entry.Cells.Count;

    public bool Repeats => entry.Repeats;

    public NextEntry? Next => entry.Next;

    public IReadOnlyList<MomentEntry> Moments => entry.Moments;

    /// <summary>Gets how many frames are shown in a second, or null when they follow the distance.</summary>
    public float? FramesPerSecond => entry.FramesPerSecond;

    /// <summary>Gets how many frames are shown for each unit of distance, or null when they follow the time.</summary>
    public float? FramesPerUnit => entry.FramesPerUnit;

    /// <summary>Gets the speed at which it is usually seen, which is 0 when the frames follow the time.</summary>
    public float UsualUnitsPerSecond => entry.UsualUnitsPerSecond ?? 0f;

    /// <summary>Gives the place of a frame in the picture.</summary>
    public int GetCell(int frame)
    {
        return entry.Cells[frame];
    }

    /// <summary>Finds the first frame with a moment, or null.</summary>
    /// <param name="moment">The name of the moment.</param>
    /// <param name="startingAt">The frame to begin with. In an animation that repeats, the search goes on from the first frame.</param>
    public int? FindFrame(string moment, int startingAt = 0)
    {
        List<int> frames = [.. Moments.Where(candidate => candidate.Name == moment).Select(candidate => candidate.Frame).Order()];
        int index = frames.FindIndex(frame => frame >= startingAt);
        return index >= 0 ? frames[index] : Repeats && frames.Count > 0 ? frames[0] : null;
    }

    /// <summary>Finds which of some moments came last, or null.</summary>
    /// <param name="frame">The frame until which to look.</param>
    /// <param name="names">The names of the moments.</param>
    public string? FindLastMoment(int frame, params IReadOnlyList<string> names)
    {
        List<MomentEntry> found = [.. Moments.Where(moment => names.Contains(moment.Name)).OrderBy(moment => moment.Frame)];
        MomentEntry? last = found.LastOrDefault(moment => moment.Frame <= frame) ?? (Repeats ? found.LastOrDefault() : null);
        return last?.Name;
    }
}
