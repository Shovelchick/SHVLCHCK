namespace Shvlchck.DeepSett.Tests;

/// <summary>The files that are next to the tests.</summary>
internal static class TestData
{
    /// <summary>Gets the folder with the recorded walk.</summary>
    public static string Recordings { get; } = Path.Combine(AppContext.BaseDirectory, "Recordings");

    /// <summary>
    /// Gets the data that the walk was recorded with. It has its own area and numbers, so tuning the game does not break the tests
    /// that use it.
    /// </summary>
    public static string Folder { get; } = Path.Combine(Recordings, "data");
}
