using System.Numerics;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework.Platforming;

/// <summary>Someone who runs and jumps through a tile map, seen from the side.</summary>
internal sealed class PlatformerCharacter
{
    private readonly CharacterFeel feel;
    private readonly TileBox box;
    private readonly JumpCurve jumpCurve;
    private readonly float stepSeconds;
    private readonly int stepsToJumpAfterEdge;
    private readonly int stepsToJumpBeforeLanding;

    private float speedRight;
    private float speedUp;

    /// <summary>How many steps ago the character walked off an edge, or null when no jump can follow from that.</summary>
    private int? stepsSinceEdge;

    /// <summary>How many steps ago the player pressed the button for a jump that has not happened yet, or null.</summary>
    private int? stepsSinceJumpPress;

    private bool isFirstStepOfJump;
    private bool isJumpCutShort;

    /// <summary>Whether something threw the character up, so the jump button does not change how high it gets.</summary>
    private bool isThrown;

    /// <param name="map">The map.</param>
    /// <param name="feel">How the character moves. <see cref="FindMistake"/> must have found nothing wrong with it.</param>
    /// <param name="feet">Where the feet are, in tiles from the lower left corner of the map. There must be room.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    /// <param name="movingLedges">Ledges that move and carry the character, or null for none. Move them before each step.</param>
    public PlatformerCharacter(
        TileMap map, CharacterFeel feel, Vector2 feet, int stepsPerSecond, IReadOnlyList<MovingLedge>? movingLedges = null)
    {
        this.feel = feel;
        stepSeconds = 1f / stepsPerSecond;
        box = new TileBox(map, feel.Size.TilesWide, feel.Size.TilesHigh, feet, movingLedges);
        jumpCurve = new JumpCurve(feel.Jump, stepSeconds);
        stepsToJumpAfterEdge = CountSteps(feel.Helps.SecondsToJumpAfterEdge, stepsPerSecond);
        stepsToJumpBeforeLanding = CountSteps(feel.Helps.SecondsToJumpBeforeLanding, stepsPerSecond);
        PreviousFeet = Feet;
        IsOnGround = box.IsOnGround;
    }

    /// <summary>Gets the middle of the box's lower side, in tiles from the lower left corner of the map.</summary>
    public Vector2 Feet => box.BottomCenter;

    /// <summary>Gets where the feet were before the last step, for smooth drawing.</summary>
    public Vector2 PreviousFeet { get; private set; }

    /// <summary>Gets the speed in tiles per second. On a slope it is the speed to the side, and Y is 0.</summary>
    public Vector2 Speed => new(speedRight, speedUp);

    public bool IsOnGround { get; private set; }

    public bool FacesRight { get; private set; } = true;

    /// <summary>Gets how far the last step went to the side, in tiles, without the way that a moving ledge carried the character.</summary>
    public float WalkedDistance { get; private set; }

    /// <summary>Gets whether a jump began in the last step.</summary>
    public bool HasJumped { get; private set; }

    /// <summary>Gets whether the character went from the air to the ground in the last step.</summary>
    public bool HasLanded { get; private set; }

    /// <summary>Finds values that do not fit together.</summary>
    /// <param name="feel">The values.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    /// <returns>What is wrong and how to correct it, or null.</returns>
    public static string? FindMistake(CharacterFeel feel, int stepsPerSecond)
    {
        return JumpCurve.FindMistake(feel.Jump, 1f / stepsPerSecond);
    }

    public void Step(CharacterInput input)
    {
        PreviousFeet = Feet;
        HasJumped = false;
        HasLanded = false;
        FollowMovingLedges();

        stepsSinceJumpPress = input.IsJumpPressed ? 0 : CountOn(stepsSinceJumpPress, stepsToJumpBeforeLanding);
        stepsSinceEdge = IsOnGround ? null : CountOn(stepsSinceEdge, stepsToJumpAfterEdge);

        if (stepsSinceJumpPress is not null)
        {
            TryToJumpOrDrop(wantsToDrop: input.Down >= feel.Jump.DownToDrop);
        }

        Run(input.Direction);

        if (IsOnGround)
        {
            NoticeEdge();
        }
        else
        {
            RiseOrFall(input.IsJumpHeld);
        }
    }

    /// <summary>Throws the character up and to the side, whatever it was doing.</summary>
    /// <param name="tilesHigh">How high the feet get, in tiles.</param>
    /// <param name="speedToTheRight">The speed to the side, in tiles per second. To the left it is below 0.</param>
    /// <param name="canBeCutShort">Whether letting go of the jump button ends the way up early, as in a jump.</param>
    public void Throw(float tilesHigh, float speedToTheRight, bool canBeCutShort = false)
    {
        IsOnGround = false;
        stepsSinceEdge = null;
        stepsSinceJumpPress = null;
        speedRight = speedToTheRight;
        speedUp = jumpCurve.GetSpeedForHeight(tilesHigh);
        isThrown = !canBeCutShort;
        isFirstStepOfJump = false;
        isJumpCutShort = false;
    }

    /// <summary>Moves the character a little to the side, without a change of its speed. A wall stops it as always.</summary>
    /// <param name="distance">How far, in tiles. To the left it is below 0.</param>
    public void Shift(float distance)
    {
        box.MoveSideways(distance, staysOnGround: IsOnGround);
    }

    private static int CountSteps(float seconds, int stepsPerSecond)
    {
        return (int)MathF.Round(seconds * stepsPerSecond);
    }

    /// <summary>Counts one more step, and forgets what happened too long ago.</summary>
    private static int? CountOn(int? steps, int most)
    {
        return steps < most ? steps + 1 : null;
    }

    /// <summary>The ledges have moved already, so this comes before everything that the character does.</summary>
    private void FollowMovingLedges()
    {
        if (IsOnGround)
        {
            box.RideMovingLedge();
        }

        if (speedUp <= 0f)
        {
            box.LiftOntoMovingLedge();
        }
    }

    private void TryToJumpOrDrop(bool wantsToDrop)
    {
        if (IsOnGround && wantsToDrop && box.TryDropThroughLedge())
        {
            IsOnGround = false;
            stepsSinceJumpPress = null;
        }
        else if (IsOnGround || stepsSinceEdge is not null)
        {
            IsOnGround = false;
            stepsSinceJumpPress = null;
            stepsSinceEdge = null;
            HasJumped = true;
            speedUp = jumpCurve.StartSpeed;
            isFirstStepOfJump = true;
            isJumpCutShort = false;
            isThrown = false;
        }
    }

    private void Run(float direction)
    {
        if (direction != 0f)
        {
            FacesRight = direction > 0f;
        }

        float nextSpeed = GetNextSpeed(direction * feel.Run.TilesPerSecond);
        float distance = (speedRight + nextSpeed) / 2f * stepSeconds;
        float startX = Feet.X;
        speedRight = box.MoveSideways(distance, staysOnGround: IsOnGround) ? nextSpeed : 0f;
        WalkedDistance = Feet.X - startX;
    }

    private float GetNextSpeed(float wantedSpeed)
    {
        SpeedChange change = IsOnGround ? feel.Run.OnGround : feel.Run.InAir;

        if (speedRight * wantedSpeed < 0f)
        {
            return Approach(speedRight, 0f, change.SecondsToTurn);
        }

        bool isSpeedingUp = Math.Abs(wantedSpeed) > Math.Abs(speedRight);
        return Approach(speedRight, wantedSpeed, isSpeedingUp ? change.SecondsToFullSpeed : change.SecondsToStop);
    }

    /// <param name="speed">The speed now.</param>
    /// <param name="wantedSpeed">The speed to get closer to.</param>
    /// <param name="secondsForFullSpeed">How long it takes to change the speed by the full speed.</param>
    private float Approach(float speed, float wantedSpeed, float secondsForFullSpeed)
    {
        // Without any time, this is infinite, and the wanted speed is reached at once.
        float mostChange = feel.Run.TilesPerSecond / secondsForFullSpeed * stepSeconds;
        float change = wantedSpeed - speed;
        return Math.Abs(change) <= mostChange ? wantedSpeed : speed + (Math.Sign(change) * mostChange);
    }

    private void NoticeEdge()
    {
        if (!box.IsOnGround)
        {
            IsOnGround = false;
            stepsSinceEdge = 0;
        }
    }

    private void RiseOrFall(bool isJumpHeld)
    {
        // A jump that was pressed before landing can begin after the button was let go. It still counts as a tap.
        isJumpCutShort |= !isJumpHeld && !isFirstStepOfJump && !isThrown;
        isFirstStepOfJump = false;

        JumpStep step = jumpCurve.Advance(speedUp, isJumpCutShort);

        if (!box.MoveUp(step.Rise, feel.Helps.CornerNudgeTiles, Math.Sign(speedRight)))
        {
            speedUp = 0f;
            return;
        }

        speedUp = step.SpeedUp;

        if (!box.MoveDown(step.Fall))
        {
            speedUp = 0f;
            IsOnGround = true;
            HasLanded = true;
        }
    }
}
