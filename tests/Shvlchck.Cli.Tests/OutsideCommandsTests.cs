using System.Net;
using System.Text.Json;
using Shvlchck.Cli.Data;
using Shvlchck.Cli.Export;
using Shvlchck.Cli.Run;
using Shvlchck.Cli.Setup;
using Shvlchck.Cli.Shaders;
using Shvlchck.Cli.Songs;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Cli.Tests;

/// <summary>The commands for a game outside the engine's folder save everything in the game's folder.</summary>
/// <remarks>The programs that they start are pretended here. OutsideGameBuildTests uses the real ones.</remarks>
public sealed class OutsideCommandsTests : IDisposable
{
    private readonly TemporaryFolder engine = new();
    private readonly TemporaryFolder game = new();
    private readonly FakeDownloads downloads = new(HttpStatusCode.OK, FakeSdl3Build.SourceZip);
    private readonly StringWriter output = new();
    private readonly StringWriter errors = new();

    public OutsideCommandsTests()
    {
        File.WriteAllText(engine.PathTo("Shvlchck.slnx"), "");
        File.WriteAllText(engine.PathTo("LICENSE"), "The engine's license");
        _ = new PretendGame(game, "src", engine.FullPath);
    }

    public void Dispose()
    {
        engine.Dispose();
        game.Dispose();
        downloads.Dispose();
    }

    [Fact]
    public async Task ARunIsSavedInTheFolderOfTheGame()
    {
        FolderPicture engineBefore = new(engine.FullPath);
        FakePrograms programs = new((_, _) => "");

        Assert.Equal(ExitCode.Success, await new RunCommand(programs, output, errors).RunAsync(game.FullPath, ["--steps", "5"]));

        Assert.EndsWith($"--output {game.PathTo("artifacts", "runs", "Star")}", programs.Commands[^1]);
        engineBefore.AssertNothingChanged();
    }

    [Fact]
    public void APackIsSavedInTheFolderOfTheGame()
    {
        FolderPicture engineBefore = new(engine.FullPath);

        Assert.Equal(ExitCode.Success, new PackCommand(output, errors).Run(game.FullPath));

        Assert.True(File.Exists(game.PathTo("artifacts", "pack", "star.pack")));
        engineBefore.AssertNothingChanged();
    }

    [Fact]
    public void ASongIsSavedInTheFolderOfTheGame()
    {
        FolderPicture engineBefore = new(engine.FullPath);
        string songPath = Path.Combine(SavedSchema.FindRepository(), "tests", "Shvlchck.Music.Tests", "References", "chiptune.json");

        Assert.Equal(ExitCode.Success, new SongCommand(output, errors).Run(game.FullPath, songPath));

        Assert.True(File.Exists(game.PathTo("artifacts", "songs", "chiptune.wav")));
        engineBefore.AssertNothingChanged();
    }

    [Fact]
    public async Task AnExportUsesTheLibraryOfTheEngineAndIsSavedInTheFolderOfTheGame()
    {
        ExportPlatform platform = ExportPlatform.Windows;
        string libraryFolder = Sdl3StaticBuilder.GetLibraryFolder(engine.FullPath, platform);
        Directory.CreateDirectory(libraryFolder);
        File.WriteAllText(Path.Combine(libraryFolder, Sdl3StaticBuilder.LicenseFileName), "The license of SDL");
        File.WriteAllText(
            Path.Combine(libraryFolder, Sdl3StaticBuilder.ReceiptFileName), Sdl3StaticBuilder.DescribeBuild(Sdl3Source.Pinned, platform));
        FolderPicture engineBefore = new(engine.FullPath);
        FakePrograms programs = new((_, arguments) => arguments[0] == "msbuild" ? DescribeProject() : Compile(arguments));
        ExportCommand export = new(CreateSdl3Builder(programs), programs, () => platform, output, errors);

        int exitCode = await export.RunAsync(game.FullPath);

        Assert.Equal("", errors.ToString());
        Assert.Equal(ExitCode.Success, exitCode);
        Assert.Single(Directory.GetFiles(game.PathTo("release"), "*.zip"));
        Assert.Contains(BuildProperty.Set("ShvlchckSdl3Folder", libraryFolder), programs.Commands[^1]);
        Assert.Empty(downloads.RequestedUrls);
        engineBefore.AssertNothingChanged();
    }

    [Fact]
    public async Task ALibraryThatTheEngineDoesNotHaveIsBuiltInTheFolderOfTheGame()
    {
        FolderPicture engineBefore = new(engine.FullPath);
        ExportPlatform platform = ExportPlatform.MacOS;
        FakePrograms programs = new((_, arguments) =>
        {
            FakeSdl3Build.Run(arguments, platform);
            return "";
        });
        Workplace workplace = Workplace.FindFrom(game.FullPath);

        string libraryFolder = await CreateSdl3Builder(programs).BuildAsync(workplace, FakeSdl3Build.Source, platform);
        string secondFolder = await CreateSdl3Builder(programs).BuildAsync(workplace, FakeSdl3Build.Source, platform);

        Assert.Equal(Sdl3StaticBuilder.GetLibraryFolder(game.FullPath, platform), libraryFolder);
        Assert.Equal(libraryFolder, secondFolder);
        Assert.True(File.Exists(Path.Combine(libraryFolder, platform.Sdl3LibraryFileName)));
        Assert.Single(downloads.RequestedUrls);
        engineBefore.AssertNothingChanged();
    }

    [Fact]
    public async Task SetupUsesTheLibraryOfTheEngineAndRemovesAnOldOneOfTheGame()
    {
        string engineLibrary = MarkSdl3AsInstalled(engine, Sdl3Package.ForThisComputer().Sha256);
        string oldLibrary = MarkSdl3AsInstalled(game, "an older version");
        FolderPicture engineBefore = new(engine.FullPath);

        Assert.Equal(ExitCode.Success, await SetUpAsync());

        Assert.Contains($"is already installed in {engineLibrary}", output.ToString());
        Assert.False(Directory.Exists(oldLibrary));
        Assert.Empty(downloads.RequestedUrls);
        engineBefore.AssertNothingChanged();
    }

    [Fact]
    public async Task SetupUsesTheGamesOwnLibraryWhenTheEngineHasNone()
    {
        string ownLibrary = MarkSdl3AsInstalled(game, Sdl3Package.ForThisComputer().Sha256);

        Assert.Equal(ExitCode.Success, await SetUpAsync());

        Assert.Contains($"is already installed in {ownLibrary}", output.ToString());
        Assert.Empty(downloads.RequestedUrls);
    }

    [Fact]
    public async Task SetupDownloadsWhatIsMissingWithoutTouchingTheEngine()
    {
        FolderPicture engineBefore = new(engine.FullPath);

        // The pretended download is not SDL3, so nothing is installed.
        Assert.Equal(ExitCode.Failed, await SetUpAsync());

        Assert.Contains("not the one the engine expects", errors.ToString());
        Assert.Single(downloads.RequestedUrls);
        engineBefore.AssertNothingChanged();
    }

    [Fact]
    public async Task TheShadersOfTheEngineAreNotForAGameToChange()
    {
        FakePrograms programs = new((_, _) => "");
        ShaderConverterBuilder converterBuilder = new(CreateDownloader(), new CMakeFinder(programs, null), programs, output);
        ShadersCommand shaders = new(converterBuilder, programs, () => ExportPlatform.Windows, output, errors);

        Assert.Equal(ExitCode.Failed, await shaders.RunAsync(game.FullPath));

        Assert.Contains("The shaders belong to the engine, which a game must not change.", errors.ToString());
        Assert.Empty(programs.Commands);
    }

    private Task<int> SetUpAsync()
    {
        return new SetupCommand(new Sdl3Installer(CreateDownloader()), output, errors).RunAsync(game.PathTo("src"));
    }

    private static string MarkSdl3AsInstalled(TemporaryFolder folder, string receipt)
    {
        Sdl3Package package = Sdl3Package.ForThisComputer();
        string installFolder = Sdl3Installer.GetInstallFolder(folder.FullPath, package);
        Directory.CreateDirectory(installFolder);
        File.WriteAllText(Path.Combine(installFolder, package.LibraryFileName), "library");
        File.WriteAllText(Path.Combine(installFolder, Sdl3Installer.ReceiptFileName), receipt);
        return installFolder;
    }

    private VerifiedDownloader CreateDownloader()
    {
        return new VerifiedDownloader(new HttpClient(downloads));
    }

    private Sdl3StaticBuilder CreateSdl3Builder(FakePrograms programs)
    {
        return new Sdl3StaticBuilder(CreateDownloader(), FakeSdl3Build.CreateCMakeFinder(game, programs), programs, output);
    }

    private string DescribeProject()
    {
        string dotNetFolder = Directory.CreateDirectory(game.PathTo("dotnet-package")).FullName;
        File.WriteAllText(Path.Combine(dotNetFolder, "LICENSE.TXT"), "The license of .NET");
        File.WriteAllText(Path.Combine(dotNetFolder, "THIRD-PARTY-NOTICES.TXT"), "The notices of .NET");
        return $$"""
            {
              "Properties": { "AssemblyName": "Star", "PublishAot": "true" },
              "Items": {
                "ResolvedRuntimePack": [
                  { "FrameworkName": "Microsoft.NETCore.App", "PackageDirectory": {{JsonSerializer.Serialize(dotNetFolder)}} }
                ]
              }
            }
            """;
    }

    private static string Compile(IReadOnlyList<string> arguments)
    {
        string publishFolder = arguments[arguments.ToList().IndexOf("--output") + 1];
        File.WriteAllText(Path.Combine(publishFolder, "Star.exe"), "compiled");
        return "";
    }
}
