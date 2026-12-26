using System.Xml.Linq;
using Shvlchck.Cli.Data;
using Shvlchck.Cli.New;
using Shvlchck.Core;

namespace Shvlchck.Cli.Tests;

/// <summary>Makes new games from the real games/Starter, in a temporary folder that looks like the repository.</summary>
/// <remarks>Building such a game takes long, so no test does it. Starter itself is built and tested, and a copy only has other names.</remarks>
public sealed class NewCommandTests : IDisposable
{
    private const string Solution = """
        <Solution>
          <Folder Name="/games/">
            <Project Path="games/Breakout/src/Breakout.csproj" />
          </Folder>
          <Folder Name="/tests/">
            <Project Path="tests/Shvlchck.Core.Tests/Shvlchck.Core.Tests.csproj" />
          </Folder>
        </Solution>
        """;

    private readonly TemporaryFolder folder = new();
    private readonly StringWriter output = new();
    private readonly StringWriter errors = new();

    public NewCommandTests()
    {
        File.WriteAllText(folder.PathTo("Shvlchck.slnx"), Solution);
        RepositoryCopy.Add(folder, "schemas", "games/Starter", "tests/Shvlchck.Starter.Tests");
        Directory.CreateDirectory(folder.PathTo("games", "Starter", "src", "bin"));
        Directory.CreateDirectory(folder.PathTo("games", "Starter", "release"));
        File.WriteAllText(folder.PathTo("games", "Starter", "src", "bin", "Starter.dll"), "");
        File.WriteAllText(folder.PathTo("games", "Starter", "release", "Starter.zip"), "");
    }

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public void TheNewGameHasItsOwnNameEverywhere()
    {
        Assert.Equal(ExitCode.Success, Run("SpaceRocks"));

        string[] files =
        [
            .. Directory.GetFiles(folder.PathTo("games", "SpaceRocks"), "*", SearchOption.AllDirectories),
            .. Directory.GetFiles(folder.PathTo("tests", "Shvlchck.SpaceRocks.Tests"), "*", SearchOption.AllDirectories),
        ];
        Assert.DoesNotContain(files, file => file.Contains("Starter", StringComparison.Ordinal));
        Assert.DoesNotContain(files, file => file.EndsWith(".dll", StringComparison.Ordinal));
        Assert.All(files.Where(IsText), file =>
            Assert.DoesNotContain("starter", File.ReadAllText(file), StringComparison.OrdinalIgnoreCase));
        Assert.Contains("namespace Shvlchck.Games.SpaceRocks;", File.ReadAllText(folder.PathTo("games", "SpaceRocks", "src", "SpaceRocksGame.cs")));
        Assert.Contains(
            "../../games/SpaceRocks/src/SpaceRocks.csproj",
            File.ReadAllText(folder.PathTo("tests", "Shvlchck.SpaceRocks.Tests", "Shvlchck.SpaceRocks.Tests.csproj")));
    }

    [Fact]
    public void TheNewGameHasGoodDataAndPictures()
    {
        Run("SpaceRocks");
        string gameFolder = folder.PathTo("games", "SpaceRocks");

        Assert.Equal(ExitCode.Success, new CheckCommand(output, errors).Run(gameFolder));
        using GameData data = GameData.OpenFolder(Path.Combine(gameFolder, "src", "data"));
        Assert.Equal(("space-rocks", "Space Rocks"), (data.ReadGameFile().Id, data.ReadGameFile().Title));
        Assert.Contains("\"heading\": \"Space Rocks\"", System.Text.Encoding.UTF8.GetString(data.ReadBytes("menus.json")));
        Assert.Equal(
            File.ReadAllBytes(folder.PathTo("games", "Starter", "src", "data", "art", "parts.png")), data.ReadBytes("art/parts.png"));
    }

    [Fact]
    public void TheNewGameHasItsSourceAndAManual()
    {
        Run("SpaceRocks");

        Assert.Equal(
            [folder.PathTo("games", "SpaceRocks", "docs"), folder.PathTo("games", "SpaceRocks", "src")],
            Directory.GetFileSystemEntries(folder.PathTo("games", "SpaceRocks")).Order());
        string manual = File.ReadAllText(folder.PathTo("games", "SpaceRocks", "docs", "manual.md"));
        Assert.StartsWith("# Space Rocks", manual);
        Assert.Contains("dotnet run --project games/SpaceRocks/src", manual);
    }

    [Fact]
    public void TheCartridgeOfStarterStaysWithStarter()
    {
        string starterManualPath = folder.PathTo("games", "Starter", "docs", "manual.md");
        string starterManual = File.ReadAllText(starterManualPath);

        Run("SpaceRocks");

        string gameFolder = folder.PathTo("games", "SpaceRocks");
        Assert.DoesNotContain(
            Directory.GetFiles(gameFolder, "*", SearchOption.AllDirectories),
            file => file.Contains("Cartridge", StringComparison.OrdinalIgnoreCase));
        string manual = File.ReadAllText(Path.Combine(gameFolder, "docs", "manual.md"));
        Assert.DoesNotContain("<div", manual);
        Assert.DoesNotContain("<img", manual);
        Assert.Contains("## Controls", manual);
        Assert.Equal(starterManual, File.ReadAllText(starterManualPath));
        Assert.True(File.Exists(folder.PathTo("games", "Starter", "img", "Starter-Cartridge.png")));
    }

    [Fact]
    public void ThePathsOfTheNewGameLeadToTheEngine()
    {
        Run("SpaceRocks");

        string project = File.ReadAllText(folder.PathTo("games", "SpaceRocks", "src", "SpaceRocks.csproj"));
        Assert.Contains("\"../../../src/Shvlchck.Engine/Shvlchck.Engine.csproj\"", project);

        string look = File.ReadAllText(folder.PathTo("games", "SpaceRocks", "src", "data", "art", "look.json"));
        Assert.Contains("\"../../schemas/look.schema.json\"", look);
    }

    [Fact]
    public void BothProjectsAreAddedToTheSolution()
    {
        Run("SpaceRocks");

        string solution = File.ReadAllText(folder.PathTo("Shvlchck.slnx"));
        Assert.Equal(
            [
                "games/Breakout/src/Breakout.csproj", "games/SpaceRocks/src/SpaceRocks.csproj",
                "tests/Shvlchck.Core.Tests/Shvlchck.Core.Tests.csproj", "tests/Shvlchck.SpaceRocks.Tests/Shvlchck.SpaceRocks.Tests.csproj",
            ],
            XDocument.Parse(solution).Descendants("Project").Select(project => project.Attribute("Path")!.Value));
        Assert.Equal(Solution.Split('\n').Length + 2, solution.Split('\n').Length);
    }

    [Fact]
    public void TheNextCommandsAreShown()
    {
        Run("SpaceRocks");

        Assert.Contains("dotnet run --project games/SpaceRocks/src", output.ToString());
        Assert.Contains("dotnet test --project tests/Shvlchck.SpaceRocks.Tests", output.ToString());
        Assert.Contains("docs/man/AI-Guide.md", output.ToString());
    }

    [Theory]
    [InlineData("spaceRocks", "cannot be the name of a game")]
    [InlineData("Space Rocks", "cannot be the name of a game")]
    [InlineData("../Rocks", "cannot be the name of a game")]
    [InlineData("Rocks\n", "cannot be the name of a game")]
    [InlineData("", "cannot be the name of a game")]
    [InlineData("RocksGame", "Leave out 'Game' at the end of 'RocksGame'")]
    [InlineData("Game", "'Game' is already the name of something")]
    [InlineData("Sprite", "'Sprite' is already the name of something")]
    [InlineData("Starter", "games/Starter already exists.")]
    public void ANameThatCannotBeUsedIsExplained(string name, string expected)
    {
        Assert.Equal(ExitCode.Failed, Run(name));

        Assert.Contains(expected, errors.ToString());
        Assert.Equal([folder.PathTo("games", "Starter")], Directory.GetDirectories(folder.PathTo("games")));
        Assert.Equal(Solution, File.ReadAllText(folder.PathTo("Shvlchck.slnx")));
    }

    [Fact]
    public void AnExistingGameIsNeverReplaced()
    {
        Run("SpaceRocks");
        string programPath = folder.PathTo("games", "SpaceRocks", "src", "Program.cs");
        File.WriteAllText(programPath, "changed");

        Assert.Equal(ExitCode.Failed, Run("SpaceRocks"));

        Assert.Contains("games/SpaceRocks already exists.", errors.ToString());
        Assert.Equal("changed", File.ReadAllText(programPath));
    }

    [Theory]
    [InlineData("Pong", "Pong", "pong")]
    [InlineData("SpaceRocks2", "Space Rocks2", "space-rocks2")]
    [InlineData("Level42Boss", "Level42 Boss", "level42-boss")]
    [InlineData("UFO", "UFO", "ufo")]
    public void TheOtherWaysToWriteANameFollowFromIt(string code, string title, string id)
    {
        GameName name = new(code);

        Assert.Equal((title, id), (name.Title, name.Id));
    }

    private static bool IsText(string path)
    {
        return Path.GetExtension(path) is ".cs" or ".csproj" or ".json" or ".md";
    }

    private int Run(string name)
    {
        return new NewCommand(output, errors).Run(folder.FullPath, name);
    }
}
