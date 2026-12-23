using Shvlchck.Games.Breakout.Rules;

namespace Shvlchck.Breakout.Tests;

/// <summary>Checks scoring, winning and losing.</summary>
public sealed class MatchTests
{
    private const string WeakBrick = "......a......";
    private const string StrongBrick = "......b......";
    private const string BrickInTheCorner = "a............";
    private const string BrickAwayFromTheWalls = "...a.........";

    private static readonly PlayerMove Launch = new(IsLaunchPressed: true);

    [Fact]
    public void AGameStartsWithTheBallOnThePaddle()
    {
        Match match = CreateMatch([WeakBrick]);
        match.Step(new PlayerMove(Direction: 1f), 0.1f);

        Assert.Equal(MatchPhase.ReadyToLaunch, match.Phase);
        Assert.Equal((0, 3, 0), (match.Score, match.Lives, match.LevelIndex));
        Assert.Equal(match.Court.Paddle.X, match.Court.Ball.Position.X);
    }

    [Fact]
    public void ABrickGivesPointsOnlyWhenItBreaks()
    {
        Match match = CreateMatch([StrongBrick, BrickInTheCorner]);
        match.Step(Launch, TestFiles.StepSeconds);

        StepUntil(match, () => match.Court.Bricks[0].HitsLeft == 1);
        Assert.Equal(0, match.Score);

        StepUntil(match, () => match.Court.Bricks[0].IsBroken);
        Assert.Equal(50, match.Score);
        Assert.Equal(MatchPhase.Playing, match.Phase);
    }

    [Fact]
    public void WinningALevelLeadsToTheNextOneAndKeepsTheScore()
    {
        Match match = CreateMatch([WeakBrick], [StrongBrick]);
        PlayUntil(match, MatchPhase.LevelWon);
        Assert.Equal(0, match.LevelIndex);

        GoOn(match);

        Assert.Equal(MatchPhase.ReadyToLaunch, match.Phase);
        Assert.Equal((10, 3, 1), (match.Score, match.Lives, match.LevelIndex));
        Assert.Equal(1, match.Court.BricksLeft);
    }

    [Fact]
    public void WinningTheLastLevelWinsTheGame()
    {
        Match match = CreateMatch([WeakBrick], [StrongBrick]);
        PlayUntil(match, MatchPhase.LevelWon);
        GoOn(match);
        PlayUntil(match, MatchPhase.GameWon);

        Assert.Equal(60, match.Score);
    }

    [Fact]
    public void ALostBallCostsALifeAndKeepsTheBricks()
    {
        Match match = CreateMatch([WeakBrick, BrickInTheCorner]);
        match.Step(Launch, TestFiles.StepSeconds);
        StepUntil(match, () => match.Score == 10);
        LoseBall(match);

        Assert.Equal(MatchPhase.ReadyToLaunch, match.Phase);
        Assert.Equal((10, 2), (match.Score, match.Lives));
        Assert.Equal(1, match.Court.BricksLeft);
    }

    [Fact]
    public void LosingTheLastBallEndsTheGameForGood()
    {
        Match match = CreateMatch([WeakBrick], [BrickAwayFromTheWalls]);
        PlayUntil(match, MatchPhase.LevelWon);
        GoOn(match);

        for (int ball = 0; ball < 3; ball++)
        {
            Assert.Equal(MatchPhase.ReadyToLaunch, match.Phase);
            match.Step(Launch, TestFiles.StepSeconds);
            LoseBall(match);
        }

        Assert.Equal(MatchPhase.GameLost, match.Phase);
        Assert.Equal((10, 0), (match.Score, match.Lives));

        GoOn(match);

        Assert.Equal(MatchPhase.GameLost, match.Phase);
        Assert.Equal((10, 0, 1), (match.Score, match.Lives, match.LevelIndex));
    }

    /// <summary>The player may press the button at the moment when the last brick breaks.</summary>
    [Fact]
    public void TheResultStaysForAMomentWhenTheButtonIsPressed()
    {
        Match match = CreateMatch([WeakBrick], [WeakBrick]);
        PlayUntil(match, MatchPhase.LevelWon);

        match.Step(Launch, 0.1f);

        Assert.Equal(MatchPhase.LevelWon, match.Phase);
    }

    [Fact]
    public void EverythingThatHappensIsReportedOnce()
    {
        Match match = CreateMatch([StrongBrick], [BrickAwayFromTheWalls]);
        List<MatchEventKind> kinds = [];
        match.Step(Launch, TestFiles.StepSeconds);
        StepUntil(match, () => Collect(match, kinds) && match.Phase == MatchPhase.LevelWon);

        Assert.Equal([MatchEventKind.BrickHit, MatchEventKind.PaddleHit, MatchEventKind.BrickBroken, MatchEventKind.LevelWon], kinds);

        kinds.Clear();
        GoOn(match);
        Assert.Empty(match.Events);

        while (match.Phase != MatchPhase.GameLost)
        {
            match.Step(new PlayerMove(match.Court.Ball.Position.X > 0f ? -1f : 1f, IsLaunchPressed: true), TestFiles.StepSeconds);
            Collect(match, kinds);
        }

        Assert.Equal(2, kinds.Count(kind => kind == MatchEventKind.BallLost));
        Assert.Equal(MatchEventKind.GameLost, kinds[^1]);
        Assert.Contains(MatchEventKind.WallHit, kinds);
    }

    private static bool Collect(Match match, List<MatchEventKind> kinds)
    {
        kinds.AddRange(match.Events.Select(matchEvent => matchEvent.Kind));
        return true;
    }

    private static Match CreateMatch(params string[][] levels)
    {
        return new Match([.. levels.Select(TestFiles.CreateLevel)], TestFiles.Rules, TestFiles.Field);
    }

    private static void PlayUntil(Match match, MatchPhase phase)
    {
        match.Step(Launch, TestFiles.StepSeconds);
        StepUntil(match, () => match.Phase == phase);
    }

    private static void GoOn(Match match)
    {
        match.Step(default, 1f);
        match.Step(Launch, TestFiles.StepSeconds);
    }

    /// <summary>Moves the paddle away from the ball.</summary>
    private static void LoseBall(Match match)
    {
        int lives = match.Lives;
        StepUntil(match, () => match.Lives < lives, () => new PlayerMove(match.Court.Ball.Position.X > 0f ? -1f : 1f));
    }

    private static void StepUntil(Match match, Func<bool> isDone, Func<PlayerMove>? chooseMove = null)
    {
        for (int step = 0; step < 6000; step++)
        {
            match.Step(chooseMove?.Invoke() ?? default, TestFiles.StepSeconds);

            if (isDone())
            {
                return;
            }
        }

        Assert.Fail("It did not happen within 100 seconds.");
    }
}
