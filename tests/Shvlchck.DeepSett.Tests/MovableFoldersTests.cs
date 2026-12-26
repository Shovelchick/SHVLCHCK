using System.Text.RegularExpressions;
using Shvlchck.Games.DeepSett;
using Shvlchck.Tests.Shared;

namespace Shvlchck.DeepSett.Tests;

/// <summary>Walking moves into the engine when this game is finished, so it must not know anything about the game.</summary>
public sealed class MovableFoldersTests
{
    private const string RootNamespace = "Shvlchck.Games.DeepSett";

    [Theory]
    [InlineData("Walking")]
    public void AFolderUsesNothingOfTheRestOfTheGame(string folder)
    {
        HashSet<string> otherNames = [.. typeof(DeepSettGame).Assembly.GetTypes()
            .Where(type => type.Namespace?.StartsWith(RootNamespace, StringComparison.Ordinal) == true)
            .Where(type => type.Namespace != $"{RootNamespace}.{folder}")
            .Select(type => type.Name)];
        string[] files = Directory.GetFiles(Path.Combine(SavedSchema.FindRepository(), "games", "DeepSett", "src", folder), "*.cs");

        Assert.NotEmpty(files);
        Assert.All(files, file =>
            Assert.DoesNotContain(Regex.Matches(File.ReadAllText(file), @"\w+").Select(word => word.Value), otherNames.Contains));
    }
}
