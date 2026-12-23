using System.Net;
using Shvlchck.Cli.Export;
using Shvlchck.Cli.External;
using Shvlchck.Cli.Setup;

namespace Shvlchck.Cli.Tests;

public sealed class ExportCommandTests : IDisposable
{
    private readonly TemporaryFolder folder = new();
    private readonly FakeDownloads downloads = new(HttpStatusCode.OK, []);
    private readonly StringWriter output = new();
    private readonly StringWriter errors = new();
    private readonly PretendGame game;

    /// <summary>What the fake compiler leaves in its output folder.</summary>
    private string[] compiledFiles = ["Star.exe", "Star.pdb", "Shvlchck.Core.xml"];
    private string publishAot = "true";

    public ExportCommandTests()
    {
        game = new PretendGame(folder);
        MarkSdl3AsBuilt(ExportPlatform.Windows);
        MarkSdl3AsBuilt(ExportPlatform.MacOS);
    }

    public void Dispose()
    {
        folder.Dispose();
        downloads.Dispose();
    }

    [Fact]
    public async Task AWindowsExportIsOneFile()
    {
        int exitCode = await ExportAsync(ExportPlatform.Windows);

        Assert.Equal("", errors.ToString());
        Assert.Equal(ExitCode.Success, exitCode);
        string[] exportedFiles = Directory.GetFiles(folder.PathTo("artifacts", "export", "win-x64", "Star"));
        Assert.Equal([folder.PathTo("artifacts", "export", "win-x64", "Star", "Star.exe")], exportedFiles);
        Assert.Contains(exportedFiles[0], output.ToString());
    }

    [Fact]
    public async Task AMacExportIsOneBundle()
    {
        compiledFiles = ["Star", Path.Combine("Star.dSYM", "Contents", "Info.plist")];

        int exitCode = await ExportAsync(ExportPlatform.MacOS);

        Assert.Equal("", errors.ToString());
        Assert.Equal(ExitCode.Success, exitCode);
        string exportFolder = folder.PathTo("artifacts", "export", "osx-arm64", "Star");
        Assert.Equal([Path.Combine(exportFolder, "Star.app")], Directory.GetFileSystemEntries(exportFolder));
        Assert.True(File.Exists(Path.Combine(exportFolder, "Star.app", "Contents", "MacOS", "Star")));
    }

    [Fact]
    public async Task FilesFromAnEarlierExportAreRemoved()
    {
        string oldFile = folder.PathTo("artifacts", "export", "win-x64", "Star", "old.dll");
        Directory.CreateDirectory(Path.GetDirectoryName(oldFile)!);
        File.WriteAllText(oldFile, "");

        await ExportAsync(ExportPlatform.Windows);

        Assert.False(File.Exists(oldFile));
    }

    [Fact]
    public async Task AProgramThatNeedsAnotherFileIsNotExported()
    {
        compiledFiles = ["Star.exe", "SDL3.dll"];

        int exitCode = await ExportAsync(ExportPlatform.Windows);

        Assert.Equal(ExitCode.Failed, exitCode);
        Assert.Contains("SDL3.dll", errors.ToString());
        Assert.False(Directory.Exists(folder.PathTo("artifacts", "export")));
    }

    [Fact]
    public async Task TheDataIsPackedAndGivenToTheCompiler()
    {
        FakePrograms programs = CreatePrograms();

        await ExportAsync(ExportPlatform.Windows, programs: programs);

        Assert.True(File.Exists(game.PackPath));
        Assert.Contains(programs.Commands, command => command.Contains($"-p:ShvlchckDataPack={game.PackPath}"));
    }

    [Fact]
    public async Task AProgramWhoseDataHasAProblemIsNotCompiled()
    {
        game.WriteData("game.json", PretendGame.GoodGameFile.Replace("60", "0"));
        FakePrograms programs = CreatePrograms();

        int exitCode = await ExportAsync(ExportPlatform.Windows, programs: programs);

        Assert.Equal(ExitCode.Failed, exitCode);
        Assert.Contains("'stepsPerSecond' is 0.", errors.ToString());
        Assert.DoesNotContain(programs.Commands, command => command.Contains("publish"));
    }

    [Fact]
    public async Task AProjectThatCannotBeExportedIsExplained()
    {
        publishAot = "";

        int exitCode = await ExportAsync(ExportPlatform.Windows);

        Assert.Equal(ExitCode.Failed, exitCode);
        Assert.Contains("build/Shvlchck.Game.props", errors.ToString());
    }

    [Fact]
    public async Task AFolderWithoutAProjectIsExplained()
    {
        int exitCode = await ExportAsync(ExportPlatform.Windows, folder.PathTo("samples"));

        Assert.Equal(ExitCode.Failed, exitCode);
        Assert.Contains("samples/Window", errors.ToString());
    }

    [Fact]
    public async Task ACompilerFailureIsShown()
    {
        FakePrograms programs = new((_, arguments) => arguments[0] == "publish"
            ? throw new ProgramFailedException("error CS1002")
            : DescribeProject());

        int exitCode = await ExportAsync(ExportPlatform.Windows, programs: programs);

        Assert.Equal(ExitCode.Failed, exitCode);
        Assert.Contains("error CS1002", errors.ToString());
    }

    [Fact]
    public async Task AnUnsupportedComputerIsExplained()
    {
        FakePrograms programs = CreatePrograms();
        ExportCommand command = CreateCommand(programs, () => throw new SetupException("Not supported."));

        int exitCode = await command.RunAsync(folder.FullPath, folder.PathTo("samples", "Star"));

        Assert.Equal(ExitCode.Failed, exitCode);
        Assert.Contains("Not supported.", errors.ToString());
        Assert.Empty(programs.Commands);
    }

    private Task<int> ExportAsync(ExportPlatform platform, string? programPath = null, FakePrograms? programs = null)
    {
        return CreateCommand(programs ?? CreatePrograms(), () => platform)
            .RunAsync(folder.FullPath, programPath ?? folder.PathTo("samples", "Star"));
    }

    private ExportCommand CreateCommand(FakePrograms programs, Func<ExportPlatform> findPlatform)
    {
        VerifiedDownloader downloader = new(new HttpClient(downloads));
        Sdl3StaticBuilder sdl3Builder = new(downloader, new CMakeFinder(programs, null), programs, output);
        return new ExportCommand(sdl3Builder, programs, findPlatform, output, errors);
    }

    private FakePrograms CreatePrograms()
    {
        return new FakePrograms((_, arguments) => arguments[0] switch
        {
            "msbuild" => DescribeProject(),
            "publish" => Compile(arguments),
            _ => "",
        });
    }

    private string DescribeProject()
    {
        return $$"""{ "Properties": { "AssemblyName": "Star", "Version": "1.0.0", "PublishAot": "{{publishAot}}" } }""";
    }

    private string Compile(IReadOnlyList<string> arguments)
    {
        string outputFolder = arguments[arguments.ToList().IndexOf("--output") + 1];

        foreach (string fileName in compiledFiles)
        {
            string path = Path.Combine(outputFolder, fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, "compiled");
        }

        return "";
    }

    private void MarkSdl3AsBuilt(ExportPlatform platform)
    {
        string libraryFolder = Sdl3StaticBuilder.GetLibraryFolder(folder.FullPath, platform);
        Directory.CreateDirectory(libraryFolder);
        File.WriteAllText(
            Path.Combine(libraryFolder, Sdl3StaticBuilder.ReceiptFileName),
            Sdl3StaticBuilder.DescribeBuild(Sdl3Source.Pinned, platform));
    }
}
