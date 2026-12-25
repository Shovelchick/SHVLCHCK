namespace Shvlchck.Games.Spadework;

/// <summary>A text for the person who changes the data files, on top of the room.</summary>
/// <param name="Text">What it says.</param>
/// <param name="IsMistake">Whether something has to be corrected. Then it stays.</param>
/// <param name="StepsLeft">How many more steps it is visible, unless it is a mistake.</param>
internal sealed record Notice(string Text, bool IsMistake, int StepsLeft = 0)
{
    /// <summary>Gives the notice as it is one step later, or null when its time is over.</summary>
    public Notice? Step()
    {
        if (IsMistake)
        {
            return this;
        }

        return StepsLeft > 1 ? this with { StepsLeft = StepsLeft - 1 } : null;
    }
}
