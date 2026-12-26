using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Breakout;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Menus;
using Shvlchck.Games.Breakout.Rules;

namespace Shvlchck.Breakout.Tests;

/// <summary>
/// Plays recorded games. One goes through all three levels, with keys, a stick and the mouse, and one lost ball. The other one
/// goes through the menus.
/// </summary>
/// <remarks>
/// The recordings have their own copy of the data files that change a game, in <c>Recordings/data</c>, so changing a level of
/// the real game does not break these tests. Changing the rules in the code does. When the change is right, copy the new data
/// files there, record a new game with <c>dotnet run --project games/Breakout/src -- --record &lt;file&gt;</c>, and correct the
/// expected end.
/// </remarks>
public sealed class RecordedGameTests : IDisposable
{
    private static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "Recordings");

    private readonly GameData data = GameData.OpenFolder(Path.Combine(Folder, "data"));

    public void Dispose()
    {
        data.Dispose();
    }

    [Fact]
    public void TheRecordedGameEndsTheWayItDidWhenItWasRecorded()
    {
        using HeadlessGame<BreakoutGame> game = Start();

        PlayThreeLevels(game);

        Match match = game.Game.Flow.Match;
        Assert.Equal(MatchPhase.GameWon, match.Phase);
        Assert.Equal((3710, 2, 2), (match.Score, match.Lives, match.LevelIndex));
    }

    [Fact]
    public void EveryStepIsExactlyTheSameEachTime()
    {
        using HeadlessGame<BreakoutGame> firstGame = Start();
        using HeadlessGame<BreakoutGame> secondGame = Start();

        Assert.Equal(PlayThreeLevels(firstGame), PlayThreeLevels(secondGame));
        Assert.Equal(firstGame.GetState().ToJson(), secondGame.GetState().ToJson());
    }

    /// <summary>
    /// The player opens the settings, makes the music quieter with a key and the effects with the mouse, goes back, plays, pauses,
    /// goes on and loses all balls.
    /// </summary>
    [Fact]
    public void TheRecordedMenusLeadToTheSameHighScore()
    {
        using HeadlessGame<BreakoutGame> game = Start();
        GameFlow flow = game.Game.Flow;
        List<GameScreen> screens = [flow.Screen];

        game.Play(InputRecording.Load(Path.Combine(Folder, "menus-and-losing.json")), afterStep: () =>
        {
            if (flow.Screen != screens[^1])
            {
                screens.Add(flow.Screen);
            }
        });

        Assert.Equal(
            [
                GameScreen.Title, GameScreen.Settings, GameScreen.Title, GameScreen.Playing, GameScreen.Paused,
                GameScreen.Playing, GameScreen.GameLost,
            ],
            screens);
        Assert.Equal((50, 25), (flow.Records.Settings.Current.MusicVolume, flow.Records.Settings.Current.EffectsVolume));
        Assert.Equal(new HighScore { Score = 60, Level = 1 }, Assert.Single(flow.Records.HighScores));
    }

    private HeadlessGame<BreakoutGame> Start()
    {
        return HeadlessGame.Start(start => new BreakoutGame(start), data: data);
    }

    /// <summary>The recording is older than the menus, so it begins with the first level.</summary>
    /// <returns>Where the ball was after every step.</returns>
    private static List<Vector2> PlayThreeLevels(HeadlessGame<BreakoutGame> game)
    {
        List<Vector2> ballPlaces = [];
        game.Play("press menu-select");
        game.Play(
            InputRecording.Load(Path.Combine(Folder, "three-levels.json")),
            afterStep: () => ballPlaces.Add(game.Game.Flow.Match.Court.Ball.Position));
        return ballPlaces;
    }
}
