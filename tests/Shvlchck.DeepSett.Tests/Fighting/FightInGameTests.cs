using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.DeepSett;
using Shvlchck.Games.DeepSett.Drawing;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;

namespace Shvlchck.DeepSett.Tests.Fighting;

/// <summary>Fights in the whole game: the buttons, the menus, reading the data again and the pictures.</summary>
public sealed class FightInGameTests
{
    [Fact]
    public void TheButtonsSwingAndRoll()
    {
        using TemporaryDataFolder folder = Draw("........", "...S....", "........");
        using HeadlessGame<DeepSettGame> game = Start(folder.Data);

        game.Play("press swing");
        Assert.Equal(HeroAction.Swing, game.Game.Hero.Action);

        game.Play("press roll");
        Assert.Equal(HeroAction.Roll, game.Game.Hero.Action);
    }

    /// <summary>The space bar chooses in a menu and rolls in a fight. One press must not do both.</summary>
    [Fact]
    public void ThePressThatChoosesInAMenuDoesNotRoll()
    {
        using HeadlessGame<DeepSettGame> game = HeadlessGame.Start(start => new DeepSettGame(start));

        game.Play("hold menu-select and roll for 5 steps\nwait 5 steps");

        Assert.Equal((GameScreen.Playing, HeroAction.Walk), (game.Game.Flow.Screen, game.Game.Hero.Action));
        Assert.Empty(game.Game.Run.Events.Recent);
    }

    [Fact]
    public void BehindAMenuTheFightStandsStill()
    {
        using TemporaryDataFolder folder = Draw("........", "...S.r..", "........");
        using HeadlessGame<DeepSettGame> game = Start(folder.Data);
        game.Play("wait 30 steps\npress pause");
        int steps = game.Game.Run.Events.StepCount;

        game.Play("wait 300 steps");

        Assert.Equal((steps, 5), (game.Game.Run.Events.StepCount, game.Game.Hero.HitsLeft));
    }

    [Fact]
    public void AfterSheWasBeatenTheAreaStartsAgainInTheGameToo()
    {
        using TemporaryDataFolder folder = Draw("............", "S..r........", "............");
        folder.Change("fight.json", "\"mostHits\": 5", "\"mostHits\": 1");
        using HeadlessGame<DeepSettGame> game = Start(folder.Data);
        game.Play("hold move-right for 30 steps");

        while (game.Game.Run.BeatenCount == 0)
        {
            game.Play("wait 1 step");
        }

        Assert.Equal((game.Game.Area.Start, HeroAction.Walk), (game.Game.Hero.Feet, game.Game.Hero.Action));
        Assert.StartsWith("stand-", game.Game.Animator.Player.Animation.Name, StringComparison.Ordinal);
        Assert.Contains("\"beatenCount\": 1", game.GetState().ToJson(), StringComparison.Ordinal);
    }

    [Fact]
    public void ANewGameAndADevelopmentKeyBringTheEnemiesBack()
    {
        using TemporaryDataFolder folder = Draw("......", "S..r..", "......");
        folder.Change("fight.json", "\"tilesOfReach\": 1.5", "\"tilesOfReach\": 9");
        using HeadlessGame<DeepSettGame> game = Start(folder.Data);
        BeatTheRat();

        game.Play("press start-again");
        Assert.Equal(2, Assert.Single(game.Game.Run.Enemies.All).HitsLeft);
        BeatTheRat();

        game.Play("press pause\npress menu-up\npress menu-select");
        Assert.Equal(GameScreen.Title, game.Game.Flow.Screen);
        Assert.Equal(2, Assert.Single(game.Game.Run.Enemies.All).HitsLeft);

        void BeatTheRat()
        {
            game.Play("press move-right\npress swing\nwait 30 steps\npress swing\nwait 60 steps");
            Assert.Empty(game.Game.Run.Enemies.All);
        }
    }

    [Fact]
    public void PlayersCannotStartAgainWithTheDevelopmentKey()
    {
        using HeadlessGame<DeepSettGame> game = HeadlessGame.Start(start => new DeepSettGame(start), isExported: true);
        game.Play("press menu-select\nhold move-down for 20 steps");

        game.Play("press start-again");

        Assert.NotEqual(game.Game.Area.Start, game.Game.Hero.Feet);
    }

    [Theory]
    [InlineData("fight.json", "\"mostHits\": 5", "\"mostHits\": 0", "mostHits")]
    [InlineData("fight.json", "\"secondsSafe\": 0.3,", "\"secondsSafe\": -1,", "secondsSafe")]
    [InlineData("enemies.json", "\"givesUpBeyondTiles\": 13", "\"givesUpBeyondTiles\": 6", "boar")]
    [InlineData("enemies.json", "\"tilesWide\": 0.95", "\"tilesWide\": 1.2", "boar")]
    [InlineData("enemies.json", "{ \"least\": 1, \"most\": 2 }", "{ \"least\": 3, \"most\": 2 }", "secondsUntilNext")]
    [InlineData("enemies.json", "{ \"least\": 0.6, \"most\": 2.5 }", "{ \"least\": 3, \"most\": 2.5 }", "secondsOfRest")]
    [InlineData("enemies.json", "\"secondsOfWarning\": 0.8", "\"secondsOfWarning\": 0", "secondsOfWarning")]
    public void AMistakeInTheNumbersOfAFightIsFoundWhileLoading(string file, string right, string wrong, string expected)
    {
        using TemporaryDataFolder folder = new();
        folder.Change(file, right, wrong);

        ShvlchckException mistake = Assert.Throws<ShvlchckException>(() => GameFiles.Read(folder.Data, stepsPerSecond: 60));

        Assert.Contains(file, mistake.Message, StringComparison.Ordinal);
        Assert.Contains(expected, mistake.Message, StringComparison.Ordinal);
    }

    /// <summary>A warning that nobody can see is not a warning. This looks at the values of the real game.</summary>
    [Fact]
    public void EveryWarningSignOfTheGameIsInThePicture()
    {
        using GameData data = GameData.Open(typeof(DeepSettGame).Assembly);
        GameFiles files = GameFiles.Read(data, stepsPerSecond: 60);
        float signHeight = files.Look.Fight.WarningSign.Shapes.Max(shape => shape.Up + shape.Height);
        float aboveHerFeet = files.Camera.HeightAboveFeet + (files.Look.View.TilesHigh / 2f);

        (EnemyKind Kind, EnemyLook Look)[] enemies =
            [(EnemyKind.Rat, files.Look.Enemies.Rat), (EnemyKind.Boar, files.Look.Enemies.Boar), (EnemyKind.Toad, files.Look.Enemies.Toad)];

        Assert.All(enemies, enemy =>
        {
            float distance = files.Rules.Enemies.GetCommon(enemy.Kind).Attack.StartsWithinTiles;
            float highest = distance + enemy.Look.SignUp + signHeight;
            Assert.True(
                highest <= aboveHerFeet,
                $"The {enemy.Kind} can warn {distance} tiles above her, where its sign is outside the picture. Make 'startsWithinTiles' smaller.");
        });
    }

    [Fact]
    public void SheBlinksOnlyWhileNothingCanHurtHerAndThePlayerSteersHer()
    {
        const int StepsOfBlink = 4;
        AreaRun run = Arena.Start(TestRules.WithoutImpact, "...S...");
        List<(HeroAction Action, bool IsSafe, bool IsVisible)> shown = [];
        run.Step(default);
        Note();
        run.Hero.TakeAttack(new System.Numerics.Vector2(1f, 0f), new KnockBackRules { Tiles = 1f, Seconds = 0.1f });
        Note();
        run.Play(90, afterStep: Note);

        Assert.All(shown.Where(moment => !moment.IsSafe || moment.Action == HeroAction.Hurt), moment => Assert.True(moment.IsVisible));
        int blinking = shown.Count(moment => moment.IsSafe && moment.Action == HeroAction.Walk);
        Assert.InRange(shown.Count(moment => !moment.IsVisible), (blinking / 2) - StepsOfBlink, (blinking / 2) + StepsOfBlink);

        void Note()
        {
            shown.Add((run.Hero.Action, !run.Hero.CanBeHurt, FighterPainter.IsHeroVisible(run.Hero, StepsOfBlink)));
        }
    }

    /// <summary>Draws a fight with everything in it: warnings, spit, hits, somebody who lies on the ground, and the boxes.</summary>
    [Fact]
    public void AWholeFightCanBeDrawn()
    {
        Assert.SkipWhen(OperatingSystem.IsMacOS(), "macOS allows this only on the thread that started the program.");

        try
        {
            using TemporaryDataFolder folder = Draw("..........", "..r....b..", "....S.....", "......t...", "..........");
            folder.Change("fight.json", "\"mostHits\": 5", "\"mostHits\": 2");
            using HeadlessGame<DeepSettGame> game = HeadlessGame.Start(
                start => new DeepSettGame(start), data: folder.Data, canTakeScreenshots: true);
            game.Play("press menu-select");
            HashSet<string> pictures = [TakePicture()];
            HashSet<FightEventKind> happened = [];

            for (int second = 0; game.Game.Run.BeatenCount == 0; second++)
            {
                game.Play(
                    second % 3 == 0 ? "press swing\npress show-boxes\nwait 28 steps" : "wait 20 steps",
                    afterStep: () => happened.UnionWith(game.Game.Run.Events.Current.Select(fightEvent => fightEvent.Kind)));
                pictures.Add(TakePicture());
            }

            Assert.Superset(
                new HashSet<FightEventKind> { FightEventKind.EnemyWarned, FightEventKind.HeroHurt, FightEventKind.HeroBeaten }, happened);
            Assert.True(pictures.Count > 5);

            string TakePicture()
            {
                return Convert.ToHexString(game.TakeScreenshot().ToPng());
            }
        }
        catch (ShvlchckException exception) when (exception.Code == "SHV2001")
        {
            Assert.Skip(exception.Message);
        }
    }

    private static TemporaryDataFolder Draw(params string[] rows)
    {
        TemporaryDataFolder folder = new();
        folder.DrawArea(rows);
        return folder;
    }

    private static HeadlessGame<DeepSettGame> Start(GameData data)
    {
        HeadlessGame<DeepSettGame> game = HeadlessGame.Start(start => new DeepSettGame(start), data: data);
        game.Play("press menu-select");
        return game;
    }
}
