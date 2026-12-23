using Shvlchck.Cli.External;

namespace Shvlchck.Cli.Tests;

/// <summary>Stands in for compilers and other tools: remembers each command and does what the test asks.</summary>
internal sealed class FakePrograms(Func<string, IReadOnlyList<string>, string> run) : IProgramRunner
{
    public List<string> Commands { get; } = [];

    public Task<string> RunAsync(string program, params IReadOnlyList<string> arguments)
    {
        Commands.Add($"{Path.GetFileNameWithoutExtension(program)} {string.Join(' ', arguments)}");
        return Task.FromResult(run(program, arguments));
    }
}
