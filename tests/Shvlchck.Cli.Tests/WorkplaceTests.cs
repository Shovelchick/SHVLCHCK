using Shvlchck.Cli.Setup;

namespace Shvlchck.Cli.Tests;

public sealed class WorkplaceTests : IDisposable
{
    private readonly TemporaryFolder folder = new();

    public WorkplaceTests()
    {
        Directory.CreateDirectory(EngineFolder);
        File.WriteAllText(Path.Combine(EngineFolder, "Shvlchck.slnx"), "");
        Directory.CreateDirectory(SourceFolder);
    }

    private string EngineFolder => folder.PathTo("the engine");

    private string GameFolder => folder.PathTo("my games", "Star");

    private string SourceFolder => Path.Combine(GameFolder, "src");

    private string EngineFolderFile => Path.Combine(GameFolder, Workplace.EngineFolderFileName);

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public void InTheRepositoryTheWorkIsSavedThere()
    {
        string startingFolder = Directory.CreateDirectory(Path.Combine(EngineFolder, "games", "Star", "src")).FullName;

        Workplace workplace = Workplace.FindFrom(startingFolder);

        Assert.Equal(new Workplace(EngineFolder, OutsideGameFolder: null), workplace);
        Assert.Equal(EngineFolder, workplace.WorkFolder);
    }

    [Fact]
    public void AGameOutsideKeepsItsWorkToItself()
    {
        File.WriteAllText(EngineFolderFile, $"{EngineFolder}\r\n");

        Workplace workplace = Workplace.FindFrom(SourceFolder);

        Assert.Equal(new Workplace(EngineFolder, GameFolder), workplace);
        Assert.Equal(GameFolder, workplace.WorkFolder);
    }

    [Theory]
    [InlineData("../../the engine")]
    [InlineData("../../the engine/")]
    public void APathThatIsNotAWholeOneStartsAtTheFolderOfTheGame(string writtenPath)
    {
        File.WriteAllText(EngineFolderFile, writtenPath);

        Assert.Equal(EngineFolder, Workplace.FindFrom(SourceFolder).EngineFolder);
    }

    [Theory]
    [InlineData("")]
    [InlineData("../not here")]
    public void AMissingEngineIsExplainedWithTheFileToChange(string writtenPath)
    {
        File.WriteAllText(EngineFolderFile, writtenPath);

        SetupException exception = Assert.Throws<SetupException>(() => Workplace.FindFrom(SourceFolder));

        Assert.Contains($"The engine is not in the folder '{writtenPath}'.", exception.Message);
        Assert.Contains($"in the file '{EngineFolderFile}'", exception.Message);
    }

    [Fact]
    public void AFolderThatBelongsToNothingIsExplained()
    {
        SetupException exception = Assert.Throws<SetupException>(() => Workplace.FindFrom(SourceFolder));

        Assert.Contains("Could not find Shvlchck.slnx or engine-folder.txt", exception.Message);
    }
}
