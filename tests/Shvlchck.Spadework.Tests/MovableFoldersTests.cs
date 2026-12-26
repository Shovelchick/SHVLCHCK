using System.Text.RegularExpressions;
using Shvlchck.Games.Spadework;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Spadework.Tests;

/// <summary>Some folders of the game move into the engine later, so they must not know anything about the game.</summary>
public sealed class MovableFoldersTests
{
    private const string RootNamespace = "Shvlchck.Games.Spadework";

    /// <param name="folder">The folder that must not know the game.</param>
    /// <param name="otherAllowedFolder">Another one that it may use.</param>
    [Theory]
    [InlineData("Animation", null)]
    [InlineData("TileMaps", null)]
    [InlineData("Platforming", "TileMaps")]
    [InlineData("Scrolling", null)]
    public void AFolderUsesNothingOfTheRestOfTheGame(string folder, string? otherAllowedFolder)
    {
        HashSet<string> forbiddenNames = [.. typeof(SpadeworkGame).Assembly.GetTypes()
            .Where(type => type.Namespace == RootNamespace || type.Namespace?.StartsWith(RootNamespace + '.') == true)
            .Where(type => type.Namespace != $"{RootNamespace}.{folder}" && type.Namespace != $"{RootNamespace}.{otherAllowedFolder}")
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
