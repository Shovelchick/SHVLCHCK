using System.Numerics;

namespace Shvlchck.Games.Spadework.Scrolling;

/// <summary>Decides which part of a level the picture shows while a character moves through it.</summary>
/// <remarks>
/// It knows nothing about the character except where the feet are and whether they are on the ground. The lower left corner of the
/// level is at 0, and Y points up.
/// </remarks>
internal sealed class ScrollingCamera
{
    private readonly ScrollingCameraSettings settings;
    private readonly Vector2 levelSize;
    private readonly SmoothedValue lookAhead;
    private readonly SmoothedValue centerX;
    private readonly SmoothedValue centerY;

    private Vector2 previousCenter;

    /// <summary>The middle of the waiting area. The character pushes the area along.</summary>
    private float areaMiddle;

    /// <summary>The height of the ground that the view belongs to.</summary>
    private float groundHeight;

    /// <summary>To which side the character pushed the area last: -1 for left, 1 for right, and 0 before the first time.</summary>
    private int side;

    /// <param name="settings">How the view moves.</param>
    /// <param name="levelSize">The size of the level. Nothing outside of it is shown.</param>
    /// <param name="feet">Where the character is at first.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public ScrollingCamera(ScrollingCameraSettings settings, Vector2 levelSize, Vector2 feet, int stepsPerSecond)
    {
        this.settings = settings;
        this.levelSize = levelSize;
        lookAhead = new SmoothedValue(settings.LookAhead.SecondsBehind, stepsPerSecond);
        centerX = new SmoothedValue(settings.SecondsBehind, stepsPerSecond);
        centerY = new SmoothedValue(settings.SecondsBehindInHeight, stepsPerSecond);
        JumpTo(feet);
    }

    /// <summary>Gets the middle of the view after the last step.</summary>
    public Vector2 Center => new(centerX.Value, centerY.Value);

    /// <summary>Shows the character at once, such as after it started again somewhere else.</summary>
    public void JumpTo(Vector2 feet)
    {
        areaMiddle = feet.X;
        groundHeight = feet.Y;
        side = 0;
        lookAhead.JumpTo(0f);
        centerX.JumpTo(feet.X);
        centerY.JumpTo(feet.Y + settings.HeightAboveFeet);
        previousCenter = Center;
    }

    /// <summary>Follows the character for one step. Call it after the character has moved.</summary>
    /// <param name="feet">Where the character is.</param>
    /// <param name="isOnGround">Whether it stands on something.</param>
    /// <param name="viewSize">How much of the level the picture shows.</param>
    public void Step(Vector2 feet, bool isOnGround, Vector2 viewSize)
    {
        previousCenter = Center;
        PushAreaToTheSide(feet.X);
        ChangeGroundHeight(feet.Y, isOnGround);

        // The goal stays in the level too. Otherwise the view would start late when the character comes back from an edge.
        lookAhead.StepTo(side * settings.LookAhead.Tiles);
        Vector2 goal = KeepInLevel(
            new Vector2(areaMiddle + lookAhead.Value, groundHeight + settings.HeightAboveFeet), viewSize);

        centerX.StepTo(goal.X);
        centerY.StepTo(goal.Y);
        KeepVisible(centerX, feet.X, viewSize.X);
        KeepVisible(centerY, feet.Y, viewSize.Y);

        Vector2 center = KeepInLevel(Center, viewSize);
        centerX.KeepBetween(center.X, center.X);
        centerY.KeepBetween(center.Y, center.Y);
    }

    /// <summary>Gives the middle of the view for a picture between the last two steps.</summary>
    /// <param name="blend">How far the picture is between the two steps, from 0 to 1.</param>
    /// <param name="viewSize">How much of the level this picture shows. The window can have another size than during the step.</param>
    public Vector2 GetCenter(float blend, Vector2 viewSize)
    {
        return KeepInLevel(Vector2.Lerp(previousCenter, Center, blend), viewSize);
    }

    private void PushAreaToTheSide(float feetX)
    {
        float halfWidth = settings.WaitingArea.TilesWide / 2f;

        if (feetX > areaMiddle + halfWidth)
        {
            areaMiddle = feetX - halfWidth;
            side = 1;
        }
        else if (feetX < areaMiddle - halfWidth)
        {
            areaMiddle = feetX + halfWidth;
            side = -1;
        }
    }

    /// <summary>A jump leaves the height alone, and only ground at another height or a fall changes it.</summary>
    private void ChangeGroundHeight(float feetY, bool isOnGround)
    {
        groundHeight = isOnGround
            ? feetY
            : Math.Clamp(groundHeight, feetY - settings.WaitingArea.TilesUp, feetY + settings.WaitingArea.TilesDown);
    }

    private void KeepVisible(SmoothedValue center, float feet, float viewLength)
    {
        // In a picture that is too small for the space on both sides, the feet are in the middle.
        float reach = Math.Max(0f, (viewLength / 2f) - settings.EdgeSpace);
        center.KeepBetween(feet - reach, feet + reach);
    }

    private Vector2 KeepInLevel(Vector2 center, Vector2 viewSize)
    {
        Vector2 halfView = viewSize / 2f;

        // A level that is narrower than the view is in its middle. A lower one stands at the bottom, because it has a ground there.
        float x = viewSize.X >= levelSize.X ? levelSize.X / 2f : Math.Clamp(center.X, halfView.X, levelSize.X - halfView.X);
        float y = viewSize.Y >= levelSize.Y ? halfView.Y : Math.Clamp(center.Y, halfView.Y, levelSize.Y - halfView.Y);
        return new Vector2(x, y);
    }
}
