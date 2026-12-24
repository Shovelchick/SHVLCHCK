using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Platform;

namespace Shvlchck.Engine;

/// <summary>Connects the mixer to the speakers.</summary>
internal static class Speakers
{
    /// <summary>Opens the sound device. Without one the game goes on in silence, so this only writes a warning.</summary>
    /// <returns>The device, or null when there is none that works.</returns>
    public static SoundDevice? TryOpen(SoundMixer mixer, TextWriter warnings)
    {
        try
        {
            return new SoundDevice(mixer.Mix, SoundMixer.SamplesPerSecond);
        }
        catch (ShvlchckException exception)
        {
            warnings.WriteLine($"Warning: the game has no sound. {exception.Message}");
            return null;
        }
    }
}
