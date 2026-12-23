using Shvlchck.Cli.Data;
using Shvlchck.Cli.Export;
using Shvlchck.Cli.Setup;
using Shvlchck.Cli.Shaders;

namespace Shvlchck.Cli;

/// <summary>Finds the command that the user typed and runs it.</summary>
internal sealed class CommandLine(
    SetupCommand setup,
    CheckCommand check,
    PackCommand pack,
    ExportCommand export,
    ShadersCommand shaders,
    TextWriter output,
    TextWriter errors)
{
    private const string Usage = """
        Usage: dotnet run --project tools/Shvlchck.Cli -- <command>

        Commands:
          setup              Download the version of SDL3 that the engine needs, and check it.
          check <program>    Read all of a program's data without starting it, and list every problem. <program> is the
                             folder that holds its project, such as samples/Window.
          pack <program>     Check a program's data, and put it into one file in artifacts/pack. The export command
                             does this by itself.
          export <program>   Make a program that runs on its own, in artifacts/export. Windows programs
                             are exported on Windows, and Mac programs on a Mac.
          shaders            Convert the shaders in src/Shvlchck.Graphics/Shaders after changing one. Only on Windows.
          help               Show this text.
        """;

    public async Task<int> RunAsync(string[] arguments)
    {
        switch (arguments)
        {
            case ["setup"]:
                return await setup.RunAsync(AppContext.BaseDirectory);

            case ["check", string programPath]:
                return check.Run(programPath);

            case ["pack", string programPath]:
                return pack.Run(AppContext.BaseDirectory, programPath);

            case ["export", string programPath]:
                return await export.RunAsync(AppContext.BaseDirectory, programPath);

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
            ["check", ..] => "The check command takes one argument, the program's folder.",
            ["pack", ..] => "The pack command takes one argument, the program's folder.",
            ["export", ..] => "The export command takes one argument, the program's folder.",
            ["shaders", ..] => "The shaders command takes no arguments.",
            _ => $"'{arguments[0]}' is not a command.",
        };
    }
}
