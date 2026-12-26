using System.Numerics;
using Shvlchck.Games.Spadework.Animation;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.Rules;

namespace Shvlchck.Games.Spadework.Hero;

/// <summary>Chooses the animation that fits what the hero does.</summary>
/// <remarks>It only watches the character and never changes it, so no animation can delay what the player does.</remarks>
internal sealed class HeroAnimator
{
    /// <summary>She turns around by way of standing still for a moment, so only more steps than this mean that something stops her.</summary>
    private const int StepsUntilBlocked = 3;

    private readonly AnimationSet animations;
    private readonly HeroRules rules;
    private readonly int stepsPerSecond;
    private readonly int stepsBeforeFalling;

    private PlatformerCharacter character;
    private bool wasOnGround;
    private bool facedRight;
    private Vector2 previousSpeed;
    private int stepsInAir;
    private int stepsWithoutMoving;

    /// <param name="animations">The animations. <see cref="HeroAnimation.FindMistake"/> must have found nothing wrong with them.</param>
    /// <param name="rules">When to show which one.</param>
    /// <param name="character">Whom to watch.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public HeroAnimator(AnimationSet animations, HeroRules rules, PlatformerCharacter character, int stepsPerSecond)
    {
        this.animations = animations;
        this.rules = rules;
        this.stepsPerSecond = stepsPerSecond;
        this.character = character;
        stepsBeforeFalling = (int)MathF.Round(rules.SecondsBeforeFalling * stepsPerSecond);
        Player = new AnimationPlayer(animations, HeroAnimation.Stand, stepsPerSecond);
        Remember();
    }

    /// <summary>Gets what plays the animation.</summary>
    public AnimationPlayer Player { get; private set; }

    /// <summary>Goes on by one step, after the character did.</summary>
    /// <param name="newCharacter">Whom to watch. After a fall out of the room it is another one, who begins by standing.</param>
    /// <param name="direction">Where the player wants to run, from -1 to 1.</param>
    /// <param name="startedAction">What she began in this step apart from moving.</param>
    /// <param name="isHeld">Whether the player cannot steer her now, so what she began goes on.</param>
    public void Step(
        PlatformerCharacter newCharacter, float direction, HeroAction startedAction = HeroAction.None, bool isHeld = false)
    {
        if (character != newCharacter)
        {
            character = newCharacter;
            Player = new AnimationPlayer(animations, HeroAnimation.Stand, stepsPerSecond);
            Remember();
        }

        stepsInAir = character.IsOnGround ? 0 : stepsInAir + 1;
        stepsWithoutMoving = Math.Abs(character.Speed.X) < rules.StandsBelowTilesPerSecond ? stepsWithoutMoving + 1 : 0;

        if (startedAction != HeroAction.None)
        {
            Player.Play(GetAnimation(startedAction));
        }
        else if (!isHeld)
        {
            // Until she can run again, the blow of the shovel or being thrown back goes on.
            Choose(direction);
        }

        Player.Step(character.WalkedDistance);
        Remember();
    }

    private static string GetAnimation(HeroAction action)
    {
        return action switch
        {
            HeroAction.DigInFront => HeroAnimation.DigInFront,
            HeroAction.DigBelow => HeroAnimation.DigBelow,
            HeroAction.Hurt => HeroAnimation.Hurt,
            _ => throw new ArgumentOutOfRangeException(nameof(action), action, "It has no animation."),
        };
    }

    private bool HasTurned => character.FacesRight != facedRight;

    private void Remember()
    {
        wasOnGround = character.IsOnGround;
        facedRight = character.FacesRight;
        previousSpeed = character.Speed;
    }

    private bool IsPlaying(params ReadOnlySpan<string> names)
    {
        return names.Contains(Player.Animation.Name);
    }

    private void Choose(float direction)
    {
        if (character.IsOnGround)
        {
            ChooseOnGround(direction);
        }
        else
        {
            ChooseInAir();
        }
    }

    private void ChooseOnGround(float direction)
    {
        bool wantsToMove = direction != 0f && stepsWithoutMoving < StepsUntilBlocked;

        if (!wasOnGround && IsInAirAnimation())
        {
            Land(wantsToMove);
        }
        else if (HasTurned)
        {
            bool isFast = Math.Abs(previousSpeed.X) >= rules.BrakesFromTilesPerSecond;
            TurnAround(isFast ? HeroAnimation.TurnWhileRunning : HeroAnimation.TurnToRun);
        }
        else if (wantsToMove)
        {
            Move(Math.Abs(direction));
        }
        else
        {
            Rest();
        }
    }

    private void ChooseInAir()
    {
        bool hasJumped = character.Speed.Y > 0f && previousSpeed.Y <= 0f;

        if (hasJumped)
        {
            Player.Play(LeadsWithNearFoot() ? HeroAnimation.TakeOffFromFarFoot : HeroAnimation.TakeOffFromNearFoot);
        }
        else if (HasTurned)
        {
            TurnAround(HeroAnimation.TurnInAir);
        }
        else if (!IsPlaying(HeroAnimation.TurnInAir))
        {
            FollowTheJump();
        }
    }

    private void FollowTheJump()
    {
        bool isPushedUp = IsPlaying(HeroAnimation.TakeOffFromNearFoot, HeroAnimation.TakeOffFromFarFoot, HeroAnimation.Rise);

        if (character.Speed.Y > rules.TopBelowTilesPerSecond)
        {
            if (!isPushedUp)
            {
                Player.Play(HeroAnimation.Rise);
            }
        }
        else if (isPushedUp)
        {
            Player.Play(HeroAnimation.Top);
        }
        else if (!IsInAirAnimation() && stepsInAir > stepsBeforeFalling)
        {
            Player.Play(HeroAnimation.StepOff);
        }
    }

    private bool IsInAirAnimation()
    {
        return IsPlaying(
            HeroAnimation.TakeOffFromNearFoot,
            HeroAnimation.TakeOffFromFarFoot,
            HeroAnimation.Rise,
            HeroAnimation.Top,
            HeroAnimation.StepOff,
            HeroAnimation.Fall,
            HeroAnimation.TurnInAir);
    }

    private void Land(bool wantsToMove)
    {
        string name = wantsToMove ? HeroAnimation.LandRunning : HeroAnimation.Land;
        bool isSoft = -previousSpeed.Y < rules.LandsHardFromTilesPerSecond;
        Player.Play(name, isSoft ? FindFrame(name, HeroMoment.Settling) : 0);
    }

    /// <summary>Begins to move, or goes on with it. What already leads to running or walking is not disturbed.</summary>
    /// <param name="strength">How far the stick is pushed.</param>
    private void Move(float strength)
    {
        bool isRunning = strength >= rules.RunsFromStrength;
        string gait = isRunning ? HeroAnimation.Run : HeroAnimation.Walk;

        if (IsPlaying(HeroAnimation.Run, HeroAnimation.Walk))
        {
            ChangeGait(gait);
        }
        else if (IsPlaying(HeroAnimation.Turn))
        {
            GoOnAtTheSameFrame(HeroAnimation.TurnToRun);
        }
        else if (IsPlaying(HeroAnimation.StopWithNearFoot, HeroAnimation.StopWithFarFoot) && !IsSettling())
        {
            // The braking foot is still in front, so she runs on over it.
            string foot = IsPlaying(HeroAnimation.StopWithNearFoot) ? HeroMoment.NearFootLeads : HeroMoment.FarFootLeads;
            Player.Play(gait, animations[gait].FindFrame(HeroMoment.FootDown, FindFrame(gait, foot)) ?? 0);
        }
        else if (!IsGettingIntoMotion())
        {
            Player.Play(isRunning ? HeroAnimation.Start : HeroAnimation.StartWalking);
        }
    }

    /// <summary>Comes to a stop, or goes on with it. What already leads to standing is not disturbed.</summary>
    private void Rest()
    {
        if (IsPlaying(HeroAnimation.TurnToRun, HeroAnimation.TurnWhileRunning))
        {
            GoOnAtTheSameFrame(HeroAnimation.Turn);
        }
        else if (IsPlaying(HeroAnimation.Run, HeroAnimation.Walk) || IsGettingIntoMotion())
        {
            // Only someone who was fast has to brake.
            bool isFast = IsPlaying(HeroAnimation.Run, HeroAnimation.LandRunning);
            string name = LeadsWithNearFoot() ? HeroAnimation.StopWithNearFoot : HeroAnimation.StopWithFarFoot;
            Player.Play(name, isFast ? 0 : FindFrame(name, HeroMoment.Settling));
        }
    }

    private bool IsGettingIntoMotion()
    {
        return IsPlaying(
            HeroAnimation.Start,
            HeroAnimation.StartWalking,
            HeroAnimation.LandRunning,
            HeroAnimation.TurnToRun,
            HeroAnimation.TurnWhileRunning);
    }

    private bool IsSettling()
    {
        return Player.Frame >= FindFrame(Player.Animation.Name, HeroMoment.Settling);
    }

    private bool LeadsWithNearFoot()
    {
        string? foot = Player.Animation.FindLastMoment(Player.Frame, HeroMoment.NearFootLeads, HeroMoment.FarFootLeads);
        return foot == HeroMoment.NearFootLeads;
    }

    /// <summary>Changes between walking and running with the same foot in the same place of its round.</summary>
    private void ChangeGait(string gait)
    {
        if (!IsPlaying(gait))
        {
            Player.Play(gait, Player.Frame * animations[gait].FrameCount / Player.Animation.FrameCount);
        }
    }

    /// <summary>All ways to turn around on the ground take the same time, so one can become another in the middle.</summary>
    private void GoOnAtTheSameFrame(string name)
    {
        Player.Play(name, Math.Min(Player.Frame, animations[name].FrameCount - 1));
    }

    private void TurnAround(string name)
    {
        bool isTurning = IsPlaying(HeroAnimation.Turn, HeroAnimation.TurnToRun, HeroAnimation.TurnWhileRunning, HeroAnimation.TurnInAir);
        Player.Play(name, isTurning ? FindFrameForTurningBack(animations[name]) : 0);
    }

    /// <summary>Finds the frame of the new turn that shows her from the same side as now, so that she does not jump around.</summary>
    private int FindFrameForTurningBack(SpriteAnimation newTurn)
    {
        int oldFront = FindFrame(Player.Animation.Name, HeroMoment.Front);
        int oldEnd = Player.Animation.FrameCount - 1;
        int newFront = FindFrame(newTurn.Name, HeroMoment.Front);
        int newEnd = newTurn.FrameCount - 1;

        // Before the front view she still shows the old side, which is the end of the new turn.
        return Player.Frame <= oldFront
            ? newEnd - ((newEnd - newFront) * Player.Frame / Math.Max(oldFront, 1))
            : newFront * (oldEnd - Player.Frame) / Math.Max(oldEnd - oldFront, 1);
    }

    private int FindFrame(string animation, string moment)
    {
        return animations[animation].FindFrame(moment) ?? 0;
    }
}
