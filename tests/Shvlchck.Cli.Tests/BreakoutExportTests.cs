using Shvlchck.Cli.Data;
using Shvlchck.Cli.Export;
using Shvlchck.Core;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Cli.Tests;

/// <summary>Packs the real Breakout, in a temporary folder that looks like the repository.</summary>
/// <remarks>
/// Compiling takes minutes, so <c>.github/workflows/build.yml</c> does that after each push. It also starts the exported game
/// where the data folder is out of reach.
/// </remarks>
public sealed class BreakoutExportTests : IDisposable
{
    private readonly TemporaryFolder folder = new();

    public BreakoutExportTests()
    {
        File.WriteAllText(folder.PathTo("Shvlchck.slnx"), "");
        Copy("schemas");
        Copy("games/Breakout/src/schemas");
        Copy("games/Breakout/src/data");
        File.WriteAllText(folder.PathTo("games", "Breakout", "src", "Breakout.csproj"), "");
    }

    private string DataFolder => folder.PathTo("games", "Breakout", "src", "data");

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public void ThePackHoldsExactlyTheDataOfTheGame()
    {
        using GameData pack = GameData.OpenPack(GamePacker.Pack(folder.FullPath, DataFolder));
        using GameData loose = GameData.OpenFolder(DataFolder);

        Assert.Equal(loose.FileNames, pack.FileNames);
        Assert.All(loose.FileNames, name => Assert.Equal(loose.ReadBytes(name), pack.ReadBytes(name)));
    }

    [Fact]
    public void PlayersSeeTheDetailsOfTheGame()
    {
        GameDetails game = GameDetails.Read(GamePacker.Pack(folder.FullPath, DataFolder));

        Assert.Equal(("Breakout", "Breakout", "Shovelchick"), (game.Title, game.FileName, game.Publisher));
        Assert.NotNull(game.Icon);
    }

    [Fact]
    public async Task AProblemThatCheckFindsStopsTheExport()
    {
        string levelPath = Path.Combine(DataFolder, "levels", "castle.json");
        File.WriteAllText(levelPath, File.ReadAllText(levelPath).Replace("\"ballSpeed\"", "\"balSpeed\""));
        FakePrograms programs = new((_, _) => throw new InvalidOperationException("Nothing may be compiled."));
        StringWriter errors = new();
        ExportCommand export = new(sdl3Builder: null!, programs, () => ExportPlatform.Windows, TextWriter.Null, errors);

        int exitCode = await export.RunAsync(folder.FullPath, folder.PathTo("games", "Breakout"));

        Assert.Equal(ExitCode.Failed, exitCode);
        Assert.Contains("Did you mean \"ballSpeed\"?", errors.ToString());
        Assert.Empty(programs.Commands);
        Assert.False(Directory.Exists(folder.PathTo("artifacts", "export")));
    }

    private void Copy(string path)
    {
        string source = Path.Combine(SavedSchema.FindRepository(), path);

        foreach (string sourceFile in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            string target = Path.Combine(folder.FullPath, path, Path.GetRelativePath(source, sourceFile));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(sourceFile, target);
        }
    }
}
