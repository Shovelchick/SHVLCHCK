using System.Reflection;
using Shvlchck.Core;

namespace Shvlchck.Engine.Tests;

/// <summary>What an exported game does around the game itself. The window opens only in a real one.</summary>
public sealed class ExportedGameTests
{
    [Fact]
    public void DevelopmentOptionsAreIncludedUntilTheGameIsExported()
    {
        Assert.True(DevelopmentOptions.AreIncluded);
    }

    [Fact]
    public void AGameThatCannotStartSaysSo()
    {
        List<string> messages = [];
        ExportedGame game = new((title, message) =>
        {
            messages.Add($"{title}|{message}");
            return true;
        });

        // This project has no data, so the game itself never runs.
        int exitCode = game.Run(Assembly.GetExecutingAssembly(), _ => Assert.Fail("The game ran without data."));

        Assert.Equal(GameExitCode.Failed, exitCode);
        Assert.Contains("SHV3005", Assert.Single(messages));
    }

    [Fact]
    public void AMissingGraphicsCardIsExplainedToThePlayer()
    {
        ShvlchckException problem = new("SHV2001", "No suitable graphics card was found.");

        string onWindows = PlayerMessage.Describe("Breakout", problem, isMac: false);
        string onMac = PlayerMessage.Describe("Breakout", problem, isMac: true);

        Assert.StartsWith("Breakout cannot start, because it needs a graphics card that supports Direct3D 12.", onWindows);
        Assert.EndsWith("SHV2001: No suitable graphics card was found.", onWindows);
        Assert.Contains("Metal", onMac);
        Assert.DoesNotContain("Direct3D", onMac);
    }

    [Fact]
    public void ADamagedGameShouldBeDownloadedAgain()
    {
        string message = PlayerMessage.Describe("Breakout", new ShvlchckException("SHV3004", "The pack is damaged."), isMac: false);

        Assert.Contains("Download Breakout again.", message);
    }

    [Fact]
    public void AMistakeInTheGameHasTextToSendToItsMakers()
    {
        string message = PlayerMessage.Describe("Breakout", new InvalidOperationException("No ball."), isMac: false);

        Assert.StartsWith("Breakout had to stop because of a problem.", message);
        Assert.EndsWith("InvalidOperationException: No ball.", message);
    }
}
