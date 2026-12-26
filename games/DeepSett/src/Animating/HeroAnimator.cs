using System.Numerics;
using Shvlchck.Animation;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.Games.DeepSett.Animating;

/// <summary>
/// Decides which picture of the hero shows. It only watches how she walks and what she does, so no animation can delay the controls.
/// </summary>
/// <remarks>
/// While she goes, the pictures follow the distance and not the time. A foot on the ground then stays where it is at every speed,
/// also while she speeds up, slows down or slides along a wall.<br/>
/// The pictures of a swing and a roll follow the rules, whatever times the data files give them. So the streak of the blade shows
/// exactly while the blade hits.
/// </remarks>
internal sealed class HeroAnimator
{
    /// <summary>A shorter way than this in one step is not a way, in tiles.</summary>
    private const float SmallestWay = 0.0005f;

    /// <summary>Somebody who turns to the other side stands for one step in between, but does not stop there.</summary>
    private const int StepsUntilRest = 2;

    private readonly HeroAnimations animations;
    private readonly HeroFile rules;
    private readonly float sidesPerStep;

    /// <summary>The two sheets have a player each.</summary>
    private readonly AnimationPlayer moving;
    private readonly AnimationPlayer acting;

    /// <summary>Whether an action shows. Its last pictures go on after the action is over, until she goes somewhere.</summary>
    private bool isActing;

    /// <summary>The number of the action that showed last.</summary>
    private int actionNumber;

    private SeenSide wantedSide;

    /// <summary>How far around she has turned, where every side is 1 long.</summary>
    private float turnedTo;

    private int stepsWithoutWay;

    /// <param name="animations">Her animations.</param>
    /// <param name="rules">When she shows which movement.</param>
    /// <param name="facing">The side that she stands to at first.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public HeroAnimator(HeroAnimations animations, HeroFile rules, Facing facing, int stepsPerSecond)
    {
        const float HalfWayAround = SeenSide.Count / 2f;
        this.animations = animations;
        this.rules = rules;
        sidesPerStep = HalfWayAround / (rules.SecondsToTurnAround * stepsPerSecond);
        wantedSide = SeenSide.From(facing);
        turnedTo = wantedSide.Index;
        moving = new AnimationPlayer(animations.Moving, animations.GetName(HeroMotion.Stand, wantedSide), stepsPerSecond);
        acting = new AnimationPlayer(animations.Actions, animations.GetName(HeroMotion.Swing, wantedSide), stepsPerSecond);
        moving.Step();
    }

    /// <summary>Gets the player that shows now, which knows the picture.</summary>
    public AnimationPlayer Player => isActing ? acting : moving;

    /// <summary>Gets the movement that shows, and its side.</summary>
    public SeenMotion Shown => animations.Find(Player.Animation.Name);

    /// <summary>Follows a step of the hero.</summary>
    /// <param name="walker">Where she went.</param>
    /// <param name="moment">What she did.</param>
    public void Step(Walker walker, in ActionMoment moment)
    {
        if (moment.Action != HeroAction.Walk)
        {
            ShowAction(moment, SeenSide.From(walker.Facing));
            return;
        }

        Vector2 way = walker.Feet - walker.PreviousFeet;
        Vector2 goingTo = FindGoingTo(walker.WantedVelocity, way);

        if (isActing && goingTo == Vector2.Zero)
        {
            ShowNextOfAction();
        }

        if (isActing && goingTo == Vector2.Zero && !acting.HasEnded)
        {
            return;
        }

        isActing = false;
        stepsWithoutWay = IsShort(way.X) && IsShort(way.Y) ? stepsWithoutWay + 1 : 0;
        wantedSide = goingTo == Vector2.Zero ? SeenSide.From(walker.Facing) : SeenSide.From(goingTo, wantedSide);
        TurnToWantedSide();
        Player.Step(way.Length());

        if (goingTo != Vector2.Zero)
        {
            GoOn(goingTo.Length());
        }
        else if (stepsWithoutWay >= StepsUntilRest)
        {
            ComeToRest();
        }

        ShowSide();
    }

    private void ShowAction(in ActionMoment moment, SeenSide side)
    {
        string name = animations.GetName(HeroMotion.Of(moment.Action), side);

        if (!isActing || moment.Number != actionNumber)
        {
            isActing = true;
            actionNumber = moment.Number;
            acting.Play(name);

            // Afterward she goes on from standing, to the side to which she looks now.
            wantedSide = side;
            turnedTo = side.Index;
            moving.Play(animations.GetName(HeroMotion.Stand, side));
            moving.Step();
        }

        if (FindFrame(moment, acting.Animation) is int frame)
        {
            acting.Play(name, frame);
            acting.Step();
        }
        else
        {
            ShowNextOfAction();
        }
    }

    /// <summary>Goes on with the pictures at their own speed. The streak of a blade that no longer hits is left out.</summary>
    private void ShowNextOfAction()
    {
        if (acting.Animation.FindFrame(HeroMotion.SwingOverMoment) is int swingOver && acting.Frame < swingOver)
        {
            acting.Play(acting.Animation.Name, swingOver);
        }

        acting.Step();
    }

    /// <summary>Finds the picture that belongs to a moment of the rules, or null when the pictures go on at their own speed.</summary>
    private static int? FindFrame(ActionMoment moment, SpriteAnimation animation)
    {
        return moment switch
        {
            { Action: HeroAction.Swing, Part: ActionPart.Before } => FindBetween(null, HeroMotion.SwingMoment),
            { Action: HeroAction.Swing, Part: ActionPart.Main } => FindBetween(HeroMotion.SwingMoment, HeroMotion.SwingOverMoment),
            { Action: HeroAction.Roll } => FindBetween(null, HeroMotion.FootDownMoment),
            _ => null,
        };

        int? FindBetween(string? firstMoment, string endMoment)
        {
            int first = firstMoment is null ? 0 : animation.FindFrame(firstMoment) ?? 0;
            int end = animation.FindFrame(endMoment) ?? animation.FrameCount;
            return first + (int)((end - first) * moment.Progress);
        }
    }

    private static bool IsShort(float way)
    {
        return MathF.Abs(way) < SmallestWay;
    }

    /// <summary>Finds where she really goes and how fast. Along a wall that is only a part of where the player steers.</summary>
    private static Vector2 FindGoingTo(Vector2 wanted, Vector2 way)
    {
        bool goesSideways = !IsShort(way.X);
        bool goesUpOrDown = !IsShort(way.Y);

        if (!goesSideways && !goesUpOrDown)
        {
            return Vector2.Zero;
        }

        // Somebody who steers only one way, but is led around a corner, still looks where the player steers.
        bool isLedSideways = wanted.X == 0f || wanted.Y == 0f;
        return isLedSideways ? wanted : new Vector2(goesSideways ? wanted.X : 0f, goesUpOrDown ? wanted.Y : 0f);
    }

    private void TurnToWantedSide()
    {
        const float HalfWayAround = SeenSide.Count / 2f;
        const float SmallestDifference = 0.01f;
        float left = wantedSide.Index - turnedTo;
        left -= MathF.Floor((left + HalfWayAround) / SeenSide.Count) * SeenSide.Count;

        // Exactly to the other side, both ways are as long. She then turns toward the viewer, who sees her face.
        if (left < SmallestDifference - HalfWayAround && turnedTo > HalfWayAround)
        {
            left = HalfWayAround;
        }

        turnedTo += Math.Clamp(left, -sidesPerStep, sidesPerStep);
        turnedTo -= MathF.Floor(turnedTo / SeenSide.Count) * SeenSide.Count;
    }

    private void GoOn(float speed)
    {
        (string motion, _) = Shown;
        Gait? current = FindGait(motion);
        Gait wanted = speed >= (current == HeroMotion.Run ? rules.WalksBelow : rules.RunsFrom) ? HeroMotion.Run : HeroMotion.Walk;

        if (current is null)
        {
            int stop = wanted.FindStop(motion);
            bool hasHardlyStopped = stop >= 0 && Player.Frame < rules.PicturesToResume;

            if (hasHardlyStopped)
            {
                PlayAt(wanted, (float)stop / wanted.Stops.Count);
            }
            else
            {
                Play(wanted.Start);
            }
        }
        else if (current != wanted && motion == current.Start)
        {
            ChangeStart(wanted);
        }
        else if (current != wanted)
        {
            PlayAt(wanted, FindPlaceInRound(current, motion));
        }
    }

    private void ComeToRest()
    {
        (string motion, SeenSide side) = Shown;

        if (FindGait(motion) is Gait gait)
        {
            bool hasHardlyStarted = motion == gait.Start && Player.Frame < rules.PicturesToResume;
            int stop = (int)MathF.Round(FindPlaceInRound(gait, motion) * gait.Stops.Count) % gait.Stops.Count;
            Play(hasHardlyStarted ? HeroMotion.Stand : gait.Stops[stop]);
        }
        else if (motion == HeroMotion.Stand && side != wantedSide)
        {
            Play(HeroMotion.Turn);
        }
    }

    private static Gait? FindGait(string motion)
    {
        return motion == HeroMotion.Run.Name || motion == HeroMotion.Run.Start ? HeroMotion.Run
            : motion == HeroMotion.Walk.Name || motion == HeroMotion.Walk.Start ? HeroMotion.Walk
            : null;
    }

    /// <summary>Goes on in the other movement from standing, as far as she has come. A stick needs a moment until it is pushed all the way.</summary>
    private void ChangeStart(Gait gait)
    {
        SpriteAnimation start = animations.Moving[animations.GetName(gait.Start, wantedSide)];
        float unitsSoFar = Player.Frame / Player.Animation.FramesPerUnit!.Value;
        Play(gait.Start, Math.Min((int)MathF.Round(unitsSoFar * start.FramesPerUnit!.Value), start.FrameCount - 1));
    }

    /// <summary>Finds which part of a round of two steps is over, from 0 to 1.</summary>
    private float FindPlaceInRound(Gait gait, string motion)
    {
        const float EndOfStart = 0.5f;
        float framesInRound = animations.Moving[animations.GetName(gait.Name, wantedSide)].FrameCount;

        // The movement from standing leads into the middle of a round.
        return motion == gait.Start
            ? MathF.Max(EndOfStart - ((Player.Animation.FrameCount - Player.Frame) / framesInRound), 0f)
            : Player.Frame / framesInRound;
    }

    private void PlayAt(Gait gait, float placeInRound)
    {
        int frames = animations.Moving[animations.GetName(gait.Name, wantedSide)].FrameCount;
        Play(gait.Name, (int)MathF.Round(placeInRound * frames) % frames);
    }

    private void Play(string motion, int frame = 0)
    {
        Player.Play(animations.GetName(motion, SeenSide.At(turnedTo), frame), frame);

        // The step that led here is over, so its picture shows at once.
        Player.Step();
    }

    /// <summary>Goes on with the same movement as it is seen from the side to which she has turned.</summary>
    private void ShowSide()
    {
        Player.ContinueAs(animations.GetName(Shown.Motion, SeenSide.At(turnedTo), Player.Frame));
    }
}
