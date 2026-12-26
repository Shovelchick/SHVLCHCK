using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>Turns the seconds of the data files into steps of the game.</summary>
/// <param name="StepsPerSecond">How many steps make one second.</param>
internal readonly record struct StepTimes(int StepsPerSecond)
{
    /// <summary>Gives the nearest number of whole steps.</summary>
    public int Count(float seconds)
    {
        return (int)MathF.Round(seconds * StepsPerSecond);
    }

    /// <summary>Gives the nearest number of whole steps, for something that takes at least one.</summary>
    public int CountAtLeastOne(float seconds)
    {
        return Math.Max(1, Count(seconds));
    }

    /// <summary>Picks a time from a range.</summary>
    public int Pick(SecondsRange range, RandomNumbers random)
    {
        return random.NextInteger(Count(range.Least), Count(range.Most));
    }
}
