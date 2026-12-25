using Shvlchck.Audio;

namespace Shvlchck.Music.Rendering;

/// <summary>Makes a sound echo as in a room. It gives only the echoes, without the sound itself.</summary>
/// <remarks>
/// It works like "Freeverb", which Jezar at Dreampoint gave to the public domain: eight comb filters side by side, and then four
/// all-pass filters one after the other, for each channel.
/// </remarks>
internal sealed class Reverb
{
    private const float InputVolume = 0.015f;

    private readonly Channel left;
    private readonly Channel right;

    /// <param name="roomSize">How long the echoes last, from 0 to 1.</param>
    public Reverb(float roomSize)
    {
        const int RightChannelDelay = 23;
        left = new Channel(roomSize, addedDelay: 0);
        right = new Channel(roomSize, RightChannelDelay);
    }

    /// <summary>Replaces left and right samples, which are in turns, with their echoes.</summary>
    public void Process(Span<float> stereo)
    {
        for (int index = 0; index < stereo.Length; index += 2)
        {
            float input = (stereo[index] + stereo[index + 1]) * InputVolume;
            stereo[index] = left.Process(input);
            stereo[index + 1] = right.Process(input);
        }
    }

    private sealed class Channel
    {
        /// <summary>The delays were chosen for this many samples per second.</summary>
        private const int OriginalSamplesPerSecond = 44_100;

        private static readonly int[] CombDelays = [1116, 1188, 1277, 1356, 1422, 1491, 1557, 1617];
        private static readonly int[] AllPassDelays = [556, 441, 341, 225];

        private readonly CombFilter[] combs;
        private readonly AllPassFilter[] allPasses;

        public Channel(float roomSize, int addedDelay)
        {
            const float ShortestFeedback = 0.7f;
            const float FeedbackRange = 0.28f;
            float feedback = (roomSize * FeedbackRange) + ShortestFeedback;
            combs = [.. CombDelays.Select(delay => new CombFilter(GetLength(delay + addedDelay), feedback))];
            allPasses = [.. AllPassDelays.Select(delay => new AllPassFilter(GetLength(delay + addedDelay)))];
        }

        public float Process(float input)
        {
            float sum = 0;

            foreach (CombFilter comb in combs)
            {
                sum += comb.Process(input);
            }

            foreach (AllPassFilter allPass in allPasses)
            {
                sum = allPass.Process(sum);
            }

            return sum;
        }

        private static int GetLength(int originalDelay)
        {
            return (int)(originalDelay * (SoundMixer.SamplesPerSecond / (double)OriginalSamplesPerSecond));
        }
    }

    /// <summary>Repeats a sound, and weakens the high frequencies more each time, as walls do.</summary>
    private sealed class CombFilter(int length, float feedback)
    {
        /// <summary>How much of the last output is mixed into the next one, for as many samples per second as the mixer has.</summary>
        private static readonly float Damping = MathF.Pow(0.5f * 0.4f, 44_100f / SoundMixer.SamplesPerSecond);

        private static readonly float Brightness = 1 - Damping;

        private readonly float[] samples = new float[length];
        private int place;
        private float dampedOutput;

        public float Process(float input)
        {
            float output = samples[place];
            dampedOutput = (output * Brightness) + (dampedOutput * Damping);
            samples[place] = input + (dampedOutput * feedback);
            place++;

            if (place == samples.Length)
            {
                place = 0;
            }

            return output;
        }
    }

    /// <summary>Spreads a sound out in time, without changing how loud each frequency is.</summary>
    private sealed class AllPassFilter(int length)
    {
        private const float Feedback = 0.5f;

        private readonly float[] samples = new float[length];
        private int place;

        public float Process(float input)
        {
            float delayed = samples[place];
            samples[place] = input + (delayed * Feedback);
            place++;

            if (place == samples.Length)
            {
                place = 0;
            }

            return delayed - input;
        }
    }
}
