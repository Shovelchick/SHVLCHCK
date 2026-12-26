namespace Shvlchck.Music.Settings;

/// <summary>Variants of a song, which can be combined.</summary>
[Flags]
internal enum Remix
{
    None = 0,

    /// <summary>Only the notes on strong beats, held for longer.</summary>
    Simple = 1,

    /// <summary>More drums, and long notes in two parts.</summary>
    Complex = 2,

    Slower = 4,

    /// <summary>Slower and in minor, with a lower melody and fewer high frequencies.</summary>
    Sadder = 8,

    Faster = 16,

    /// <summary>Faster and in major, with a higher melody.</summary>
    Happier = 32,

    /// <summary>The drums play at half the speed.</summary>
    HalfTime = 64,

    /// <summary>Notes between two beats come a little later.</summary>
    Swing = 128,

    /// <summary>Only low frequencies.</summary>
    Muffled = 256,
}
