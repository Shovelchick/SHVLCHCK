using Shvlchck.Cli.Export;
using Shvlchck.Cli.External;
using Shvlchck.Cli.Setup;

namespace Shvlchck.Cli.Shaders;

/// <summary>Converts the engine's shaders for Direct3D 12 and Metal. Run it after changing one.</summary>
internal sealed class ShadersCommand(
    ShaderConverterBuilder converterBuilder,
    IProgramRunner programs,
    Func<ExportPlatform> findPlatform,
    TextWriter output,
    TextWriter errors)
{
    private const string SourceExtension = ".hlsl";

    /// <summary>DXIL is for Direct3D 12, and MSL is for Metal. The converter picks the format from the file name.</summary>
    private static readonly string[] ConvertedExtensions = [".dxil", ".msl"];

    /// <summary>Where the engine's shaders are.</summary>
    public static string GetShaderFolder(string repositoryFolder)
    {
        return Path.Combine(repositoryFolder, "src", "Shvlchck.Graphics", "Shaders");
    }

    /// <summary>Where the project file of the graphics library looks for the converted shaders.</summary>
    public static string GetConvertedFolder(string shaderFolder)
    {
        return Path.Combine(shaderFolder, "Converted");
    }

    /// <summary>Converts every shader in the repository that contains the starting folder.</summary>
    public async Task<int> RunAsync(string startingFolder)
    {
        try
        {
            if (findPlatform() != ExportPlatform.Windows)
            {
                throw new ShaderException(
                    "Shaders are converted on Windows only, because Microsoft's shader compiler signs them there. The "
                        + "converted files for macOS are in the repository too.");
            }

            string repositoryFolder = FindRepository(startingFolder);
            string converter = await converterBuilder.BuildAsync(repositoryFolder, ShaderConverterSource.Pinned);
            await ConvertAsync(converter, GetShaderFolder(repositoryFolder));
            return ExitCode.Success;
        }
        catch (Exception exception) when (exception is ShaderException or ExportException or SetupException
            or ProgramFailedException or IOException or UnauthorizedAccessException)
        {
            errors.WriteLine($"Converting the shaders failed. {exception.Message}");
            return ExitCode.Failed;
        }
    }

    /// <summary>Converting writes into the engine, which only people who work on the engine itself may do.</summary>
    private static string FindRepository(string startingFolder)
    {
        Workplace workplace = Workplace.FindFrom(startingFolder);

        return workplace.OutsideGameFolder is null
            ? workplace.EngineFolder
            : throw new ShaderException(
                "The shaders belong to the engine, which a game must not change. To work on the engine itself, run this command in "
                    + $"its folder, {workplace.EngineFolder}.");
    }

    private async Task ConvertAsync(string converter, string shaderFolder)
    {
        string convertedFolder = GetConvertedFolder(shaderFolder);
        Directory.CreateDirectory(convertedFolder);

        foreach (string shaderPath in ShaderRecord.FindShaders(shaderFolder))
        {
            string shaderName = Path.GetFileName(shaderPath)[..^SourceExtension.Length];

            foreach (string extension in ConvertedExtensions)
            {
                string convertedPath = Path.Combine(convertedFolder, shaderName + extension);
                await programs.RunAsync(converter, shaderPath, "-o", convertedPath);
                output.WriteLine($"Converted {shaderName}{extension}");
            }
        }

        // Written last, so that a shader that could not be converted still counts as out of date.
        await File.WriteAllTextAsync(
            Path.Combine(convertedFolder, ShaderRecord.FileName),
            ShaderRecord.Create(shaderFolder, ShaderConverterSource.Pinned));
    }
}
