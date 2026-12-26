using System.Globalization;
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.DeepSett;
using Shvlchck.Games.DeepSett.Walking;
using Shvlchck.Tests.Shared;

namespace Shvlchck.DeepSett.Tests;

/// <summary>Plays a recorded walk through the test area, and writes down exactly how it went.</summary>
/// <remarks>
/// The recording has its own copies of the area and of how she walks, so new numbers for the real game do not break these tests.
/// Changing the rules of walking does. When the change is right, correct the expected places.
/// </remarks>
public sealed class RecordedWalkTests
{
    private const int StepsPerLine = 30;

    [Fact]
    public void TheWalkGoesTheWayItDidWhenItWasRecorded()
    {
        List<Moment> moments = PlayWalk();
        (int Step, Vector2 Feet)[] expected =
        [
            (90, new Vector2(18.123047f, 17.625f)),
            (240, new Vector2(22.148438f, 23.291016f)),
            (480, new Vector2(33.98633f, 18.273438f)),
            (630, new Vector2(37.6875f, 13f)),
            (780, new Vector2(31.90039f, 10.951172f)),
            (1050, new Vector2(17.851562f, 8f)),
            (1290, new Vector2(27.6875f, 4.5273438f)),
            (1458, new Vector2(32.873047f, 6.205078f)),
        ];

        Assert.Equal(expected, expected.Select(moment => (moment.Step, moments[moment.Step - 1].Feet)));
    }

    [Fact]
    public void EveryStepIsExactlyTheSameEachTime()
    {
        Assert.Equal(PlayWalk(), PlayWalk());
    }

    /// <summary>
    /// Saves the walk in <c>artifacts</c>. Comparing the file from Windows with the one from macOS shows whether she walks the same
    /// way on both.
    /// </summary>
    [Fact]
    public void TheExactWalkIsSavedForComparingComputers()
    {
        List<Moment> moments = PlayWalk();
        string path = Path.Combine(SavedSchema.FindRepository(), "artifacts", "recorded-runs", "DeepSett.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        IEnumerable<string> lines = moments
            .Select((moment, index) => (Step: index + 1, Moment: moment))
            .Where(line => line.Step % StepsPerLine == 0 || line.Step == moments.Count)
            .Select(line => $"step {line.Step} {line.Moment}");
        File.WriteAllText(path, string.Join('\n', lines) + "\n");

        Assert.StartsWith($"step {moments.Count} ", File.ReadLines(path).Last());
    }

    private static List<Moment> PlayWalk()
    {
        using GameData data = GameData.OpenFolder(TestData.Folder);
        using HeadlessGame<DeepSettGame> game = HeadlessGame.Start(start => new DeepSettGame(start), data: data);
        game.Play("press menu-select");
        List<Moment> moments = [];

        game.Play(File.ReadAllText(Path.Combine(TestData.Recordings, "walk.txt")), afterStep: () =>
        {
            Walker hero = game.Game.Hero.Walker;
            Assert.False(GroundCheck.IsInsideGround(game.Game.Area.Map, width: 0.625f, height: 0.375f, hero.Feet));
            moments.Add(new Moment(hero.Feet, hero.Velocity, hero.Facing));
        });
        return moments;
    }

    /// <summary>Where she was after a step, with every digit.</summary>
    private readonly record struct Moment(Vector2 Feet, Vector2 Velocity, Facing Facing)
    {
        public override string ToString()
        {
            return string.Create(
                CultureInfo.InvariantCulture,
                $"feet ({Feet.X}, {Feet.Y}) velocity ({Velocity.X}, {Velocity.Y}) {Facing}");
        }
    }
}
