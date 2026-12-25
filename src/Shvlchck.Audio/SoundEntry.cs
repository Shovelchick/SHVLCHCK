using Shvlchck.Core;

namespace Shvlchck.Audio;

/// <summary>A sound file and its volume, for data files. Use it as the type of a property.</summary>
/// <remarks>
/// Load the sound with <see cref="Sound.Load"/> and <see cref="File"/>, and give <see cref="Volume"/> to
/// <see cref="SoundMixer.PlayEffect"/> or <see cref="SoundMixer.PlayMusic(Sound, float)"/>.
/// </remarks>
public sealed record SoundEntry
{
    /// <summary>Gets the name of the WAV file, such as "sounds/hit.wav".</summary>
    [DataValue("The sound file.", FileExtension = ".wav")]
    public required string File { get; init; }

    /// <summary>Gets how loud the sound is played, from 0 for silent to 1 for as loud as in the file.</summary>
    [DataValue("The volume, from 0 for silent to 1 for as loud as in the file.", Minimum = 0, Maximum = 1)]
    public required float Volume { get; init; }
}
