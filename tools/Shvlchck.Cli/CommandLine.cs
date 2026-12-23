using Shvlchck.Cli.Setup;

namespace Shvlchck.Cli;

/// <summary>Finds the command that the user typed and runs it.</summary>
internal sealed class CommandLine(SetupCommand setup, TextWriter output, TextWriter errors)
{
    private const string Usage = """
        Usage: dotnet run --project tools/Shvlchck.Cli -- <command>

        Commands:
          setup    Download the version of SDL3 that the engine needs, and check it.
          help     Show this text.
        """;

    public async Task<int> RunAsync(string[] arguments)
    {
        switch (arguments)
        {
            case ["setup"]:
                return await setup.RunAsync(AppContext.BaseDirectory);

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
            _ => $"'{arguments[0]}' is not a command.",
        };
    }
}
