using Shvlchck.Core;

namespace Shvlchck.Engine;

/// <summary>Finds the names of a game's actions.</summary>
internal static class InputNames
{
    /// <summary>A game without an input file has no actions.</summary>
    public static IEnumerable<string> GetActions(InputFile? file)
    {
        return file is null ? [] : file.Actions.Keys;
    }
}
