using Shvlchck.Core;
using Shvlchck.Music.Notes;

namespace Shvlchck.Music.Settings;

/// <summary>The shape of a synth's sound wave.</summary>
internal enum Wave
{
    Pulse,
    Triangle,
    Saw,
}

/// <summary>The drum sounds that a song uses.</summary>
internal enum DrumKit
{
    /// <summary>Noise and simple tones, as in old game consoles.</summary>
    Chip,

    /// <summary>The sounds of a drum machine.</summary>
    Electronic,
}

/// <summary>How the synth of one part sounds.</summary>
internal sealed record SynthVoice(
    [property: DataValue("The shape of the sound wave.")] Wave Wave,
    [property: DataValue("How loud it is.")] float Level,
    [property: DataValue("How much of a pulse wave is up, from 0 to 1.")] float Duty = 0.5f,
    [property: DataValue("How long a note takes to get loud, in seconds.")] float Attack = 0.002f,
    [property: DataValue("How long it then takes to fall to its lasting loudness, in seconds.")] float Decay = 0.12f,
    [property: DataValue("The loudness of a held note, from 0 to 1.")] float Sustain = 0.65f,
    [property: DataValue("How long a note takes to fade out, in seconds.")] float Release = 0.03f,
    [property: DataValue("How much higher a second wave is, in hundredths of a semitone. 0 for no second wave.")] float Detune = 0,
    [property: DataValue("Frequencies above this one are weakened, in hertz. 0 leaves all of them.")] float Cutoff = 0,
    [property: DataValue("How much it is distorted.")] float Drive = 0,
    [property: DataValue("How strong its chorus is, from 0 to 1.")] float Chorus = 0);

/// <summary>The sounds of all parts.</summary>
internal sealed record Instruments(
    DrumKit DrumKit, SynthVoice Bass, SynthVoice Harmony, SynthVoice Melody, SynthVoice Pad, SynthVoice CounterMelody)
{
    /// <summary>Gives the synth of a part, or null for drums, which have a kit instead.</summary>
    public SynthVoice? FindVoice(SongLayer role)
    {
        return role switch
        {
            SongLayer.Bass => Bass,
            SongLayer.Harmony => Harmony,
            SongLayer.Melody => Melody,
            SongLayer.Pad => Pad,
            SongLayer.CounterMelody => CounterMelody,
            _ => null,
        };
    }
}
