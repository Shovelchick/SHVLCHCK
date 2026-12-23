using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;

namespace Shvlchck.Cli.Setup;

/// <summary>Downloads an SDL3 package, checks it and puts its library where the build looks for it.</summary>
internal sealed class Sdl3Installer(HttpClient httpClient)
{
    /// <summary>Written last, so the build can tell a finished setup from an interrupted one.</summary>
    public const string ReceiptFileName = "installed.txt";

    private const string LicenseFileName = "SDL3-LICENSE.txt";

    public static string GetInstallFolder(string repositoryFolder, Sdl3Package package)
    {
        return Path.Combine(repositoryFolder, "artifacts", "native", "sdl3", package.PlatformName);
    }

    /// <summary>True when this exact package is already in place.</summary>
    public static bool IsInstalled(string installFolder, Sdl3Package package)
    {
        string receiptPath = Path.Combine(installFolder, ReceiptFileName);

        return File.Exists(Path.Combine(installFolder, package.LibraryFileName))
            && File.Exists(receiptPath)
            && File.ReadAllText(receiptPath).Trim() == package.Sha256;
    }

    public async Task InstallAsync(string installFolder, Sdl3Package package)
    {
        byte[] packageBytes = await DownloadAsync(package.Url);
        CheckChecksum(packageBytes, package);

        Directory.CreateDirectory(installFolder);
        string receiptPath = Path.Combine(installFolder, ReceiptFileName);
        File.Delete(receiptPath);

        if (package.Format == Sdl3PackageFormat.Zip)
        {
            ExtractFromZip(packageBytes, package, installFolder);
        }
        else
        {
            await ExtractFromDiskImageAsync(packageBytes, package, installFolder);
        }

        await File.WriteAllTextAsync(receiptPath, package.Sha256);
    }

    private async Task<byte[]> DownloadAsync(Uri url)
    {
        try
        {
            return await httpClient.GetByteArrayAsync(url);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            throw new SetupException(
                $"Could not download {url}. Check the internet connection and try again. {exception.Message}", exception);
        }
    }

    private static void CheckChecksum(byte[] packageBytes, Sdl3Package package)
    {
        string actualChecksum = Convert.ToHexStringLower(SHA256.HashData(packageBytes));

        if (actualChecksum != package.Sha256)
        {
            throw new SetupException(
                $"The file from {package.Url} is not the one the engine expects, so it was not installed. "
                    + $"Expected SHA-256 {package.Sha256}, but got {actualChecksum}. "
                    + "The download may be damaged, so try again. If it keeps happening, do not use the file.");
        }
    }

    private static void ExtractFromZip(byte[] packageBytes, Sdl3Package package, string installFolder)
    {
        using ZipArchive archive = new(new MemoryStream(packageBytes));
        ExtractEntry(archive, package.LibraryPath, Path.Combine(installFolder, package.LibraryFileName));
        ExtractEntry(archive, package.LicensePath, Path.Combine(installFolder, LicenseFileName));
    }

    private static void ExtractEntry(ZipArchive archive, string entryPath, string destinationPath)
    {
        ZipArchiveEntry entry = archive.GetEntry(entryPath)
            ?? throw new SetupException($"The SDL3 package does not contain '{entryPath}'.");
        entry.ExtractToFile(destinationPath, overwrite: true);
    }

    /// <summary>Uses hdiutil, which is part of macOS, because .NET cannot read Apple disk images.</summary>
    private static async Task ExtractFromDiskImageAsync(byte[] packageBytes, Sdl3Package package, string installFolder)
    {
        DirectoryInfo temporaryFolder = Directory.CreateTempSubdirectory("shvlchck-setup-");

        try
        {
            string imagePath = Path.Combine(temporaryFolder.FullName, "SDL3.dmg");
            string mountPath = Path.Combine(temporaryFolder.FullName, "mounted");
            await File.WriteAllBytesAsync(imagePath, packageBytes);
            await RunDiskImageToolAsync("attach", imagePath, "-nobrowse", "-readonly", "-mountpoint", mountPath);

            try
            {
                CopyOver(Path.Combine(mountPath, package.LibraryPath), Path.Combine(installFolder, package.LibraryFileName));
                CopyOver(Path.Combine(mountPath, package.LicensePath), Path.Combine(installFolder, LicenseFileName));
            }
            finally
            {
                await RunDiskImageToolAsync("detach", mountPath);
            }
        }
        finally
        {
            temporaryFolder.Delete(recursive: true);
        }
    }

    private static void CopyOver(string sourcePath, string destinationPath)
    {
        File.Copy(sourcePath, destinationPath, overwrite: true);
    }

    private static async Task RunDiskImageToolAsync(params string[] arguments)
    {
        ProcessStartInfo startInfo = new("/usr/bin/hdiutil", arguments) { RedirectStandardOutput = true };
        using Process process = Process.Start(startInfo)
            ?? throw new SetupException("Could not start hdiutil, the macOS disk image tool.");
        string toolOutput = await process.StandardOutput.ReadToEndAsync();
        await process.WaitForExitAsync();

        if (process.ExitCode != 0)
        {
            throw new SetupException($"hdiutil {arguments[0]} failed with code {process.ExitCode}. {toolOutput}");
        }
    }
}
