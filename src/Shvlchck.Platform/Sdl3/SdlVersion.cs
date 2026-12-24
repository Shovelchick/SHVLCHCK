namespace Shvlchck.Platform.Sdl3;

/// <summary>The SDL3 version the engine is written for. The setup command downloads this version.</summary>
/// <remarks>When this changes, also change the checksums in Shvlchck.Cli and check the bindings against the new headers.</remarks>
internal static class SdlVersion
{
    public const int Major = 3;
    public const int Minor = 4;
    public const int Patch = 22;

    public static string Text { get; } = $"{Major}.{Minor}.{Patch}";

    /// <summary>The same form as SDL_VERSIONNUM, which SDL_GetVersion returns.</summary>
    public const int Number = (Major * 1_000_000) + (Minor * 1_000) + Patch;

    public static string Describe(int versionNumber)
    {
        return $"{versionNumber / 1_000_000}.{versionNumber / 1_000 % 1_000}.{versionNumber % 1_000}";
    }
}
