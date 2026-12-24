using System.Runtime.InteropServices;

namespace Shvlchck.Platform.Sdl3;

/// <summary>Stands for SDL_AudioStream, whose contents are private to SDL.</summary>
internal struct SdlAudioStream;

/// <summary>SDL_AudioFormat.</summary>
internal enum SdlAudioFormat
{
    /// <summary>Floating-point samples of 32 bits, as Windows and macOS keep them in memory.</summary>
    Float32LittleEndian = 0x8120,
}

/// <summary>SDL_AudioSpec.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct SdlAudioSpec
{
    public SdlAudioFormat Format;
    public int Channels;
    public int Frequency;
}

/// <summary>The SDL3 functions for sending sound to the speakers.</summary>
internal static unsafe partial class SdlAudio
{
    /// <summary>SDL_AUDIO_DEVICE_DEFAULT_PLAYBACK. SDL follows when the player chooses other speakers.</summary>
    public const uint DefaultPlaybackDevice = 0xFFFFFFFF;

    /// <summary>Opens a device that is paused at first. SDL calls the callback on a thread of its own to get more sound.</summary>
    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_OpenAudioDeviceStream")]
    public static partial SdlAudioStream* OpenDeviceStream(
        uint device,
        SdlAudioSpec* spec,
        delegate* unmanaged[Cdecl]<void*, SdlAudioStream*, int, int, void> callback,
        void* userData);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_PutAudioStreamData")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool PutStreamData(SdlAudioStream* stream, void* data, int byteCount);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_ResumeAudioStreamDevice")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool ResumeStreamDevice(SdlAudioStream* stream);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_PauseAudioStreamDevice")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool PauseStreamDevice(SdlAudioStream* stream);

    /// <summary>Also closes the device. The callback does not run any more after this.</summary>
    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_DestroyAudioStream")]
    public static partial void DestroyStream(SdlAudioStream* stream);
}
