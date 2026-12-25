namespace Shvlchck.Spadework.Tests;

/// <summary>The files that are next to the tests.</summary>
internal static class TestData
{
    /// <summary>Gets the folder with the recorded tour.</summary>
    public static string Recordings { get; } = Path.Combine(AppContext.BaseDirectory, "Recordings");

    /// <summary>
    /// Gets the data that the tour was recorded with. It has its own room and numbers, so tuning the game does not break the
    /// tests that use it.
    /// </summary>
    public static string Folder { get; } = Path.Combine(Recordings, "data");
}
