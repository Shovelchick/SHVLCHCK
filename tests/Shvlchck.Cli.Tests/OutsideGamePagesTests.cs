using System.Net;
using System.Text.RegularExpressions;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Cli.Tests;

/// <summary>Finds commands that do not exist in the pages for games outside the engine's folder.</summary>
/// <remarks>OutsideGameBuildTests shows that these commands work in the folder of a game.</remarks>
public sealed partial class OutsideGamePagesTests
{
    private const string PromptPage = "docs/man/New-Game-Prompt.md";

    [Theory]
    [InlineData(PromptPage)]
    [InlineData("docs/man/README.md")]
    [InlineData("docs/man/Command-Line.md")]
    [InlineData("docs/man/AI-Guide.md")]
    [InlineData("tools/Shvlchck.Cli/New/OutsideGame/AGENTS.md.template")]
    public async Task TheHelpKnowsEveryCommand(string path)
    {
        using StringWriter help = new();
        using FakeDownloads downloads = new(HttpStatusCode.OK, []);
        await CommandLineTests.CreateCommandLine(downloads, help, TextWriter.Null).RunAsync(["help"]);

        string[] commands = [.. Commands().Matches(Read(path)).Select(match => match.Groups["command"].Value).Distinct()];

        Assert.NotEmpty(commands);
        Assert.All(commands, command => Assert.Matches($"(?m)^  {command}\\b", help.ToString()));
    }

    [Fact]
    public void ThePromptMakesTheGameInAFolderAndNamesTheGuide()
    {
        string prompt = Prompt().Match(Read(PromptPage)).Value;

        Assert.Contains("dotnet run --project tools/Shvlchck.Cli -- new <GameName> \"<folder for the game>\"", prompt);
        Assert.Contains("docs/man/AI-Guide.md", prompt);
        Assert.Contains("AGENTS.md", prompt);
    }

    [Fact]
    public void ThePromptPageGetsTheEngineFromItsRepository()
    {
        string page = Read(PromptPage);

        Assert.Contains("git clone https://github.com/SHVLCHCK/SHVLCHCK_ENGN", page);
        Assert.DoesNotContain("github.com/Shovelchick/", page);
    }

    private static string Read(string path)
    {
        return File.ReadAllText(Path.Combine(SavedSchema.FindRepository(), path));
    }

    [GeneratedRegex("--project engine -- (?<command>[a-z]+)")]
    private static partial Regex Commands();

    /// <summary>The first block of text, which people copy.</summary>
    [GeneratedRegex("```text.*?```", RegexOptions.Singleline)]
    private static partial Regex Prompt();
}
