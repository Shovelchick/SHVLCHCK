namespace Shvlchck.Games.DeepSett.Animating;

/// <summary>Turns a picture around smoothly, over the sides between two others.</summary>
/// <param name="side">The side that shows at first.</param>
/// <param name="secondsToTurnAround">How long it takes to turn to the other side.</param>
/// <param name="stepsPerSecond">How many steps make one second.</param>
internal sealed class SideTurn(SeenSide side, float secondsToTurnAround, int stepsPerSecond)
{
    private const float HalfWayAround = SeenSide.Count / 2f;

    private readonly float sidesPerStep = HalfWayAround / (secondsToTurnAround * stepsPerSecond);

    /// <summary>How far around it has turned, where every side is 1 long.</summary>
    private float turnedTo = side.Index;

    /// <summary>Gets the side where the turn ends.</summary>
    public SeenSide Wanted { get; private set; } = side;

    /// <summary>Gets the side that shows now.</summary>
    public SeenSide Shown => SeenSide.At(turnedTo);

    /// <summary>Shows a side at once.</summary>
    public void JumpTo(SeenSide other)
    {
        Wanted = other;
        turnedTo = other.Index;
    }

    /// <summary>Turns for one step.</summary>
    /// <param name="wanted">Where to turn. It can be another side in each step.</param>
    public void StepTo(SeenSide wanted)
    {
        const float SmallestDifference = 0.01f;
        Wanted = wanted;
        float left = wanted.Index - turnedTo;
        left -= MathF.Floor((left + HalfWayAround) / SeenSide.Count) * SeenSide.Count;

        // Exactly to the other side, both ways are as long. It then turns toward the viewer, who sees the face.
        if (left < SmallestDifference - HalfWayAround && turnedTo > HalfWayAround)
        {
            left = HalfWayAround;
        }

        turnedTo += Math.Clamp(left, -sidesPerStep, sidesPerStep);
        turnedTo -= MathF.Floor(turnedTo / SeenSide.Count) * SeenSide.Count;
    }
}
