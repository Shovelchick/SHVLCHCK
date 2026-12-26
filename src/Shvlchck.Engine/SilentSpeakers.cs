using Shvlchck.Audio;

namespace Shvlchck.Engine;

/// <summary>
/// Takes the place of the speakers when there are none, or when a game runs without a window. Music that is made while it plays
/// would stand still otherwise.
/// </summary>
/// <param name="mixer">The game's mixer.</param>
/// <param name="stepsPerSecond">How many steps the game runs in one second.</param>
internal sealed class SilentSpeakers(SoundMixer mixer, int stepsPerSecond)
{
    private long stepCount;
    private long playedSamples;

    /// <summary>
    /// Lets the music go on for the time of one step. Call it before each step, so that a step sees the music where it is then.
    /// </summary>
    public void PlayStep()
    {
        stepCount++;

        // Counted from the start, because one step can take a number of samples that is not whole.
        long dueSamples = stepCount * SoundMixer.SamplesPerSecond / stepsPerSecond;
        mixer.SkipLiveMusic((int)(dueSamples - playedSamples));
        playedSamples = dueSamples;
    }
}
