namespace Shvlchck.Music.Notes;

/// <summary>The sections of a song.</summary>
internal enum SectionKind
{
    /// <summary>Played once at the start.</summary>
    Intro,

    A,
    B,

    /// <summary>Played once to end the song.</summary>
    Outro,

    C,

    /// <summary>A few quiet bars. Played only when a game asks for them.</summary>
    Break,
}
