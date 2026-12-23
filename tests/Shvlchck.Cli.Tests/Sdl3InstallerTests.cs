using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using Shvlchck.Cli.Setup;

namespace Shvlchck.Cli.Tests;

public sealed class Sdl3InstallerTests : IDisposable
{
    private static readonly byte[] LibraryBytes = [1, 2, 3, 4];

    private readonly TemporaryFolder folder = new();

    private string InstallFolder => folder.PathTo("sdl3");

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public async Task InstallsTheLibraryAndItsLicense()
    {
        byte[] zip = CreateZip("SDL3.dll", "LICENSE.txt");
        Sdl3Package package = CreatePackage(zip);

        await InstallAsync(zip, package);

        Assert.Equal(LibraryBytes, File.ReadAllBytes(Path.Combine(InstallFolder, "SDL3.dll")));
        Assert.True(File.Exists(Path.Combine(InstallFolder, "SDL3-LICENSE.txt")));
        Assert.True(Sdl3Installer.IsInstalled(InstallFolder, package));
    }

    [Fact]
    public async Task RejectsAPackageWithTheWrongChecksumAndWritesNothing()
    {
        byte[] zip = CreateZip("SDL3.dll", "LICENSE.txt");
        Sdl3Package package = CreatePackage(zip) with { Sha256 = new string('0', 64) };

        SetupException error = await Assert.ThrowsAsync<SetupException>(() => InstallAsync(zip, package));

        Assert.Contains(package.Sha256, error.Message);
        Assert.Contains(Convert.ToHexStringLower(SHA256.HashData(zip)), error.Message);
        Assert.False(Directory.Exists(InstallFolder));
    }

    [Fact]
    public async Task ReportsAFailedDownload()
    {
        Sdl3Package package = CreatePackage([]);

        SetupException error = await Assert.ThrowsAsync<SetupException>(
            () => InstallAsync([], package, HttpStatusCode.NotFound));

        Assert.Contains(package.Url.ToString(), error.Message);
        Assert.False(Directory.Exists(InstallFolder));
    }

    [Fact]
    public async Task APackageWithoutTheLibraryIsNotMarkedAsInstalled()
    {
        byte[] zip = CreateZip("LICENSE.txt");
        Sdl3Package package = CreatePackage(zip);

        SetupException error = await Assert.ThrowsAsync<SetupException>(() => InstallAsync(zip, package));

        Assert.Contains("SDL3.dll", error.Message);
        Assert.False(File.Exists(Path.Combine(InstallFolder, Sdl3Installer.ReceiptFileName)));
    }

    [Fact]
    public async Task AnOlderPackageIsReplaced()
    {
        byte[] zip = CreateZip("SDL3.dll", "LICENSE.txt");
        Sdl3Package package = CreatePackage(zip);
        Directory.CreateDirectory(InstallFolder);
        File.WriteAllBytes(Path.Combine(InstallFolder, "SDL3.dll"), [9]);
        File.WriteAllText(Path.Combine(InstallFolder, Sdl3Installer.ReceiptFileName), "older checksum");
        Assert.False(Sdl3Installer.IsInstalled(InstallFolder, package));

        await InstallAsync(zip, package);

        Assert.Equal(LibraryBytes, File.ReadAllBytes(Path.Combine(InstallFolder, "SDL3.dll")));
        Assert.True(Sdl3Installer.IsInstalled(InstallFolder, package));
    }

    private async Task InstallAsync(byte[] download, Sdl3Package package, HttpStatusCode status = HttpStatusCode.OK)
    {
        using HttpClient httpClient = new(new FakeDownloads(status, download));
        await new Sdl3Installer(new VerifiedDownloader(httpClient)).InstallAsync(InstallFolder, package);
    }

    private static Sdl3Package CreatePackage(byte[] packageBytes)
    {
        return Sdl3Package.Windows with { Sha256 = Convert.ToHexStringLower(SHA256.HashData(packageBytes)) };
    }

    private static byte[] CreateZip(params string[] entryNames)
    {
        using MemoryStream stream = new();

        using (ZipArchive archive = new(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (string entryName in entryNames)
            {
                using Stream entry = archive.CreateEntry(entryName).Open();
                entry.Write(LibraryBytes);
            }
        }

        return stream.ToArray();
    }
}
