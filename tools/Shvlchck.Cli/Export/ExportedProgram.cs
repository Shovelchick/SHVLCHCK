using System.Text.Json;
using Shvlchck.Cli.External;

namespace Shvlchck.Cli.Export;

/// <summary>What the export needs to know about a program, read from its project file.</summary>
/// <param name="ProjectPath">The full path of the .csproj file.</param>
/// <param name="Name">The name that the build gives the program. Players see the title of the game instead.</param>
/// <param name="DotNetFolder">The folder of the .NET package that the program is compiled with.</param>
internal sealed record ExportedProgram(string ProjectPath, string Name, string DotNetFolder)
{
    /// <summary>What .NET calls the part of itself that every program uses.</summary>
    private const string DotNetName = "Microsoft.NETCore.App";

    /// <summary>
    /// Games keep everything that is needed to work on them in this folder. Other files of the game can then be next to it.
    /// </summary>
    internal const string SourceFolderName = "src";

    /// <summary>Accepts a project file, or a folder that contains exactly one, either directly or in its src folder.</summary>
    public static string FindProject(string path)
    {
        string fullPath = Path.GetFullPath(path);

        if (File.Exists(fullPath) && Path.GetExtension(fullPath) == ".csproj")
        {
            return fullPath;
        }

        string[] projects = FindProjectsIn(fullPath);

        if (projects.Length == 0)
        {
            projects = FindProjectsIn(Path.Combine(fullPath, SourceFolderName));
        }

        return projects.Length == 1
            ? projects[0]
            : throw new ExportException(
                $"Expected '{fullPath}' to be a .csproj file, or a folder with exactly one in it or in its "
                    + $"{SourceFolderName} folder, but found {projects.Length}. Name the program's folder, such as games/Window, or . when you are in it.");
    }

    private static string[] FindProjectsIn(string folder)
    {
        return Directory.Exists(folder) ? Directory.GetFiles(folder, "*.csproj") : [];
    }

    public static async Task<ExportedProgram> ReadAsync(IProgramRunner programs, string projectPath, ExportPlatform platform)
    {
        string json = await programs.RunAsync(
            "dotnet",
            "msbuild",
            projectPath,
            "-restore",
            "-target:ResolveFrameworkReferences",
            "-p:Configuration=Release",
            $"-p:RuntimeIdentifier={platform.RuntimeIdentifier}",
            "-p:ShvlchckExport=true",
            "-getProperty:AssemblyName",
            "-getProperty:PublishAot",
            "-getItem:ResolvedRuntimePack");

        using JsonDocument document = JsonDocument.Parse(json);
        JsonElement properties = document.RootElement.GetProperty("Properties");

        // This is on only when the project uses the build files that know how to export.
        if (properties.GetProperty("PublishAot").GetString() != "true")
        {
            throw new ExportException(
                $"'{projectPath}' is not set up for exporting. Put it in the games folder, "
                    + "or import build/Shvlchck.Game.props and build/Shvlchck.Game.targets the way the games folder does.");
        }

        return new ExportedProgram(
            projectPath,
            properties.GetProperty("AssemblyName").GetString()!,
            FindDotNetFolder(document.RootElement));
    }

    private static string FindDotNetFolder(JsonElement project)
    {
        JsonElement package = project.GetProperty("Items").GetProperty("ResolvedRuntimePack").EnumerateArray()
            .FirstOrDefault(package => package.GetProperty("FrameworkName").GetString() == DotNetName);

        return package.ValueKind == JsonValueKind.Object
            ? package.GetProperty("PackageDirectory").GetString()!
            : throw new ExportException(
                $"The build did not say where its package {DotNetName} is, which has the licenses that a game must contain.");
    }
}
