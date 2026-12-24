namespace Shvlchck.Core.Data;

/// <summary>One mistake in a game's data.</summary>
/// <param name="FileName">The file, as the reader should see it.</param>
/// <param name="Line">The line, starting at 1, or null when the problem is with the whole file.</param>
/// <param name="Message">What is wrong, what was expected and how to fix it.</param>
internal sealed record DataProblem(string FileName, int? Line, string Message)
{
    public override string ToString()
    {
        return Line is null ? $"{FileName}: {Message}" : $"{FileName}, line {Line}: {Message}";
    }
}
