namespace Shvlchck.Core;

/// <summary>A place in a text file, for telling a person where a mistake is. Both numbers begin at 1, as in a text editor.</summary>
/// <param name="Line">The line.</param>
/// <param name="Column">The character in the line.</param>
public readonly record struct FilePlace(int Line, int Column)
{
    /// <summary>Writes the place the way that error messages have it, such as <c>line 27, column 9</c>.</summary>
    /// <returns>The text.</returns>
    public override string ToString()
    {
        return $"line {Line}, column {Column}";
    }
}
