using System.Text.RegularExpressions;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>An example in the guide.</summary>
/// <param name="Language">What is written after the three backticks, such as csharp.</param>
/// <param name="SourcePath">The file that the example is copied from, or null when the guide names none.</param>
/// <param name="Code">The example.</param>
/// <param name="LineNumber">The line of the guide where the example starts.</param>
internal sealed record GuideExample(string Language, string? SourcePath, string Code, int LineNumber);

/// <summary>Finds the examples in docs/man/AI-Guide.md.</summary>
internal static partial class GuideDocument
{
    public const string GuidePath = "docs/man/AI-Guide.md";

    public static IReadOnlyList<GuideExample> ReadExamples()
    {
        string guide = ReadGuide();
        return
        [
            .. Examples().Matches(guide).Select(match => new GuideExample(
                match.Groups["language"].Value,
                match.Groups["source"] is { Success: true } source ? source.Value : null,
                match.Groups["code"].Value,
                guide[..match.Index].Count(character => character == '\n') + 1)),
        ];
    }

    /// <summary>Gives the name of the game that the guide makes with the new command.</summary>
    public static string ReadExampleName()
    {
        Match command = NewCommand().Match(ReadGuide());
        Assert.True(command.Success, $"{GuidePath} has no example of the new command.");
        return command.Groups["name"].Value;
    }

    /// <summary>Counts the comments that name the file of an example, also those without an example.</summary>
    public static int CountSourceComments()
    {
        return SourceComments().Count(ReadGuide());
    }

    private static string ReadGuide()
    {
        return File.ReadAllText(Path.Combine(SavedSchema.FindRepository(), GuidePath)).ReplaceLineEndings("\n");
    }

    [GeneratedRegex("^<!-- from ", RegexOptions.Multiline)]
    private static partial Regex SourceComments();

    [GeneratedRegex(@"tools/Shvlchck\.Cli -- new (?<name>\w+)")]
    private static partial Regex NewCommand();

    /// <summary>An example, with the comment above it that names the file, such as "&lt;!-- from games/Starter/src/Program.cs --&gt;".</summary>
    [GeneratedRegex(@"(^<!-- from (?<source>\S+) -->\n)?^```(?<language>\w+)\n(?<code>.*?)^```$", RegexOptions.Multiline | RegexOptions.Singleline)]
    private static partial Regex Examples();
}
