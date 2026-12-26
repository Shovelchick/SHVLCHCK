using System.Text.RegularExpressions;
using Shvlchck.Games.Spadework;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Spadework.Tests;

/// <summary>A folder of the game that can move into the engine later must not know anything about the game.</summary>
public sealed class MovableFoldersTests
{
    private const string RootNamespace = "Shvlchck.Games.Spadework";

    /// <param name="folder">The folder that must not know the game.</param>
    [Theory]
    [InlineData("Platforming")]
    public void AFolderUsesNothingOfTheRestOfTheGame(string folder)
    {
        HashSet<string> forbiddenNames = [.. typeof(SpadeworkGame).Assembly.GetTypes()
            .Where(type => type.Namespace == RootNamespace || type.Namespace?.StartsWith(RootNamespace + '.') == true)
            .Where(type => type.Namespace != $"{RootNamespace}.{folder}")
            .Select(type => type.Name)];
        string path = Path.Combine(SavedSchema.FindRepository(), "games", "Spadework", "src", folder);

        foreach (string file in Directory.EnumerateFiles(path, "*.cs"))
        {
            IEnumerable<string> words = Regex.Matches(File.ReadAllText(file), @"\w+").Select(match => match.Value);
            Assert.Empty(words.Where(forbiddenNames.Contains).Select(name => $"{Path.GetFileName(file)} uses {name}"));
        }

        Assert.Contains("SpadeworkGame", forbiddenNames);
        Assert.NotEmpty(Directory.EnumerateFiles(path, "*.cs"));
    }
}
