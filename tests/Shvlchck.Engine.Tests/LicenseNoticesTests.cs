using System.Reflection;
using Shvlchck.Cli.Tests;

namespace Shvlchck.Engine.Tests;

public sealed class LicenseNoticesTests : IDisposable
{
    private readonly TemporaryFolder folder = new();
    private readonly List<string> openedFiles = [];
    private readonly List<string> messages = [];

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public void TheTextIsOpenedFromAFile()
    {
        Create(folder.FullPath, canOpen: true).Show();

        string path = Assert.Single(openedFiles);
        Assert.Equal(folder.PathTo("star-licenses.txt"), path);
        Assert.Equal("All licenses ©", File.ReadAllText(path));
        Assert.Empty(messages);
    }

    [Fact]
    public void WithoutATextProgramThePlayerLearnsWhereTheFileIs()
    {
        Create(folder.FullPath, canOpen: false).Show();

        Assert.Contains(folder.PathTo("star-licenses.txt"), Assert.Single(messages));
    }

    [Fact]
    public void AFileThatCannotBeWrittenIsExplained()
    {
        Create(folder.PathTo("missing"), canOpen: true).Show();

        Assert.Empty(openedFiles);
        Assert.Contains("could not be shown", Assert.Single(messages));
    }

    [Fact]
    public void AGameThatIsNotExportedSaysSo()
    {
        Assert.Contains("not exported", LicenseNotices.Read(Assembly.GetExecutingAssembly()));
    }

    [Fact]
    public void AGameWithoutAWindowShowsNothing()
    {
        new GameWindow(window: null, licenses: null).ShowLicenses();
    }

    private LicenseNotices Create(string targetFolder, bool canOpen)
    {
        return new LicenseNotices(
            "All licenses ©",
            "star",
            targetFolder,
            path =>
            {
                openedFiles.Add(path);
                return canOpen;
            },
            (_, message) =>
            {
                messages.Add(message);
                return true;
            });
    }
}
