using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using Shvlchck.Cli.Export;
using Shvlchck.Cli.Setup;
using Shvlchck.Cli.Shaders;

namespace Shvlchck.Cli.Tests;

public sealed class ShaderConverterBuilderTests : IDisposable
{
    private const string FakeCMakePath = "cmake.exe";

    private readonly TemporaryFolder folder = new();
    private readonly byte[] zip = CreateZip("bin/x64/dxcompiler.dll", "bin/x64/dxil.dll", "lib/x64/SDL3.dll");
    private readonly FakeDownloads downloads;
    private readonly FakePrograms programs;

    /// <summary>What the fake CMake leaves behind when it installs the converter.</summary>
    private string[] builtFiles = ["shadercross.exe", "SDL3_shadercross.dll"];

    public ShaderConverterBuilderTests()
    {
        downloads = new FakeDownloads(HttpStatusCode.OK, zip);
        programs = new FakePrograms(RunFakeProgram);
    }

    public void Dispose()
    {
        folder.Dispose();
        downloads.Dispose();
    }

    [Fact]
    public async Task KeepsTheConverterAndItsLibrariesTogether()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "The converter is built on Windows only.");

        string converter = await CreateBuilder().BuildAsync(folder.FullPath, CreateSource());

        string programFolder = ShaderConverterBuilder.GetProgramFolder(folder.FullPath);
        Assert.Equal(Path.Combine(programFolder, "shadercross.exe"), converter);
        Assert.Equal(
            [
                "SDL3.dll", "SDL3_shadercross.dll", "built.txt", "dxcompiler.dll", "dxil.dll", "shadercross.exe",
                "spirv-cross-c-shared.dll",
            ],
            Directory.GetFiles(programFolder).Select(Path.GetFileName).Order(StringComparer.Ordinal));
        Assert.False(Directory.Exists(folder.PathTo("artifacts", "native", "shader-converter-build")));
    }

    [Fact]
    public async Task BuildsOnlyOnce()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "The converter is built on Windows only.");

        await CreateBuilder().BuildAsync(folder.FullPath, CreateSource());
        int commandCount = programs.Commands.Count;
        await CreateBuilder().BuildAsync(folder.FullPath, CreateSource());

        Assert.Equal(4, downloads.RequestedUrls.Count);
        Assert.Equal(commandCount, programs.Commands.Count);
    }

    [Fact]
    public async Task AMissingFileIsReportedAndNotMarkedAsBuilt()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "The converter is built on Windows only.");
        builtFiles = ["shadercross.exe"];

        ShaderException error = await Assert.ThrowsAsync<ShaderException>(
            () => CreateBuilder().BuildAsync(folder.FullPath, CreateSource()));

        Assert.Contains("SDL3_shadercross.dll", error.Message);
        Assert.False(File.Exists(
            Path.Combine(ShaderConverterBuilder.GetProgramFolder(folder.FullPath), ShaderConverterBuilder.ReceiptFileName)));
    }

    [Fact]
    public async Task ADownloadWithTheWrongChecksumIsNeverRun()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "The converter is built on Windows only.");

        await Assert.ThrowsAsync<SetupException>(
            () => CreateBuilder().BuildAsync(folder.FullPath, CreateSource(new string('0', 64))));

        Assert.DoesNotContain(programs.Commands, command => command.StartsWith("cmake", StringComparison.Ordinal));
    }

    [Fact]
    public void EveryPartComesFromItsOfficialProject()
    {
        string[] officialProjects =
        [
            "https://github.com/libsdl-org/",
            "https://github.com/KhronosGroup/SPIRV-Cross/",
            "https://github.com/microsoft/DirectXShaderCompiler/releases/",
        ];

        Assert.All(ShaderConverterSource.Pinned.Parts, part =>
        {
            Assert.Contains(officialProjects, project => part.Url.ToString().StartsWith(project, StringComparison.Ordinal));
            Assert.Matches("^[0-9a-f]{64}$", part.Sha256);
        });
    }

    private static byte[] CreateZip(params string[] fileNames)
    {
        using MemoryStream stream = new();

        using (ZipArchive archive = new(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (string fileName in fileNames)
            {
                archive.CreateEntry(fileName);
            }
        }

        return stream.ToArray();
    }

    /// <summary>Answers for vswhere, which finds CMake, and for CMake itself.</summary>
    private string RunFakeProgram(string program, IReadOnlyList<string> arguments)
    {
        if (program != FakeCMakePath)
        {
            return FakeCMakePath;
        }

        if (arguments[0] == "--install")
        {
            string buildFolder = arguments[1];
            string programFolder = Path.Combine(Path.GetDirectoryName(buildFolder)!, "result", "bin");
            Directory.CreateDirectory(programFolder);
            string[] files = buildFolder.EndsWith("spirv-build", StringComparison.Ordinal)
                ? ["spirv-cross-c-shared.dll"]
                : builtFiles;

            foreach (string file in files)
            {
                File.WriteAllText(Path.Combine(programFolder, file), "built");
            }
        }

        return "";
    }

    private ShaderConverterSource CreateSource(string? checksum = null)
    {
        ShaderConverterPart part = new(
            "Test", "1", new Uri("https://example.test/part.zip"), checksum ?? Convert.ToHexStringLower(SHA256.HashData(zip)));
        return new ShaderConverterSource(part, part, part, part);
    }

    private ShaderConverterBuilder CreateBuilder()
    {
        VerifiedDownloader downloader = new(new HttpClient(downloads));
        return new ShaderConverterBuilder(downloader, new CMakeFinder(programs, null), programs, TextWriter.Null);
    }
}
