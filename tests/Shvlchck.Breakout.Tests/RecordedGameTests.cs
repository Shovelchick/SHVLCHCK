using System.Numerics;
using Shvlchck.Core;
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
/// The first recording only has the moves of the match, and its own copy of the data files in <c>Recordings/data</c>, so changing a level of the real game does not
/// break these tests. Changing the rules in the code does. When the change is right, copy the new data files there, record a new
/// game with <c>dotnet run --project games/Breakout -- --record &lt;file&gt;</c>, and correct the expected end.
/// </remarks>
public sealed class RecordedGameTests : IDisposable
{
    private static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "Recordings");

    private readonly GameData data = GameData.OpenFolder(Path.Combine(Folder, "data"));
    private readonly InputRecording recording = InputRecording.Load(Path.Combine(Folder, "three-levels.json"));

    public void Dispose()
    {
        data.Dispose();
    }

    [Fact]
    public void TheRecordedGameEndsTheWayItDidWhenItWasRecorded()
    {
        Match match = PlayRecording().Match;

        Assert.Equal(MatchPhase.GameWon, match.Phase);
        Assert.Equal((3710, 2, 2), (match.Score, match.Lives, match.LevelIndex));
    }

    [Fact]
    public void EveryStepIsExactlyTheSameEachTime()
    {
        Assert.Equal(PlayRecording().BallPlaces, PlayRecording().BallPlaces);
    }

    /// <summary>
    /// The player opens the settings, makes the music quieter with a key and the effects with the mouse, goes back, plays, pauses,
    /// goes on and loses all balls.
    /// </summary>
    [Fact]
    public void TheRecordedMenusLeadToTheSameHighScore()
    {
        InputRecording menuRecording = InputRecording.Load(Path.Combine(Folder, "menus-and-losing.json"));
        BreakoutGame game = new(data, playerFiles: null);
        List<GameScreen> screens = [game.Flow.Screen];

        foreach (InputState input in menuRecording.Play())
        {
            game.Play(input, 1f / menuRecording.StepsPerSecond);

            if (game.Flow.Screen != screens[^1])
            {
                screens.Add(game.Flow.Screen);
            }
        }

        Assert.Equal(
            [
                GameScreen.Title, GameScreen.Settings, GameScreen.Title, GameScreen.Playing, GameScreen.Paused,
                GameScreen.Playing, GameScreen.GameLost,
            ],
            screens);
        Assert.Equal((50, 25), (game.Flow.Records.Settings.MusicVolume, game.Flow.Records.Settings.EffectsVolume));
        Assert.Equal(new HighScore { Score = 60, Level = 1 }, Assert.Single(game.Flow.Records.HighScores));
    }

    private (Match Match, List<Vector2> BallPlaces) PlayRecording()
    {
        MatchMaker matchMaker = new(data);
        MoveReader moveReader = new(matchMaker.Field);
        Match match = matchMaker.CreateMatch();
        List<Vector2> ballPlaces = [];

        foreach (InputState input in recording.Play())
        {
            match.Step(moveReader.Read(input), 1f / recording.StepsPerSecond);
            ballPlaces.Add(match.Court.Ball.Position);
        }

        return (match, ballPlaces);
    }
}
