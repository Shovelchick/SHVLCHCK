using Shvlchck.Cli.Sounds;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Cli.Tests;

public sealed class SoundsCommandTests : IDisposable
{
    private const string Beep = """
        { "formatVersion": 1, "seconds": 0.1, "loudness": 0.5,
          "tones": [ { "kind": "sine", "volume": 1, "seconds": 0.1, "pitch": 440, "fadeOut": 0.1 } ] }
        """;

    private readonly TemporaryFolder folder = new();
    private readonly StringWriter output = new();
    private readonly StringWriter errors = new();
    private readonly PretendGame game;

    public SoundsCommandTests()
    {
        game = new PretendGame(folder);
    }

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public void TheSavedSchemaIsCurrent()
    {
        SavedSchema.AssertAreCurrent((SoundDescription.Format.CreateSchema(), "schemas/sound.schema.json"));
    }

    [Fact]
    public void EachDescriptionBecomesAFileInTheDataFolder()
    {
        WriteDescription("beep.json", Beep);
        WriteDescription("menu/beep.json", Beep);

        Assert.Equal(ExitCode.Success, Run());

        Assert.True(File.Exists(PathToSound("beep.wav")));
        Assert.Equal(File.ReadAllBytes(PathToSound("beep.wav")), File.ReadAllBytes(PathToSound("menu/beep.wav")));
        Assert.Contains("Sounds made: 2. Files that changed: 2.", output.ToString());
    }

    [Fact]
    public void OnlyFilesThatChangeAreWritten()
    {
        WriteDescription("beep.json", Beep);
        WriteDescription("other.json", Beep);
        Run();
        output.GetStringBuilder().Clear();

        WriteDescription("beep.json", Beep.Replace("440", "880"));
        Run();

        Assert.Contains("beep.wav", output.ToString());
        Assert.DoesNotContain("other.wav", output.ToString());
        Assert.Contains("Sounds made: 2. Files that changed: 1.", output.ToString());
    }

    [Fact]
    public void AllMistakesAreListedAndNothingIsWritten()
    {
        WriteDescription("beep.json", Beep);
        WriteDescription("loud.json", Beep.Replace("0.5", "5"));
        WriteDescription("mute.json", Beep.Replace("\"pitch\": 440, ", ""));
        WriteDescription("Wrong Name.json", Beep);

        Assert.Equal(ExitCode.Failed, Run());

        string report = errors.ToString();
        Assert.Contains("loud.json, line 1", report);
        Assert.Contains("'loudness'", report);
        Assert.Contains("mute.json: Tone 1: It needs a 'pitch' or 'notes'.", report);
        Assert.Contains("Use 'wrong-name.json'. Rename the file.", report);
        Assert.False(File.Exists(PathToSound("beep.wav")));
    }

    [Fact]
    public void AGameWithoutDescriptionsIsExplained()
    {
        Assert.Equal(ExitCode.Failed, Run());
        Assert.Contains("There is no folder", errors.ToString());

        Directory.CreateDirectory(Path.Combine(game.ProgramFolder, "sounds"));
        Assert.Equal(ExitCode.Failed, Run());
        Assert.Contains("There is no .json file in", errors.ToString());
    }

    /// <summary>A sound that was changed by hand, or whose description changed later, would be lost the next time.</summary>
    [Theory]
    [InlineData("games/MarbleRun")]
    [InlineData("games/Spadework")]
    public void TheSoundsOfTheGamesMatchTheirDescriptions(string program)
    {
        IReadOnlyList<MadeSound> sounds = GameSounds.Make(Path.Combine(SavedSchema.FindRepository(), program));

        Assert.All(sounds, sound => Assert.True(
            File.Exists(sound.Path) && File.ReadAllBytes(sound.Path).AsSpan().SequenceEqual(sound.Contents),
            $"{sound.Path} does not match its description. Run this from the repository folder:\n"
                + $"dotnet run --project tools/Shvlchck.Cli -- sounds {program}"));
    }

    private int Run()
    {
        return new SoundsCommand(output, errors).Run(game.ProgramFolder);
    }

    private void WriteDescription(string name, string contents)
    {
        string path = Path.Combine(game.ProgramFolder, "sounds", name);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, contents);
    }

    private string PathToSound(string name)
    {
        return Path.Combine(game.ProgramFolder, "data", "sounds", name);
    }
}
