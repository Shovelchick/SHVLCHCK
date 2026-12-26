namespace Shvlchck.Spadework.Tests;

/// <summary>Two small rooms with the exit next to the start, for tests of what happens after a level.</summary>
internal static class ShortLevels
{
    public const string FirstName = "Test room";
    public const string SecondName = "Second room";
    public const string FirstFile = "levels/test-room.json";
    public const string SecondFile = "levels/second-room.json";

    /// <summary>Longer than the results wait to show, and then to be chosen from.</summary>
    public const string WaitForTheResults = "wait 120 steps";

    public static void Use(TemporaryDataFolder files)
    {
        files.Change(FirstFile, "E...................", "....................");
        files.Change(FirstFile, ".S.rR#Ll.d#b..d##...", ".SErR#Ll.d#b..d##...");
        files.Add(SecondFile, File.ReadAllText(files.GetPath(FirstFile)).Replace(FirstName, SecondName, StringComparison.Ordinal));
        files.Change("levels.json", $"[\"{FirstFile}\"]", $"[\"{FirstFile}\", \"{SecondFile}\"]");
    }
}
