using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Cli.Export;

/// <summary>Collects the licenses of the software that becomes part of an exported game.</summary>
internal static class LicenseText
{
    private const string EngineName = "SHVLCHCK";
    private const string EngineLicenseFileName = "LICENSE";

    /// <summary>.NET ships these two in the package whose code ends up in the game.</summary>
    private const string DotNetLicenseFileName = "LICENSE.TXT";
    private const string DotNetNoticesFileName = "THIRD-PARTY-NOTICES.TXT";

    private static readonly string Line = new('=', 80);

    /// <param name="title">The name of the game.</param>
    /// <param name="repositoryFolder">The folder of the engine.</param>
    /// <param name="sdl3Folder">The folder with the static SDL3 library and its license.</param>
    /// <param name="dotNetFolder">The folder of the .NET package that the game is compiled with.</param>
    public static string Create(string title, string repositoryFolder, string sdl3Folder, string dotNetFolder)
    {
        string[] parts =
        [
            $"{title} contains the software below. Each part keeps its own license.\n",
            Describe($"The {EngineName} engine", Path.Combine(repositoryFolder, EngineLicenseFileName)),
            Describe($"SDL {SdlVersion.Text}", Path.Combine(sdl3Folder, Sdl3StaticBuilder.LicenseFileName)),
            Describe(".NET", Path.Combine(dotNetFolder, DotNetLicenseFileName)),
            Describe("Software inside .NET", Path.Combine(dotNetFolder, DotNetNoticesFileName)),
        ];

        return string.Join('\n', parts);
    }

    private static string Describe(string name, string licensePath)
    {
        return File.Exists(licensePath)
            ? $"{Line}\n{name}\n{Line}\n\n{File.ReadAllText(licensePath).ReplaceLineEndings("\n").Trim('\n')}\n"
            : throw new ExportException(
                $"The game must contain the license of {name}, but there is no file '{licensePath}'.");
    }
}
