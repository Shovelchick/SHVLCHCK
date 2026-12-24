using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Cli.Setup;

/// <summary>Gets a fresh copy of the repository ready to build.</summary>
internal sealed class SetupCommand(Sdl3Installer installer, TextWriter output, TextWriter errors)
{
    /// <summary>Installs SDL3 into the repository that contains the starting folder.</summary>
    public async Task<int> RunAsync(string startingFolder)
    {
        try
        {
            await InstallSdl3Async(RepositoryFolder.FindFrom(startingFolder), Sdl3Package.ForThisComputer());
            return ExitCode.Success;
        }
        catch (Exception exception) when (exception is SetupException or IOException or UnauthorizedAccessException)
        {
            errors.WriteLine($"Setup failed. {exception.Message}");
            return ExitCode.Failed;
        }
    }

    private async Task InstallSdl3Async(string repositoryFolder, Sdl3Package package)
    {
        string installFolder = Sdl3Installer.GetInstallFolder(repositoryFolder, package);

        if (Sdl3Installer.IsInstalled(installFolder, package))
        {
            output.WriteLine($"SDL3 {SdlVersion.Text} is already installed in {installFolder}");
            return;
        }

        output.WriteLine($"Downloading {package.Url}");
        await installer.InstallAsync(installFolder, package);
        output.WriteLine($"The checksum is correct. SDL3 {SdlVersion.Text} is installed in {installFolder}");
    }
}
