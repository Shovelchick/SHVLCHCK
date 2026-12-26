using Shvlchck.Core;

namespace Shvlchck.Music.Tests;

/// <summary>Looks at the errors for files that cannot be played.</summary>
internal static class SongErrors
{
    /// <summary>Checks that there is exactly one mistake, with this text in its message.</summary>
    public static void AssertIs(string expected, byte[] file)
    {
        string line = Assert.Single(ReadLines(file));
        Assert.Contains(expected, line);
    }

    /// <summary>Gives the message, with a line for each mistake.</summary>
    public static string[] ReadLines(byte[] file)
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => ReferenceSongs.Read(file));
        Assert.Equal("SHV7001", error.Code);
        return error.Message.Split(Environment.NewLine);
    }
}
