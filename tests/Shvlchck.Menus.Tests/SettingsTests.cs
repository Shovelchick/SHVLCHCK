using System.Text.Json.Nodes;
using Shvlchck.Cli.Tests;
using Shvlchck.Core;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Menus.Tests;

public sealed class SettingsTests : IDisposable
{
    private static readonly PlayerSettings Changed = new() { MusicVolume = 0, EffectsVolume = 100, IsFullScreen = true };

    private readonly TemporaryFolder folder = new();
    private readonly StringWriter warnings = new();

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public void SettingsAreWrittenOnlyWhenTheyChanged()
    {
        SettingsKeeper keeper = Open();
        Assert.Equal(TestMenus.NewPlayer, keeper.Current);
        keeper.Save();
        Assert.Empty(Directory.GetFiles(folder.FullPath));

        keeper.Current = Changed;
        keeper.Save();

        Assert.Equal(Changed, Open().Current);
        Assert.Empty(warnings.ToString());
    }

    /// <summary>These files are on the computers of players, so they must stay readable.</summary>
    [Fact]
    public void AFileFromAnEarlierGameCanStillBeRead()
    {
        File.WriteAllText(
            folder.PathTo(PlayerSettings.FileName),
            """{ "formatVersion": 1, "musicVolume": 0, "effectsVolume": 100, "isFullScreen": true }""");

        Assert.Equal(Changed, Open().Current);
    }

    [Fact]
    public void DamagedSettingsStartAnew()
    {
        File.WriteAllText(folder.PathTo(PlayerSettings.FileName), """{ "formatVersion": 1, "musicVolume": 900 }""");

        Assert.Equal(TestMenus.NewPlayer, Open().Current);
        Assert.Contains("SHV3006", warnings.ToString());
    }

    [Fact]
    public void AFailedWriteIsNotTriedAgainInEveryStep()
    {
        Directory.CreateDirectory(folder.PathTo(PlayerSettings.FileName));
        SettingsKeeper keeper = Open();
        keeper.Current = Changed;

        keeper.Save();
        string warningsAfterFirst = warnings.ToString();
        keeper.Save();

        Assert.NotEmpty(warningsAfterFirst);
        Assert.Equal(warningsAfterFirst, warnings.ToString());
        Assert.Equal(Changed, keeper.Current);
    }

    [Fact]
    public void HalfTheVolumeIsAQuarterOfTheLoudness()
    {
        PlayerSettings settings = Changed with { MusicVolume = 50 };

        Assert.Equal((0.25f, 1f), (settings.MusicLoudness, settings.EffectsLoudness));
        Assert.Equal(0f, Changed.MusicLoudness);
    }

    [Fact]
    public void TheStateHasAllSettings()
    {
        GameState state = new();
        Changed.ReportState(state);

        Assert.True(JsonNode.DeepEquals(
            JsonNode.Parse("""{ "musicVolume": 0, "effectsVolume": 100, "isFullScreen": true }"""), JsonNode.Parse(state.ToJson())));
    }

    [Fact]
    public void TheSavedSchemaIsCurrent()
    {
        SavedSchema.AssertAreCurrent((PlayerSettings.Format.CreateSchema(), "schemas/settings.schema.json"));
    }

    private SettingsKeeper Open()
    {
        return new SettingsKeeper(new SafePlayerFiles(PlayerFiles.InFolder(folder.FullPath), warnings), TestMenus.NewPlayer);
    }
}
