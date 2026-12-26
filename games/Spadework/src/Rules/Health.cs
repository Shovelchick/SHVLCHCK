namespace Shvlchck.Games.Spadework.Rules;

/// <summary>How many hits the hero can still take, and whether something can hurt her now.</summary>
/// <param name="rules">How many hits, and how long the times are.</param>
/// <param name="stepsPerSecond">How many steps make one second.</param>
internal sealed class Health(HitRules rules, int stepsPerSecond)
{
    private int stepsWithoutControlLeft;

    /// <summary>Gets how many hits she can take before she goes back to the checkpoint.</summary>
    public int HitsLeft { get; private set; } = rules.MostHits;

    /// <summary>Gets how many hits she took in the whole level.</summary>
    public int HitCount { get; private set; }

    /// <summary>Gets for how many steps nothing can hurt her.</summary>
    public int SafeStepsLeft { get; private set; }

    public bool IsSafe => SafeStepsLeft > 0;

    /// <summary>Gets whether the player cannot steer her.</summary>
    public bool IsWithoutControl => stepsWithoutControlLeft > 0;

    /// <summary>Lets the times go on by one step.</summary>
    public void Step()
    {
        SafeStepsLeft = Math.Max(0, SafeStepsLeft - 1);
        stepsWithoutControlLeft = Math.Max(0, stepsWithoutControlLeft - 1);
    }

    /// <summary>Takes a hit. Do not call it while she is safe.</summary>
    /// <returns>Whether it was the last one.</returns>
    public bool TakeHit()
    {
        HitCount++;
        HitsLeft--;
        SafeStepsLeft = CountSteps(rules.SecondsSafe);
        stepsWithoutControlLeft = CountSteps(rules.SecondsWithoutControl);
        return HitsLeft <= 0;
    }

    /// <summary>Makes her as healthy as at the start, after she went back to a checkpoint.</summary>
    public void Restore()
    {
        HitsLeft = rules.MostHits;
        SafeStepsLeft = CountSteps(rules.SecondsSafe);
        stepsWithoutControlLeft = 0;
    }

    private int CountSteps(float seconds)
    {
        return (int)MathF.Round(seconds * stepsPerSecond);
    }
}
