using System.IO.Compression;
using Shvlchck.Cli.Export;
using Shvlchck.Cli.External;
using Shvlchck.Cli.Setup;

namespace Shvlchck.Cli.Shaders;

/// <summary>Builds SDL_shadercross, because its makers publish only the source.</summary>
internal sealed class ShaderConverterBuilder(
    VerifiedDownloader downloader,
    CMakeFinder cmakeFinder,
    IProgramRunner programs,
    TextWriter output)
{
    public const string ProgramFileName = "shadercross.exe";

    /// <summary>Written last, so that an interrupted build is not mistaken for a finished one.</summary>
    public const string ReceiptFileName = "built.txt";

    /// <summary>The converter and the libraries that it needs next to it.</summary>
    private static readonly string[] ProgramFiles =
    [
        ProgramFileName,
        "SDL3_shadercross.dll",
        "spirv-cross-c-shared.dll",
        "dxcompiler.dll",
        "dxil.dll",
        "SDL3.dll",
    ];

    public static string GetProgramFolder(string repositoryFolder)
    {
        return Path.Combine(repositoryFolder, "artifacts", "native", "shader-converter", "win-x64");
    }

    /// <summary>Returns the path of the converter, and builds it first when this version has not been built before.</summary>
    public async Task<string> BuildAsync(string repositoryFolder, ShaderConverterSource source)
    {
        string programFolder = GetProgramFolder(repositoryFolder);
        string programPath = Path.Combine(programFolder, ProgramFileName);
        string receipt = string.Join('\n', source.Parts.Select(part => part.Sha256));

        if (IsBuilt(programFolder, receipt))
        {
            return programPath;
        }

        string cmake = await cmakeFinder.FindAsync(ExportPlatform.Windows);
        string workFolder = Path.Combine(repositoryFolder, "artifacts", "native", "shader-converter-build");
        OutputFolder.Recreate(workFolder);

        string resultFolder = await CompileAsync(cmake, workFolder, source);
        OutputFolder.Recreate(programFolder);
        CopyProgram(resultFolder, programFolder);
        await File.WriteAllTextAsync(Path.Combine(programFolder, ReceiptFileName), receipt);
        Directory.Delete(workFolder, recursive: true);
        return programPath;
    }

    private static bool IsBuilt(string programFolder, string receipt)
    {
        string receiptPath = Path.Combine(programFolder, ReceiptFileName);
        return File.Exists(receiptPath) && File.ReadAllText(receiptPath) == receipt;
    }

    /// <summary>Returns a folder that has every file of the converter somewhere inside it.</summary>
    private async Task<string> CompileAsync(string cmake, string workFolder, ShaderConverterSource source)
    {
        string resultFolder = Path.Combine(workFolder, "result");
        string spirvFolder = await DownloadAsync(source.SpirvCross, Path.Combine(workFolder, "spirv"));
        string shaderCrossFolder = await DownloadAsync(source.ShaderCross, Path.Combine(workFolder, "sc"));
        string sdlFolder = await DownloadAsync(source.Sdl3, Path.Combine(workFolder, "sdl"));

        // The converter's own build looks for Microsoft's compiler in exactly this folder.
        string compilerFolder = Path.Combine(shaderCrossFolder, "external", "DirectXShaderCompiler-binaries");
        await DownloadAsync(source.DirectXShaderCompiler, compilerFolder);

        output.WriteLine("Building the shader converter. This takes about a minute, and only the first run does it.");
        await BuildWithCMakeAsync(
            cmake,
            spirvFolder,
            Path.Combine(workFolder, "spirv-build"),
            resultFolder,
            "-DSPIRV_CROSS_SHARED=ON",
            "-DSPIRV_CROSS_STATIC=OFF",
            "-DSPIRV_CROSS_CLI=OFF",
            "-DSPIRV_CROSS_ENABLE_TESTS=OFF");
        await BuildWithCMakeAsync(
            cmake,
            shaderCrossFolder,
            Path.Combine(workFolder, "sc-build"),
            resultFolder,
            "-DSDLSHADERCROSS_INSTALL=ON",
            "-DSDLSHADERCROSS_INSTALL_CPACK=OFF",
            $"-Dspirv_cross_c_shared_DIR={Path.Combine(resultFolder, "share", "spirv_cross_c_shared", "cmake")}",
            $"-DSDL3_DIR={Path.Combine(sdlFolder, "cmake")}");

        string resultPrograms = Path.Combine(resultFolder, "bin");
        CopyInto(resultPrograms, Path.Combine(compilerFolder, "bin", "x64", "dxcompiler.dll"));
        CopyInto(resultPrograms, Path.Combine(compilerFolder, "bin", "x64", "dxil.dll"));
        CopyInto(resultPrograms, Path.Combine(sdlFolder, "lib", "x64", "SDL3.dll"));
        return resultPrograms;
    }

    /// <summary>Unpacks one part. Returns the one folder inside the zip file, or the target when there are several.</summary>
    private async Task<string> DownloadAsync(ShaderConverterPart part, string targetFolder)
    {
        output.WriteLine($"Downloading {part.Url}");
        byte[] contents = await downloader.DownloadAsync(part.Url, part.Sha256);
        ZipFile.ExtractToDirectory(new MemoryStream(contents), targetFolder);

        string[] folders = Directory.GetDirectories(targetFolder);
        return folders.Length == 1 ? folders[0] : targetFolder;
    }

    private async Task BuildWithCMakeAsync(
        string cmake, string sourceFolder, string buildFolder, string resultFolder, params string[] options)
    {
        await programs.RunAsync(
            cmake, ["-S", sourceFolder, "-B", buildFolder, $"-DCMAKE_INSTALL_PREFIX={resultFolder}", .. options]);
        await programs.RunAsync(
            cmake, "--build", buildFolder, "--config", "Release", "--parallel", $"{Environment.ProcessorCount}");
        await programs.RunAsync(cmake, "--install", buildFolder, "--config", "Release");
    }

    private static void CopyInto(string folder, string filePath)
    {
        File.Copy(filePath, Path.Combine(folder, Path.GetFileName(filePath)));
    }

    private static void CopyProgram(string resultFolder, string programFolder)
    {
        foreach (string fileName in ProgramFiles)
        {
            string builtFile = Path.Combine(resultFolder, fileName);

            if (!File.Exists(builtFile))
            {
                throw new ShaderException($"The shader converter was built, but '{fileName}' is missing.");
            }

            CopyInto(programFolder, builtFile);
        }
    }
}
