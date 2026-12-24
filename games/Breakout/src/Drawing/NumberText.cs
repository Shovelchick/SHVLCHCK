namespace Shvlchck.Games.Breakout.Drawing;

/// <summary>A text with a number in it. It is only put together again when the number changes, so drawing makes no garbage.</summary>
/// <param name="template">The text, with a name in braces where the number goes, such as "Score {score}".</param>
/// <param name="name">That name, with its braces.</param>
internal sealed class NumberText(string template, string name)
{
    private int? shownNumber;
    private string text = string.Empty;

    public string Get(int number)
    {
        if (number != shownNumber)
        {
            shownNumber = number;
            text = template.Replace(name, number.ToString(), StringComparison.Ordinal);
        }

        return text;
    }
}
