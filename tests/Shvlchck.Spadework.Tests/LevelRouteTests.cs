using System.Globalization;
using Shvlchck.Engine;
using Shvlchck.Games.Spadework;

namespace Shvlchck.Spadework.Tests;

/// <summary>
/// The automatic player follows a way through each level that players have, with the real numbers. That shows that each level can
/// be won and that its golden egg can be had. It does not show that a level is fun or fair.
/// </summary>
/// <remarks>A way says where to go, so it has to be changed when a level is changed around it.</remarks>
public sealed class LevelRouteTests(ITestOutputHelper output)
{
    private static readonly Leg[] MeadowToTheExit =
    [
        // The loose earth in front of the wall is the only way on.
        new RunTo(123f),
        new DigDownTo(3f),
        new RunTo(235.5f),
    ];

    private static readonly Leg[] MeadowForTheEgg =
    [
        new RunTo(123f),
        new DigDownTo(3f),
        new RunTo(181.5f),

        // Up the ledges to the shelf, and into the mound.
        new JumpTo(184.5f),
        new RunTo(185.5f),
        new JumpTo(189f),
        new RunTo(190.5f),
        new JumpTo(194.5f),
        new RunTo(199f),
        new RunTo(235.5f),
    ];

    private static readonly Leg[] MillraceToTheExit =
    [
        new RunTo(276.5f),
    ];

    private static readonly Leg[] MillraceForTheEgg =
    [
        // Down into the pit under the first platform, while the platform is away.
        new RunTo(114.5f),
        new WaitUntil(room => room.Platforms[1].Ledge.UpperLeft.X >= 124f),
        new JumpTo(118f, IsTap: true),
        new RunTo(112.5f),
        new RunTo(131f),
        new RunTo(276.5f),
    ];

    private static readonly Leg[] SummitToTheExit =
    [
        new RunTo(91.5f),
        new DigDownTo(3f),
        new RunTo(295.5f),
    ];

    private static readonly Leg[] SummitForTheEgg =
    [
        new RunTo(91.5f),
        new DigDownTo(3f),
        new RunTo(176f),

        // Back over the ledges to the island above.
        new JumpTo(178f),
        new JumpTo(173f),
        new RunTo(172.5f),
        new JumpTo(167.5f),
        new RunTo(163.5f),

        // Over the long pit when the bee is at the far end of its way.
        new RunTo(243.5f),
        new WaitUntil(room => IsAnyCreatureWithin(room, left: 248f, right: 250f)),
        new RunTo(295.5f),
    ];

    [Fact]
    public void TheFirstLevelCanBeWon()
    {
        Play(level: 0, "Meadow", MeadowToTheExit, needsEgg: false);
    }

    [Fact]
    public void TheEggOfTheFirstLevelCanBeHad()
    {
        Play(level: 0, "Meadow", MeadowForTheEgg, needsEgg: true);
    }

    [Fact]
    public void TheSecondLevelCanBeWon()
    {
        Play(level: 1, "Millrace", MillraceToTheExit, needsEgg: false);
    }

    [Fact]
    public void TheEggOfTheSecondLevelCanBeHad()
    {
        Play(level: 1, "Millrace", MillraceForTheEgg, needsEgg: true);
    }

    [Fact]
    public void TheThirdLevelCanBeWon()
    {
        Play(level: 2, "Summit", SummitToTheExit, needsEgg: false);
    }

    [Fact]
    public void TheEggOfTheThirdLevelCanBeHad()
    {
        Play(level: 2, "Summit", SummitForTheEgg, needsEgg: true);
    }

    private static bool IsAnyCreatureWithin(RoomRun room, float left, float right)
    {
        return room.Creatures.All.Any(creature => creature.IsAlive && creature.Feet.X >= left && creature.Feet.X <= right);
    }

    private void Play(int level, string name, IReadOnlyList<Leg> route, bool needsEgg)
    {
        using HeadlessGame<SpadeworkGame> game = HeadlessGame.Start(start => new SpadeworkGame(start));

        if (level == 0)
        {
            game.EnterFirstLevel();
        }

        for (int next = 0; next < level; next++)
        {
            game.Play("press next-level");
        }

        Assert.Equal(name, game.Game.Room.Level.Name);
        long firstStep = game.StepCount;

        string? problem = new AutomaticPlayer(game).Follow(route);

        RoomRun room = game.Game.Room;
        output.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"{name}: {(game.StepCount - firstStep) / 60.0:0.0} seconds, {room.Collectables.SeedCount} of "
                + $"{room.Level.Contents.Seeds.Count} seeds, falls {room.FallCount}, beaten {room.BeatenCount}, "
                + $"egg {room.Collectables.HasGoldenEgg}"));
        Assert.True(problem is null, problem);
        Assert.True(room.IsFinished, $"She did not reach the exit. She is at {room.Character.Feet}.");
        Assert.Equal((0, 0), (room.FallCount, room.BeatenCount));
        Assert.True(!needsEgg || room.Collectables.HasGoldenEgg, "She does not have the golden egg.");
    }
}
