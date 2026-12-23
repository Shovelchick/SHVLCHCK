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

/// <summary>A whole game with its levels, lives and score. It needs no window, and never draws. It ends with
/// <see cref="MatchPhase.GameWon"/> or <see cref="MatchPhase.GameLost"/>, and the menus start a new one.</summary>
internal sealed class Match
{
    private readonly IReadOnlyList<Level> levels;
    private readonly RulesFile rules;
    private readonly Field playingField;
    private readonly Paddle paddle;
    private readonly List<MatchEvent> events = [];
    private float secondsInPhase;

    public Match(IReadOnlyList<Level> levels, RulesFile rules, Field playingField)
    {
        this.levels = levels;
        this.rules = rules;
        this.playingField = playingField;
        paddle = new Paddle(playingField, rules);
        Lives = rules.Lives;
        Court = new Court(levels[0], rules, playingField, paddle);
    }

    public MatchPhase Phase { get; private set; }

    public int Score { get; private set; }

    /// <summary>How many balls are left, with the one that is being played.</summary>
    public int Lives { get; private set; }

    /// <summary>The place of the level in the list, starting at 0.</summary>
    public int LevelIndex { get; private set; }

    public int LevelCount => levels.Count;

    public Level Level => levels[LevelIndex];

    /// <summary>What happened during the last step.</summary>
    public IReadOnlyList<MatchEvent> Events => events;

    public Court Court { get; private set; }

    /// <summary>Plays one step.</summary>
    public void Step(PlayerMove move, float seconds)
    {
        secondsInPhase += seconds;
        events.Clear();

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
                events.AddRange(Court.Events);
                CheckEndOfPlay();
                break;

            default:
                // The ball stays where it is while the picture shows the result.
                paddle.Step(move, seconds);
                Court.Ball.BeginStep();

                if (Phase == MatchPhase.LevelWon && move.IsLaunchPressed && secondsInPhase >= rules.SecondsBeforeGoingOn)
                {
                    StartNextLevel();
                }

                break;
        }
    }

    private void CheckEndOfPlay()
    {
        if (Court.BricksLeft == 0)
        {
            bool isLastLevel = LevelIndex + 1 == levels.Count;
            Enter(isLastLevel ? MatchPhase.GameWon : MatchPhase.LevelWon);
            AddEvent(isLastLevel ? MatchEventKind.GameWon : MatchEventKind.LevelWon);
        }
        else if (Court.IsBallLost)
        {
            Lives--;

            if (Lives == 0)
            {
                Enter(MatchPhase.GameLost);
                AddEvent(MatchEventKind.GameLost);
                return;
            }

            AddEvent(MatchEventKind.BallLost);
            Court.PutBallOnPaddle();
            Enter(MatchPhase.ReadyToLaunch);
        }
    }

    private void StartNextLevel()
    {
        LevelIndex++;
        Court = new Court(Level, rules, playingField, paddle);
        Enter(MatchPhase.ReadyToLaunch);
    }

    private void AddEvent(MatchEventKind kind)
    {
        events.Add(new MatchEvent(kind, Court.Ball.Position.X));
    }

    private void Enter(MatchPhase phase)
    {
        Phase = phase;
        secondsInPhase = 0f;
    }
}
