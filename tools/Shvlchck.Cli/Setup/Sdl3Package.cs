using System.Runtime.InteropServices;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Cli.Setup;

/// <summary>How a package from the SDL project is packed.</summary>
internal enum Sdl3PackageFormat
{
    Zip,
    AppleDiskImage,
}

/// <summary>One official SDL3 download, and the files to take out of it.</summary>
/// <param name="PlatformName">The folder name for this system. Shvlchck.Platform.csproj uses the same names.</param>
/// <param name="Url">Where to download the package.</param>
/// <param name="Sha256">The expected checksum of the package, as lowercase hexadecimal.</param>
/// <param name="Format">How the package is packed.</param>
/// <param name="LibraryPath">The library's path inside the package.</param>
/// <param name="LibraryFileName">The name .NET looks for next to the program.</param>
/// <param name="LicensePath">The path of SDL's license inside the package.</param>
internal sealed record Sdl3Package(
    string PlatformName,
    Uri Url,
    string Sha256,
    Sdl3PackageFormat Format,
    string LibraryPath,
    string LibraryFileName,
    string LicensePath)
{
    private static readonly string ReleaseUrl =
        $"https://github.com/libsdl-org/SDL/releases/download/release-{SdlVersion.Text}";

    // The checksums are the ones GitHub lists for each file on the release page.

    public static Sdl3Package Windows { get; } = new(
        PlatformName: "win-x64",
        Url: new Uri($"{ReleaseUrl}/SDL3-{SdlVersion.Text}-win32-x64.zip"),
        Sha256: "274a51d063f1e66dc4a529af80e52e5f9de382be3f045b84f0560d76b277f417",
        Format: Sdl3PackageFormat.Zip,
        LibraryPath: "SDL3.dll",
        LibraryFileName: "SDL3.dll",
        LicensePath: "LICENSE.txt");

    public static Sdl3Package MacOS { get; } = new(
        PlatformName: "osx-arm64",
        Url: new Uri($"{ReleaseUrl}/SDL3-{SdlVersion.Text}.dmg"),
        Sha256: "9f5e89a9280b25ed82fc74f647d56fc75e5aac10da3e79851db43c9725365231",
        Format: Sdl3PackageFormat.AppleDiskImage,
        LibraryPath: "SDL3.xcframework/macos-arm64_x86_64/SDL3.framework/Versions/A/SDL3",
        LibraryFileName: "libSDL3.dylib",
        LicensePath: "LICENSE.txt");

    /// <summary>Picks the package for the computer this runs on.</summary>
    public static Sdl3Package ForThisComputer()
    {
        return For(
            OperatingSystem.IsWindows(),
            OperatingSystem.IsMacOS(),
            RuntimeInformation.OSArchitecture);
    }

    internal static Sdl3Package For(bool isWindows, bool isMacOS, Architecture architecture)
    {
        return (isWindows, isMacOS, architecture) switch
        {
            (true, _, Architecture.X64) => Windows,
            (_, true, Architecture.Arm64) => MacOS,
            _ => throw new SetupException(
                $"The engine does not support this computer ({RuntimeInformation.OSDescription}, {architecture}). "
                    + "It needs 64-bit Windows on an Intel or AMD processor, or macOS on Apple Silicon."),
        };
    }
}
