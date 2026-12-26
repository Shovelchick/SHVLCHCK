namespace Shvlchck.Cli.Sounds;

/// <summary>Makes the samples of a sound from its description. The same description always gives the same samples.</summary>
internal static class SoundMaker
{
    /// <summary>What the engine's mixer uses, so that it has nothing to convert.</summary>
    public const int SamplesPerSecond = 48_000;

    /// <summary>Makes the sound.</summary>
    /// <param name="description">What it sounds like.</param>
    /// <returns>The samples, from -1 to 1.</returns>
    /// <exception cref="SoundDescriptionException">
    /// Thrown when values in the description do not fit together.
    /// </exception>
    public static double[] Make(SoundDescription description)
    {
        double[] sound = new double[CountSamples(description.Seconds)];

        for (int index = 0; index < description.Tones.Count; index++)
        {
            try
            {
                AddTone(sound, description, description.Tones[index], seed: index + 1);
            }
            catch (SoundDescriptionException exception)
            {
                throw new SoundDescriptionException($"Tone {index + 1}: {exception.Message}");
            }
        }

        MakeAsLoudAs(description.Loudness, sound);
        return sound;
    }

    public static int CountSamples(double seconds)
    {
        return (int)Math.Round(seconds * SamplesPerSecond);
    }

    private static void AddTone(double[] sound, SoundDescription description, ToneDescription tone, int seed)
    {
        bool repeats = description.Repeats ?? false;
        double?[] pitches = ReadPitches(tone);
        double secondsPerNote = tone.SecondsPerNote ?? 0d;
        double start = tone.Start ?? 0d;
        ThrowIfFadesAreTooLong(tone);

        for (int note = 0; note < pitches.Length; note++)
        {
            if (pitches[note] is not double pitch)
            {
                continue;
            }

            int firstSample = CountSamples(start + (note * secondsPerNote));
            bool isSeamless = repeats && IsAsLongAs(sound, tone);
            double endPitch = tone.EndPitch ?? pitch;

            if (isSeamless && endPitch != pitch)
            {
                throw new SoundDescriptionException(
                    "It lasts for the whole repeating sound without fades, so its end must fit to its beginning. Remove 'endPitch'.");
            }

            double[] samples = ToneMaker.Make(tone, pitch, endPitch, isSeamless, seed);
            ThrowIfItDoesNotFit(firstSample, samples.Length, sound.Length, repeats);

            for (int index = 0; index < samples.Length; index++)
            {
                // In a sound that repeats, what goes past the end is heard at the beginning.
                sound[(firstSample + index) % sound.Length] += samples[index] * tone.Volume;
            }
        }
    }

    /// <summary>Gives a pitch for each time that the tone plays, or null for a pause.</summary>
    private static double?[] ReadPitches(ToneDescription tone)
    {
        bool isNoise = tone.Kind == ToneKind.Noise;

        if (tone.Notes is null)
        {
            if (tone.SecondsPerNote is not null)
            {
                throw new SoundDescriptionException("It has 'secondsPerNote' but no 'notes'. Add the notes, or remove it.");
            }

            return [tone.Pitch ?? throw new SoundDescriptionException("It needs a 'pitch' or 'notes'.")];
        }

        if (tone.SecondsPerNote is null)
        {
            throw new SoundDescriptionException("It has 'notes', so it also needs 'secondsPerNote'.");
        }

        if (!isNoise && (tone.Pitch ?? tone.EndPitch) is not null)
        {
            throw new SoundDescriptionException("It has 'notes', which say how high it is. Remove 'pitch' and 'endPitch'.");
        }

        double?[] pitches = NoteReader.Read(tone.Notes);

        if (!isNoise)
        {
            return pitches;
        }

        double noisePitch = tone.Pitch ?? throw new SoundDescriptionException("Noise always needs a 'pitch', which is how bright it is.");
        return [.. pitches.Select(pitch => pitch is null ? null : (double?)noisePitch)];
    }

    private static bool IsAsLongAs(double[] sound, ToneDescription tone)
    {
        return CountSamples(tone.Seconds) == sound.Length && (tone.FadeIn ?? 0d) == 0d && (tone.FadeOut ?? 0d) == 0d;
    }

    private static void ThrowIfFadesAreTooLong(ToneDescription tone)
    {
        // Whole samples are compared, because 0.02 + 0.07 is a tiny bit more than 0.09 for a computer.
        if (CountSamples(tone.FadeIn ?? 0d) + CountSamples(tone.FadeOut ?? 0d) > CountSamples(tone.Seconds))
        {
            throw new SoundDescriptionException("'fadeIn' and 'fadeOut' together are longer than its 'seconds'. Make them shorter.");
        }
    }

    private static void ThrowIfItDoesNotFit(int firstSample, int length, int soundLength, bool repeats)
    {
        int end = firstSample + length;

        if (!repeats && end > soundLength)
        {
            throw new SoundDescriptionException(
                $"It ends after {ToSeconds(end)} seconds, but the sound after {ToSeconds(soundLength)}. Make the sound longer, or "
                    + "start the tone earlier.");
        }

        if (firstSample >= soundLength || length > soundLength)
        {
            throw new SoundDescriptionException(
                $"The sound repeats after {ToSeconds(soundLength)} seconds, and each tone must start before that and not be longer.");
        }
    }

    private static string ToSeconds(int samples)
    {
        return FormattableString.Invariant($"{(double)samples / SamplesPerSecond:0.###}");
    }

    private static void MakeAsLoudAs(double loudness, double[] sound)
    {
        double loudest = sound.Length == 0 ? 0d : sound.Max(Math.Abs);

        if (loudest == 0d)
        {
            throw new SoundDescriptionException("Nothing would be heard, because it has no tones or only pauses.");
        }

        for (int index = 0; index < sound.Length; index++)
        {
            sound[index] *= loudness / loudest;
        }
    }
}
