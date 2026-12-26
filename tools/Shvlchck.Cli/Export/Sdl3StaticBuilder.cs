using System.IO.Compression;
using Shvlchck.Cli.External;
using Shvlchck.Cli.Setup;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Cli.Export;

/// <summary>Builds SDL3 from source as a static library, which can become part of a program.</summary>
internal sealed class Sdl3StaticBuilder(
    VerifiedDownloader downloader,
    CMakeFinder cmakeFinder,
    IProgramRunner programs,
    TextWriter output)
{
    /// <summary>Holds one argument for the linker on each line. build/Shvlchck.Game.targets reads it.</summary>
    public const string LinkerArgumentsFileName = "linker-arguments.txt";

    /// <summary>Written last, so that an interrupted build is not mistaken for a finished one.</summary>
    public const string ReceiptFileName = "built.txt";

    public const string LicenseFileName = "SDL3-LICENSE.txt";

    private static readonly string[] SharedCMakeOptions =
    [
        "-DSDL_STATIC=ON",
        "-DSDL_SHARED=OFF",
        "-DSDL_TEST_LIBRARY=OFF",
        "-DSDL_INSTALL=ON",
    ];

    /// <summary>The folder for the library. The export command gives it to build/Shvlchck.Game.targets.</summary>
    /// <param name="workFolder">The engine's repository, or the folder of a game that is not in it.</param>
    /// <param name="platform">The system that the library is for.</param>
    public static string GetLibraryFolder(string workFolder, ExportPlatform platform)
    {
        return Path.Combine(workFolder, "artifacts", "native", "sdl3-static", platform.RuntimeIdentifier);
    }

    /// <summary>Does nothing when the library has already been built from the same source with the same options.</summary>
    /// <remarks>Building takes minutes, so a game in a folder of its own uses the library of the engine when that is ready.</remarks>
    /// <returns>The folder with the finished library.</returns>
    public async Task<string> BuildAsync(Workplace workplace, Sdl3Source source, ExportPlatform platform)
    {
        string libraryFolder = GetLibraryFolder(workplace.WorkFolder, platform);
        string engineLibraryFolder = GetLibraryFolder(workplace.EngineFolder, platform);
        string receipt = DescribeBuild(source, platform);

        if (IsBuilt(engineLibraryFolder, receipt))
        {
            return engineLibraryFolder;
        }

        if (IsBuilt(libraryFolder, receipt))
        {
            return libraryFolder;
        }

        string cmake = await cmakeFinder.FindAsync(platform);
        output.WriteLine($"Downloading {source.Url}");
        byte[] sourceZip = await downloader.DownloadAsync(source.Url, source.Sha256);
        output.WriteLine($"Building SDL3 {SdlVersion.Text}. This can take a few minutes, and only the first export does it.");

        string workFolder = Path.Combine(workplace.WorkFolder, "artifacts", "native", "sdl3-build");
        OutputFolder.Recreate(workFolder);
        ZipFile.ExtractToDirectory(new MemoryStream(sourceZip), workFolder);
        string installFolder = await CompileAsync(cmake, workFolder, source, platform);

        OutputFolder.Recreate(libraryFolder);
        CopyResults(installFolder, libraryFolder, platform);
        await File.WriteAllTextAsync(Path.Combine(libraryFolder, ReceiptFileName), receipt);
        Directory.Delete(workFolder, recursive: true);
        return libraryFolder;
    }

    internal static string DescribeBuild(Sdl3Source source, ExportPlatform platform)
    {
        return string.Join('\n', [source.Sha256, .. SharedCMakeOptions, .. platform.CMakeOptions]);
    }

    private static bool IsBuilt(string libraryFolder, string receipt)
    {
        string receiptPath = Path.Combine(libraryFolder, ReceiptFileName);
        return File.Exists(receiptPath) && File.ReadAllText(receiptPath) == receipt;
    }

    /// <summary>Returns the folder that holds the finished library.</summary>
    private async Task<string> CompileAsync(string cmake, string workFolder, Sdl3Source source, ExportPlatform platform)
    {
        string buildFolder = Path.Combine(workFolder, "build");
        string installFolder = Path.Combine(workFolder, "installed");

        await programs.RunAsync(
            cmake,
            [
                "-S", Path.Combine(workFolder, source.FolderName),
                "-B", buildFolder,
                $"-DCMAKE_INSTALL_PREFIX={installFolder}",
                .. SharedCMakeOptions,
                .. platform.CMakeOptions,
            ]);
        await programs.RunAsync(
            cmake, "--build", buildFolder, "--config", "Release", "--parallel", $"{Environment.ProcessorCount}");
        await programs.RunAsync(cmake, "--install", buildFolder, "--config", "Release");
        return installFolder;
    }

    private static void CopyResults(string installFolder, string libraryFolder, ExportPlatform platform)
    {
        File.Copy(
            FindFile(installFolder, platform.Sdl3LibraryFileName),
            Path.Combine(libraryFolder, platform.Sdl3LibraryFileName));
        File.Copy(FindFile(installFolder, "LICENSE.txt"), Path.Combine(libraryFolder, LicenseFileName));

        string packageDescription = File.ReadAllText(FindFile(installFolder, "sdl3.pc"));
        File.WriteAllLines(
            Path.Combine(libraryFolder, LinkerArgumentsFileName),
            Sdl3LinkerArguments.Read(packageDescription, platform));
    }

    /// <summary>Searches for the file, because SDL's folders are different on each system.</summary>
    private static string FindFile(string installFolder, string fileName)
    {
        return Directory.EnumerateFiles(installFolder, fileName, SearchOption.AllDirectories).FirstOrDefault()
            ?? throw new ExportException($"SDL3's build finished, but did not make '{fileName}' in '{installFolder}'.");
    }
}
