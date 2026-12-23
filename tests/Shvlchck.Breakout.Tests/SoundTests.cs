using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Games.Breakout;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Menus;
using Shvlchck.Games.Breakout.Rules;
using Shvlchck.Games.Breakout.Sounds;

namespace Shvlchck.Breakout.Tests;

public sealed class SoundTests : IDisposable
{
    private const float Semitone = 1.0594631f;

    private readonly GameData data = GameData.Open(typeof(BreakoutGame).Assembly);
    private readonly SoundsFile file;
    private readonly EffectChooser chooser;

    public SoundTests()
    {
        file = data.Read(SoundsFile.FileName, SoundsFile.Format) with { SideWidth = 0.5f, SemitonesPerBrick = 1f, MostSemitones = 2f };
        chooser = new EffectChooser(file, TestFiles.Field);
    }

    public void Dispose()
    {
        data.Dispose();
    }

    [Fact]
    public void EverythingThatHappensHasASoundOfItsOwn()
    {
        EffectSound[] sounds = [.. Enum.GetValues<MatchEventKind>().Select(kind => chooser.Choose(new MatchEvent(kind, 0f)).Sound)];

        Assert.Equal(sounds.Length, sounds.Distinct().Count());
        Assert.Equal(file.Effects.MenuMove, chooser.Choose(MenuEvent.Moved)?.Sound);
        Assert.Equal(file.Effects.MenuSelect, chooser.Choose(MenuEvent.Chosen)?.Sound);
        Assert.Null(chooser.Choose(MenuEvent.None));
    }

    [Fact]
    public void ASoundComesFromTheSideWhereTheBallIs()
    {
        Assert.Equal(0f, chooser.Choose(new MatchEvent(MatchEventKind.WallHit, 0f)).Pan);
        Assert.Equal(-0.25f, chooser.Choose(new MatchEvent(MatchEventKind.PaddleHit, TestFiles.Field.Left / 2f)).Pan);
        Assert.Equal(0.5f, chooser.Choose(new MatchEvent(MatchEventKind.BrickHit, TestFiles.Field.Right * 2f)).Pan);
    }

    [Fact]
    public void EachBrickSoundsHigherUntilThePaddleIsTouched()
    {
        MatchEvent brick = new(MatchEventKind.BrickBroken, 0f);

        Assert.Equal(1f, chooser.Choose(brick).Pitch);
        Assert.Equal(Semitone, chooser.Choose(brick).Pitch, tolerance: 0.0001f);
        chooser.Choose(new MatchEvent(MatchEventKind.WallHit, 0f));
        Assert.Equal(Semitone * Semitone, chooser.Choose(brick).Pitch, tolerance: 0.0001f);
        Assert.Equal(Semitone * Semitone, chooser.Choose(brick).Pitch, tolerance: 0.0001f);

        chooser.Choose(new MatchEvent(MatchEventKind.PaddleHit, 0f));
        Assert.Equal(1f, chooser.Choose(brick).Pitch);
    }

    [Fact]
    public void TheSettingsReachTheMixer()
    {
        SoundMixer mixer = new();
        SoundPlayer player = new(data, mixer, TestFiles.Field);
        MenusFile menus = data.Read(MenusFile.FileName, MenusFile.Format);
        SettingsFile settings = new() { MusicVolume = 50, EffectsVolume = 0, IsFullScreen = false };
        PlayerRecords records = new(PlayerFiles.InMemory(), settings, mostScores: 1, TextWriter.Null);

        player.Play(new GameFlow(new MatchMaker(data), menus, new MenuLayout(menus), records));

        Assert.Equal(0.25f, mixer.MusicVolume);
        Assert.Equal(0f, mixer.EffectsVolume);
    }

    [Fact]
    public void AFullVolumeIsAsLoudAsPossible()
    {
        Assert.Equal(1f, SoundPlayer.ToLoudness(100));
        Assert.Equal(0f, SoundPlayer.ToLoudness(0));
    }
}
