using Shvlchck.Cli.External;

namespace Shvlchck.Cli.Export;

/// <summary>Finds CMake, the program that builds SDL3 and the shader converter.</summary>
internal sealed class CMakeFinder(IProgramRunner programs, string? searchPath)
{
    private const string PathInVisualStudio =
        @"Common7\IDE\CommonExtensions\Microsoft\CMake\CMake\bin\cmake.exe";

    public async Task<string> FindAsync(ExportPlatform platform)
    {
        return platform == ExportPlatform.Windows
            ? await FindInVisualStudioAsync()
            : FindInSearchPath("cmake");
    }

    /// <summary>Uses the copy that comes with the C++ tools, because it always knows that version of Visual Studio.</summary>
    private async Task<string> FindInVisualStudioAsync()
    {
        string visualStudioFinder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            "Microsoft Visual Studio",
            "Installer",
            "vswhere.exe");

        string output = File.Exists(visualStudioFinder)
            ? await programs.RunAsync(
                visualStudioFinder,
                "-latest",
                "-products", "*",
                "-requires", "Microsoft.VisualStudio.Component.VC.Tools.x86.x64",
                "-find", PathInVisualStudio)
            : "";

        return FirstLine(output)
            ?? throw new ExportException(
                "This command needs the C++ tools. Open the Visual Studio Installer, choose Modify, "
                    + "tick 'Desktop development with C++' and install it. Then try again.");
    }

    private string FindInSearchPath(string programName)
    {
        string[] folders = (searchPath ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);

        return folders
            .Select(folder => Path.Combine(folder, programName))
            .FirstOrDefault(File.Exists)
            ?? throw new ExportException(
                "This command needs CMake. Install it with 'brew install cmake' or from https://cmake.org/download. "
                    + "It also needs Apple's command line tools, from 'xcode-select --install'. Then try again.");
    }

    private static string? FirstLine(string text)
    {
        return text.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
    }
}
