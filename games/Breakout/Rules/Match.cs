using Shvlchck.Games.Breakout.Files;

namespace Shvlchck.Games.Breakout.Rules;

/// <summary>What is going on in the game.</summary>
internal enum MatchPhase
{
    /// <summary>The ball rests on the paddle.</summary>
    ReadyToLaunch,

    Playing,

    /// <summary>All bricks of a level are gone, and there is another level.</summary>
    LevelWon,

    /// <summary>All bricks of the last level are gone.</summary>
    GameWon,

    /// <summary>The last ball is lost.</summary>
    GameLost,
}

/// <summary>A whole game with its levels, lives and score. It needs no window, and never draws.</summary>
internal sealed class Match
{
    /// <summary>The player may still be pressing the button when a level ends, so it does nothing for this long.</summary>
    private const float SecondsBeforeGoingOn = 0.5f;

    private readonly IReadOnlyList<Level> levels;
    private readonly RulesFile rules;
    private readonly Paddle paddle;
    private float secondsInPhase;

    public Match(IReadOnlyList<Level> levels, RulesFile rules)
    {
        this.levels = levels;
        this.rules = rules;
        paddle = new Paddle(rules);
        Lives = rules.Lives;
        Court = new Court(levels[0], rules, paddle);
    }

    public MatchPhase Phase { get; private set; }

    public int Score { get; private set; }

    /// <summary>How many balls are left, with the one that is being played.</summary>
    public int Lives { get; private set; }

    /// <summary>The place of the level in the list, starting at 0.</summary>
    public int LevelIndex { get; private set; }

    public int LevelCount => levels.Count;

    public Level Level => levels[LevelIndex];

    public Court Court { get; private set; }

    /// <summary>Plays one step.</summary>
    public void Step(PlayerMove move, float seconds)
    {
        secondsInPhase += seconds;

        switch (Phase)
        {
            case MatchPhase.ReadyToLaunch:
                Court.StepBeforeLaunch(move, seconds);

                if (move.IsLaunchPressed)
                {
                    Court.Launch();
                    Enter(MatchPhase.Playing);
                }

                break;

            case MatchPhase.Playing:
                Score += Court.Step(move, seconds);
                CheckEndOfPlay();
                break;

            default:
                // The ball stays where it is while the picture shows the result.
                paddle.Step(move, seconds);
                Court.Ball.BeginStep();

                if (move.IsLaunchPressed && secondsInPhase >= SecondsBeforeGoingOn)
                {
                    GoOn();
                }

                break;
        }
    }

    private void CheckEndOfPlay()
    {
        if (Court.BricksLeft == 0)
        {
            Enter(LevelIndex + 1 < levels.Count ? MatchPhase.LevelWon : MatchPhase.GameWon);
        }
        else if (Court.IsBallLost)
        {
            Lives--;

            if (Lives == 0)
            {
                Enter(MatchPhase.GameLost);
                return;
            }

            Court.PutBallOnPaddle();
            Enter(MatchPhase.ReadyToLaunch);
        }
    }

    /// <summary>Starts the next level, or a new game when this one is over.</summary>
    private void GoOn()
    {
        if (Phase == MatchPhase.LevelWon)
        {
            LevelIndex++;
        }
        else
        {
            LevelIndex = 0;
            Score = 0;
            Lives = rules.Lives;
        }

        Court = new Court(Level, rules, paddle);
        Enter(MatchPhase.ReadyToLaunch);
    }

    private void Enter(MatchPhase phase)
    {
        Phase = phase;
        secondsInPhase = 0f;
    }
}
