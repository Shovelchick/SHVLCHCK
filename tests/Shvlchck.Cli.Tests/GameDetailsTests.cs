using Shvlchck.Cli.Data;
using Shvlchck.Cli.Export;

namespace Shvlchck.Cli.Tests;

public sealed class GameDetailsTests : IDisposable
{
    private readonly TemporaryFolder folder = new();

    public void Dispose()
    {
        folder.Dispose();
    }

    [Theory]
    [InlineData("Breakout", "Breakout")]
    [InlineData("Fixin'", "Fixin'")]
    [InlineData("Star: The Game?", "Star The Game")]
    [InlineData("Wait...", "Wait")]
    [InlineData("Éclair/Ærø", "ÉclairÆrø")]
    [InlineData("Console", "Console")]
    public void TheFileIsNamedAfterTheTitle(string title, string expected)
    {
        Assert.Equal(expected, GameDetails.ToFileName(title));
    }

    [Theory]
    [InlineData("???")]
    [InlineData("...")]
    [InlineData("nul")]
    [InlineData("Com1.5")]
    public void ATitleThatCannotNameAFileIsExplained(string title)
    {
        ExportException error = Assert.Throws<ExportException>(() => GameDetails.ToFileName(title));

        Assert.Contains($"'{title}'", error.Message);
    }

    [Fact]
    public void AVersionThatIsTooHighIsExplained()
    {
        PretendGame game = new(folder);
        game.WriteData("game.json", PretendGame.GoodGameFile.Replace("0.1.0", "1.0.65535"));
        string packPath = GamePacker.Pack(folder.FullPath, Path.Combine(game.ProgramFolder, "data"));

        ExportException error = Assert.Throws<ExportException>(() => GameDetails.Read(packPath));

        Assert.Contains("at most 65534", error.Message);
    }

    [Theory]
    [InlineData("Star 1.0_a-b", "-p:Name=Star 1.0_a-b")]
    [InlineData("a,b;c=\"$(d)\"%", "-p:Name=a%2Cb%3Bc%3D%22%24%28d%29%22%25")]
    [InlineData("Ærø", "-p:Name=Ærø")]
    [InlineData("Fixin'", "-p:Name=Fixin%27")]
    public void ABuildPropertyKeepsEveryCharacter(string value, string expected)
    {
        Assert.Equal(expected, BuildProperty.Set("Name", value));
    }
}
