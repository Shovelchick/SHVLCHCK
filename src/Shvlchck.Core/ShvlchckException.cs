using Shvlchck.Core.Data;

namespace Shvlchck.Core;

/// <summary>A problem that the engine cannot continue from, with what happened and how to fix it.</summary>
public sealed class ShvlchckException : Exception
{
    /// <summary>Creates an error with a code and a message.</summary>
    /// <param name="code">The code that identifies this kind of error, such as <c>SHV1001</c>.</param>
    /// <param name="problem">What went wrong and what to do about it.</param>
    /// <param name="innerException">The error that caused this one, if there was one.</param>
    public ShvlchckException(string code, string problem, Exception? innerException = null)
        : base($"{code}: {problem}", innerException)
    {
        Code = code;
    }

    /// <summary>Creates an error for a data file, with everything that is wrong with it.</summary>
    internal ShvlchckException(string code, IReadOnlyList<DataProblem> problems)
        : this(code, string.Join(Environment.NewLine, problems))
    {
        Problems = problems;
    }

    /// <summary>Gets the code that identifies this kind of error. It stays the same between versions.</summary>
    public string Code { get; }

    /// <summary>The mistakes in a data file one by one, or nothing for other errors. The message has all of them too.</summary>
    internal IReadOnlyList<DataProblem> Problems { get; } = [];
}
