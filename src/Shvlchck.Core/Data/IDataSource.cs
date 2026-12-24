namespace Shvlchck.Core.Data;

/// <summary>Where a game's data comes from.</summary>
internal interface IDataSource : IDisposable
{
    /// <summary>Gets the names of all files, with / between folders, in upper and lower case as they really are.</summary>
    IReadOnlyCollection<string> FileNames { get; }

    /// <summary>Gets the whole contents of a file that is in <see cref="FileNames"/>.</summary>
    byte[] Read(string name);

    /// <summary>Says where a file is, for error messages.</summary>
    string Describe(string name);
}
