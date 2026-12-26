using Shvlchck.Core;
using Shvlchck.Games.Spadework.Animation;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Hero;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Spadework.Tests.Animation;
using Shvlchck.Spadework.Tests.Platforming;
using Shvlchck.Spadework.Tests.TileMaps;

namespace Shvlchck.Spadework.Tests.Hero;

/// <summary>Uses the real animations, but numbers of its own for how the character moves.</summary>
public sealed class HeroAnimatorTests
{
    private static readonly TileMap Field = MapDrawing.Read([.. Enumerable.Repeat(new string('.', 60), 12), new string('#', 60)]);
    private static readonly HeroFile File = ReadHero();

    [Fact]
    public void SheStandsUntilThePlayerDoesSomething()
    {
        Actor actor = new(Field, 5f, 1f);

        Assert.Equal(["stand"], actor.Hold(400));
    }

    [Fact]
    public void SheStartsRunsAndStops()
    {
        Actor actor = new(Field, 5f, 1f);

        Assert.Equal(["start", "run"], actor.Hold(60, direction: 1f));
        Assert.Matches("^stop-(near|far)$", Assert.Single(actor.Hold(8)));
        Assert.Equal("stand", actor.Hold(60)[^1]);
    }

    /// <summary>The picture must answer in the same step as the character, or the controls would feel slow.</summary>
    [Fact]
    public void EveryButtonShowsInTheSameStep()
    {
        Actor actor = new(Field, 20f, 1f);

        Assert.Equal(["start"], actor.Hold(1, direction: 1f));
        Assert.StartsWith("take-off", Assert.Single(actor.Hold(1, direction: 1f, jump: true)));
        actor.Hold(100);
        Assert.StartsWith("take-off", Assert.Single(actor.Hold(1, jump: true)));
        actor.Hold(100);
        Assert.StartsWith("turn", actor.HoldUntilTurned(-1f));
    }

    [Fact]
    public void AStickThatIsPushedALittleLetsHerWalk()
    {
        Actor actor = new(Field, 5f, 1f);

        Assert.Equal(["start-walking", "walk"], actor.Hold(90, direction: 0.4f));
        Assert.Equal(["run"], actor.Hold(20, direction: 1f));
        Assert.Equal(["walk"], actor.Hold(20, direction: 0.4f));
    }

    [Fact]
    public void AJumpGoesThroughAllItsPicturesInOrder()
    {
        Actor actor = new(Field, 5f, 1f);

        IReadOnlyList<string> shown = actor.Hold(120, jump: true);

        Assert.Equal(["take-off", "rise", "top", "fall", "land", "stand"], shown);
    }

    /// <summary>Someone who runs brakes with the foot in front. Someone who walks only comes to rest.</summary>
    [Theory]
    [InlineData(1f, true)]
    [InlineData(0.4f, false)]
    public void SheStopsWithTheFootThatIsInFront(float direction, bool brakesHard)
    {
        HashSet<string> seen = [];

        for (int steps = 40; steps < 110; steps += 2)
        {
            Actor actor = new(Field, 5f, 1f);
            actor.Hold(steps, direction);
            string expected = GetLeadingFoot(actor) == HeroMoment.NearFootLeads ? "stop-near" : "stop-far";
            string shown = Assert.Single(actor.Hold(1));

            Assert.Equal(expected, shown);
            Assert.Equal(brakesHard, actor.Hero.Player.Frame == 0);
            seen.Add(shown);
        }

        Assert.Equal(2, seen.Count);
    }

    [Fact]
    public void ChangingBetweenWalkingAndRunningKeepsTheSameFootInFront()
    {
        for (int steps = 40; steps < 110; steps += 2)
        {
            Actor actor = new(Field, 5f, 1f);
            actor.Hold(steps, direction: 0.4f);
            double place = GetPlaceInRound(actor);

            Assert.Equal(["run"], actor.Hold(1, direction: 1f));

            double difference = Math.Abs(GetPlaceInRound(actor) - place);
            Assert.True(Math.Min(difference, 1d - difference) < 0.05, $"She jumped by {difference:0.00} of a round after {steps} steps.");
        }

        static double GetPlaceInRound(Actor actor)
        {
            return (double)actor.Hero.Player.Frame / actor.Hero.Player.Animation.FrameCount;
        }
    }

    /// <summary>The foot that is behind swings up, whichever it is.</summary>
    [Fact]
    public void SheTakesOffFromTheFootThatIsInFront()
    {
        HashSet<string> seen = [];

        for (int steps = 30; steps < 60; steps++)
        {
            Actor actor = new(Field, 5f, 1f);
            actor.Hold(steps, direction: 1f);
            string? foot = GetLeadingFoot(actor);
            string shown = Assert.Single(actor.Hold(1, direction: 1f, jump: true));

            Assert.Equal(foot == HeroMoment.NearFootLeads ? "take-off-far" : "take-off", shown);
            seen.Add(shown);
        }

        Assert.Equal(2, seen.Count);
    }

    [Fact]
    public void SheRunsOnAfterLandingWhenThePlayerDoes()
    {
        Actor actor = new(Field, 5f, 1f);
        actor.Hold(40, direction: 1f);

        IReadOnlyList<string> shown = actor.Hold(80, direction: 1f, jump: true);

        Assert.Equal(["land-running", "run"], shown.TakeLast(2));
    }

    [Fact]
    public void SheGoesDownOnHerKneesOnlyAfterAFastFall()
    {
        CharacterFeel slowFall = TestFeel.Normal with { Jump = TestFeel.Normal.Jump with { FastestFallTilesPerSecond = 5f } };

        Assert.Equal(0, FindFirstLandingFrame(new Actor(Field, 5f, 1f)));
        Assert.Equal(
            File.Sheet.Animations[HeroAnimation.Land].FindFrame(HeroMoment.Settling),
            FindFirstLandingFrame(new Actor(Field, 5f, 1f, slowFall)));

        static int FindFirstLandingFrame(Actor actor)
        {
            const int MostSteps = 200;

            for (int step = 0; step < MostSteps; step++)
            {
                if (actor.Hold(1, jump: true)[^1] == HeroAnimation.Land)
                {
                    return actor.Hero.Player.Frame;
                }
            }

            throw new InvalidOperationException("She never landed.");
        }
    }

    [Fact]
    public void SheTurnsAroundInEveryWay()
    {
        Assert.Equal("turn-starting", new Actor(Field, 20f, 1f).HoldUntilTurned(-1f));

        Actor runner = new(Field, 20f, 1f);
        runner.Hold(60, direction: 1f);
        Assert.StartsWith("turn", runner.HoldUntilTurned(-1f));
        Assert.Equal("run", runner.Hold(60, direction: -1f)[^1]);

        Actor jumper = new(Field, 20f, 1f);
        jumper.Hold(10, direction: 1f, jump: true);
        Assert.Equal("turn-in-air", jumper.HoldUntilTurned(-1f, jump: true));
    }

    /// <summary>Letting go in the middle of a turn ends in standing, without beginning the turn again.</summary>
    [Fact]
    public void ATurnThatIsLetGoGoesOnToStanding()
    {
        Actor actor = new(Field, 20f, 1f);
        actor.HoldUntilTurned(-1f);
        actor.Hold(1, direction: -1f);
        int frame = actor.Hero.Player.Frame;

        Assert.Equal(["turn"], actor.Hold(1));
        Assert.True(actor.Hero.Player.Frame >= frame);
        Assert.Equal("stand", actor.Hold(60)[^1]);
    }

    /// <summary>Quick changes of the direction must not make her jump between the two sides.</summary>
    [Fact]
    public void TurningBackInTheMiddleOfATurnGoesOnFromTheSameSide()
    {
        for (int steps = 1; steps < 10; steps++)
        {
            Actor actor = new(Field, 20f, 1f);
            actor.HoldUntilTurned(-1f);
            actor.Hold(steps, direction: -1f);
            bool looksToTheOldSide = IsBeforeFront(actor);
            bool oldDirection = actor.Character.FacesRight;

            actor.HoldUntilTurned(1f);

            // The two pictures are mirrored to each other, so the old side of one turn is the new side of the other.
            Assert.NotEqual(oldDirection, actor.Character.FacesRight);

            if (steps is < 3 or > 7)
            {
                Assert.NotEqual(looksToTheOldSide, IsBeforeFront(actor));
            }
        }

        static bool IsBeforeFront(Actor actor)
        {
            return actor.Hero.Player.Frame < actor.Hero.Player.Animation.FindFrame(HeroMoment.Front);
        }
    }

    [Fact]
    public void SheStandsInFrontOfAWall()
    {
        TileMap room = MapDrawing.Read([.. Enumerable.Repeat(".......#", 5), "########"]);
        Actor actor = new(room, 5f, 1f);

        Assert.Equal("stand", actor.Hold(80, direction: 1f)[^1]);
        Assert.Equal(["stand"], actor.Hold(80, direction: 1f));
    }

    /// <summary>A step down of a slope or a stair is over so soon that it should not look like a fall.</summary>
    [Fact]
    public void SheFallsOnlyAfterAMomentInTheAir()
    {
        TileMap cliff = MapDrawing.Read([.. Enumerable.Repeat("............", 4), "####........", .. Enumerable.Repeat("####........", 8), "############"]);
        Actor actor = new(cliff, 2f, 10f);
        List<string> shownInAir = [];

        while (shownInAir.Count < 20)
        {
            string shown = Assert.Single(actor.Hold(1, direction: 1f));

            if (!actor.Character.IsOnGround)
            {
                shownInAir.Add(shown);
            }
        }

        int stepsBeforeFalling = (int)MathF.Round(File.Rules.SecondsBeforeFalling * TestFeel.StepsPerSecond);
        Assert.All(shownInAir.Take(stepsBeforeFalling), shown => Assert.DoesNotContain(shown, new[] { "step-off", "fall" }));
        Assert.Equal("step-off", shownInAir[stepsBeforeFalling]);
    }

    /// <summary>After a fall out of the room there is a new character at the start.</summary>
    [Fact]
    public void ANewCharacterBeginsByStanding()
    {
        Actor actor = new(Field, 5f, 1f);
        actor.Hold(40, direction: 1f, jump: true);

        PlatformerCharacter newCharacter = new(Field, TestFeel.Normal, new(3f, 1f), TestFeel.StepsPerSecond);
        actor.Hero.Step(newCharacter, 0f);

        Assert.Equal(("stand", 0), (actor.Hero.Player.Animation.Name, actor.Hero.Player.Frame));
    }

    /// <summary>Presses buttons at random for a long time. No frame may be missing, and nobody runs in the air for long.</summary>
    [Fact]
    public void RandomButtonsNeverLeaveHerInAWrongAnimation()
    {
        Random random = new(26);
        Actor actor = new(Field, 30f, 1f);
        string[] onGroundOnly = ["stand", "walk", "run", "land", "land-running"];
        int stepsInAir = 0;

        for (int change = 0; change < 4000; change++)
        {
            float direction = random.Next(5) switch { 0 => 0f, 1 => 1f, 2 => -1f, 3 => 0.4f, _ => -0.4f };
            bool jump = random.Next(3) == 0;
            int steps = random.Next(1, 15);

            for (int step = 0; step < steps; step++)
            {
                string shown = Assert.Single(actor.Hold(1, direction, jump));
                stepsInAir = actor.Character.IsOnGround ? 0 : stepsInAir + 1;
                Assert.False(stepsInAir > 8 && onGroundOnly.Contains(shown), $"She shows '{shown}' after {stepsInAir} steps in the air.");
            }
        }
    }

    [Fact]
    public void AMissingAnimationIsNamed()
    {
        string? mistake = HeroAnimation.FindMistake(
            TestAnimations.CreateSet(("stand", TestAnimations.Create(1))));

        Assert.Contains("needs an animation 'start-walking'", mistake);
        Assert.Null(HeroAnimation.FindMistake(File.Sheet.Animations));
    }

    private static string? GetLeadingFoot(Actor actor)
    {
        AnimationPlayer player = actor.Hero.Player;
        return player.Animation.FindLastMoment(player.Frame, HeroMoment.NearFootLeads, HeroMoment.FarFootLeads);
    }

    private static HeroFile ReadHero()
    {
        using GameData data = GameData.OpenFolder(TestData.Folder);
        return HeroFile.Read(data);
    }

    /// <summary>A character that moves as it is told, and the hero's animations that follow it.</summary>
    private sealed class Actor
    {
        private bool wasJumpHeld;

        public Actor(TileMap map, float x, float y, CharacterFeel? feel = null)
        {
            Character = new PlatformerCharacter(map, feel ?? TestFeel.Normal, new(x, y), TestFeel.StepsPerSecond);
            Hero = new HeroAnimator(File.Sheet.Animations, File.Rules, Character, TestFeel.StepsPerSecond);
            Hold(2);
        }

        public PlatformerCharacter Character { get; }

        public HeroAnimator Hero { get; }

        /// <summary>Goes on with the same buttons, and gives the names of the animations that showed, one after the other.</summary>
        public IReadOnlyList<string> Hold(int steps, float direction = 0f, bool jump = false)
        {
            List<string> shown = [];

            for (int step = 0; step < steps; step++)
            {
                Character.Step(new CharacterInput(direction, IsJumpPressed: jump && !wasJumpHeld, IsJumpHeld: jump, Down: 0f));
                wasJumpHeld = jump;
                Hero.Step(Character, direction);

                if (shown.LastOrDefault() != Hero.Player.Animation.Name)
                {
                    shown.Add(Hero.Player.Animation.Name);
                }
            }

            return shown;
        }

        /// <summary>Goes on until she faces the other way, and gives the animation of that step.</summary>
        public string HoldUntilTurned(float direction, bool jump = false)
        {
            bool facedRight = Character.FacesRight;

            for (int step = 0; step < 60; step++)
            {
                string shown = Hold(1, direction, jump)[^1];

                if (Character.FacesRight != facedRight)
                {
                    return shown;
                }
            }

            throw new InvalidOperationException("She never turned around.");
        }
    }
}
