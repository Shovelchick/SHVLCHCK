using Shvlchck.Cli.Data;
using Shvlchck.Cli.Export;
using Shvlchck.Cli.New;
using Shvlchck.Cli.Run;
using Shvlchck.Cli.Setup;
using Shvlchck.Cli.Shaders;
using Shvlchck.Cli.Songs;
using Shvlchck.Cli.Sounds;

namespace Shvlchck.Cli;

/// <summary>Finds the command that the user typed and runs it.</summary>
internal sealed class CommandLine(
    SetupCommand setup,
    NewCommand newGame,
    RunCommand run,
    CheckCommand check,
    PackCommand pack,
    ExportCommand export,
    ShadersCommand shaders,
    SoundsCommand sounds,
    SongCommand song,
    TextWriter output,
    TextWriter errors)
{
    private const string Usage = """
        Usage: dotnet run --project tools/Shvlchck.Cli -- <command>
        In the folder of a game outside the engine's: dotnet run --project engine -- <command>, with . as the <program>.

        Commands:
          setup              Download the version of SDL3 that the engine needs, and check it.
          check <program>    Read all of a program's data without starting it, and list every problem. <program> is the
                             folder that holds its project or its src folder, such as games/Breakout.
          new <Name> <folder>
                             Make a small game that works right away, with a test. The name looks like this: StarCatch.
                             Without <folder>, it is in games/<Name> of the engine. With <folder>, an empty or new one
                             outside the engine, the game is there and never changes the engine.
          run <program> <options>
                             Build a game and play it without a window, faster than real time. Prints the game's state,
                             and saves it with the screenshots in artifacts/runs. It needs --steps, --input or both:
                               --steps <number>       How many steps to play. Without it, as many as the input has.
                               --input <file>         What the player does: a script (.txt) or a recording (.json).
                               --seed <number>        What the random numbers follow from. 0 if it is not given.
                               --screenshots <steps>  After which steps to save a picture, such as 0,60,end.
                               --size <size>          The size of the pictures, such as 640x360.
                               --output <folder>      Where to save instead. Files there with the same names are replaced.
                             It returns 0 when all went well, 1 for a problem that is not in the game's code, such as a
                             data file, 2 for wrong options, 3 when the game's code failed or never finished, and 4 when
                             the game does not build.
          pack <program>     Check a program's data, and put it into one file in artifacts/pack. The export command
                             does this by itself.
          export <program>   Make a program that runs on its own, as a zip in its release folder, such as
                             games/Breakout/release. Windows programs are exported on Windows, and Mac programs on a
                             Mac.
          sounds <program>   Make a game's simple sounds from the descriptions in its src/sounds folder. They become WAV
                             files in src/data/sounds. Run it again after changing a description.
          song <file> <wav>  Play a project file of the Soundtrack Editor into a WAV file, to listen to it: the intro, and
                             then the loop twice. Without <wav>, it is saved in artifacts/songs.
          shaders            Convert the shaders in src/Shvlchck.Graphics/Shaders after changing one. Only on Windows.
          help               Show this text.
        """;

    public async Task<int> RunAsync(string[] arguments)
    {
        switch (arguments)
        {
            case ["setup"]:
                return await setup.RunAsync(AppContext.BaseDirectory);

            case ["new", string name]:
                return newGame.Run(AppContext.BaseDirectory, name);

            case ["new", string name, string gameFolder]:
                return newGame.Run(AppContext.BaseDirectory, name, gameFolder);

            case ["run", string programPath, .. string[] options] when !programPath.StartsWith('-'):
                return await run.RunAsync(programPath, options);

            case ["check", string programPath]:
                return check.Run(programPath);

            case ["pack", string programPath]:
                return pack.Run(programPath);

            case ["export", string programPath]:
                return await export.RunAsync(programPath);

            case ["sounds", string programPath]:
                return sounds.Run(programPath);

            case ["song", string songPath]:
                return song.Run(AppContext.BaseDirectory, songPath);

            case ["song", string songPath, string wavPath]:
                return song.Run(AppContext.BaseDirectory, songPath, wavPath);

            case ["shaders"]:
                return await shaders.RunAsync(AppContext.BaseDirectory);

            case ["help" or "--help" or "-h"]:
                output.WriteLine(Usage);
                return ExitCode.Success;

            default:
                errors.WriteLine(DescribeMistake(arguments));
                errors.WriteLine();
                errors.WriteLine(Usage);
                return ExitCode.WrongUsage;
        }
    }

    private static string DescribeMistake(string[] arguments)
    {
        return arguments switch
        {
            [] => "No command was given.",
            ["setup", ..] => "The setup command takes no arguments.",
            ["new", ..] => "The new command takes the game's name, such as StarCatch, and then a folder if the game should be outside the engine's.",
            ["run", ..] => "The run command takes the program's folder first, and then its options.",
            ["check", ..] => "The check command takes one argument, the program's folder.",
            ["pack", ..] => "The pack command takes one argument, the program's folder.",
            ["export", ..] => "The export command takes one argument, the program's folder.",
            ["sounds", ..] => "The sounds command takes one argument, the program's folder.",
            ["song", ..] => "The song command takes the song's project file, and then the WAV file to save if you want to choose it.",
            ["shaders", ..] => "The shaders command takes no arguments.",
            _ => $"'{arguments[0]}' is not a command.",
        };
    }
}
