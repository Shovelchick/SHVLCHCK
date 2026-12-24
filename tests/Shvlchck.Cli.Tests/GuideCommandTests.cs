using System.Net;
using System.Text.RegularExpressions;
using Shvlchck.Cli.New;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Cli.Tests;

/// <summary>Finds commands and options in docs/man/AI-Guide.md that do not exist. GuideTests checks its other examples.</summary>
public sealed partial class GuideCommandTests
{
    private static readonly string Guide = File.ReadAllText(Path.Combine(SavedSchema.FindRepository(), "docs/man/AI-Guide.md"));

    [Fact]
    public async Task TheHelpKnowsEveryCommandAndOptionInTheGuide()
    {
        string help = await GetHelpAsync();
        string[] commands = [.. Commands().Matches(Guide).Select(match => match.Groups["command"].Value).Distinct()];
        string[] options = [.. Options().Matches(Guide).Select(match => match.Value).Distinct()];

        Assert.Equal(["check", "export", "new", "run", "setup", "sounds"], commands.Order());
        Assert.All(commands, command => Assert.Matches($@"(?m)^  {command}\b", help));
        Assert.Contains("--steps", options);
        Assert.All(options, option => Assert.Contains($"{option} <", help));
    }

    /// <summary>GuideTests checks that no game has this name yet.</summary>
    [Fact]
    public async Task TheHelpAndTheErrorsUseTheSameNewNameAsTheGuide()
    {
        string name = NewName().Match(Guide).Groups["name"].Value;
        using StringWriter errors = new();
        using FakeDownloads downloads = new(HttpStatusCode.OK, []);
        await CommandLineTests.CreateCommandLine(downloads, TextWriter.Null, errors).RunAsync(["new"]);

        Assert.NotEmpty(name);
        Assert.Contains($"this: {name}.", await GetHelpAsync());
        Assert.Contains($"such as {name}.", errors.ToString());
        Assert.Contains($"such as {name}.", Assert.Throws<NewGameException>(() => new GameName("wrong name")).Message);
    }

    private static async Task<string> GetHelpAsync()
    {
        using StringWriter output = new();
        using FakeDownloads downloads = new(HttpStatusCode.OK, []);
        await CommandLineTests.CreateCommandLine(downloads, output, TextWriter.Null).RunAsync(["help"]);
        return output.ToString();
    }

    [GeneratedRegex("tools/Shvlchck.Cli -- (?<command>[a-z]+)")]
    private static partial Regex Commands();

    [GeneratedRegex(@"tools/Shvlchck\.Cli -- new (?<name>\w+)")]
    private static partial Regex NewName();

    /// <summary>The options of the run command. The others belong to dotnet, and to a game that is started directly.</summary>
    [GeneratedRegex("--(?!project|record|play)[a-z]+")]
    private static partial Regex Options();
}
