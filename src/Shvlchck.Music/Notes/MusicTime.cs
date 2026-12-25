namespace Shvlchck.Music.Notes;

/// <summary>How songs count time. Every bar has four beats, and a beat has four steps.</summary>
internal static class MusicTime
{
    public const int TicksPerBeat = 480;
    public const int BeatsPerBar = 4;
    public const int TicksPerBar = TicksPerBeat * BeatsPerBar;
    public const int TicksPerStep = TicksPerBeat / 4;
    public const int StepsPerBar = TicksPerBar / TicksPerStep;

    /// <summary>With more bars, the number of ticks would not fit into an int.</summary>
    public const int MostBars = int.MaxValue / TicksPerBar;
}
