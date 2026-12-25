namespace Shvlchck.Music.Rendering;

/// <summary>Plays the notes of one part, several at once.</summary>
internal abstract class Instrument
{
    /// <summary>The most notes at once. One more takes the place of the oldest.</summary>
    private const int VoiceCount = 12;

    /// <summary>Any number but 0 works. This one is the editor's.</summary>
    private const uint FirstNoiseBits = 0x7FF1;

    private readonly Voice[] voices = new Voice[VoiceCount];

    public void StartNote(int pitch, int velocity)
    {
        voices[FindPlaceForNote()] = new Voice
        {
            IsActive = true,
            Pitch = pitch,
            Volume = velocity / 127.0,
            NoiseBits = FirstNoiseBits + (uint)pitch,
        };
    }

    /// <summary>Lets every note with this pitch fade out.</summary>
    public void EndNote(int pitch)
    {
        foreach (ref Voice voice in voices.AsSpan())
        {
            voice.IsEnding |= voice.IsActive && voice.Pitch == pitch;
        }
    }

    /// <summary>Lets every note fade out.</summary>
    public void EndAllNotes()
    {
        foreach (ref Voice voice in voices.AsSpan())
        {
            voice.IsEnding |= voice.IsActive;
        }
    }

    /// <summary>Makes the next samples.</summary>
    /// <param name="stereo">Gets left and right samples in turns, which are the same. What was in it is replaced.</param>
    public void Render(Span<float> stereo)
    {
        stereo.Clear();

        foreach (ref Voice voice in voices.AsSpan())
        {
            if (voice.IsActive)
            {
                AddVoice(ref voice, stereo);
            }
        }

        for (int index = 0; index < stereo.Length; index += 2)
        {
            stereo[index] = Finish(stereo[index]);
            stereo[index + 1] = stereo[index];
        }
    }

    /// <summary>Adds the next samples of one note to the left ones.</summary>
    protected abstract void AddVoice(ref Voice voice, Span<float> stereo);

    /// <summary>Changes a sample of all notes together.</summary>
    protected virtual float Finish(float sample)
    {
        return sample;
    }

    private int FindPlaceForNote()
    {
        int oldest = 0;

        for (int index = 0; index < voices.Length; index++)
        {
            if (!voices[index].IsActive)
            {
                return index;
            }

            if (voices[index].Age > voices[oldest].Age)
            {
                oldest = index;
            }
        }

        return oldest;
    }

    /// <summary>A note that is being played.</summary>
    protected struct Voice
    {
        public bool IsActive;
        public bool IsEnding;
        public int Pitch;

        /// <summary>How many samples it has played.</summary>
        public int Age;

        /// <summary>How loud it is, from 0 to 1. It follows from how hard the note is played.</summary>
        public double Volume;

        /// <summary>The place in the sound wave, from 0 to 1.</summary>
        public double Phase;

        /// <summary>The place in the second sound wave.</summary>
        public double SecondPhase;

        /// <summary>How loud it is at the moment, from 0 to 1. It rises and falls while a note is played.</summary>
        public double Level;

        /// <summary>The bits that decide how the noise goes on. Only drums use them.</summary>
        public uint NoiseBits;

        /// <summary>The noise at the moment, which is -1 or 1.</summary>
        public double Noise;
    }
}
