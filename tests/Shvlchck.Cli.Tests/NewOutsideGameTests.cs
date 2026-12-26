using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Shvlchck.Cli.Data;
using Shvlchck.Cli.New;
using Shvlchck.Cli.Setup;
using Shvlchck.Core;

namespace Shvlchck.Cli.Tests;

/// <summary>Makes new games in folders of their own, next to a copy of the parts of the engine that they come from.</summary>
/// <remarks>OutsideGameBuildTests also builds and plays such a game.</remarks>
public sealed partial class NewOutsideGameTests : IDisposable
{
    private readonly TemporaryFolder engine = new();
    private readonly TemporaryFolder folder = new();
    private readonly StringWriter output = new();
    private readonly StringWriter errors = new();

    public NewOutsideGameTests()
    {
        RepositoryCopy.Add(
            engine,
            "Shvlchck.slnx",
            ".editorconfig",
            "global.json",
            "schemas",
            "games/Starter",
            "tests/Shvlchck.Starter.Tests",
            "tools/Shvlchck.Cli/New/OutsideGame");
    }

    private string GameFolder => folder.PathTo("my games", "Space Rocks");

    public void Dispose()
    {
        engine.Dispose();
        folder.Dispose();
    }

    [Fact]
    public void TheFolderHasTheGameItsTestsAndWhatTheyNeedToBuild()
    {
        FolderPicture engineBefore = new(engine.FullPath);

        Assert.Equal(ExitCode.Success, Create());

        Assert.Equal("", errors.ToString());
        Assert.Equal(
            [
                ".editorconfig", ".gitignore", "AGENTS.md", "Directory.Build.props", "Directory.Build.targets", "SpaceRocks.slnx",
                "docs", "engine", "engine-folder.txt", "global.json", "src", "tests",
            ],
            Directory.GetFileSystemEntries(GameFolder).Select(Path.GetFileName).Order(StringComparer.Ordinal));
        Assert.True(File.Exists(Path.Combine(GameFolder, "src", "SpaceRocks.csproj")));
        Assert.True(File.Exists(Path.Combine(GameFolder, "engine", "EngineCommands.csproj")));
        engineBefore.AssertNothingChanged();
    }

    [Fact]
    public void TheNewGameHasItsOwnNameEverywhere()
    {
        Create();

        string[] files = [.. Directory.GetFiles(GameFolder, "*", SearchOption.AllDirectories)];
        Assert.DoesNotContain(files, file => Path.GetRelativePath(GameFolder, file).Contains("Starter", StringComparison.Ordinal));
        Assert.DoesNotContain(files, file => file.EndsWith(".template", StringComparison.Ordinal));
        Assert.All(files.Where(IsText), file =>
            Assert.DoesNotContain("starter", File.ReadAllText(file), StringComparison.OrdinalIgnoreCase));
        Assert.StartsWith("# Space Rocks", File.ReadAllText(Path.Combine(GameFolder, "AGENTS.md")));
        Assert.StartsWith("# Space Rocks", File.ReadAllText(Path.Combine(GameFolder, "docs", "manual.md")));
    }

    [Fact]
    public void OnlyOneFileHasThePathOfTheEngine()
    {
        Create();

        string engineName = Path.GetFileName(engine.FullPath);
        string file = Assert.Single(
            Directory.GetFiles(GameFolder, "*", SearchOption.AllDirectories).Where(IsText),
            file => File.ReadAllText(file).Contains(engineName, StringComparison.Ordinal));
        Assert.Equal(Path.Combine(GameFolder, Workplace.EngineFolderFileName), file);
        Assert.Equal(engine.FullPath, File.ReadAllText(file).Trim());
        Assert.Equal(new Workplace(engine.FullPath, GameFolder), Workplace.FindFrom(Path.Combine(GameFolder, "src")));
    }

    [Fact]
    public void NoProjectNamesAProjectOfTheEngine()
    {
        Create();

        string[] projects = Directory.GetFiles(GameFolder, "*.csproj", SearchOption.AllDirectories);
        Assert.Equal(3, projects.Length);
        Assert.Equal(
            ["../src/SpaceRocks.csproj"],
            projects.SelectMany(project => XDocument.Load(project).Descendants("ProjectReference"))
                .Select(reference => reference.Attribute("Include")!.Value));
    }

    [Fact]
    public void AnEditorFindsTheSchemaOfEveryDataFileInTheFolderOfTheGame()
    {
        Create();

        string[] dataFiles = Directory.GetFiles(Path.Combine(GameFolder, "src", "data"), "*.json", SearchOption.AllDirectories);
        Assert.NotEmpty(dataFiles);
        Assert.All(dataFiles, dataFile =>
        {
            string schemaPath = JsonNode.Parse(File.ReadAllText(dataFile))!["$schema"]!.GetValue<string>();
            string fullSchemaPath = Path.GetFullPath(schemaPath, Path.GetDirectoryName(dataFile)!);
            Assert.True(File.Exists(fullSchemaPath), $"{dataFile} names {schemaPath}, which does not exist.");
            Assert.StartsWith(GameFolder, fullSchemaPath);
        });
    }

    [Fact]
    public void TheDataHasNoProblems()
    {
        Create();

        Assert.Equal(ExitCode.Success, new CheckCommand(output, errors).Run(GameFolder));
        using GameData data = GameData.OpenFolder(Path.Combine(GameFolder, "src", "data"));
        Assert.Equal(("space-rocks", "Space Rocks"), (data.ReadGameFile().Id, data.ReadGameFile().Title));
    }

    [Fact]
    public void TheInstructionsNameFilesThatExist()
    {
        Create();

        string instructions = File.ReadAllText(Path.Combine(GameFolder, "AGENTS.md"));
        Assert.Contains("`docs/man/AI-Guide.md` in the engine's folder", instructions);
        string[] paths = [.. PathsInTheTable().Matches(instructions).Select(match => match.Value)];
        Assert.Contains("src/", paths);
        Assert.All(
            paths.Except(["release/", "artifacts/"]),
            path => Assert.True(Path.Exists(Path.Combine(GameFolder, path)), $"AGENTS.md names {path}, which does not exist."));
    }

    [Fact]
    public void TheManualLinksToPagesThatPlayersCanOpen()
    {
        Create();

        string manual = File.ReadAllText(Path.Combine(GameFolder, "docs", "manual.md"));
        Assert.DoesNotContain("](..", manual);
        Assert.DoesNotContain("<img", manual);
        Assert.Contains("dotnet run --project src", manual);
        Assert.Contains("](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/main/docs/", manual);
    }

    [Fact]
    public void TheNextCommandsAreShown()
    {
        Create();

        Assert.Contains($"cd \"{GameFolder}\"", output.ToString());
        Assert.Contains("dotnet run --project engine -- check .", output.ToString());
        Assert.Contains(Path.Combine(engine.FullPath, "docs", "man", "AI-Guide.md"), output.ToString());
    }

    [Fact]
    public void AFolderWithFilesIsNeverUsed()
    {
        Directory.CreateDirectory(GameFolder);
        string notesPath = Path.Combine(GameFolder, "notes.txt");
        File.WriteAllText(notesPath, "mine");

        Assert.Equal(ExitCode.Failed, Create());

        Assert.Contains($"The folder '{GameFolder}' is not empty, and nothing in it was changed.", errors.ToString());
        Assert.Equal([notesPath], Directory.GetFileSystemEntries(GameFolder));
    }

    [Fact]
    public void ANewGitRepositoryIsEmptyEnough()
    {
        Directory.CreateDirectory(Path.Combine(GameFolder, ".git"));

        Assert.Equal(ExitCode.Success, Create());
    }

    [Fact]
    public void AFileIsNotAFolder()
    {
        Directory.CreateDirectory(folder.PathTo("my games"));
        File.WriteAllText(GameFolder, "mine");

        Assert.Equal(ExitCode.Failed, Create());

        Assert.Contains("is a file. Choose another name for the folder.", errors.ToString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("games/SpaceRocks")]
    [InlineData("..games")]
    public void AFolderOfTheEngineIsRefused(string path)
    {
        FolderPicture engineBefore = new(engine.FullPath);

        Assert.Equal(ExitCode.Failed, Create(engine.PathTo(path)));

        Assert.Contains("is in the engine's folder. Choose a folder somewhere else", errors.ToString());
        Assert.Contains("games/SpaceRocks", errors.ToString());
        engineBefore.AssertNothingChanged();
    }

    [Fact]
    public void AGameOutsideCanMakeAnotherOneButOnlyInAFolder()
    {
        Create();
        FolderPicture engineBefore = new(engine.FullPath);
        string otherFolder = folder.PathTo("other");

        Assert.Equal(ExitCode.Failed, new NewCommand(output, errors).Run(GameFolder, "Comets"));
        Assert.Equal(ExitCode.Success, new NewCommand(output, errors).Run(GameFolder, "Comets", otherFolder));

        Assert.Contains("Say where the new game should be, with a folder after its name.", errors.ToString());
        Assert.Equal(engine.FullPath, Workplace.FindFrom(otherFolder).EngineFolder);
        engineBefore.AssertNothingChanged();
    }

    private static bool IsText(string path)
    {
        return Path.GetExtension(path) is ".cs" or ".csproj" or ".json" or ".md" or ".props" or ".slnx" or ".targets" or ".txt";
    }

    private int Create(string? gameFolder = null)
    {
        return new NewCommand(output, errors).Run(engine.FullPath, "SpaceRocks", gameFolder ?? GameFolder);
    }

    /// <summary>The paths in the first column, such as src/.</summary>
    [GeneratedRegex(@"(?<=^\|[^|]*`)[A-Za-z./-]+(?=`[^|]*\|)", RegexOptions.Multiline)]
    private static partial Regex PathsInTheTable();
}
