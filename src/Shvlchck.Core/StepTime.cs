namespace Shvlchck.Core;

/// <summary>Says which simulation step is running and how much game time has passed.</summary>
/// <remarks>
/// Use this instead of the system clock. Every step covers the same amount of time, so a game that uses only this
/// gives the same result each time it is run with the same input.
/// </remarks>
/// <param name="StepNumber">The number of steps that ran before this one. The first step is 0.</param>
/// <param name="StepsPerSecond">How many steps make one second of game time.</param>
public readonly record struct StepTime(long StepNumber, int StepsPerSecond)
{
    /// <summary>Gets the length of one step, in seconds. Multiply a speed per second by this to move one step.</summary>
    public float StepSeconds => 1f / StepsPerSecond;

    /// <summary>Gets the game time that passed before this step, in seconds.</summary>
    public double TotalSeconds => (double)StepNumber / StepsPerSecond;
}
