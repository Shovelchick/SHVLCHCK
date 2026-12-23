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

    /// <summary>Gets the code that identifies this kind of error. It stays the same between versions.</summary>
    public string Code { get; }
}
