namespace Shvlchck.MarbleRun.Tests;

/// <summary>
/// The data that most tests of the whole game run with: a test course with one of each piece, copies of the numbers, and the
/// real controls, colors and text. So tuning the game does not break these tests.
/// </summary>
internal static class TestData
{
    /// <summary>Gets the folder with the recorded runs and their own data.</summary>
    public static string Recordings { get; } = Path.Combine(AppContext.BaseDirectory, "Recordings");

    /// <summary>Gets the folder of the game with the one test course.</summary>
    public static string Folder { get; } = Path.Combine(AppContext.BaseDirectory, "TestData");
}
