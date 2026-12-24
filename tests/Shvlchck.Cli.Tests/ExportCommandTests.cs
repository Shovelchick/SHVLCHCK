using System.IO.Compression;
using System.Net;
using System.Text.Json;
using Shvlchck.Cli.Export;
using Shvlchck.Cli.External;
using Shvlchck.Cli.Setup;
using Shvlchck.Graphics;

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

    private string DotNetFolder => folder.PathTo("dotnet-package");

    public ExportCommandTests()
    {
        game = new PretendGame(folder);
        File.WriteAllText(folder.PathTo("LICENSE"), "The engine's license");
        Directory.CreateDirectory(DotNetFolder);
        File.WriteAllText(Path.Combine(DotNetFolder, "LICENSE.TXT"), "The license of .NET");
        File.WriteAllText(Path.Combine(DotNetFolder, "THIRD-PARTY-NOTICES.TXT"), "The notices of .NET");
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
    public async Task AWindowsGameIsMovedIntoAZipNextToItsSource()
    {
        string gameFolder = AddGame();

        Assert.Equal(ExitCode.Success, await ExportAsync(ExportPlatform.Windows, gameFolder));

        string zipPath = Path.Combine(gameFolder, "release", "Star.zip");
        Assert.Contains($"Exported {zipPath}", output.ToString());
        Assert.False(Directory.Exists(folder.PathTo("artifacts", "export", "win-x64", "Star")));
        using ZipArchive zip = ZipFile.OpenRead(zipPath);
        ZipArchiveEntry program = Assert.Single(zip.Entries);
        using StreamReader contents = new(program.Open());
        Assert.Equal(("Star.exe", "compiled"), (program.FullName, contents.ReadToEnd()));
    }

    [Fact]
    public async Task AMacGameIsPackedByTheSystemUnderItsOwnName()
    {
        string gameFolder = AddGame();
        string windowsZipPath = Path.Combine(gameFolder, "release", "Star.zip");
        await ExportAsync(ExportPlatform.Windows, gameFolder);
        byte[] windowsZip = File.ReadAllBytes(windowsZipPath);
        compiledFiles = ["Star"];
        FakePrograms programs = CreatePrograms();

        Assert.Equal(ExitCode.Success, await ExportAsync(ExportPlatform.MacOS, gameFolder, programs));

        string exportFolder = folder.PathTo("artifacts", "export", "osx-arm64", "Star");
        Assert.Contains(
            $"ditto -c -k --keepParent {Path.Combine(exportFolder, "Star.app")} {Path.Combine(exportFolder, "Star-macOS.zip")}",
            programs.Commands);
        Assert.True(File.Exists(Path.Combine(gameFolder, "release", "Star-macOS.zip")));
        Assert.Equal(windowsZip, File.ReadAllBytes(windowsZipPath));
    }

    [Fact]
    public async Task ANewExportReplacesTheZipAndAFailedOneDoesNot()
    {
        string gameFolder = AddGame();
        string zipPath = Path.Combine(gameFolder, "release", "Star.zip");
        Directory.CreateDirectory(Path.GetDirectoryName(zipPath)!);
        File.WriteAllText(zipPath, "old");

        compiledFiles = ["Star.exe", "SDL3.dll"];
        Assert.Equal(ExitCode.Failed, await ExportAsync(ExportPlatform.Windows, gameFolder));
        Assert.Equal("old", File.ReadAllText(zipPath));

        compiledFiles = ["Star.exe"];
        Assert.Equal(ExitCode.Success, await ExportAsync(ExportPlatform.Windows, gameFolder));
        Assert.NotEqual("old", File.ReadAllText(zipPath));
        Assert.Equal([zipPath], Directory.GetFileSystemEntries(Path.GetDirectoryName(zipPath)!));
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
        Assert.Contains(programs.Commands, command => command.Contains(BuildProperty.Set("ShvlchckDataPack", game.PackPath)));
    }

    [Fact]
    public async Task TheDetailsComeFromTheGameFile()
    {
        game.WriteData("game.json", PretendGame.GoodGameFile
            .Replace("\"title\": \"Star\"", "\"title\": \"Star: Again, 100%\"")
            .Replace("0.1.0", "2.5.1"));
        FakePrograms programs = CreatePrograms();

        await ExportAsync(ExportPlatform.Windows, programs: programs);

        Assert.Equal("", errors.ToString());
        Assert.True(File.Exists(folder.PathTo("artifacts", "export", "win-x64", "Star", "Star Again, 100%.exe")));
        string publish = Assert.Single(programs.Commands, command => command.Contains(" publish "));
        Assert.Contains("-p:ShvlchckGameTitle=Star%3A Again%2C 100%25 ", publish);
        Assert.Contains("-p:ShvlchckGamePublisher=Shovelchick ", publish);
        Assert.Contains("-p:ShvlchckGameVersion=2.5.1 ", publish);
    }

    [Fact]
    public async Task TheIconIsMadeForTheSystem()
    {
        game.WriteData("game.json", PretendGame.GoodGameFile.Replace("\"title\"", "\"icon\": \"icon.png\", \"title\""));
        File.WriteAllBytes(
            Path.Combine(game.ProgramFolder, "data", "icon.png"), new Image(GameIcon.PictureSize, GameIcon.PictureSize).ToPng());
        FakePrograms programs = CreatePrograms();
        string iconPath = Path.ChangeExtension(game.PackPath, ".ico");

        await ExportAsync(ExportPlatform.Windows, programs: programs);
        compiledFiles = ["Star"];
        await ExportAsync(ExportPlatform.MacOS, programs: programs);

        Assert.Equal("", errors.ToString());
        Assert.True(File.Exists(iconPath));
        Assert.Contains(programs.Commands, command => command.Contains(BuildProperty.Set("ShvlchckGameIcon", iconPath)));
        Assert.True(File.Exists(folder.PathTo(
            "artifacts", "export", "osx-arm64", "Star", "Star.app", "Contents", "Resources", "Icon.icns")));
        Assert.DoesNotContain("no icon", output.ToString());
    }

    [Fact]
    public async Task AGameWithoutAnIconIsExportedWithANote()
    {
        Assert.Equal(ExitCode.Success, await ExportAsync(ExportPlatform.Windows));
        Assert.Contains("no icon of its own", output.ToString());
    }

    [Fact]
    public async Task AllLicensesAreGivenToTheCompiler()
    {
        FakePrograms programs = CreatePrograms();
        string licensesPath = Path.ChangeExtension(game.PackPath, ".licenses.txt");

        await ExportAsync(ExportPlatform.Windows, programs: programs);

        Assert.Contains(programs.Commands, command => command.Contains(BuildProperty.Set("ShvlchckLicenses", licensesPath)));
        string licenses = File.ReadAllText(licensesPath);
        Assert.StartsWith("Star contains the software below.", licenses);
        Assert.Contains("The engine's license", licenses);
        Assert.Contains("The license of SDL", licenses);
        Assert.Contains("The license of .NET", licenses);
        Assert.Contains("The notices of .NET", licenses);
    }

    [Fact]
    public async Task AGameIsNotExportedWithoutALicenseItNeeds()
    {
        File.Delete(Path.Combine(DotNetFolder, "THIRD-PARTY-NOTICES.TXT"));

        Assert.Equal(ExitCode.Failed, await ExportAsync(ExportPlatform.Windows));
        Assert.Contains("must contain the license of Software inside .NET", errors.ToString());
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
        int exitCode = await ExportAsync(ExportPlatform.Windows, folder.PathTo("programs"));

        Assert.Equal(ExitCode.Failed, exitCode);
        Assert.Contains("games/Window", errors.ToString());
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

        int exitCode = await command.RunAsync(folder.FullPath, folder.PathTo("programs", "Star"));

        Assert.Equal(ExitCode.Failed, exitCode);
        Assert.Contains("Not supported.", errors.ToString());
        Assert.Empty(programs.Commands);
    }

    private Task<int> ExportAsync(ExportPlatform platform, string? programPath = null, FakePrograms? programs = null)
    {
        return CreateCommand(programs ?? CreatePrograms(), () => platform)
            .RunAsync(folder.FullPath, programPath ?? folder.PathTo("programs", "Star"));
    }

    /// <summary>Adds a game with its source in games/Star/src, and returns games/Star.</summary>
    private string AddGame()
    {
        _ = new PretendGame(folder, "games/Star/src");
        return folder.PathTo("games", "Star");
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
            "-c" => MakeMacZip(arguments),
            _ => "",
        });
    }

    private string DescribeProject()
    {
        return $$"""
            {
              "Properties": { "AssemblyName": "Star", "PublishAot": "{{publishAot}}" },
              "Items": {
                "ResolvedRuntimePack": [
                  { "FrameworkName": "Another.Package", "PackageDirectory": "nowhere" },
                  { "FrameworkName": "Microsoft.NETCore.App", "PackageDirectory": {{JsonSerializer.Serialize(DotNetFolder)}} }
                ]
              }
            }
            """;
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

    /// <summary>Stands in for ditto, which only a Mac has.</summary>
    private static string MakeMacZip(IReadOnlyList<string> arguments)
    {
        File.WriteAllText(arguments[^1], "zip");
        return "";
    }

    private void MarkSdl3AsBuilt(ExportPlatform platform)
    {
        string libraryFolder = Sdl3StaticBuilder.GetLibraryFolder(folder.FullPath, platform);
        Directory.CreateDirectory(libraryFolder);
        File.WriteAllText(Path.Combine(libraryFolder, Sdl3StaticBuilder.LicenseFileName), "The license of SDL");
        File.WriteAllText(
            Path.Combine(libraryFolder, Sdl3StaticBuilder.ReceiptFileName),
            Sdl3StaticBuilder.DescribeBuild(Sdl3Source.Pinned, platform));
    }
}
