using System.Text;
using Shvlchck.Cli.Export;
using Shvlchck.Cli.Setup;

namespace Shvlchck.Cli.New;

/// <summary>Makes a new game from games/Starter. That is a real game with tests of its own, so a copy always works.</summary>
internal sealed class NewCommand(TextWriter output, TextWriter errors)
{
    private const string SolutionName = "Shvlchck.slnx";
    private const string StarterName = "Starter";
    private const string StarterFolder = "games/Starter";
    private const string StarterTestsFolder = "tests/Shvlchck.Starter.Tests";

    /// <summary>What a build and an export make. It belongs to Starter and not to the new game.</summary>
    private static readonly string[] OutputFolders = ["bin", "obj", "release"];

    /// <summary>In these the name is replaced. Pictures and sounds are copied as they are.</summary>
    private static readonly string[] TextExtensions = [".cs", ".csproj", ".json", ".md", ".txt"];

    /// <param name="startingFolder">Any folder inside the engine's repository.</param>
    /// <param name="name">The name of the game, such as StarCatch.</param>
    public int Run(string startingFolder, string name)
    {
        try
        {
            Create(RepositoryFolder.FindFrom(startingFolder), new GameName(name));
            return ExitCode.Success;
        }
        catch (Exception exception) when (exception
            is NewGameException or SetupException or IOException or UnauthorizedAccessException)
        {
            errors.WriteLine($"New failed. {exception.Message}");
            return ExitCode.Failed;
        }
    }

    private void Create(string repositoryFolder, GameName name)
    {
        string gameFolder = $"games/{name.Code}";
        string sourceFolder = $"{gameFolder}/{ExportedProgram.SourceFolderName}";
        string testsFolder = $"tests/Shvlchck.{name.Code}.Tests";
        ThrowIfTaken(repositoryFolder, gameFolder);
        ThrowIfTaken(repositoryFolder, testsFolder);

        // The solution comes first, because it is the only file here that can have a problem of its own.
        string solutionPath = Path.Combine(repositoryFolder, SolutionName);
        string solution = File.ReadAllText(solutionPath);
        solution = SolutionFile.AddProject(solution, "games", $"{sourceFolder}/{name.Code}.csproj");
        solution = SolutionFile.AddProject(solution, "tests", $"{testsFolder}/Shvlchck.{name.Code}.Tests.csproj");

        CopyFolder(Path.Combine(repositoryFolder, StarterFolder), Path.Combine(repositoryFolder, gameFolder), name);
        CopyFolder(Path.Combine(repositoryFolder, StarterTestsFolder), Path.Combine(repositoryFolder, testsFolder), name);
        File.WriteAllText(solutionPath, solution);

        output.WriteLine($"""
            Created the game in {gameFolder} and its test in {testsFolder}, and added both to {SolutionName}.
            The title and publisher that players see are in {sourceFolder}/data/game.json.
            The menus and their texts are in {sourceFolder}/data/menus.json.
            Players read {gameFolder}/docs/manual.md, so change it along with the game.
            Visitors find the game through games/README.md, so add it there.

            Play it:           dotnet run --project {sourceFolder}
            Test it:           dotnet test --project {testsFolder}
            Check its data:    dotnet run --project tools/Shvlchck.Cli -- check {gameFolder}
            Look at it:        dotnet run --project tools/Shvlchck.Cli -- run {gameFolder} --steps 120 --screenshots end

            docs/man/AI-Guide.md explains how to go on.
            """);
    }

    private static void ThrowIfTaken(string repositoryFolder, string folder)
    {
        if (Path.Exists(Path.Combine(repositoryFolder, folder)))
        {
            throw new NewGameException($"{folder} already exists. Choose another name.");
        }
    }

    private static void CopyFolder(string source, string target, GameName name)
    {
        if (!Directory.Exists(source))
        {
            throw new NewGameException($"New games are copies of '{source}', which does not exist. Get it back from Git, then try again.");
        }

        foreach (string sourcePath in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            string relativePath = Path.GetRelativePath(source, sourcePath);

            if (relativePath.Split(Path.DirectorySeparatorChar).Any(OutputFolders.Contains))
            {
                continue;
            }

            string targetPath = Path.Combine(target, relativePath.Replace(StarterName, name.Code));
            Directory.CreateDirectory(Path.GetDirectoryName(targetPath)!);
            CopyFile(sourcePath, targetPath, name);
        }
    }

    private static void CopyFile(string sourcePath, string targetPath, GameName name)
    {
        if (!TextExtensions.Contains(Path.GetExtension(sourcePath)))
        {
            File.Copy(sourcePath, targetPath);
            return;
        }

        StringBuilder text = new(File.ReadAllText(sourcePath));

        // The name alone comes last, because the others contain it.
        text.Replace($"# {StarterName}", $"# {name.Title}")
            .Replace($"\"title\": \"{StarterName}\"", $"\"title\": \"{name.Title}\"")
            .Replace($"\"heading\": \"{StarterName}\"", $"\"heading\": \"{name.Title}\"")
            .Replace("\"id\": \"starter\"", $"\"id\": \"{name.Id}\"")
            .Replace(StarterName, name.Code);
        File.WriteAllText(targetPath, text.ToString());
    }
}
