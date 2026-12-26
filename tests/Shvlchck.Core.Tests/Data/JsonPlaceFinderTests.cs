using System.Text;

namespace Shvlchck.Core.Tests.Data;

/// <summary>Tile maps test this too, with drawings that have escapes and invisible bytes in them.</summary>
public sealed class JsonPlaceFinderTests
{
    private static readonly byte[] File = Encoding.UTF8.GetBytes(
        """
        {
          "formatVersion": 1,
          "doors": { "north": { "key": "gold" }, "süd": 5, "west": 7 },
          "rows": [
            "abc",
            "d\"e"
          ]
        }
        """);

    [Fact]
    public void ANameIsFoundAtItsFirstLetter()
    {
        Assert.Equal(new FilePlace(3, 15), JsonPlaceFinder.FindName(File, "doors", "north"));
        Assert.Equal(new FilePlace(3, 26), JsonPlaceFinder.FindName(File, "doors.north", "key"));
    }

    /// <summary>The column counts letters as an editor does, and not bytes.</summary>
    [Fact]
    public void ALetterOfSeveralBytesIsOneColumn()
    {
        Assert.Equal(new FilePlace(3, 53), JsonPlaceFinder.FindName(File, "doors", "west"));
    }

    [Fact]
    public void AValueIsFoundWhereItBegins()
    {
        Assert.Equal(new FilePlace(4, 11), JsonPlaceFinder.FindValue(File, "rows"));
        Assert.Equal(new FilePlace(3, 32), JsonPlaceFinder.FindValue(File, "doors.north.key"));
    }

    [Theory]
    [InlineData(0, 2, 5, 8)]
    [InlineData(1, 0, 6, 6)]
    [InlineData(1, 1, 6, 7)]
    [InlineData(1, 2, 6, 9)]
    public void ACharacterIsFoundBehindEscapesToo(int item, int character, int line, int column)
    {
        Assert.Equal(new FilePlace(line, column), JsonPlaceFinder.FindCharacter(File, "rows", item, character));
    }

    [Fact]
    public void AWrongPathIsNamed()
    {
        Assert.Contains("'windows'", Assert.Throws<ArgumentException>(() => JsonPlaceFinder.FindValue(File, "windows")).Message);
    }

    [Fact]
    public void APlaceReadsLikeAnErrorMessage()
    {
        Assert.Equal("line 27, column 9", new FilePlace(27, 9).ToString());
    }
}
