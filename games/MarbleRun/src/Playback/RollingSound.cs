using Shvlchck.Audio;
using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.Games.MarbleRun.Playback;

/// <summary>The sound of the rolling marble. The faster it rolls, the louder and higher it is.</summary>
internal sealed class RollingSound(RollingSettings settings, Sound sound, SoundMixer mixer)
{
    /// <summary>How loud it is now, as a part of the full volume.</summary>
    private float share;

    /// <summary>Null while nothing is heard, so that a marble at rest uses no voice of the mixer.</summary>
    private SoundLoop? loop;

    public bool IsPlaying => loop is not null;

    public float Volume => share * settings.Volume;

    public float Pitch { get; private set; } = settings.LowestPitch;

    /// <summary>Follows the marble for one step.</summary>
    /// <param name="speed">How fast it rolls on what is under it, or 0 in the air and while the game stands still.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Step(float speed, float seconds)
    {
        float wantedShare = GetShareOfSpeed(speed);
        float largestChange = settings.FadeSeconds == 0f ? 1f : seconds / settings.FadeSeconds;
        share += Math.Clamp(wantedShare - share, -largestChange, largestChange);

        // While it fades out, for example in the air, it keeps its last pitch. It would sound as if the marble slowed down.
        if (wantedShare > 0f)
        {
            Pitch = float.Lerp(settings.LowestPitch, settings.HighestPitch, wantedShare);
        }

        if (share == 0f)
        {
            loop?.Stop();
            loop = null;
            return;
        }

        loop ??= mixer.PlayLoop(sound, Volume, pitch: Pitch);
        loop.Volume = Volume;
        loop.Pitch = Pitch;
    }

    private float GetShareOfSpeed(float speed)
    {
        return Math.Clamp((speed - settings.SlowestSpeed) / (settings.FastestSpeed - settings.SlowestSpeed), 0f, 1f);
    }
}
