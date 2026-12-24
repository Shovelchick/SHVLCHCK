using System.Text.RegularExpressions;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Samples.Tests;

/// <summary>Visitors find the games through games/README.md, so every game must be in it, and its links must work.</summary>
public sealed partial class GamesListTests
{
    private static readonly string GamesFolder = Path.Combine(SavedSchema.FindRepository(), "games");

    [Fact]
    public void EveryGameIsInTheListAndHasAManual()
    {
        string list = File.ReadAllText(Path.Combine(GamesFolder, "README.md"));

        Assert.All(Directory.GetDirectories(GamesFolder).Select(folder => Path.GetFileName(folder)), name =>
        {
            Assert.True(
                File.Exists(Path.Combine(GamesFolder, name, "docs", "manual.md")),
                $"games/{name} has no docs/manual.md. Write a simple one that explains the game and its controls.");
            Assert.True(
                list.Contains($"({name}/docs/manual.md)", StringComparison.Ordinal),
                $"games/{name} is not in games/README.md. Add a row with what it is, and links to {name}/docs/manual.md, "
                    + $"{name}/src and, after the first export, {name}/release/{name}.zip.");
        });
    }

    [Fact]
    public void EveryLinkInTheListAndTheManualsLeadsToAFile()
    {
        string[] documents =
        [
            Path.Combine(GamesFolder, "README.md"),
            .. Directory.GetDirectories(GamesFolder).Select(folder => Path.Combine(folder, "docs", "manual.md")),
        ];

        Assert.All(documents.Where(File.Exists), document =>
            Assert.All(Links().Matches(File.ReadAllText(document)), link =>
            {
                string path = link.Groups["path"].Value;
                Assert.True(
                    Path.Exists(Path.Combine(Path.GetDirectoryName(document)!, path)),
                    $"{document} has a link to '{path}', which does not exist.");
            }));
    }

    /// <summary>The links to files of the repository, without the part of the page after a #.</summary>
    [GeneratedRegex(@"\]\((?!https?:|#)(?<path>[^)#]+)[^)]*\)")]
    private static partial Regex Links();
}
