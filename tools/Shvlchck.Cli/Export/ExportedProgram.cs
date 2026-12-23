using System.Text.Json;
using Shvlchck.Cli.External;

namespace Shvlchck.Cli.Export;

/// <summary>What the export needs to know about a program, read from its project file.</summary>
/// <param name="ProjectPath">The full path of the .csproj file.</param>
/// <param name="Name">The name that players see on the exported file.</param>
/// <param name="Version">The program's version, such as 1.0.0.</param>
internal sealed record ExportedProgram(string ProjectPath, string Name, string Version)
{
    /// <summary>Accepts a project file, or a folder that contains exactly one.</summary>
    public static string FindProject(string path)
    {
        string fullPath = Path.GetFullPath(path);

        if (File.Exists(fullPath) && Path.GetExtension(fullPath) == ".csproj")
        {
            return fullPath;
        }

        string[] projects = Directory.Exists(fullPath) ? Directory.GetFiles(fullPath, "*.csproj") : [];

        return projects.Length == 1
            ? projects[0]
            : throw new ExportException(
                $"Expected '{fullPath}' to be a .csproj file, or a folder with exactly one in it, but found {projects.Length}. "
                    + "Name the program's folder, such as samples/Window.");
    }

    public static async Task<ExportedProgram> ReadAsync(IProgramRunner programs, string projectPath, ExportPlatform platform)
    {
        string json = await programs.RunAsync(
            "dotnet",
            "msbuild",
            projectPath,
            "-p:Configuration=Release",
            $"-p:RuntimeIdentifier={platform.RuntimeIdentifier}",
            "-p:ShvlchckExport=true",
            "-getProperty:AssemblyName",
            "-getProperty:Version",
            "-getProperty:PublishAot");

        using JsonDocument document = JsonDocument.Parse(json);
        JsonElement properties = document.RootElement.GetProperty("Properties");

        // This is on only when the project uses the build files that know how to export.
        if (properties.GetProperty("PublishAot").GetString() != "true")
        {
            throw new ExportException(
                $"'{projectPath}' is not set up for exporting. Put it in the samples folder, "
                    + "or import build/Shvlchck.Game.props and build/Shvlchck.Game.targets the way the samples folder does.");
        }

        return new ExportedProgram(
            projectPath,
            properties.GetProperty("AssemblyName").GetString()!,
            properties.GetProperty("Version").GetString()!);
    }
}
