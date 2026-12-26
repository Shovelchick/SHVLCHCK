using System.Net;
using Shvlchck.Cli.Data;
using Shvlchck.Cli.Export;
using Shvlchck.Cli.New;
using Shvlchck.Cli.Run;
using Shvlchck.Cli.Setup;
using Shvlchck.Cli.Shaders;
using Shvlchck.Cli.Songs;
using Shvlchck.Cli.Sounds;

namespace Shvlchck.Cli.Tests;

public sealed class CommandLineTests : IDisposable
{
    private readonly StringWriter output = new();
    private readonly StringWriter errors = new();
    private readonly FakeDownloads downloads = new(HttpStatusCode.OK, "not SDL3"u8.ToArray());
    private readonly TemporaryFolder folder = new();

    public void Dispose()
    {
        folder.Dispose();
        downloads.Dispose();
    }

    [Theory]
    [InlineData("help")]
    [InlineData("--help")]
    [InlineData("-h")]
    public async Task HelpListsTheCommands(string argument)
    {
        int exitCode = await CreateCommandLine().RunAsync([argument]);

        Assert.Equal(ExitCode.Success, exitCode);
        Assert.Contains("setup", output.ToString());
        Assert.Contains("new <Name>", output.ToString());
        Assert.Contains("run <program>", output.ToString());
        Assert.Contains("check", output.ToString());
        Assert.Contains("pack", output.ToString());
        Assert.Contains("export", output.ToString());
        Assert.Contains("shaders", output.ToString());
        Assert.Contains("sounds <program>", output.ToString());
        Assert.Contains("song <file>", output.ToString());
        Assert.Empty(errors.ToString());
    }

    [Fact]
    public async Task NoCommandShowsHowToUseTheProgram()
    {
        int exitCode = await CreateCommandLine().RunAsync([]);

        Assert.Equal(ExitCode.WrongUsage, exitCode);
        Assert.Contains("No command was given.", errors.ToString());
        Assert.Contains("Usage:", errors.ToString());
    }

    [Theory]
    [InlineData("'stup' is not a command.", "stup")]
    [InlineData("The setup command takes no arguments.", "setup", "now")]
    [InlineData("The new command takes the game's name", "new")]
    [InlineData("The new command takes the game's name", "new", "Space", "Rocks", "Here")]
    [InlineData("The run command takes the program's folder first", "run")]
    [InlineData("The run command takes the program's folder first", "run", "--steps", "5")]
    [InlineData("The check command takes one argument", "check")]
    [InlineData("The pack command takes one argument", "pack", "games/Window", "now")]
    [InlineData("The export command takes one argument", "export")]
    [InlineData("The shaders command takes no arguments.", "shaders", "Sprite.vert")]
    [InlineData("The export command takes one argument", "export", "games/Window", "now")]
    [InlineData("The sounds command takes one argument", "sounds")]
    [InlineData("The song command takes the song's project file", "song")]
    [InlineData("The song command takes the song's project file", "song", "a.json", "a.wav", "now")]
    public async Task AMistakeIsExplained(string expectedMessage, params string[] arguments)
    {
        int exitCode = await CreateCommandLine().RunAsync(arguments);

        Assert.Equal(ExitCode.WrongUsage, exitCode);
        Assert.Contains(expectedMessage, errors.ToString());
        Assert.Empty(downloads.RequestedUrls);
    }

    [Fact]
    public async Task SetupFailsClearlyOutsideTheRepository()
    {
        int exitCode = await CreateSetupCommand().RunAsync(folder.FullPath);

        Assert.Equal(ExitCode.Failed, exitCode);
        Assert.Contains("Could not find Shvlchck.slnx", errors.ToString());
        Assert.Empty(downloads.RequestedUrls);
    }

    [Fact]
    public async Task SetupFindsTheRepositoryAboveItAndRejectsAFakeDownload()
    {
        File.WriteAllText(folder.PathTo("Shvlchck.slnx"), "");
        string startingFolder = Directory.CreateDirectory(folder.PathTo("tools", "bin")).FullName;

        int exitCode = await CreateSetupCommand().RunAsync(startingFolder);

        Assert.Equal(ExitCode.Failed, exitCode);
        Assert.Contains("not the one the engine expects", errors.ToString());
        Assert.Single(downloads.RequestedUrls);
        Assert.False(Directory.Exists(folder.PathTo("artifacts")));
    }

    [Fact]
    public async Task SetupDownloadsNothingWhenSdl3IsAlreadyInstalled()
    {
        File.WriteAllText(folder.PathTo("Shvlchck.slnx"), "");
        Sdl3Package package = Sdl3Package.ForThisComputer();
        string installFolder = Sdl3Installer.GetInstallFolder(folder.FullPath, package);
        Directory.CreateDirectory(installFolder);
        File.WriteAllText(Path.Combine(installFolder, package.LibraryFileName), "library");
        File.WriteAllText(Path.Combine(installFolder, Sdl3Installer.ReceiptFileName), package.Sha256);

        int exitCode = await CreateSetupCommand().RunAsync(folder.FullPath);

        Assert.Equal(ExitCode.Success, exitCode);
        Assert.Contains("already installed", output.ToString());
        Assert.Empty(downloads.RequestedUrls);
    }

    [Fact]
    public async Task CheckLooksAtTheNamedProgram()
    {
        PretendGame game = new(folder);

        Assert.Equal(ExitCode.Success, await CreateCommandLine().RunAsync(["check", game.ProgramFolder]));
        Assert.Contains("No problems found", output.ToString());
    }

    private CommandLine CreateCommandLine()
    {
        return CreateCommandLine(downloads, output, errors);
    }

    internal static CommandLine CreateCommandLine(FakeDownloads downloads, TextWriter output, TextWriter errors)
    {
        return new CommandLine(
            new SetupCommand(new Sdl3Installer(new VerifiedDownloader(new HttpClient(downloads))), output, errors),
            new NewCommand(output, errors),
            new RunCommand(new FakePrograms((_, _) => ""), output, errors),
            new CheckCommand(output, errors),
            new PackCommand(output, errors),
            CreateExportCommand(downloads, output, errors),
            CreateShadersCommand(downloads, output, errors),
            new SoundsCommand(output, errors),
            new SongCommand(output, errors),
            output,
            errors);
    }

    private static ExportCommand CreateExportCommand(FakeDownloads downloads, TextWriter output, TextWriter errors)
    {
        FakePrograms programs = new((_, _) => "");
        Sdl3StaticBuilder sdl3Builder = new(
            new VerifiedDownloader(new HttpClient(downloads)), new CMakeFinder(programs, null), programs, output);
        return new ExportCommand(sdl3Builder, programs, () => ExportPlatform.Windows, output, errors);
    }

    private static ShadersCommand CreateShadersCommand(FakeDownloads downloads, TextWriter output, TextWriter errors)
    {
        FakePrograms programs = new((_, _) => "");
        ShaderConverterBuilder converterBuilder = new(
            new VerifiedDownloader(new HttpClient(downloads)), new CMakeFinder(programs, null), programs, output);
        return new ShadersCommand(converterBuilder, programs, () => ExportPlatform.Windows, output, errors);
    }

    private SetupCommand CreateSetupCommand()
    {
        return new SetupCommand(new Sdl3Installer(new VerifiedDownloader(new HttpClient(downloads))), output, errors);
    }
}
