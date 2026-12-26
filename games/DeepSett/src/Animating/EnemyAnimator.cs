using System.Numerics;
using Shvlchck.Animation;
using Shvlchck.Games.DeepSett.Fighting;

namespace Shvlchck.Games.DeepSett.Animating;

/// <summary>
/// Decides which picture of an enemy shows. It only watches. The pictures of a warning, a leap and a fall follow the rules, whatever times
/// the data files give them, so the last picture of a warning is always the one right before the attack.
/// </summary>
internal sealed class EnemyAnimator
{
    /// <summary>A shorter way than this in one step is not a way, in tiles.</summary>
    private const float SmallestWay = 0.0005f;

    /// <summary>Somebody who stops for less than this many steps goes on with the same stride.</summary>
    private const int StepsUntilStanding = 4;

    private readonly FigureAnimations animations;
    private readonly SideTurn turn;
    private int stepsWithoutWay = StepsUntilStanding;

    /// <param name="animations">The animations of its kind.</param>
    /// <param name="enemy">The enemy as it is at first.</param>
    /// <param name="secondsToTurnAround">How long its picture takes to turn to the other side.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public EnemyAnimator(FigureAnimations animations, Enemy enemy, float secondsToTurnAround, int stepsPerSecond)
    {
        this.animations = animations;
        turn = new SideTurn(SeenSide.From(enemy.Aim, new SeenSide(0)), secondsToTurnAround, stepsPerSecond);
        Player = new AnimationPlayer(animations.Sheet, animations.GetName(Motion, turn.Shown), stepsPerSecond);
        Player.Step();
    }

    /// <summary>Gets the player, which knows the picture that shows.</summary>
    public AnimationPlayer Player { get; }

    /// <summary>Gets the movement that shows.</summary>
    public string Motion { get; private set; } = FigureMotion.Stand;

    /// <summary>Follows a step of the enemy.</summary>
    public void Step(Enemy enemy)
    {
        float way = Vector2.Distance(enemy.Walker.PreviousFeet, enemy.Walker.Feet);
        stepsWithoutWay = way < SmallestWay ? stepsWithoutWay + 1 : 0;
        turn.StepTo(SeenSide.From(enemy.Aim, turn.Wanted));

        string motion = FindMotion(enemy.State);
        string name = animations.GetName(motion, turn.Shown);

        if (FindProgress(enemy) is float progress)
        {
            ShowProgress(name, progress);
        }
        else if (motion == Motion)
        {
            Player.ContinueAs(name);
        }
        else
        {
            Player.Play(name);
        }

        Motion = motion;
        Player.Step(way);
    }

    private string FindMotion(EnemyState state)
    {
        return state switch
        {
            EnemyState.Warning => FigureMotion.Warn,
            EnemyState.Attacking => FigureMotion.Attack,
            EnemyState.Resting => FigureMotion.Rest,
            EnemyState.Dazed => FigureMotion.Dazed,
            EnemyState.Beaten => FigureMotion.Beaten,
            _ => stepsWithoutWay < StepsUntilStanding ? FigureMotion.Walk : FigureMotion.Stand,
        };
    }

    /// <summary>Gives how much of what it does is over, or null when the pictures go on at their own speed.</summary>
    private static float? FindProgress(Enemy enemy)
    {
        return enemy.State switch
        {
            EnemyState.Warning => enemy.WarningProgress,
            EnemyState.Attacking => enemy.AttackProgress,
            EnemyState.Beaten => enemy.BeatenProgress,
            _ => null,
        };
    }

    private void ShowProgress(string name, float progress)
    {
        int frames = animations.Sheet[name].FrameCount;
        Player.Play(name, Math.Min((int)(progress * frames), frames - 1));
    }
}
