using System.Text;
using System.Text.RegularExpressions;

namespace Shvlchck.Cli.New;

/// <summary>Copies files of games/Starter for a new game, and gives them its name.</summary>
internal static partial class StarterCopy
{
    public const string StarterName = "Starter";
    public const string StarterFolder = "games/Starter";
    public const string StarterTestsFolder = "tests/Shvlchck.Starter.Tests";

    /// <summary>What a build and an export make. It belongs to Starter and not to the new game.</summary>
    private static readonly string[] OutputFolders = ["bin", "obj", "release"];

    /// <summary>What a new game gets. The rest of Starter's folder is only for Starter, such as its cartridge picture in img.</summary>
    private static readonly string[] GameFolders = ["docs", "src"];

    /// <summary>In these the name is replaced. Pictures and sounds are copied as they are.</summary>
    private static readonly string[] TextExtensions = [".cs", ".csproj", ".json", ".md", ".slnx", ".txt"];

    /// <summary>Copies the game itself. Its manual begins with the title instead of Starter's cartridge picture.</summary>
    /// <param name="engineFolder">The engine's repository.</param>
    /// <param name="target">The full path of the new game's folder.</param>
    /// <param name="name">The name of the new game.</param>
    /// <param name="adapt">The same as for <see cref="CopyFolder"/>.</param>
    public static void CopyGame(string engineFolder, string target, GameName name, Func<string, string, string>? adapt = null)
    {
        foreach (string folder in GameFolders)
        {
            CopyFolder(
                Path.Combine(engineFolder, StarterFolder, folder),
                Path.Combine(target, folder),
                name,
                (path, text) => ReplaceCartridge(path, adapt?.Invoke(path, text) ?? text));
        }
    }

    /// <summary>Copies a folder with everything in it, except what a build or an export made.</summary>
    /// <param name="source">The full path of the folder to copy.</param>
    /// <param name="target">The full path of the new folder.</param>
    /// <param name="name">The name of the new game.</param>
    /// <param name="adapt">
    /// Gets the full path and the text of each text file, and returns what to write instead. It sees the text before the name
    /// is replaced.
    /// </param>
    public static void CopyFolder(string source, string target, GameName name, Func<string, string, string>? adapt = null)
    {
        if (!Directory.Exists(source))
        {
            throw new NewGameException($"New games are copies of '{source}', which does not exist. Get it back from Git, then try again.");
        }

        foreach (string sourcePath in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            string relativePath = Path.GetRelativePath(source, sourcePath);

            if (relativePath.Split(Path.DirectorySeparatorChar).Any(OutputFolders.Contains))
            {
                continue;
            }

            string targetPath = Path.Combine(target, relativePath.Replace(StarterName, name.Code));
            Directory.CreateDirectory(Path.GetDirectoryName(targetPath)!);

            if (TextExtensions.Contains(Path.GetExtension(sourcePath)))
            {
                string text = File.ReadAllText(sourcePath);
                File.WriteAllText(targetPath, ReplaceName(adapt?.Invoke(sourcePath, text) ?? text, name));
            }
            else
            {
                File.Copy(sourcePath, targetPath);
            }
        }
    }

    /// <summary>Writes the name of the new game wherever a text has the name of Starter.</summary>
    public static string ReplaceName(string text, GameName name)
    {
        // The name alone comes last, because the others contain it.
        return new StringBuilder(text)
            .Replace($"# {StarterName}", $"# {name.Title}")
            .Replace($"\"title\": \"{StarterName}\"", $"\"title\": \"{name.Title}\"")
            .Replace($"\"heading\": \"{StarterName}\"", $"\"heading\": \"{name.Title}\"")
            .Replace("\"id\": \"starter\"", $"\"id\": \"{name.Id}\"")
            .Replace(StarterName, name.Code)
            .ToString();
    }

    private static string ReplaceCartridge(string path, string text)
    {
        return Path.GetExtension(path) == ".md" ? CartridgeAtTheTop().Replace(text, $"# {StarterName}") : text;
    }

    /// <summary>The centered block with the picture, but only when a page begins with it.</summary>
    [GeneratedRegex(@"\A<div align=""center"">.*?</div>", RegexOptions.Singleline)]
    private static partial Regex CartridgeAtTheTop();
}
