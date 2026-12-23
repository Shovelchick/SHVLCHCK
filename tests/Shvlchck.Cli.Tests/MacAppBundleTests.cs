using System.Xml.Linq;
using Shvlchck.Cli.Export;
using Shvlchck.Graphics;

namespace Shvlchck.Cli.Tests;

public sealed class MacAppBundleTests : IDisposable
{
    private static readonly GameDetails Game = new(
        Id: "star-game",
        Title: "Star: Game",
        FileName: "Star Game",
        Publisher: "Red & Blue",
        Version: "1.2.3",
        Icon: new Image(GameIcon.PictureSize, GameIcon.PictureSize));

    private readonly TemporaryFolder folder = new();

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public async Task PutsTheProgramInTheBundleAndSignsItLast()
    {
        bool wasCompleteWhenSigned = false;
        string bundlePath = folder.PathTo("Star Game.app");
        FakePrograms programs = new((_, _) =>
        {
            wasCompleteWhenSigned = File.Exists(Path.Combine(bundlePath, "Contents", "MacOS", "Star Game"))
                && File.Exists(Path.Combine(bundlePath, "Contents", "Info.plist"))
                && File.Exists(Path.Combine(bundlePath, "Contents", "Resources", "Icon.icns"));
            return "";
        });
        string executablePath = folder.PathTo("built");
        File.WriteAllText(executablePath, "program");

        string result = await new MacAppBundle(programs).CreateAsync(executablePath, Game, folder.FullPath);

        Assert.Equal(bundlePath, result);
        Assert.True(wasCompleteWhenSigned);
        Assert.Equal(
            [$"codesign --force --sign - {bundlePath}", $"codesign --verify --strict {bundlePath}"],
            programs.Commands);
    }

    [Fact]
    public void DescribesTheProgramToMacOS()
    {
        string text = MacAppBundle.DescribeProgram(Game);
        XElement[] entries = [.. XDocument.Parse(text).Root!.Element("dict")!.Elements()];
        Dictionary<string, string> values = entries
            .Where((_, index) => index % 2 == 0)
            .Zip(entries.Where((_, index) => index % 2 == 1))
            .ToDictionary(pair => pair.First.Value, pair => pair.Second.Value);

        Assert.StartsWith("<?xml version=\"1.0\" encoding=\"UTF-8\"?>", text);
        Assert.Contains("<!DOCTYPE plist PUBLIC \"-//Apple//DTD PLIST 1.0//EN\"", text);
        Assert.Equal("Star Game", values["CFBundleExecutable"]);
        Assert.Equal("Star: Game", values["CFBundleDisplayName"]);
        Assert.Equal("Icon.icns", values["CFBundleIconFile"]);
        Assert.Equal("com.red---blue.star-game", values["CFBundleIdentifier"]);
        Assert.Equal("1.2.3", values["CFBundleShortVersionString"]);
        Assert.Equal("14.0", values["LSMinimumSystemVersion"]);
    }
}
