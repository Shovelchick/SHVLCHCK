namespace Shvlchck.Core.Data;

/// <summary>The names of all the files in a game's data. Upper and lower case must match on every system.</summary>
internal sealed class DataFileIndex(IEnumerable<string> names)
{
    private readonly HashSet<string> names = new(names, StringComparer.Ordinal);

    public IReadOnlyCollection<string> Names => names;

    /// <summary>Returns null when the file is there, or the reason why it is not and how to fix it.</summary>
    public MissingFile? FindMistake(string name)
    {
        if (DataNames.FindMistake(name) is string mistake)
        {
            return new MissingFile(DataErrorCodes.NameNotAllowed, mistake);
        }

        return names.Contains(name) ? null : new MissingFile(DataErrorCodes.FileNotFound, DescribeMissing(name));
    }

    private string DescribeMissing(string name)
    {
        string? otherCase = names.FirstOrDefault(other => string.Equals(name, other, StringComparison.OrdinalIgnoreCase));

        if (otherCase is not null)
        {
            return $"There is no data file '{name}', only '{otherCase}'. Upper and lower case must match exactly. "
                + $"Rename the file to '{name}'.";
        }

        string advice = CloseName.Find(name, names) is string closeName
            ? $"Did you mean '{closeName}'?"
            : "Add the file to the data folder, or correct the name.";
        return $"There is no data file '{name}'. {advice}";
    }
}

/// <summary>Why a data file cannot be found.</summary>
/// <param name="Code">The error code.</param>
/// <param name="Message">What is wrong and how to fix it.</param>
internal sealed record MissingFile(string Code, string Message);
