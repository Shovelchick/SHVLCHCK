using Shvlchck.Audio;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Rendering;

/// <summary>Makes the sound of one part, with its own effects, and adds it to the song.</summary>
internal sealed class PartRenderer
{
    /// <summary>How much the volume of the layer changes with each sample while it fades, which takes a quarter of a second.</summary>
    private const float FadeStep = 1f / (0.25f * SoundMixer.SamplesPerSecond);

    private readonly Instrument instrument;
    private readonly Chorus? chorus;
    private readonly Equalizer equalizer;
    private readonly float leftVolume;
    private readonly float rightVolume;
    private readonly float reverbVolume;
    private readonly float echoVolume;
    private readonly float[] samples = new float[Band.LongestBlock * SoundMixer.ChannelCount];

    /// <summary>How much of the layer is heard, from 0 to 1.</summary>
    private float layerVolume = 1f;
    private float targetLayerVolume = 1f;

    public PartRenderer(SongLayer role, Instruments instruments, Mixer mixer)
    {
        SynthVoice? voice = instruments.FindVoice(role);
        instrument = voice is null ? new DrumMachine(instruments.DrumKit) : new Synth(voice);
        chorus = voice is { Chorus: > 0 } ? new Chorus(voice.Chorus) : null;

        MixerChannel channel = mixer[role];
        equalizer = new Equalizer(channel.Eq);
        float volume = mixer.GetVolume(role);
        leftVolume = volume * (1 - Math.Clamp(channel.Pan, 0f, 1f));
        rightVolume = volume * (1 + Math.Clamp(channel.Pan, -1f, 0f));
        reverbVolume = Math.Clamp(channel.Reverb, 0f, 1f);
        echoVolume = Math.Clamp(channel.Echo, 0f, 1f);
    }

    public void Play(in NoteEvent noteEvent)
    {
        if (noteEvent.IsStart)
        {
            instrument.StartNote(noteEvent.Pitch, noteEvent.Velocity);
        }
        else
        {
            instrument.EndNote(noteEvent.Pitch);
        }
    }

    /// <summary>Lets every note fade out.</summary>
    public void EndAllNotes()
    {
        instrument.EndAllNotes();
    }

    /// <summary>Fades the layer in or out. Its notes go on while it is silent, so it comes back in the middle of its tune.</summary>
    /// <param name="isHeard">Whether it is heard from now on.</param>
    /// <param name="atOnce">Whether to leave out the fading.</param>
    public void SetHeard(bool isHeard, bool atOnce)
    {
        targetLayerVolume = isHeard ? 1f : 0f;

        if (atOnce)
        {
            layerVolume = targetLayerVolume;
        }
    }

    /// <summary>Adds the next samples to the song. All three have left and right samples in turns, and the same length.</summary>
    /// <param name="song">What is heard directly.</param>
    /// <param name="reverbInput">What the reverb gets.</param>
    /// <param name="echoInput">What the echo gets.</param>
    /// <returns>The size of the loudest sample that this part added to the song.</returns>
    public float AddTo(Span<float> song, Span<float> reverbInput, Span<float> echoInput)
    {
        Span<float> part = samples.AsSpan(0, song.Length);
        instrument.Render(part);
        chorus?.Process(part);
        equalizer.Process(part);
        float peak = 0f;

        for (int index = 0; index < song.Length; index += 2)
        {
            layerVolume += Math.Clamp(targetLayerVolume - layerVolume, -FadeStep, FadeStep);
            float left = part[index] * layerVolume * leftVolume;
            float right = part[index + 1] * layerVolume * rightVolume;
            song[index] += left;
            song[index + 1] += right;
            reverbInput[index] += left * reverbVolume;
            reverbInput[index + 1] += right * reverbVolume;
            echoInput[index] += left * echoVolume;
            echoInput[index + 1] += right * echoVolume;
            peak = MathF.Max(peak, MathF.Max(MathF.Abs(left), MathF.Abs(right)));
        }

        return peak;
    }
}
