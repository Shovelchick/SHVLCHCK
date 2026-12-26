using System.Text.RegularExpressions;
using Shvlchck.Cli.Setup;

namespace Shvlchck.Cli.New;

/// <summary>Makes a new game in a folder of its own, which uses the engine without ever changing it.</summary>
/// <remarks>
/// The game's files come from games/Starter, like those of a game in the repository. The files around them come from
/// New/OutsideGame. build/Shvlchck.OutsideGame.targets says how such a game is built.
/// </remarks>
internal static partial class OutsideGame
{
    private const string TemplatesFolder = "tools/Shvlchck.Cli/New/OutsideGame";

    /// <summary>
    /// Without this ending, the templates would count for the engine itself. An AI model would follow the AGENTS.md, for example.
    /// </summary>
    private const string TemplateExtension = ".template";

    /// <summary>Where the game keeps its copy of the engine's schemas. Each build brings the copy up to date.</summary>
    private const string SchemasFolder = "engine/schemas";

    /// <summary>Files of the engine that every game needs just as they are.</summary>
    private static readonly string[] SharedFiles = [".editorconfig", "global.json"];

    /// <summary>A new Git repository without any files is empty enough.</summary>
    private const string GitFolderName = ".git";

    private const string DocumentsAddress = "https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/main/docs/";

    /// <param name="engineFolder">The engine's repository.</param>
    /// <param name="gameFolder">The full path of the new folder.</param>
    /// <param name="name">The name of the game.</param>
    /// <exception cref="NewGameException">The folder cannot be used. The message says why, and nothing was made.</exception>
    public static void Create(string engineFolder, string gameFolder, GameName name)
    {
        ThrowIfUnusable(engineFolder, gameFolder, name);

        string sourceFolder = Path.Combine(engineFolder, StarterCopy.StarterFolder);
        string testsFolder = Path.Combine(engineFolder, StarterCopy.StarterTestsFolder);
        StarterCopy.CopyFolder(
            sourceFolder, gameFolder, name, (path, text) => Adapt(path, text, engineFolder, sourceFolder));
        StarterCopy.CopyFolder(
            testsFolder, Path.Combine(gameFolder, "tests"), name, (path, text) => Adapt(path, text, engineFolder, sourceFolder));

        CopyTemplates(Path.Combine(engineFolder, TemplatesFolder), gameFolder, name);
        CopyFiles(Directory.GetFiles(Path.Combine(engineFolder, "schemas"), "*.json"), Path.Combine(gameFolder, SchemasFolder));
        CopyFiles(SharedFiles.Select(file => Path.Combine(engineFolder, file)), gameFolder);
        File.WriteAllText(Path.Combine(gameFolder, Workplace.EngineFolderFileName), engineFolder + Environment.NewLine);
    }

    private static void ThrowIfUnusable(string engineFolder, string gameFolder, GameName name)
    {
        string wayFromEngine = Path.GetRelativePath(engineFolder, gameFolder);
        bool isInEngine = !Path.IsPathRooted(wayFromEngine) && wayFromEngine.Split(Path.DirectorySeparatorChar)[0] != "..";

        if (isInEngine)
        {
            throw new NewGameException(
                $"'{gameFolder}' is in the engine's folder. Choose a folder somewhere else, or leave the folder out to make the game "
                    + $"in games/{name.Code}.");
        }

        if (File.Exists(gameFolder))
        {
            throw new NewGameException($"'{gameFolder}' is a file. Choose another name for the folder.");
        }

        if (Directory.Exists(gameFolder)
            && Directory.EnumerateFileSystemEntries(gameFolder).Any(path => Path.GetFileName(path) != GitFolderName))
        {
            throw new NewGameException(
                $"The folder '{gameFolder}' is not empty, and nothing in it was changed. Choose an empty folder, or one that does "
                    + "not exist yet.");
        }
    }

    /// <summary>Changes the paths in a file of Starter to those of a game in a folder of its own.</summary>
    private static string Adapt(string path, string text, string engineFolder, string starterFolder)
    {
        return Path.GetExtension(path) switch
        {
            ".csproj" => AdaptProject(text),
            ".json" => AdaptSchemaPath(path, text, engineFolder, starterFolder),
            _ => text
                .Replace("in the folder of the repository", "in the folder of the game")
                .Replace("](../../../docs/", $"]({DocumentsAddress}")
                .Replace($"{StarterCopy.StarterFolder}/", ""),
        };
    }

    /// <summary>The engine's libraries come from build/Shvlchck.OutsideLibraries.targets instead.</summary>
    private static string AdaptProject(string text)
    {
        return EngineReferences().Replace(text, "")
            .Replace($"../../{StarterCopy.StarterFolder}/", "../")
            .Replace("\"../Shared/", "\"$(RepositoryRoot)tests/Shared/");
    }

    /// <summary>A path to a schema of the engine becomes one to the copy in the game's folder. The game's own stay as they are.</summary>
    private static string AdaptSchemaPath(string path, string text, string engineFolder, string starterFolder)
    {
        string engineSchemas = Path.Combine(engineFolder, "schemas");

        return SchemaPath().Replace(text, match =>
        {
            string fileFolder = Path.GetDirectoryName(path)!;
            string schemaPath = Path.GetFullPath(Path.Combine(fileFolder, match.Value));

            return Path.GetDirectoryName(schemaPath) == Path.GetFullPath(engineSchemas)
                ? Path.GetRelativePath(fileFolder, Path.Combine(starterFolder, SchemasFolder, Path.GetFileName(schemaPath)))
                    .Replace('\\', '/')
                : match.Value;
        });
    }

    private static void CopyTemplates(string templatesFolder, string gameFolder, GameName name)
    {
        foreach (string templatePath in Directory.EnumerateFiles(templatesFolder, "*" + TemplateExtension, SearchOption.AllDirectories))
        {
            string relativePath = Path.GetRelativePath(templatesFolder, templatePath)[..^TemplateExtension.Length];
            string targetPath = Path.Combine(gameFolder, StarterCopy.ReplaceName(relativePath, name));
            Directory.CreateDirectory(Path.GetDirectoryName(targetPath)!);
            File.WriteAllText(targetPath, StarterCopy.ReplaceName(File.ReadAllText(templatePath), name));
        }
    }

    private static void CopyFiles(IEnumerable<string> sourcePaths, string targetFolder)
    {
        Directory.CreateDirectory(targetFolder);

        foreach (string sourcePath in sourcePaths)
        {
            File.Copy(sourcePath, Path.Combine(targetFolder, Path.GetFileName(sourcePath)));
        }
    }

    /// <summary>Whole lines, such as one that names Shvlchck.Engine.csproj in the engine's src folder.</summary>
    [GeneratedRegex(@"(?m)^[ \t]*<ProjectReference Include=""\.\./\.\./\.\./src/[^>]*/>\r?\n")]
    private static partial Regex EngineReferences();

    /// <summary>The path in the "$schema" line of a data file.</summary>
    [GeneratedRegex(@"(?<=""\$schema"": "")\.\.?/[^""]+")]
    private static partial Regex SchemaPath();
}
