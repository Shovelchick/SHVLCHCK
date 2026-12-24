using System.ComponentModel;
using System.Diagnostics;

namespace Shvlchck.Cli.External;

/// <summary>Runs real programs.</summary>
internal sealed class ProgramRunner : IProgramRunner
{
    public async Task<string> RunAsync(string program, params IReadOnlyList<string> arguments)
    {
        using Process process = Start(program, arguments, isOutputHidden: true);

        // Both are read at the same time, because a program stops when the output nobody reads fills up.
        Task<string> output = process.StandardOutput.ReadToEndAsync();
        Task<string> errors = process.StandardError.ReadToEndAsync();
        await Task.WhenAll(output, errors, process.WaitForExitAsync());

        if (process.ExitCode != 0)
        {
            throw new ProgramFailedException(
                $"This command failed with code {process.ExitCode}: {program} {string.Join(' ', arguments)}"
                    + $"{Environment.NewLine}{await output}{await errors}");
        }

        return await output;
    }

    public async Task<int> RunVisiblyAsync(string program, params IReadOnlyList<string> arguments)
    {
        using Process process = Start(program, arguments, isOutputHidden: false);
        await process.WaitForExitAsync();
        return process.ExitCode;
    }

    private static Process Start(string program, IReadOnlyList<string> arguments, bool isOutputHidden)
    {
        ProcessStartInfo startInfo = new(program, arguments)
        {
            RedirectStandardOutput = isOutputHidden,
            RedirectStandardError = isOutputHidden,
        };

        try
        {
            return Process.Start(startInfo)
                ?? throw new ProgramFailedException($"Could not start '{program}'.");
        }
        catch (Win32Exception exception)
        {
            throw new ProgramFailedException($"Could not start '{program}'. {exception.Message}", exception);
        }
    }
}
