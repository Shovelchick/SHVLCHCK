namespace Shvlchck.Cli.External;

/// <summary>Runs other programs, such as compilers. Tests replace it, so that they do not need those programs.</summary>
internal interface IProgramRunner
{
    /// <summary>Runs a program until it ends, and returns what it wrote to its standard output.</summary>
    /// <exception cref="ProgramFailedException">The program could not start, or it reported a failure.</exception>
    Task<string> RunAsync(string program, params IReadOnlyList<string> arguments);

    /// <summary>Runs a program until it ends, shows everything that it writes, and returns its exit code.</summary>
    /// <exception cref="ProgramFailedException">The program could not start.</exception>
    Task<int> RunVisiblyAsync(string program, params IReadOnlyList<string> arguments);
}
