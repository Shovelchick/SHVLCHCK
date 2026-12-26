namespace Shvlchck.Games.Spadework.Scrolling;

/// <summary>A number that goes to a goal softly: it speeds up, slows down, and never swings past a goal that stands still.</summary>
/// <remarks>
/// It moves like a weight on a spring with exactly as much friction as it needs to not swing. The movement between two steps is
/// calculated and not guessed, so any number of steps per second gives the same movement.
/// </remarks>
internal sealed class SmoothedValue
{
    private readonly float stepSeconds;

    /// <summary>How strong the spring is. It is infinite when the value is always at its goal.</summary>
    private readonly float stiffness;

    /// <summary>How much of the distance and the speed friction leaves after one step.</summary>
    private readonly float partAfterStep;

    private float speed;

    /// <param name="secondsBehind">How far the value stays behind a goal that moves evenly. With 0 it is always at the goal.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public SmoothedValue(float secondsBehind, int stepsPerSecond)
    {
        stepSeconds = 1f / stepsPerSecond;
        stiffness = 2f / secondsBehind;
        partAfterStep = MathF.Exp(-stiffness * stepSeconds);
    }

    public float Value { get; private set; }

    /// <summary>Goes one step nearer to a goal.</summary>
    public void StepTo(float goal)
    {
        if (float.IsInfinity(stiffness))
        {
            Value = goal;
            return;
        }

        float distance = Value - goal;
        float push = (speed + (stiffness * distance)) * stepSeconds;
        Value = goal + ((distance + push) * partAfterStep);
        speed = (speed - (stiffness * push)) * partAfterStep;
    }

    /// <summary>Puts the value somewhere at once, where it stands still.</summary>
    public void JumpTo(float value)
    {
        Value = value;
        speed = 0f;
    }

    /// <summary>Moves the value into a range. It keeps its speed, so it goes on softly from there.</summary>
    public void KeepBetween(float least, float most)
    {
        Value = Math.Clamp(Value, least, most);
    }
}
