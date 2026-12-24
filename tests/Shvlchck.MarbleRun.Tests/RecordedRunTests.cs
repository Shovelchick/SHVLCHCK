using System.Globalization;
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Physics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.MarbleRun.Tests;

/// <summary>Plays a recorded run around the test course, and writes down exactly how it went.</summary>
/// <remarks>
/// The recording has its own copy of the data files that change a run, in <c>Recordings/data</c>, so new numbers for the real
/// game do not break these tests. Changing the physics does. When the change is right, correct the expected end.
/// </remarks>
public sealed class RecordedRunTests : IDisposable
{
    private const int StepsPerLine = 60;

    private static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "Recordings");

    private readonly GameData data = GameData.OpenFolder(Path.Combine(Folder, "data"));

    public void Dispose()
    {
        data.Dispose();
    }

    /// <summary>
    /// It allows a small difference, because nobody knows yet whether every computer calculates the same last digit. The GitHub
    /// workflow compares all digits.
    /// </summary>
    [Fact]
    public void TheRecordedRunEndsTheWayItDidWhenItWasRecorded()
    {
        using HeadlessGame<MarbleRunGame> game = Start();

        Play(game);

        Assert.Equal(3, game.Game.Run.FallCount);
        Assert.True(
            Vector3.Distance(new Vector3(3f, 0.5f, 24.5835f), game.Game.Run.Marble.Position) < 0.01f,
            $"The marble is at {game.Game.Run.Marble.Position}.");
    }

    [Fact]
    public void EveryStepIsExactlyTheSameEachTime()
    {
        using HeadlessGame<MarbleRunGame> firstGame = Start();
        using HeadlessGame<MarbleRunGame> secondGame = Start();

        Assert.Equal(Play(firstGame), Play(secondGame));
        Assert.Equal(firstGame.GetState().ToJson(), secondGame.GetState().ToJson());
    }

    /// <summary>
    /// Saves every digit of the run, so that two computers can be compared. The GitHub workflow does that with Windows and macOS.
    /// </summary>
    [Fact]
    public void TheExactRunIsSavedForComparingComputers()
    {
        using HeadlessGame<MarbleRunGame> game = Start();
        List<string> steps = Play(game);
        string path = Path.Combine(SavedSchema.FindRepository(), "artifacts", "recorded-runs", "MarbleRun.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        // The last line is the end, and the ones before it help to find where two computers begin to differ.
        List<string> lines = [.. steps.Where((_, step) => step % StepsPerLine == 0), steps[^1]];
        File.WriteAllText(path, string.Join('\n', lines) + "\n");

        Assert.StartsWith($"step {steps.Count} ", File.ReadLines(path).Last());
    }

    private HeadlessGame<MarbleRunGame> Start()
    {
        return HeadlessGame.Start(start => new MarbleRunGame(start), data: data);
    }

    /// <returns>Everything about the marble after each step, with all digits.</returns>
    private static List<string> Play(HeadlessGame<MarbleRunGame> game)
    {
        List<string> steps = [];
        game.Play(
            File.ReadAllText(Path.Combine(Folder, "around-the-test-course.txt")),
            afterStep: () => steps.Add(Describe(steps.Count + 1, game.Game.Run)));
        return steps;
    }

    private static string Describe(int step, CourseRun run)
    {
        Ball marble = run.Marble;
        return string.Create(
            CultureInfo.InvariantCulture,
            $"step {step} falls {run.FallCount} position {Describe(marble.ExactPosition)} velocity {Describe(marble.ExactVelocity)} spin {Describe(marble.ExactSpin)} rotation {Describe(marble.ExactRotation)}");
    }

    /// <summary>.NET writes as many digits as are needed to get exactly the same number back.</summary>
    private static string Describe(PreciseVector vector)
    {
        return string.Create(CultureInfo.InvariantCulture, $"({vector.X}, {vector.Y}, {vector.Z})");
    }

    private static string Describe(PreciseRotation rotation)
    {
        return string.Create(CultureInfo.InvariantCulture, $"({rotation.X}, {rotation.Y}, {rotation.Z}, {rotation.W})");
    }
}
