using Shvlchck.Cli.Export;

namespace Shvlchck.Cli.Tests;

public sealed class CMakeFinderTests : IDisposable
{
    private readonly TemporaryFolder folder = new();

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public async Task OnAMacItSearchesEachFolderInThePath()
    {
        string programFolder = Directory.CreateDirectory(folder.PathTo("bin")).FullName;
        string cmakePath = Path.Combine(programFolder, "cmake");
        File.WriteAllText(cmakePath, "");
        string searchPath = string.Join(Path.PathSeparator, folder.PathTo("empty"), programFolder);

        Assert.Equal(cmakePath, await CreateFinder(searchPath).FindAsync(ExportPlatform.MacOS));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("a-folder-that-does-not-exist")]
    public async Task OnAMacItSaysHowToInstallCMake(string? searchPath)
    {
        ExportException error = await Assert.ThrowsAsync<ExportException>(
            () => CreateFinder(searchPath).FindAsync(ExportPlatform.MacOS));

        Assert.Contains("brew install cmake", error.Message);
        Assert.Contains("xcode-select --install", error.Message);
    }

    [Fact]
    public async Task OnWindowsItSaysHowToInstallTheTools()
    {
        // Visual Studio's finder prints nothing when the C++ tools are not installed.
        ExportException error = await Assert.ThrowsAsync<ExportException>(
            () => CreateFinder(null).FindAsync(ExportPlatform.Windows));

        Assert.Contains("Desktop development with C++", error.Message);
    }

    private static CMakeFinder CreateFinder(string? searchPath)
    {
        return new CMakeFinder(new FakePrograms((_, _) => ""), searchPath);
    }
}
