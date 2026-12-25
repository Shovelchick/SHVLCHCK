namespace Shvlchck.Audio;

/// <summary>What the mixer tells about a sound that starts.</summary>
/// <param name="File">The name of the file with the sound or the song.</param>
/// <param name="IsMusic">True for music, and false for an effect.</param>
/// <param name="Volume">The volume that the game asked for, from 0 to 1.</param>
/// <param name="Pan">Where it is, from -1 for left to 1 for right.</param>
/// <param name="Pitch">How fast it is played, where 1 is normal.</param>
internal readonly record struct StartedSound(string File, bool IsMusic, float Volume, float Pan, float Pitch)
{
    /// <summary>True for an effect that goes on until it is stopped.</summary>
    public bool IsLoop { get; init; }

    /// <summary>
    /// The number that the mixer tells again when the sound is stopped. It is 0 for effects that play once, because nobody can
    /// stop them.
    /// </summary>
    public long Number { get; init; }
}
