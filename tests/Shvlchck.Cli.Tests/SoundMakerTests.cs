using Shvlchck.Audio;
using Shvlchck.Cli.Sounds;

namespace Shvlchck.Cli.Tests;

public sealed class SoundMakerTests
{
    private const int Rate = SoundMaker.SamplesPerSecond;

    private static readonly ToneDescription Sine = new() { Kind = ToneKind.Sine, Volume = 1d, Seconds = 0.5d, Pitch = 480d };

    private static readonly ToneDescription Noise = Sine with { Kind = ToneKind.Noise, Pitch = 1000d };

    [Theory]
    [InlineData(nameof(ToneKind.Sine))]
    [InlineData(nameof(ToneKind.Triangle))]
    [InlineData(nameof(ToneKind.Square))]
    public void AToneVibratesAsOftenAsItsPitchSays(string kind)
    {
        double[] sound = Make(0.5d, Sine with { Kind = Enum.Parse<ToneKind>(kind) });

        Assert.Equal(Rate / 2, sound.Length);
        Assert.InRange(CountVibrations(sound), 239, 241);
        Assert.Equal(0.5d, sound.Max(), tolerance: 0.0001d);
        Assert.Equal(-0.5d, sound.Min(), tolerance: 0.0001d);
    }

    [Fact]
    public void TheSineIsExact()
    {
        for (double turn = 0d; turn < 1d; turn += 0.001d)
        {
            Assert.Equal(Math.Sin(turn * 2d * Math.PI), ToneMaker.GetSine(turn), tolerance: 0.00000001d);
        }
    }

    [Fact]
    public void ThePitchMovesEvenlyToItsEnd()
    {
        double[] sound = Make(1d, Sine with { Seconds = 1d, Pitch = 200d, EndPitch = 1000d });

        int tenth = Rate / 10;
        Assert.InRange(CountVibrations(sound[..tenth]), 22, 26);
        Assert.InRange(CountVibrations(sound[^tenth..]), 94, 98);
        Assert.InRange(CountVibrations(sound), 598, 602);
    }

    [Fact]
    public void FadesStartAndEndInSilence()
    {
        double[] sound = Make(0.5d, Sine with { Kind = ToneKind.Square, FadeIn = 0.1d, FadeOut = 0.2d });

        Assert.Equal(0d, sound[0]);
        Assert.Equal(0d, sound[^1]);
        Assert.Equal(0.25d, Math.Abs(sound[Rate / 20]), tolerance: 0.001d);
        Assert.Equal(0.5d, Math.Abs(sound[Rate / 5]), tolerance: 0.001d);

        // Halfway through the fade at the end a quarter is left, because it falls fast at first.
        Assert.Equal(0.125d, Math.Abs(sound[Rate * 4 / 10]), tolerance: 0.001d);
    }

    [Fact]
    public void FadesCanFillTheWholeTone()
    {
        Assert.NotEmpty(Make(0.5d, Sine with { Seconds = 0.09d, FadeIn = 0.02d, FadeOut = 0.07d }));
    }

    [Fact]
    public void BrighterNoiseChangesFaster()
    {
        double[] rumble = Make(0.5d, Noise with { Pitch = 100d });
        double[] hiss = Make(0.5d, Noise with { Pitch = 8000d });

        Assert.Equal(0.5d, rumble.Max(Math.Abs), tolerance: 0.0001d);
        Assert.Equal(0.5d, hiss.Max(Math.Abs), tolerance: 0.0001d);
        Assert.True(CountVibrations(hiss) > CountVibrations(rumble) * 10);
    }

    [Fact]
    public void NotesFollowEachOtherWithPauses()
    {
        ToneDescription row = Sine with { Seconds = 0.1d, Pitch = null, Notes = "A4 - A5", SecondsPerNote = 0.1d };

        double[] sound = Make(0.3d, row);

        int note = Rate / 10;
        Assert.InRange(CountVibrations(sound[..note]), 43, 45);
        Assert.All(sound[note..(note * 2)], sample => Assert.Equal(0d, sample));
        Assert.InRange(CountVibrations(sound[(note * 2)..]), 87, 89);
    }

    [Theory]
    [InlineData("A4", 440d)]
    [InlineData("C4", 261.6256d)]
    [InlineData("F#5", 739.9888d)]
    [InlineData("Bb3", 233.0819d)]
    [InlineData("C8", 4186.009d)]
    public void NotesHaveTheirUsualPitch(string note, double pitch)
    {
        Assert.Equal(pitch, Assert.Single(NoteReader.Read(note))!.Value, tolerance: 0.001d);
    }

    /// <summary>The largest step where the sound repeats must not stand out from the steps inside it.</summary>
    [Theory]
    [InlineData(nameof(ToneKind.Sine), 333.3d)]
    [InlineData(nameof(ToneKind.Triangle), 99.9d)]
    [InlineData(nameof(ToneKind.Noise), 300d)]
    public void ALongToneRepeatsWithoutASeam(string kind, double pitch)
    {
        double[] sound = Make(0.5d, repeats: true, Sine with { Kind = Enum.Parse<ToneKind>(kind), Pitch = pitch });

        double largestStep = sound.Zip(sound.Skip(1), (first, second) => Math.Abs(second - first)).Max();
        Assert.InRange(Math.Abs(sound[0] - sound[^1]), 0d, largestStep * 1.01d);
    }

    [Fact]
    public void WhatStillRingsAtTheEndGoesOnAtTheBeginning()
    {
        ToneDescription ringing = Sine with { Kind = ToneKind.Square, Start = 0.3d, Seconds = 0.4d };

        double[] sound = Make(0.5d, repeats: true, ringing);

        Assert.Equal(0.5d, Math.Abs(sound[Rate / 10]), tolerance: 0.0001d);
        Assert.Equal(0d, sound[Rate / 4]);
        Assert.Equal(0.5d, Math.Abs(sound[Rate * 4 / 10]), tolerance: 0.0001d);
    }

    [Fact]
    public void TheFileHoldsTheSoundAndIsAlwaysTheSame()
    {
        double[] sound = Make(0.5d, Sine, Noise with { Volume = 0.3d, FadeOut = 0.5d });
        byte[] file = WavWriter.Write(sound);

        Sound read = Sound.FromWav(file, "test.wav");

        Assert.Equal((1, Rate, sound.Length), (read.ChannelCount, read.SamplesPerSecond, read.Length));
        Assert.All(
            Enumerable.Range(0, sound.Length), index => Assert.Equal(sound[index], read.GetSample(index, side: 0), tolerance: 0.0001d));
        Assert.Equal(file, WavWriter.Write(Make(0.5d, Sine, Noise with { Volume = 0.3d, FadeOut = 0.5d })));
    }

    [Fact]
    public void ValuesThatDoNotFitTogetherAreExplained()
    {
        AssertMistake("Tone 1: It needs a 'pitch' or 'notes'.", Sine with { Pitch = null });
        AssertMistake("'H4' in 'notes' is not a note", Sine with { Pitch = null, Notes = "C4 H4", SecondsPerNote = 0.1d });
        AssertMistake("'Cx4' in 'notes' is not a note", Sine with { Pitch = null, Notes = "Cx4", SecondsPerNote = 0.1d });
        AssertMistake("'notes' is empty", Sine with { Pitch = null, Notes = " ", SecondsPerNote = 0.1d });
        AssertMistake("also needs 'secondsPerNote'", Sine with { Pitch = null, Notes = "C4" });
        AssertMistake("has 'secondsPerNote' but no 'notes'", Sine with { SecondsPerNote = 0.1d });
        AssertMistake("Remove 'pitch' and 'endPitch'", Sine with { Notes = "C4", SecondsPerNote = 0.1d });
        AssertMistake("Noise always needs a 'pitch'", Noise with { Pitch = null, Notes = "C4", SecondsPerNote = 0.1d });
        AssertMistake("together are longer", Sine with { FadeIn = 0.3d, FadeOut = 0.3d });
        AssertMistake("It ends after 0.6 seconds, but the sound after 0.5", Sine with { Start = 0.1d });
        AssertMistake("Tone 2: It needs", Sine, Sine with { Pitch = null });
        AssertMistake("Nothing would be heard");
        AssertMistake("Nothing would be heard", Sine with { Pitch = null, Notes = "-", SecondsPerNote = 0.1d });
    }

    [Fact]
    public void ARepeatingSoundHasMistakesOfItsOwn()
    {
        AssertMistakeWhenRepeating("Remove 'endPitch'", Sine with { EndPitch = 600d });
        AssertMistakeWhenRepeating("must start before that and not be longer", Sine with { Seconds = 0.6d });
        AssertMistakeWhenRepeating("must start before that and not be longer", Sine with { Start = 0.5d, Seconds = 0.1d });
    }

    private static void AssertMistake(string expected, params ToneDescription[] tones)
    {
        Assert.Contains(expected, Assert.Throws<SoundDescriptionException>(() => Make(0.5d, tones)).Message);
    }

    private static void AssertMistakeWhenRepeating(string expected, ToneDescription tone)
    {
        Assert.Contains(expected, Assert.Throws<SoundDescriptionException>(() => Make(0.5d, repeats: true, tone)).Message);
    }

    private static double[] Make(double seconds, params ToneDescription[] tones)
    {
        return Make(seconds, repeats: false, tones);
    }

    private static double[] Make(double seconds, bool repeats, params ToneDescription[] tones)
    {
        return SoundMaker.Make(new SoundDescription { Seconds = seconds, Loudness = 0.5d, Repeats = repeats, Tones = tones });
    }

    /// <summary>Counts how often the sound rises above zero.</summary>
    private static int CountVibrations(double[] sound)
    {
        return sound.Zip(sound.Skip(1)).Count(pair => pair.First <= 0d && pair.Second > 0d);
    }
}
