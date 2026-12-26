using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Cli.Setup;

/// <summary>Gets a fresh copy of the repository, or a game in a folder of its own, ready to build.</summary>
internal sealed class SetupCommand(Sdl3Installer installer, TextWriter output, TextWriter errors)
{
    /// <summary>Installs SDL3 for the repository or the game that contains the starting folder.</summary>
    public async Task<int> RunAsync(string startingFolder)
    {
        try
        {
            await InstallSdl3Async(Workplace.FindFrom(startingFolder), Sdl3Package.ForThisComputer());
            return ExitCode.Success;
        }
        catch (Exception exception) when (exception is SetupException or IOException or UnauthorizedAccessException)
        {
            errors.WriteLine($"Setup failed. {exception.Message}");
            return ExitCode.Failed;
        }
    }

    private async Task InstallSdl3Async(Workplace workplace, Sdl3Package package)
    {
        string installFolder = Sdl3Installer.GetInstallFolder(workplace.WorkFolder, package);
        string engineInstallFolder = Sdl3Installer.GetInstallFolder(workplace.EngineFolder, package);

        if (!Sdl3Installer.IsInstalled(installFolder, package) && Sdl3Installer.IsInstalled(engineInstallFolder, package))
        {
            RemoveOldInstallation(installFolder);
            installFolder = engineInstallFolder;
        }

        if (Sdl3Installer.IsInstalled(installFolder, package))
        {
            output.WriteLine($"SDL3 {SdlVersion.Text} is already installed in {installFolder}");
            return;
        }

        output.WriteLine($"Downloading {package.Url}");
        await installer.InstallAsync(installFolder, package);
        output.WriteLine($"The checksum is correct. SDL3 {SdlVersion.Text} is installed in {installFolder}");
    }

    /// <summary>
    /// A game in a folder of its own uses its own library before that of the engine, so an old one there must go. See
    /// build/Shvlchck.Sdl3.props.
    /// </summary>
    private static void RemoveOldInstallation(string installFolder)
    {
        if (Directory.Exists(installFolder))
        {
            Directory.Delete(installFolder, recursive: true);
        }
    }
}
