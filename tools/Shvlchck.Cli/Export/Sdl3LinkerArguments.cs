namespace Shvlchck.Cli.Export;

/// <summary>Reads which parts of the operating system a program needs when SDL3 is built into it.</summary>
/// <remarks>SDL's build lists them in a file named sdl3.pc, so the engine does not have to keep a list of its own.</remarks>
internal static class Sdl3LinkerArguments
{
    private const string LibrariesLabel = "Libs:";
    private const string LibraryOption = "-l";
    private const string FolderOption = "-L";

    /// <summary>Returns the arguments in the form that the system's own linker accepts.</summary>
    public static IReadOnlyList<string> Read(string packageDescription, ExportPlatform platform)
    {
        string line = packageDescription
            .Split('\n', StringSplitOptions.TrimEntries)
            .FirstOrDefault(line => line.StartsWith(LibrariesLabel, StringComparison.Ordinal))
            ?? throw new ExportException($"SDL3's build did not say which libraries it needs. Its sdl3.pc has no '{LibrariesLabel}' line.");

        return
        [
            .. line[LibrariesLabel.Length..]
                .Split(' ', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                .Where(argument => !IsAboutSdl3Itself(argument))
                .Select(argument => Translate(argument, platform)),
        ];
    }

    /// <summary>The build already knows where the SDL3 library is.</summary>
    private static bool IsAboutSdl3Itself(string argument)
    {
        return argument.StartsWith(FolderOption, StringComparison.Ordinal)
            || argument is "-lSDL3" or "-lSDL3-static";
    }

    /// <summary>Microsoft's linker wants "user32.lib" where the others want "-luser32".</summary>
    private static string Translate(string argument, ExportPlatform platform)
    {
        bool isWindowsLibrary = platform == ExportPlatform.Windows
            && argument.StartsWith(LibraryOption, StringComparison.Ordinal);

        return isWindowsLibrary ? $"{argument[LibraryOption.Length..]}.lib" : argument;
    }
}
