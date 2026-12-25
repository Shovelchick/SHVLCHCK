using Shvlchck.Cli.Data;
using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Cli.Tests;

public sealed class DataCommandTests : IDisposable
{
    private const string BrickSchema = """
        {
          "title": "brick",
          "description": "One kind of brick.",
          "type": "object",
          "properties": {
            "formatVersion": { "const": 1 },
            "hits": { "description": "How many hits it takes.", "type": "integer", "minimum": 1 },
            "picture": { "description": "The picture.", "type": "string", "x-dataFile": ".png" }
          },
          "required": ["formatVersion", "hits", "picture"],
          "additionalProperties": false
        }
        """;

    private readonly TemporaryFolder folder = new();
    private readonly StringWriter output = new();
    private readonly StringWriter errors = new();
    private readonly PretendGame game;

    public DataCommandTests()
    {
        game = new PretendGame(folder);
        File.WriteAllText(folder.PathTo("schemas", "brick.schema.json"), BrickSchema);
    }

    public void Dispose()
    {
        folder.Dispose();
    }

    [Theory]
    [InlineData("games/Window")]
    [InlineData("games/ManySprites")]
    [InlineData("games/MixedScene")]
    [InlineData("games/Starter")]
    [InlineData("games/Breakout")]
    [InlineData("games/Pong")]
    [InlineData("games/MarbleRun")]
    [InlineData("games/Jukebox")]
    public void TheDataOfEverySampleAndGameIsGood(string program)
    {
        int exitCode = Check(Path.Combine(SavedSchema.FindRepository(), program));

        Assert.Equal("", errors.ToString());
        Assert.Equal(ExitCode.Success, exitCode);
    }

    [Fact]
    public void GoodDataIsReported()
    {
        Assert.Equal(ExitCode.Success, Check());
        Assert.Contains("No problems found in", output.ToString());
        Assert.Contains("Files checked: 1", output.ToString());
    }

    [Fact]
    public void AllProblemsInAllFilesAreListedAtOnce()
    {
        game.WriteData("game.json", PretendGame.GoodGameFile.Replace("1280", "\"wide\"").Replace("\"title\"", "\"titel\""));
        game.WriteData("bricks/red.json", """
            { "$schema": "../../../../schemas/brick.schema.json", "formatVersion": 1,
              "hits": 0,
              "picture": "art/red.png" }
            """);
        game.WriteData("bricks/blue.json", "{ \"hits\": 1, }");
        game.WriteData("art/blue.png", "GIF89a");
        game.WriteData("sounds/hit.wav", "OggS");
        game.WriteData("Notes.txt", "");

        Assert.Equal(ExitCode.Failed, Check());

        string report = errors.ToString();
        Assert.Contains("Found 8 problems in 6 files:", report);
        Assert.Contains("data/game.json, line 5: There is no value named \"titel\". Did you mean \"title\"?", report);
        Assert.Contains("data/game.json, line 8: 'window.width' is \"wide\". It must be a whole number from 1 to 16384.", report);
        Assert.Contains("data/bricks/red.json, line 2: 'hits' is 0. It must be a whole number, 1 or more.", report);
        Assert.Contains("data/bricks/red.json, line 3: 'picture' does not name a data file. There is no data file 'art/red.png'.", report);
        Assert.Contains("data/bricks/blue.json, line 1: There is a comma before the closing }.", report);
        Assert.Contains("data/art/blue.png: SHV2003:", report);
        Assert.Contains("data/sounds/hit.wav: SHV5001:", report);
        Assert.Contains("data/Notes.txt: 'Notes.txt' is not a name that a data file can have.", report);
    }

    [Fact]
    public void AnIconOfTheWrongSizeIsAProblem()
    {
        game.WriteData("game.json", PretendGame.GoodGameFile.Replace("\"title\"", "\"icon\": \"icon.png\", \"title\""));
        File.WriteAllBytes(Path.Combine(game.ProgramFolder, "data", "icon.png"), new Image(64, 32).ToPng());

        Assert.Equal(ExitCode.Failed, Check());
        Assert.Contains("data/icon.png: SHV3001: The picture is 64 by 32 pixels", errors.ToString());
    }

    [Fact]
    public void AGoodSongHasNoProblems()
    {
        game.WriteData("songs/castle.song", ReadReferenceSong());

        Check();

        Assert.Equal("", errors.ToString());
        Assert.Contains("Files checked: 2", output.ToString());
    }

    [Fact]
    public void AllMistakesInASongAreListedWithTheirLines()
    {
        string song = ReadReferenceSong()
            .Replace("\"tempo\":150", "\n\"tempo\":0")
            .Replace("\"octave\":0", "\n\"octave\":true");
        game.WriteData("songs/castle.song", song);

        Assert.Equal(ExitCode.Failed, Check());

        string report = errors.ToString();
        Assert.Contains("Found 2 problems in 1 file:", report);
        Assert.Contains("data/songs/castle.song, line 2: 'project.tempo' is 0.", report);
        Assert.Contains("data/songs/castle.song, line 3: 'project.octave' is true.", report);
    }

    [Fact]
    public void AProjectFileWithTheEndingOfTheEditorIsExplained()
    {
        game.WriteData("songs/Castle.SHVLCHCK_SNDTRK_project", ReadReferenceSong());

        Assert.Equal(ExitCode.Failed, Check());

        string report = errors.ToString();
        Assert.Contains("Found 1 problem in 1 file:", report);
        Assert.Contains("This is a project of the Soundtrack Editor.", report);
        Assert.Contains("such as songs/castle.song.", report);
    }

    [Fact]
    public void AMissingGameFileIsExplained()
    {
        game.DeleteData("game.json");

        Assert.Equal(ExitCode.Failed, Check());
        Assert.Contains("data/game.json: Every game needs this file.", errors.ToString());
    }

    [Theory]
    [InlineData("{ \"formatVersion\": 1 }", "'$schema' is missing.")]
    [InlineData("[]", "'$schema' is missing.")]
    [InlineData("{ \"$schema\": \"brick.schema.json\" }", "'$schema' is \"brick.schema.json\", but there is no file")]
    [InlineData("{ \"$schema\": \"https://example.com/brick.schema.json\" }", "but there is no file")]
    [InlineData("{ \"$schema\": \"game.json\" }", "cannot be used.")]
    public void AFileWithoutAUsableSchemaIsAProblem(string contents, string expectedMessage)
    {
        game.WriteData("brick.json", contents);

        Assert.Equal(ExitCode.Failed, Check());
        Assert.Contains(expectedMessage, errors.ToString());
    }

    [Fact]
    public void AMissingDataFolderIsExplained()
    {
        Directory.Delete(Path.Combine(game.ProgramFolder, "data"), recursive: true);

        Assert.Equal(ExitCode.Failed, Check());
        Assert.Contains("SHV3005: There is no data folder", errors.ToString());
    }

    [Fact]
    public void AFolderWithoutAProjectIsExplained()
    {
        Assert.Equal(ExitCode.Failed, Check(folder.PathTo("programs")));
        Assert.Contains("games/Window", errors.ToString());
    }

    [Fact]
    public void APackHoldsTheSameFilesAsTheFolder()
    {
        game.WriteData("notes/first.txt", "Hello");

        int exitCode = new PackCommand(output, errors).Run(folder.FullPath, game.ProgramFolder);

        Assert.Equal("", errors.ToString());
        Assert.Equal(ExitCode.Success, exitCode);
        Assert.Contains(game.PackPath, output.ToString());
        using GameData data = GameData.OpenPack(game.PackPath);
        Assert.Equal(["game.json", "notes/first.txt"], data.FileNames);
        Assert.Equal("Star", data.ReadGameFile().Title);
        Assert.Equal("Hello"u8, data.ReadBytes("notes/first.txt"));
    }

    [Fact]
    public void DataWithAProblemIsNotPacked()
    {
        game.WriteData("game.json", "{");

        Assert.Equal(ExitCode.Failed, new PackCommand(output, errors).Run(folder.FullPath, game.ProgramFolder));
        Assert.Contains("Pack failed. Found 1 problem in 1 file:", errors.ToString());
        Assert.False(File.Exists(game.PackPath));
    }

    private static string ReadReferenceSong()
    {
        return File.ReadAllText(Path.Combine(
            SavedSchema.FindRepository(), "tests", "Shvlchck.Music.Tests", "References", "chiptune.json"));
    }

    private int Check(string? programPath = null)
    {
        return new CheckCommand(output, errors).Run(programPath ?? game.ProgramFolder);
    }
}
