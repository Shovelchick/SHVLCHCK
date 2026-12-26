using Shvlchck.Cli.Export;
using Shvlchck.Cli.Setup;

namespace Shvlchck.Cli.New;

/// <summary>Makes a new game from games/Starter. That is a real game with tests of its own, so a copy always works.</summary>
internal sealed class NewCommand(TextWriter output, TextWriter errors)
{
    private const string SolutionName = "Shvlchck.slnx";

    /// <param name="startingFolder">Any folder inside the engine's repository, or inside a game that has a folder of its own.</param>
    /// <param name="name">The name of the game, such as StarCatch.</param>
    /// <param name="gameFolder">
    /// An empty or new folder outside the repository for the game. Without it, the game is made in the repository.
    /// </param>
    public int Run(string startingFolder, string name, string? gameFolder = null)
    {
        try
        {
            Workplace workplace = Workplace.FindFrom(startingFolder);
            GameName gameName = new(name);

            if (gameFolder is not null)
            {
                CreateOutside(workplace.EngineFolder, gameFolder, gameName);
            }
            else if (workplace.OutsideGameFolder is null)
            {
                CreateInRepository(workplace.EngineFolder, gameName);
            }
            else
            {
                throw new NewGameException(
                    "Say where the new game should be, with a folder after its name. Without one it would be made in the engine's "
                        + "folder, which a game must not change.");
            }

            return ExitCode.Success;
        }
        catch (Exception exception) when (exception
            is NewGameException or SetupException or IOException or UnauthorizedAccessException)
        {
            errors.WriteLine($"New failed. {exception.Message}");
            return ExitCode.Failed;
        }
    }

    private void CreateInRepository(string repositoryFolder, GameName name)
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

        StarterCopy.CopyFolder(
            Path.Combine(repositoryFolder, StarterCopy.StarterFolder), Path.Combine(repositoryFolder, gameFolder), name);
        StarterCopy.CopyFolder(
            Path.Combine(repositoryFolder, StarterCopy.StarterTestsFolder), Path.Combine(repositoryFolder, testsFolder), name);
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

    private void CreateOutside(string engineFolder, string gameFolder, GameName name)
    {
        string fullGameFolder = Path.TrimEndingDirectorySeparator(Path.GetFullPath(gameFolder));
        OutsideGame.Create(engineFolder, fullGameFolder, name);

        output.WriteLine($"""
            Created the game in {fullGameFolder}. It uses the engine in {engineFolder}, and never changes it.
            If the engine moves, write its new path in {Workplace.EngineFolderFileName}. No other file has it.
            AGENTS.md says how to work on the game. An AI model should read it first.
            The title and publisher that players see are in src/data/game.json.
            The menus and their texts are in src/data/menus.json.
            Players read docs/manual.md, so change it along with the game.

            Run everything in the game's folder: cd "{fullGameFolder}"

            Play it:           dotnet run --project src
            Test it:           dotnet test
            Check its data:    dotnet run --project engine -- check .
            Look at it:        dotnet run --project engine -- run . --steps 120 --screenshots end
            Give it to others: dotnet run --project engine -- export .

            {Path.Combine(engineFolder, "docs", "man", "AI-Guide.md")} explains how to go on.
            """);
    }

    private static void ThrowIfTaken(string repositoryFolder, string folder)
    {
        if (Path.Exists(Path.Combine(repositoryFolder, folder)))
        {
            throw new NewGameException($"{folder} already exists. Choose another name.");
        }
    }
}
