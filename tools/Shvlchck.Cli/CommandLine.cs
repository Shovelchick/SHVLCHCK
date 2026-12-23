using Shvlchck.Cli.Export;
using Shvlchck.Cli.Setup;

namespace Shvlchck.Cli;

/// <summary>Finds the command that the user typed and runs it.</summary>
internal sealed class CommandLine(SetupCommand setup, ExportCommand export, TextWriter output, TextWriter errors)
{
    private const string Usage = """
        Usage: dotnet run --project tools/Shvlchck.Cli -- <command>

        Commands:
          setup              Download the version of SDL3 that the engine needs, and check it.
          export <program>   Make a program that runs on its own, in artifacts/export. <program> is the folder
                             that holds its project, such as samples/Window. Windows programs are exported
                             on Windows, and Mac programs on a Mac.
          help               Show this text.
        """;

    public async Task<int> RunAsync(string[] arguments)
    {
        switch (arguments)
        {
            case ["setup"]:
                return await setup.RunAsync(AppContext.BaseDirectory);

            case ["export", string programPath]:
                return await export.RunAsync(AppContext.BaseDirectory, programPath);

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
            ["export", ..] => "The export command takes one argument, the program's folder.",
            _ => $"'{arguments[0]}' is not a command.",
        };
    }
}
