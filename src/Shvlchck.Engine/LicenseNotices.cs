using System.Reflection;
using Shvlchck.Platform;

namespace Shvlchck.Engine;

/// <summary>The licenses of the software inside an exported game.</summary>
/// <remarks>
/// They are far too long for a game's own screens and use characters that its font may not have, so the player's text program
/// shows them.
/// </remarks>
/// <param name="text">All licenses.</param>
/// <param name="gameId">The id of the game, for the name of the file.</param>
/// <param name="folder">Where to put the file that the text program opens.</param>
/// <param name="openFile">Opens a file, and returns false when that is impossible.</param>
/// <param name="showError">Shows a title and a text.</param>
internal sealed class LicenseNotices(
    string text, string gameId, string folder, Func<string, bool> openFile, Func<string, string, bool> showError)
{
    /// <summary>The export command makes the text, and build/Shvlchck.Game.targets gives it this name in the program.</summary>
    private const string ResourceName = "licenses.txt";

    private const string TextWithoutExport =
        "This game is not exported. The export command adds the licenses of all software that is in the exported game.\n";

    /// <summary>Uses the player's temporary folder, because a game never writes next to itself.</summary>
    public static LicenseNotices For(Assembly program, string gameId)
    {
        return new LicenseNotices(
            Read(program), gameId, Path.GetTempPath(), SystemDesktop.OpenFile, SystemDesktop.ShowError);
    }

    public void Show()
    {
        const string ErrorTitle = "Licenses";
        string path = Path.Combine(folder, $"{gameId}-licenses.txt");

        try
        {
            File.WriteAllText(path, text);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            showError(ErrorTitle, $"The licenses could not be shown. {exception.Message}");
            return;
        }

        if (!openFile(path))
        {
            showError(ErrorTitle, $"No program could be opened to show the licenses. They are in this file:\n{path}");
        }
    }

    internal static string Read(Assembly program)
    {
        using Stream? resource = program.GetManifestResourceStream(ResourceName);

        if (resource is null)
        {
            return TextWithoutExport;
        }

        using StreamReader reader = new(resource);
        return reader.ReadToEnd();
    }
}
