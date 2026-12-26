using System.Numerics;

namespace Shvlchck.Games.Jukebox;

/// <summary>What a button waits for after it was pressed.</summary>
internal enum ButtonTiming
{
    AtOnce,
    NextBeat,
    NextBar,
}

/// <summary>A button of the jukebox. Most of them change the music.</summary>
internal sealed record JukeboxButton
{
    public required string Text { get; init; }

    /// <summary>The middle of the button.</summary>
    public required Vector2 Center { get; init; }

    public required ButtonTiming Timing { get; init; }

    public required Action Press { get; init; }

    /// <summary>Says whether the change was asked for and has not happened yet.</summary>
    public required Func<bool> IsWaiting { get; init; }

    /// <summary>Says whether what the button starts is heard now.</summary>
    public required Func<bool> IsPlaying { get; init; }

    /// <summary>Whether it only shows the buttons of other states, instead of changing the music.</summary>
    public bool TurnsPage { get; init; }
}
