namespace Shvlchck.Games.DeepSett;

/// <summary>A short text for whoever changes the data files, in the place of the help.</summary>
/// <param name="Text">What it says.</param>
/// <param name="IsMistake">Whether something has to be corrected. Then it stays until the files are read again.</param>
/// <param name="StepsLeft">How many more steps it shows, unless it is a mistake.</param>
internal sealed record Notice(string Text, bool IsMistake, int StepsLeft)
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
