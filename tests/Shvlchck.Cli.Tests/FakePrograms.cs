using Shvlchck.Cli.External;

namespace Shvlchck.Cli.Tests;

/// <summary>Stands in for compilers and other tools: remembers each command and does what the test asks.</summary>
internal sealed class FakePrograms(Func<string, IReadOnlyList<string>, string> run) : IProgramRunner
{
    public List<string> Commands { get; } = [];

    /// <summary>What a program that is run visibly returns.</summary>
    public int ExitCode { get; init; }

    public Task<string> RunAsync(string program, params IReadOnlyList<string> arguments)
    {
        Commands.Add($"{Path.GetFileNameWithoutExtension(program)} {string.Join(' ', arguments)}");
        return Task.FromResult(run(program, arguments));
    }

    public async Task<int> RunVisiblyAsync(string program, params IReadOnlyList<string> arguments)
    {
        await RunAsync(program, arguments);
        return ExitCode;
    }
}
