using Shvlchck.Core;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Hero;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Spadework.Tests.Platforming;
using Shvlchck.Spadework.Tests.TileMaps;

namespace Shvlchck.Spadework.Tests.Hero;

/// <summary>What the hero shows while she digs and when something hurts her.</summary>
public sealed class HeroActionTests
{
    private static readonly TileMap Field = MapDrawing.Read([.. Enumerable.Repeat(new string('.', 30), 6), new string('#', 30)]);
    private static readonly HeroFile File = ReadHero();

    private readonly PlatformerCharacter character = new(Field, TestFeel.Normal, new(10f, 1f), TestFeel.StepsPerSecond);
    private readonly HeroAnimator hero;

    public HeroActionTests()
    {
        hero = new HeroAnimator(File.Sheet.Animations, File.Rules, character, TestFeel.StepsPerSecond);
        Hold(5);
    }

    private string Shown => hero.Player.Animation.Name;

    [Theory]
    [InlineData("DigInFront", "dig-front")]
    [InlineData("DigBelow", "dig-below")]
    [InlineData("Hurt", "hurt")]
    public void EachActionHasItsAnimation(string action, string expected)
    {
        Hold(1, startedAction: Enum.Parse<HeroAction>(action), isHeld: true);

        Assert.Equal((expected, 0), (Shown, hero.Player.Frame));
    }

    [Fact]
    public void TheBlowGoesOnUntilSheCanRun()
    {
        Hold(1, startedAction: HeroAction.DigInFront, isHeld: true);

        Hold(10, direction: 1f, isHeld: true);
        Assert.Equal(("dig-front", 10), (Shown, hero.Player.Frame));

        Hold(5, direction: 1f);
        Assert.NotEqual("dig-front", Shown);
    }

    [Fact]
    public void WithoutRunningTheWholeBlowShows()
    {
        Hold(1, startedAction: HeroAction.DigBelow, isHeld: true);
        int frames = hero.Player.Animation.FrameCount;

        Hold(frames - 2);
        Assert.Equal("dig-below", Shown);

        Hold(60);
        Assert.Equal("stand", Shown);
    }

    [Fact]
    public void TheNextBlowBeginsAnew()
    {
        Hold(1, startedAction: HeroAction.DigInFront, isHeld: true);
        Hold(20, isHeld: true);

        Hold(1, startedAction: HeroAction.DigInFront, isHeld: true);

        Assert.Equal(("dig-front", 0), (Shown, hero.Player.Frame));
    }

    private void Hold(int steps, float direction = 0f, HeroAction startedAction = HeroAction.None, bool isHeld = false)
    {
        for (int step = 0; step < steps; step++)
        {
            character.Step(new CharacterInput(isHeld ? 0f : direction, IsJumpPressed: false, IsJumpHeld: false, Down: 0f));
            hero.Step(character, direction, startedAction, isHeld);
        }
    }

    private static HeroFile ReadHero()
    {
        using GameData data = GameData.OpenFolder(TestData.Folder);
        return HeroFile.Read(data);
    }
}
