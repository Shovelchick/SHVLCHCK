using System.Globalization;
using System.Numerics;
using System.Text;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Physics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.MarbleRun.Tests;

/// <summary>Plays recorded runs, and writes down exactly how they went.</summary>
/// <remarks>
/// The recordings have their own copies of the data files that change a run, in <c>Recordings</c>, so new numbers for the real
/// game do not break these tests. Changing the physics does. When the change is right, correct the expected end.
/// </remarks>
public sealed class RecordedRunTests
{
    private const string AroundTheCourse = "around-the-test-course.txt";
    private const string OverAllPieces = "over-all-pieces.txt";

    private const int StepsPerLine = 60;

    private static readonly string Folder = TestData.Recordings;

    /// <summary>
    /// It allows a small difference, because nobody knows yet whether every computer calculates the same last digit.
    /// </summary>
    [Theory]
    [InlineData(AroundTheCourse, 3, 3f, 0.5f, 24.5835f)]
    [InlineData(OverAllPieces, 1, 5.2058f, 0.3044f, 9.1559f)]
    public void ARecordedRunEndsTheWayItDidWhenItWasRecorded(string script, int fallCount, float x, float y, float z)
    {
        using RecordedGame game = new(script);

        game.Play();

        Assert.Equal(fallCount, game.Run.FallCount);
        Assert.True(Vector3.Distance(new Vector3(x, y, z), game.Run.Marble.Position) < 0.01f, $"The marble is at {game.Run.Marble.Position}.");
    }

    [Theory]
    [InlineData(AroundTheCourse)]
    [InlineData(OverAllPieces)]
    public void EveryStepIsExactlyTheSameEachTime(string script)
    {
        using RecordedGame firstGame = new(script);
        using RecordedGame secondGame = new(script);

        Assert.Equal(firstGame.Play(), secondGame.Play());
        Assert.Equal(firstGame.GetState(), secondGame.GetState());
    }

    /// <summary>
    /// Saves every digit of the run in <c>artifacts</c>. Comparing the file from Windows with the one from macOS shows whether
    /// the physics is the same on both.
    /// </summary>
    [Theory]
    [InlineData(AroundTheCourse, "MarbleRun.txt")]
    [InlineData(OverAllPieces, "MarbleRun-pieces.txt")]
    public void TheExactRunIsSavedForComparingComputers(string script, string fileName)
    {
        using RecordedGame game = new(script);
        List<string> steps = game.Play();
        string path = Path.Combine(SavedSchema.FindRepository(), "artifacts", "recorded-runs", fileName);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        // The last line is the end, and the ones before it help to find where two computers begin to differ.
        List<string> lines = [.. steps.Where((_, step) => step % StepsPerLine == 0), steps[^1]];
        File.WriteAllText(path, string.Join('\n', lines) + "\n");

        Assert.StartsWith($"step {steps.Count} ", File.ReadLines(path).Last());
    }

    /// <summary>A recording that misses a piece says nothing about it.</summary>
    [Fact]
    public void TheSecondRunUsesEveryPiece()
    {
        using RecordedGame game = new(OverAllPieces);
        HashSet<string> usedPieces = [];

        game.Play(afterStep: run =>
        {
            foreach (Contact contact in run.Marble.Contacts)
            {
                bool isBumper = contact.Surface?.Kick > 0f;
                usedPieces.Add(isBumper ? "bumper" : contact.MovingSurface is not null ? "platform" : contact.OtherBall is not null ? "loose marble" : "ground");
            }
        });

        Assert.Equal(["bumper", "ground", "loose marble", "platform"], usedPieces.Order());
    }

    /// <summary>The game with one of the recordings, without a window.</summary>
    private sealed class RecordedGame : IDisposable
    {
        private readonly string script;
        private readonly GameData data;
        private readonly HeadlessGame<MarbleRunGame> game;

        public RecordedGame(string script)
        {
            this.script = script;
            data = GameData.OpenFolder(Path.Combine(Folder, script == OverAllPieces ? "data-with-pieces" : "data"));
            game = HeadlessGame.Start(start => new MarbleRunGame(start), data: data);

            // The recordings are older than the menus, so they begin with the first step of the course.
            game.Play(TestData.StartFirstCourse);
        }

        public CourseRun Run => game.Game.Run;

        public void Dispose()
        {
            game.Dispose();
            data.Dispose();
        }

        /// <returns>Everything that moves after each step, with all digits.</returns>
        public List<string> Play(Action<CourseRun>? afterStep = null)
        {
            List<string> steps = [];
            game.Play(File.ReadAllText(Path.Combine(Folder, script)), afterStep: () =>
            {
                steps.Add(Describe(steps.Count + 1, Run));
                afterStep?.Invoke(Run);
            });
            return steps;
        }

        public string GetState()
        {
            return game.GetState().ToJson();
        }
    }

    private static string Describe(int step, CourseRun run)
    {
        StringBuilder text = new();
        text.Append(CultureInfo.InvariantCulture, $"step {step} falls {run.FallCount} {Describe(run.Marble)}");

        foreach (MovingSurface platform in run.Platforms)
        {
            text.Append(CultureInfo.InvariantCulture, $" platform {Describe(platform.ExactPosition)}");
        }

        foreach (Ball marble in run.LooseMarbles)
        {
            text.Append(CultureInfo.InvariantCulture, $" loose marble {Describe(marble)}");
        }

        return text.ToString();
    }

    private static string Describe(Ball marble)
    {
        return string.Create(
            CultureInfo.InvariantCulture,
            $"position {Describe(marble.ExactPosition)} velocity {Describe(marble.ExactVelocity)} spin {Describe(marble.ExactSpin)} rotation {Describe(marble.ExactRotation)}");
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
