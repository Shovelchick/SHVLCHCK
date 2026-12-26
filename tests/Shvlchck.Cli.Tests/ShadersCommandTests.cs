using System.Net;
using Shvlchck.Cli.Export;
using Shvlchck.Cli.External;
using Shvlchck.Cli.Setup;
using Shvlchck.Cli.Shaders;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Cli.Tests;

public sealed class ShadersCommandTests : IDisposable
{
    private readonly TemporaryFolder folder = new();
    private readonly FakeDownloads downloads = new(HttpStatusCode.OK, []);
    private readonly StringWriter output = new();
    private readonly StringWriter errors = new();

    public ShadersCommandTests()
    {
        File.WriteAllText(folder.PathTo("Shvlchck.slnx"), "");
        Directory.CreateDirectory(ShaderFolder);
        File.WriteAllText(Path.Combine(ShaderFolder, "Star.vert.hlsl"), "vertex\nshader\n");
        File.WriteAllText(Path.Combine(ShaderFolder, "Star.frag.hlsl"), "fragment shader");
        MarkConverterAsBuilt();
    }

    private string ShaderFolder => ShadersCommand.GetShaderFolder(folder.FullPath);

    private string ConvertedFolder => ShadersCommand.GetConvertedFolder(ShaderFolder);

    public void Dispose()
    {
        folder.Dispose();
        downloads.Dispose();
    }

    [Fact]
    public async Task EveryShaderIsConvertedForBothSystems()
    {
        int exitCode = await RunAsync(ExportPlatform.Windows, ConvertPretendShader);

        Assert.Equal("", errors.ToString());
        Assert.Equal(ExitCode.Success, exitCode);
        Assert.Equal(
            ["Star.frag.dxil", "Star.frag.msl", "Star.vert.dxil", "Star.vert.msl", ShaderRecord.FileName],
            Directory.GetFiles(ConvertedFolder).Select(Path.GetFileName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task TheRecordChangesWithTheSourceButNotWithItsLineEndings()
    {
        await RunAsync(ExportPlatform.Windows, ConvertPretendShader);
        string record = ReadRecord();

        File.WriteAllText(Path.Combine(ShaderFolder, "Star.vert.hlsl"), "vertex\r\nshader\r\n");
        Assert.Equal(record, ShaderRecord.Create(ShaderFolder, ShaderConverterSource.Pinned));

        File.WriteAllText(Path.Combine(ShaderFolder, "Star.vert.hlsl"), "other\nshader\n");
        Assert.NotEqual(record, ShaderRecord.Create(ShaderFolder, ShaderConverterSource.Pinned));
    }

    [Fact]
    public async Task AMistakeInAShaderIsShownAndLeavesNoRecord()
    {
        int exitCode = await RunAsync(
            ExportPlatform.Windows, (_, _) => throw new ProgramFailedException("Star.frag.hlsl:3: unknown word"));

        Assert.Equal(ExitCode.Failed, exitCode);
        Assert.Contains("Star.frag.hlsl:3: unknown word", errors.ToString());
        Assert.False(File.Exists(Path.Combine(ConvertedFolder, ShaderRecord.FileName)));
    }

    [Fact]
    public async Task OtherSystemsAreToldToUseWindows()
    {
        int exitCode = await RunAsync(ExportPlatform.MacOS, ConvertPretendShader);

        Assert.Equal(ExitCode.Failed, exitCode);
        Assert.Contains("on Windows only", errors.ToString());
    }

    [Fact]
    public void TheConvertedShadersInTheRepositoryAreUpToDate()
    {
        string shaderFolder = ShadersCommand.GetShaderFolder(SavedSchema.FindRepository());
        string convertedFolder = ShadersCommand.GetConvertedFolder(shaderFolder);
        string record = File.ReadAllText(Path.Combine(convertedFolder, ShaderRecord.FileName)).ReplaceLineEndings("\n");

        Assert.True(
            record == ShaderRecord.Create(shaderFolder, ShaderConverterSource.Pinned),
            "A shader changed after the last conversion. Run: dotnet run --project tools/Shvlchck.Cli -- shaders");

        foreach (string shaderPath in ShaderRecord.FindShaders(shaderFolder))
        {
            string shaderName = Path.GetFileNameWithoutExtension(shaderPath);
            Assert.True(File.Exists(Path.Combine(convertedFolder, shaderName + ".dxil")));
            Assert.True(File.Exists(Path.Combine(convertedFolder, shaderName + ".msl")));
        }
    }

    /// <summary>Writes the file that the real converter would write.</summary>
    private static string ConvertPretendShader(string program, IReadOnlyList<string> arguments)
    {
        Assert.Equal(ShaderConverterBuilder.ProgramFileName, Path.GetFileName(program));
        Assert.Equal("-o", arguments[1]);
        File.WriteAllText(arguments[2], "converted");
        return "";
    }

    private Task<int> RunAsync(ExportPlatform platform, Func<string, IReadOnlyList<string>, string> runProgram)
    {
        FakePrograms programs = new(runProgram);
        ShaderConverterBuilder converterBuilder = new(
            new VerifiedDownloader(new HttpClient(downloads)), new CMakeFinder(programs, null), programs, output);
        return new ShadersCommand(converterBuilder, programs, () => platform, output, errors).RunAsync(folder.FullPath);
    }

    /// <summary>Leaves the receipt of a finished build, so that the command does not start a real one.</summary>
    private void MarkConverterAsBuilt()
    {
        string programFolder = ShaderConverterBuilder.GetProgramFolder(folder.FullPath);
        Directory.CreateDirectory(programFolder);
        File.WriteAllText(
            Path.Combine(programFolder, ShaderConverterBuilder.ReceiptFileName),
            string.Join('\n', ShaderConverterSource.Pinned.Parts.Select(part => part.Sha256)));
    }

    private string ReadRecord()
    {
        return File.ReadAllText(Path.Combine(ConvertedFolder, ShaderRecord.FileName));
    }
}
