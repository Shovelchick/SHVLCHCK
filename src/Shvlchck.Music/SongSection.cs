using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Music;

/// <summary>The sections of a song. It plays the intro once, and then A, B, A and C again and again.</summary>
/// <remarks>In the data files of a game, the names start with a small letter, such as "intro".</remarks>
[JsonConverter(typeof(DataEnumConverter<SongSection>))]
public enum SongSection
{
    /// <summary>Played once at the start.</summary>
    Intro,

    /// <summary>The first section of the part that repeats. It comes back after <see cref="B"/>.</summary>
    A,

    /// <summary>The second section of the part that repeats.</summary>
    B,

    /// <summary>Written to end a song.</summary>
    Outro,

    /// <summary>The last section of the part that repeats.</summary>
    C,

    /// <summary>A few quiet bars.</summary>
    Break,
}
