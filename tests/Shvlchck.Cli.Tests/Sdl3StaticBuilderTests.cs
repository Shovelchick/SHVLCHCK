using System.Net;
using Shvlchck.Cli.Export;
using Shvlchck.Cli.Setup;

namespace Shvlchck.Cli.Tests;

public sealed class Sdl3StaticBuilderTests : IDisposable
{
    private static readonly ExportPlatform Platform = ExportPlatform.MacOS;

    private readonly TemporaryFolder folder = new();
    private readonly FakeDownloads downloads = new(HttpStatusCode.OK, FakeSdl3Build.SourceZip);
    private readonly FakePrograms programs = new((_, arguments) =>
    {
        FakeSdl3Build.Run(arguments, Platform);
        return "";
    });

    private string LibraryFolder => Sdl3StaticBuilder.GetLibraryFolder(folder.FullPath, Platform);

    private Workplace Workplace => new(folder.FullPath, OutsideGameFolder: null);

    public void Dispose()
    {
        folder.Dispose();
        downloads.Dispose();
    }

    [Fact]
    public async Task KeepsWhatAnExportNeedsAndCleansUpTheRest()
    {
        await BuildAsync(Platform);

        Assert.Equal("library", ReadResult("libSDL3.a"));
        Assert.Equal("license", ReadResult("SDL3-LICENSE.txt"));
        Assert.Equal("-lm", ReadResult(Sdl3StaticBuilder.LinkerArgumentsFileName).Trim());
        Assert.False(Directory.Exists(folder.PathTo("artifacts", "native", "sdl3-build")));
    }

    [Fact]
    public async Task ConfiguresAStaticLibraryThenBuildsThenInstalls()
    {
        await BuildAsync(Platform);

        Assert.Equal(3, programs.Commands.Count);
        Assert.Contains("-DSDL_STATIC=ON", programs.Commands[0]);
        Assert.Contains("-DSDL_SHARED=OFF", programs.Commands[0]);
        Assert.Contains("-DCMAKE_OSX_ARCHITECTURES=arm64", programs.Commands[0]);
        Assert.Contains("--build", programs.Commands[1]);
        Assert.Contains("--install", programs.Commands[2]);
    }

    [Fact]
    public async Task BuildsOnlyOnce()
    {
        await BuildAsync(Platform);
        await BuildAsync(Platform);

        Assert.Single(downloads.RequestedUrls);
        Assert.Equal(3, programs.Commands.Count);
    }

    [Fact]
    public async Task BuildsAgainWhenTheOptionsChange()
    {
        await BuildAsync(Platform);
        await BuildAsync(Platform with { CMakeOptions = ["-DNEW=ON"] });

        Assert.Equal(2, downloads.RequestedUrls.Count);
    }

    [Fact]
    public async Task RejectsSourceWithTheWrongChecksumBeforeUnpackingIt()
    {
        Sdl3Source source = FakeSdl3Build.Source with { Sha256 = new string('0', 64) };

        await Assert.ThrowsAsync<SetupException>(() => CreateBuilder().BuildAsync(Workplace, source, Platform));

        Assert.Empty(programs.Commands);
        Assert.False(Directory.Exists(folder.PathTo("artifacts")));
    }

    [Fact]
    public async Task ABuildThatMakesNoLibraryIsNotMarkedAsBuilt()
    {
        ExportPlatform platform = Platform with { Sdl3LibraryFileName = "libOther.a" };
        FakePrograms otherPrograms = new((_, arguments) =>
        {
            FakeSdl3Build.Run(arguments, Platform);
            return "";
        });

        ExportException error = await Assert.ThrowsAsync<ExportException>(
            () => CreateBuilder(otherPrograms).BuildAsync(Workplace, FakeSdl3Build.Source, platform));

        Assert.Contains("libOther.a", error.Message);
        Assert.False(File.Exists(Path.Combine(LibraryFolder, Sdl3StaticBuilder.ReceiptFileName)));
    }

    [Fact]
    public void TheSourceIsTheSameReleaseAsTheDevelopmentLibrary()
    {
        const string OfficialRelease = "https://github.com/libsdl-org/SDL/releases/download/release-3.4.22/";

        Assert.StartsWith(OfficialRelease, Sdl3Source.Pinned.Url.ToString());
        Assert.StartsWith(OfficialRelease, Sdl3Package.Windows.Url.ToString());
    }

    private Task BuildAsync(ExportPlatform platform)
    {
        return CreateBuilder().BuildAsync(Workplace, FakeSdl3Build.Source, platform);
    }

    private Sdl3StaticBuilder CreateBuilder(FakePrograms? replacement = null)
    {
        FakePrograms chosen = replacement ?? programs;
        VerifiedDownloader downloader = new(new HttpClient(downloads));
        return new Sdl3StaticBuilder(
            downloader, FakeSdl3Build.CreateCMakeFinder(folder, chosen), chosen, TextWriter.Null);
    }

    private string ReadResult(string fileName)
    {
        return File.ReadAllText(Path.Combine(LibraryFolder, fileName));
    }
}
