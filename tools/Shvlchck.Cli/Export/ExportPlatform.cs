using Shvlchck.Cli.Setup;

namespace Shvlchck.Cli.Export;

/// <summary>A system that programs can be exported for. Each one is exported on that same system.</summary>
/// <param name="RuntimeIdentifier">.NET's name for the system, which is also the name of its output folders.</param>
/// <param name="ProgramExtension">What a program's file name ends with.</param>
/// <param name="ZipNameEnding">What follows the game's name in the name of its zip, so that the zips of all systems fit in one folder.</param>
/// <param name="Sdl3LibraryFileName">The static SDL3 library. build/Shvlchck.Game.targets uses the same name.</param>
/// <param name="CMakeOptions">The options for building SDL3 that only this system needs.</param>
internal sealed record ExportPlatform(
    string RuntimeIdentifier,
    string ProgramExtension,
    string ZipNameEnding,
    string Sdl3LibraryFileName,
    IReadOnlyList<string> CMakeOptions)
{
    /// <summary>The oldest macOS that .NET 11 supports. SDL3, the program and the bundle must all agree on it.</summary>
    public const string OldestMacOSVersion = "14.0";

    public static ExportPlatform Windows { get; } = new(
        RuntimeIdentifier: "win-x64",
        ProgramExtension: ".exe",
        ZipNameEnding: "",
        Sdl3LibraryFileName: "SDL3-static.lib",
        // Native AOT builds the C runtime into the program, so SDL3 must be compiled to expect that.
        CMakeOptions: ["-DCMAKE_MSVC_RUNTIME_LIBRARY=MultiThreaded"]);

    public static ExportPlatform MacOS { get; } = new(
        RuntimeIdentifier: "osx-arm64",
        ProgramExtension: "",
        ZipNameEnding: "-macOS",
        Sdl3LibraryFileName: "libSDL3.a",
        CMakeOptions:
        [
            "-DCMAKE_BUILD_TYPE=Release",
            "-DCMAKE_OSX_ARCHITECTURES=arm64",
            $"-DCMAKE_OSX_DEPLOYMENT_TARGET={OldestMacOSVersion}",
        ]);

    /// <summary>Picks the platform for the computer this runs on.</summary>
    public static ExportPlatform ForThisComputer()
    {
        return Sdl3Package.ForThisComputer() == Sdl3Package.MacOS ? MacOS : Windows;
    }
}
