using System.Xml.Linq;
using Shvlchck.Cli.Export;

namespace Shvlchck.Cli.Tests;

public sealed class MacAppBundleTests : IDisposable
{
    private static readonly ExportedProgram Program = new("Star Game.csproj", "Star Game", "1.2.3");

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
                && File.Exists(Path.Combine(bundlePath, "Contents", "Info.plist"));
            return "";
        });
        string executablePath = folder.PathTo("built");
        File.WriteAllText(executablePath, "program");

        string result = await new MacAppBundle(programs).CreateAsync(executablePath, Program, folder.FullPath);

        Assert.Equal(bundlePath, result);
        Assert.True(wasCompleteWhenSigned);
        Assert.Equal(
            [$"codesign --force --sign - {bundlePath}", $"codesign --verify --strict {bundlePath}"],
            programs.Commands);
    }

    [Fact]
    public void DescribesTheProgramToMacOS()
    {
        string text = MacAppBundle.DescribeProgram(Program);
        XElement[] entries = [.. XDocument.Parse(text).Root!.Element("dict")!.Elements()];
        Dictionary<string, string> values = entries
            .Where((_, index) => index % 2 == 0)
            .Zip(entries.Where((_, index) => index % 2 == 1))
            .ToDictionary(pair => pair.First.Value, pair => pair.Second.Value);

        Assert.StartsWith("<?xml version=\"1.0\" encoding=\"UTF-8\"?>", text);
        Assert.Contains("<!DOCTYPE plist PUBLIC \"-//Apple//DTD PLIST 1.0//EN\"", text);
        Assert.Equal("Star Game", values["CFBundleExecutable"]);
        Assert.Equal("com.shovelchick.star-game", values["CFBundleIdentifier"]);
        Assert.Equal("1.2.3", values["CFBundleShortVersionString"]);
        Assert.Equal("14.0", values["LSMinimumSystemVersion"]);
    }
}
