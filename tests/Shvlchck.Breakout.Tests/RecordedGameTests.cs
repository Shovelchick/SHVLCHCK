using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Breakout;
using Shvlchck.Games.Breakout.Rules;

namespace Shvlchck.Breakout.Tests;

/// <summary>
/// Plays a recorded game through all three levels, with keys, a stick and the mouse, and one lost ball.
/// </summary>
/// <remarks>
/// The recording has its own copy of the data files in <c>Recordings/data</c>, so changing a level of the real game does not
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

    private (Match Match, List<Vector2> BallPlaces) PlayRecording()
    {
        BreakoutGame game = new(data);
        List<Vector2> ballPlaces = [];

        foreach (InputState input in recording.Play())
        {
            game.Play(input, 1f / recording.StepsPerSecond);
            ballPlaces.Add(game.Match.Court.Ball.Position);
        }

        return (game.Match, ballPlaces);
    }
}
