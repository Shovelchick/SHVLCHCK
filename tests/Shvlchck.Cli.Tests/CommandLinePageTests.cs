using System.Net;
using System.Text.RegularExpressions;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Cli.Tests;

/// <summary>Keeps docs/man/Command-Line.md complete: it must have every command and option that the help lists.</summary>
public sealed partial class CommandLinePageTests
{
    private const string PagePath = "docs/man/Command-Line.md";

    private static readonly string Page = File.ReadAllText(Path.Combine(SavedSchema.FindRepository(), PagePath));

    [Fact]
    public async Task EveryCommandHasASectionWithAnExample()
    {
        string help = await GetHelpAsync();
        string[] commands = [.. HelpCommands().Matches(help).Select(match => match.Groups["command"].Value)];

        Assert.Contains("setup", commands);
        Assert.All(commands, command =>
        {
            Assert.True(Regex.IsMatch(Page, $@"(?m)^## {command}\r?$"), $"{PagePath} has no section '## {command}'.");
            Assert.True(
                Regex.IsMatch(Page, $@"(?m)^dotnet run --project tools/Shvlchck\.Cli -- {command}\b"),
                $"{PagePath} has no example of the {command} command.");
        });
        Assert.All(
            PageExamples().Matches(Page).Select(match => match.Groups["command"].Value),
            command => Assert.Contains(command, commands));
    }

    [Fact]
    public async Task EveryOptionOfTheHelpIsExplained()
    {
        string help = await GetHelpAsync();
        string[] options = [.. HelpOptions().Matches(help).Select(match => match.Groups["option"].Value)];

        Assert.Contains("--steps", options);
        Assert.All(options, option => Assert.Contains($"`{option} <", Page));
    }

    private static async Task<string> GetHelpAsync()
    {
        using StringWriter output = new();
        using FakeDownloads downloads = new(HttpStatusCode.OK, []);
        await CommandLineTests.CreateCommandLine(downloads, output, TextWriter.Null).RunAsync(["help"]);
        return output.ToString();
    }

    /// <summary>A command in the help starts after exactly two spaces.</summary>
    [GeneratedRegex("(?m)^  (?<command>[a-z]+)")]
    private static partial Regex HelpCommands();

    [GeneratedRegex(@"(?m)^ +(?<option>--[a-z]+) <")]
    private static partial Regex HelpOptions();

    [GeneratedRegex(@"(?m)^dotnet run --project tools/Shvlchck\.Cli -- (?<command>[a-z]+)")]
    private static partial Regex PageExamples();
}
