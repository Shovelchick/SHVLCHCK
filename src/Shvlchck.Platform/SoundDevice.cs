using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Platform;

/// <summary>Makes the next part of the sound. It runs on SDL's sound thread, so it must be quick and must not throw.</summary>
/// <param name="output">Must be filled completely with left and right samples in turns, from -1 to 1.</param>
internal delegate void SoundSource(Span<float> output);

/// <summary>The speakers or headphones that the player has chosen for the computer.</summary>
internal sealed unsafe class SoundDevice : IDisposable
{
    private const int ChannelCount = 2;

    /// <summary>How many samples are made at once. SDL asks for more than this in several rounds.</summary>
    private const int BufferLength = 1024;

    private readonly SoundSource source;

    /// <summary>Lets SDL's callback find this object.</summary>
    private GCHandle self;

    private SdlAudioStream* stream;
    private bool isPlaying;

    /// <summary>Opens the device. It is silent until <see cref="Play"/> is called.</summary>
    /// <param name="source">What makes the sound.</param>
    /// <param name="samplesPerSecond">How many samples per second each channel has.</param>
    /// <exception cref="Core.ShvlchckException">
    /// Thrown when the computer has no sound device, or it does not work.
    /// </exception>
    public SoundDevice(SoundSource source, int samplesPerSecond)
    {
        this.source = source;

        if (!SdlPlatform.InitSubSystem(SdlInitFlags.Audio))
        {
            throw SdlError.Create("Could not start the sound of SDL3.", PlatformErrorCodes.NoSoundDevice);
        }

        self = GCHandle.Alloc(this);
        SdlAudioSpec spec = new()
        {
            Format = SdlAudioFormat.Float32LittleEndian,
            Channels = ChannelCount,
            Frequency = samplesPerSecond,
        };
        stream = SdlAudio.OpenDeviceStream(
            SdlAudio.DefaultPlaybackDevice, &spec, &GiveMoreSound, (void*)GCHandle.ToIntPtr(self));

        if (stream == null)
        {
            // Closing also calls SDL, so the reason must be read first.
            Core.ShvlchckException error = SdlError.Create("Could not open a sound device.", PlatformErrorCodes.NoSoundDevice);
            Close();
            throw error;
        }
    }

    /// <summary>Starts the sound, or goes on after <see cref="Pause"/>. Calling it again does nothing.</summary>
    public void Play()
    {
        if (!isPlaying)
        {
            isPlaying = SdlAudio.ResumeStreamDevice(stream);
        }
    }

    /// <summary>Makes the device silent and stops asking for sound. Calling it again does nothing.</summary>
    public void Pause()
    {
        if (isPlaying)
        {
            isPlaying = !SdlAudio.PauseStreamDevice(stream);
        }
    }

    public void Dispose()
    {
        if (stream == null)
        {
            return;
        }

        SdlAudio.DestroyStream(stream);
        stream = null;
        Close();
    }

    private void Close()
    {
        self.Free();
        SdlPlatform.QuitSubSystem(SdlInitFlags.Audio);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void GiveMoreSound(void* userData, SdlAudioStream* stream, int neededBytes, int totalBytes)
    {
        SoundDevice device = (SoundDevice)GCHandle.FromIntPtr((nint)userData).Target!;
        Span<float> buffer = stackalloc float[BufferLength];

        for (int givenBytes = 0; givenBytes < neededBytes; givenBytes += BufferLength * sizeof(float))
        {
            device.source(buffer);

            fixed (float* samples = buffer)
            {
                SdlAudio.PutStreamData(stream, samples, BufferLength * sizeof(float));
            }
        }
    }
}
