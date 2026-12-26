namespace Shvlchck.Core.Data;

/// <summary>Which program makes the files of one kind, and how they say what version they have.</summary>
/// <param name="VersionProperty">The name of the value that holds the version.</param>
/// <param name="AdviceForOlder">What to do with a file of an older version.</param>
/// <param name="AdviceForNewer">What to do with a file of a newer version.</param>
internal sealed record DataFileOrigin(string VersionProperty, string AdviceForOlder, string AdviceForNewer)
{
    /// <summary>The files of the engine and its games.</summary>
    public static DataFileOrigin Engine { get; } = new(
        DataFileShape.VersionProperty,
        "The file was made for an older version of this program. Change it to fit the current format first.",
        "The file was made for a newer version of this program, so update the program.");

    /// <summary>
    /// Whether another program writes the files, which the engine only reads. Such a file does not name a schema, can say
    /// null for a value that may be left out, and can leave out values for which the C# type has a default.
    /// </summary>
    public bool IsOtherProgram { get; init; }
}
