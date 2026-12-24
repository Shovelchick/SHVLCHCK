using System.Security.Cryptography;
using System.Text;

namespace Shvlchck.Cli.Shaders;

/// <summary>Remembers what the converted shaders were made from, so that a test can tell when they are out of date.</summary>
internal static class ShaderRecord
{
    public const string FileName = "converted-from.txt";

    /// <summary>Lists the converter's version, and each shader with the checksum of its source.</summary>
    public static string Create(string shaderFolder, ShaderConverterSource converter)
    {
        StringBuilder record = new();
        record.Append("The shaders command writes this file. ")
            .Append("It lists the parts of the converter, then each shader and its checksum.\n\n");
        record.Append(converter.Describe()).Append("\n\n");

        foreach (string shaderPath in FindShaders(shaderFolder))
        {
            record.Append($"{Path.GetFileName(shaderPath)} {CalculateChecksum(shaderPath)}\n");
        }

        return record.ToString();
    }

    /// <summary>Gives the HLSL files in the same order on every computer.</summary>
    public static IReadOnlyList<string> FindShaders(string shaderFolder)
    {
        return [.. Directory.GetFiles(shaderFolder, "*.hlsl").Order(StringComparer.Ordinal)];
    }

    /// <summary>Line endings do not count, because Git changes them on Windows.</summary>
    private static string CalculateChecksum(string shaderPath)
    {
        string source = File.ReadAllText(shaderPath).ReplaceLineEndings("\n");
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(source)));
    }
}
