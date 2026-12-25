namespace Shvlchck.Music;

/// <summary>The layers of a song. Each one is played by its own instrument.</summary>
/// <remarks>The order decides the order in which they are mixed, and song files use the names.</remarks>
public enum SongLayer
{
    /// <summary>The drums that keep the beat.</summary>
    Drums,

    /// <summary>The lowest notes.</summary>
    Bass,

    /// <summary>The chords.</summary>
    Harmony,

    /// <summary>The tune.</summary>
    Melody,

    /// <summary>Smaller drums and shakers beside the main ones.</summary>
    Percussion,

    /// <summary>Long, soft chords in the background.</summary>
    Pad,

    /// <summary>A second tune that answers the first one.</summary>
    CounterMelody,
}

/// <summary>Facts about the layers.</summary>
internal static class SongLayers
{
    public static IReadOnlyList<SongLayer> All { get; } = Enum.GetValues<SongLayer>();

    /// <summary>Whether the value is one of the layers. Unlike <see cref="Enum.IsDefined{TEnum}(TEnum)"/>, it never makes garbage.</summary>
    public static bool Exists(this SongLayer layer)
    {
        return layer is >= SongLayer.Drums and <= SongLayer.CounterMelody;
    }

    /// <summary>The pitch of a drum note chooses the drum, so it never moves with the key or the octave.</summary>
    public static bool IsDrums(this SongLayer layer)
    {
        return layer is SongLayer.Drums or SongLayer.Percussion;
    }
}
