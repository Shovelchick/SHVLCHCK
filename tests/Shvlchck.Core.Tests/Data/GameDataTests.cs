using System.Text;
using Shvlchck.Cli.Tests;
using Shvlchck.Core.Data;

namespace Shvlchck.Core.Tests.Data;

/// <summary>Runs the same tests on a folder and on a pack, because a game must not notice the difference.</summary>
public sealed class GameDataTests : IDisposable
{
    private const string GoodGameFile = """
        {
          "formatVersion": 1,
          "id": "test-game",
          "title": "Test",
          "publisher": "Shovelchick",
          "version": "0.1.0",
          "window": { "width": 640, "height": 480 },
          "stepsPerSecond": 60
        }
        """;

    private readonly TemporaryFolder folder = new();

    public GameDataTests()
    {
        WriteData("game.json", GoodGameFile);
        WriteData("art/ball.png", "picture");
        WriteData("empty.txt", "");
    }

    private string DataFolder => folder.PathTo("data");

    private string PackPath => folder.PathTo("test.pack");

    public void Dispose()
    {
        folder.Dispose();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FilesAreRead(bool usePack)
    {
        using GameData data = Open(usePack);

        Assert.Equal(["art/ball.png", "empty.txt", "game.json"], data.FileNames);
        Assert.Equal("picture", Encoding.UTF8.GetString(data.ReadBytes("art/ball.png")));
        Assert.Empty(data.ReadBytes("empty.txt"));

        GameFile game = data.ReadGameFile();
        Assert.Equal("test-game", game.Id);
        Assert.Equal(new WindowSize { Width = 640, Height = 480 }, game.Window);
    }

    [Fact]
    public void AnInputFileIsReadWhenThereIsOne()
    {
        using GameData without = GameData.OpenFolder(DataFolder);
        Assert.Null(without.ReadInputFile());

        WriteData("input.json", """{ "formatVersion": 1, "actions": { "jump": ["keySpace", "gamepadLeftStickUp"] } }""");
        using GameData with = GameData.OpenFolder(DataFolder);
        Assert.Equal([InputControl.KeySpace, InputControl.GamepadLeftStickUp], with.ReadInputFile()!.Actions["jump"]);
    }

    [Fact]
    public void AMistakeInTheNameOfAKeyIsExplainedBriefly()
    {
        WriteData("input.json", """{ "formatVersion": 1, "actions": { "jump": ["keySpase"] } }""");
        using GameData data = GameData.OpenFolder(DataFolder);

        string message = Assert.Throws<ShvlchckException>(data.ReadInputFile).Message;
        Assert.Contains("'actions.jump[0]' is \"keySpase\". It must be one of the ", message);
        Assert.EndsWith("Did you mean \"keySpace\"?", message);
        Assert.InRange(message.Length, 1, 400);
    }

    [Theory]
    [InlineData("art/Ball.png", "SHV3003", "Use 'art/ball.png'.")]
    [InlineData("Art/ball.png", "SHV3003", "Use 'art/ball.png'.")]
    [InlineData("art\\ball.png", "SHV3003", "Use 'art/ball.png'.")]
    [InlineData("../secret.txt", "SHV3003", "is not a name that a data file can have")]
    [InlineData("/art/ball.png", "SHV3003", "Use 'art/ball.png'.")]
    [InlineData("C:/art/ball.png", "SHV3003", "is not a name that a data file can have")]
    [InlineData("", "SHV3003", "is not a name that a data file can have")]
    [InlineData("art/bal.png", "SHV3002", "Did you mean 'art/ball.png'?")]
    [InlineData("music/tune.wav", "SHV3002", "Add the file to the data folder, or correct the name.")]
    public void AWrongNameGivesTheSameErrorForAFolderAndAPack(string name, string expectedCode, string expectedMessage)
    {
        using GameData fromFolder = Open(usePack: false);
        using GameData fromPack = Open(usePack: true);

        ShvlchckException folderError = Assert.Throws<ShvlchckException>(() => fromFolder.ReadBytes(name));
        ShvlchckException packError = Assert.Throws<ShvlchckException>(() => fromPack.ReadBytes(name));

        Assert.Equal(expectedCode, folderError.Code);
        Assert.Contains(expectedMessage, folderError.Message);
        Assert.Equal(folderError.Message, packError.Message);
    }

    [Fact]
    public void AFileWithCapitalLettersOnTheDiskIsNotFound()
    {
        WriteData("art/Star.png", "picture");
        using GameData data = Open(usePack: false);

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => data.ReadBytes("art/star.png"));

        Assert.Equal("SHV3002", error.Code);
        Assert.Contains("only 'art/Star.png'. Upper and lower case must match exactly. Rename the file", error.Message);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AMistakeInAFileNamesTheFileAndTheLine(bool usePack)
    {
        WriteData("game.json", GoodGameFile.Replace("640", "\"wide\""));
        using GameData data = Open(usePack);

        ShvlchckException error = Assert.Throws<ShvlchckException>(data.ReadGameFile);

        Assert.Equal("SHV3001", error.Code);
        Assert.Contains("game.json", error.Message);
        Assert.Contains("line 7: 'window.width' is \"wide\".", error.Message);
    }

    [Theory]
    [InlineData("test-game", "Test Game")]
    [InlineData("Shovelchick", "Shovel/chick")]
    [InlineData("Shovelchick", "..")]
    [InlineData("0.1.0", "0.1")]
    [InlineData("\"Test\"", "\" \"")]
    public void GameFilesRefuseUnusableText(string good, string bad)
    {
        WriteData("game.json", GoodGameFile.Replace(good, bad));
        using GameData data = Open(usePack: false);

        Assert.Equal("SHV3001", Assert.Throws<ShvlchckException>(data.ReadGameFile).Code);
    }

    [Fact]
    public void FilesOfTheSystemAreNotData()
    {
        WriteData("art/.DS_Store", "");
        WriteData("Thumbs.db", "");

        using GameData data = Open(usePack: false);

        Assert.Equal(3, data.FileNames.Count);
    }

    [Fact]
    public void MissingDataIsExplained()
    {
        AssertMissing("There is no data folder", () => GameData.OpenFolder(folder.PathTo("nothing")));
        AssertMissing("There is no pack file", () => GameData.OpenPack(folder.PathTo("nothing.pack")));
        AssertMissing("does not say where its data is", () => GameData.Open(typeof(GameData).Assembly));
    }

    [Fact]
    public void SeveralThreadsCanReadAPackAtOnce()
    {
        using GameData data = Open(usePack: true);

        Parallel.For(0, 2000, index =>
        {
            string name = index % 2 == 0 ? "art/ball.png" : "game.json";
            string expected = index % 2 == 0 ? "picture" : GoodGameFile;
            Assert.Equal(expected, Encoding.UTF8.GetString(data.ReadBytes(name)));
        });
    }

    private static void AssertMissing(string expectedMessage, Func<GameData> open)
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(open);
        Assert.Equal("SHV3005", error.Code);
        Assert.Contains(expectedMessage, error.Message);
    }

    private GameData Open(bool usePack)
    {
        if (!usePack)
        {
            return GameData.OpenFolder(DataFolder);
        }

        using (FolderSource source = new(DataFolder))
        using (FileStream pack = File.Create(PackPath))
        {
            PackWriter.Write(pack, source);
        }

        return GameData.OpenPack(PackPath);
    }

    private void WriteData(string name, string contents)
    {
        string path = Path.Combine(DataFolder, name);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, contents);
    }
}
