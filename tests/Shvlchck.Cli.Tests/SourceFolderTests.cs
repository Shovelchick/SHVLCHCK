using Shvlchck.Cli.Data;
using Shvlchck.Cli.Export;
using Shvlchck.Cli.Run;

namespace Shvlchck.Cli.Tests;

/// <summary>The commands find a game by its folder, although its project is one level deeper, in src.</summary>
public sealed class SourceFolderTests : IDisposable
{
    private readonly TemporaryFolder folder = new();

    public SourceFolderTests()
    {
        Directory.CreateDirectory(SourceFolder);
        File.WriteAllText(ProjectPath, "");
    }

    private string GameFolder => folder.PathTo("games", "Star");

    private string SourceFolder => Path.Combine(GameFolder, "src");

    private string ProjectPath => Path.Combine(SourceFolder, "Star.csproj");

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public void TheGameTheSourceFolderAndTheProjectAllNameTheSameProgram()
    {
        Assert.All([GameFolder, SourceFolder, ProjectPath], path => Assert.Equal(ProjectPath, ExportedProgram.FindProject(path)));
    }

    [Fact]
    public void TheDataIsInTheSourceFolder()
    {
        Assert.Equal(Path.Combine(SourceFolder, "data").Replace('\\', '/'), GameDataFolder.Find(GameFolder));
    }

    [Fact]
    public void AProjectDirectlyInTheFolderComesFirst()
    {
        string otherProjectPath = Path.Combine(GameFolder, "Other.csproj");
        File.WriteAllText(otherProjectPath, "");

        Assert.Equal(otherProjectPath, ExportedProgram.FindProject(GameFolder));
    }

    [Fact]
    public void TwoProjectsInTheSourceFolderAreExplained()
    {
        File.WriteAllText(Path.Combine(SourceFolder, "Other.csproj"), "");

        ExportException exception = Assert.Throws<ExportException>(() => ExportedProgram.FindProject(GameFolder));

        Assert.Contains("but found 2.", exception.Message);
        Assert.Contains("games/Window", exception.Message);
    }

    [Fact]
    public async Task TheResultsOfARunAreNamedAfterTheGame()
    {
        File.WriteAllText(folder.PathTo("Shvlchck.slnx"), "");
        RunCommand run = new(new FakePrograms((_, _) => ""), TextWriter.Null, TextWriter.Null);

        await run.RunAsync(folder.FullPath, GameFolder, ["--steps", "5"]);

        Assert.Equal([folder.PathTo("artifacts", "runs", "Star")], Directory.GetDirectories(folder.PathTo("artifacts", "runs")));
    }
}
