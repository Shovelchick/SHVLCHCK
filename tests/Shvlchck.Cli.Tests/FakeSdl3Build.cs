using System.IO.Compression;
using System.Security.Cryptography;
using Shvlchck.Cli.Export;

namespace Shvlchck.Cli.Tests;

/// <summary>A tiny stand-in for SDL3's source, and for what CMake makes from it.</summary>
internal static class FakeSdl3Build
{
    public const string FolderName = "SDL3-test";

    public static byte[] SourceZip { get; } = CreateSourceZip();

    public static Sdl3Source Source { get; } = new(
        new Uri("https://example.test/SDL3.zip"),
        Convert.ToHexStringLower(SHA256.HashData(SourceZip)),
        FolderName);

    /// <summary>Makes a file that a search path can contain, so that no real CMake is needed.</summary>
    public static CMakeFinder CreateCMakeFinder(TemporaryFolder folder, FakePrograms programs)
    {
        File.WriteAllText(folder.PathTo("cmake"), "");
        return new CMakeFinder(programs, folder.FullPath);
    }

    /// <summary>Does what "cmake --install" would do when the arguments ask for it.</summary>
    public static void Run(IReadOnlyList<string> arguments, ExportPlatform platform)
    {
        if (arguments[0] != "--install")
        {
            return;
        }

        string installFolder = Path.Combine(Path.GetDirectoryName(arguments[1])!, "installed");
        string libraryFolder = Directory.CreateDirectory(Path.Combine(installFolder, "lib")).FullName;
        File.WriteAllText(Path.Combine(libraryFolder, platform.Sdl3LibraryFileName), "library");
        File.WriteAllText(Path.Combine(libraryFolder, "sdl3.pc"), "Libs: -L${libdir} -lSDL3 -lm");
        File.WriteAllText(Path.Combine(installFolder, "LICENSE.txt"), "license");
    }

    private static byte[] CreateSourceZip()
    {
        using MemoryStream stream = new();

        using (ZipArchive archive = new(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            archive.CreateEntry($"{FolderName}/CMakeLists.txt");
        }

        return stream.ToArray();
    }
}
