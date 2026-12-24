using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Pong;

namespace Shvlchck.Pong.Tests;

/// <summary>Plays a whole match with written input, to notice when a change of the code changes how the game plays.</summary>
/// <remarks>
/// The match has its own copy of the rules, in <c>Recordings/data</c>, so tuning the real game does not break these tests.
/// Changing the rules in the code does. When the change is right, correct the expected end. If one side then no longer wins,
/// write a new match in <c>Recordings/whole-match.txt</c>.
/// </remarks>
public sealed class WholeMatchTests : IDisposable
{
    private static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "Recordings");

    private readonly GameData data = GameData.OpenFolder(Path.Combine(Folder, "data"));

    public void Dispose()
    {
        data.Dispose();
    }

    [Fact]
    public void TheWrittenMatchEndsTheWayItAlwaysDid()
    {
        using HeadlessGame<PongGame> game = PlayWholeMatch();

        Match match = game.Game.Match;
        Assert.Equal((Screen.Winner, Side.Player), (game.Game.Screen, match.Winner));
        Assert.Equal((7, 5), (match.PlayerScore, match.ComputerScore));
    }

    [Fact]
    public void TheWrittenMatchIsExactlyTheSameEachTime()
    {
        using HeadlessGame<PongGame> firstGame = PlayWholeMatch();
        using HeadlessGame<PongGame> secondGame = PlayWholeMatch();

        Assert.Equal(firstGame.GetState().ToJson(), secondGame.GetState().ToJson());
    }

    private HeadlessGame<PongGame> PlayWholeMatch()
    {
        HeadlessGame<PongGame> game = HeadlessGame.Start(start => new PongGame(start), seed: 1, data: data);
        game.Play(File.ReadAllText(Path.Combine(Folder, "whole-match.txt")));
        return game;
    }
}
