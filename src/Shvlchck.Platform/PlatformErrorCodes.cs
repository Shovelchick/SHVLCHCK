namespace Shvlchck.Platform;

/// <summary>The error codes for windows, SDL3 and the speakers. docs/TROUBLESHOOTING.md explains each one.</summary>
internal static class PlatformErrorCodes
{
    /// <summary>The build uses the same code when SDL3 has not been downloaded.</summary>
    public const string Sdl3Missing = "SHV1001";

    public const string Sdl3WrongVersion = "SHV1002";

    public const string Sdl3CallFailed = "SHV1003";

    /// <summary>Only a warning, because a game can be played without sound.</summary>
    public const string NoSoundDevice = "SHV5002";
}
