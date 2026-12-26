using Shvlchck.Core;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.MarbleRun.Tests;

public sealed class BestTimesTests : IDisposable
{
    private const string FirstCourse = "courses/first.json";
    private const string SecondCourse = "courses/second.json";

    private readonly string folder = Directory.CreateTempSubdirectory("shvlchck-best-times-").FullName;
    private readonly StringWriter warnings = new();

    private string FilePath => Path.Combine(folder, BestTimesFile.FileName);

    public void Dispose()
    {
        Directory.Delete(folder, recursive: true);
    }

    [Fact]
    public void OnlyTheShortestTimeOfEachCourseIsKept()
    {
        BestTimes times = new(OpenFiles());
        Assert.Null(times.Get(FirstCourse));

        Assert.True(times.Offer(FirstCourse, 40.5));
        Assert.False(times.Offer(FirstCourse, 40.5));
        Assert.False(times.Offer(FirstCourse, 41));
        Assert.True(times.Offer(FirstCourse, 40.4));
        Assert.True(times.Offer(SecondCourse, 90));

        BestTimes restarted = new(OpenFiles());
        Assert.Equal((40.4, 90d), (restarted.Get(FirstCourse), restarted.Get(SecondCourse)));
        Assert.Empty(warnings.ToString());
    }

    [Fact]
    public void ADamagedFileStartsAnewAndIsKept()
    {
        File.WriteAllText(FilePath, """{ "formatVersion": 1, "seconds": { "courses/first.json": -5 } }""");
        SafePlayerFiles files = OpenFiles();

        BestTimes times = new(files);

        Assert.Null(times.Get(FirstCourse));
        Assert.Equal(PlayerFileProblem.Unreadable, files.Problem);
        Assert.True(times.Offer(FirstCourse, 12));
        Assert.Equal(12d, new BestTimes(OpenFiles()).Get(FirstCourse));
        Assert.True(File.Exists(FilePath + ".unreadable"));
    }

    /// <summary>A folder in the place of the file makes the write fail on every system, the way a full disk does.</summary>
    [Fact]
    public void ATimeThatCannotBeSavedStillCountsUntilTheEnd()
    {
        Directory.CreateDirectory(FilePath);
        SafePlayerFiles files = OpenFiles();
        BestTimes times = new(files);

        Assert.True(times.Offer(FirstCourse, 12));

        Assert.Equal(PlayerFileProblem.NotSaved, files.Problem);
        Assert.Equal(12d, times.Get(FirstCourse));
    }

    private SafePlayerFiles OpenFiles()
    {
        return new SafePlayerFiles(PlayerFiles.InFolder(folder), warnings);
    }
}
