using System.Globalization;
using System.Numerics;
using Shvlchck.Engine;
using Shvlchck.Games.DeepSett;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Tests.Shared;

namespace Shvlchck.DeepSett.Tests.Fighting;

/// <summary>Plays a recorded fight, and writes down exactly how it went.</summary>
/// <remarks>
/// She does nothing at first, so she is beaten and the area starts again. Then she beats everybody. Like the recorded walk, it has its
/// own numbers, so tuning the game does not break it. Changing the rules does. When the change is right, correct the expected moments.
/// </remarks>
public sealed class RecordedFightTests
{
    /// <summary>The area of the recording.</summary>
    internal static readonly string[] Rows =
    [
        "########################",
        "#..........#...........#",
        "#..........#.....~~~~..#",
        "#...r......#....~~~~~..#",
        "#...............~~~~...#",
        "#......p...........~.t.#",
        "#...S..................#",
        "#.............p........#",
        "#...........T..........#",
        "#.r..#####.............#",
        "#........#..........b..#",
        "#........#.............#",
        "########################",
    ];

    private const int StepsPerLine = 15;

    [Fact]
    public void TheFightGoesTheWayItDidWhenItWasRecorded()
    {
        List<Moment> moments = PlayFight();
        (int Step, HeroAction Action, Vector2 Feet, int HitsLeft, int BeatenCount, int EnemyCount)[] expected =
        [
            (55, HeroAction.Walk, new Vector2(4.5f, 6f), 5, 0, 4),
            (70, HeroAction.Hurt, new Vector2(4.9726562f, 6.6347656f), 4, 0, 4),
            (150, HeroAction.Hurt, new Vector2(5.4101562f, 7.1523438f), 3, 0, 4),
            (335, HeroAction.Hurt, new Vector2(6.6152344f, 8.068359f), 1, 0, 4),
            (430, HeroAction.Beaten, new Vector2(8.208984f, 9.044922f), 0, 0, 4),
            (546, HeroAction.Walk, new Vector2(4.5f, 6f), 5, 1, 4),
            (600, HeroAction.Roll, new Vector2(3.9140625f, 4.5f), 5, 1, 4),
            (745, HeroAction.Roll, new Vector2(4.3242188f, 7.3183594f), 5, 1, 4),
            (760, HeroAction.Swing, new Vector2(5.2558594f, 7.2460938f), 5, 1, 4),
            (905, HeroAction.Roll, new Vector2(7.5878906f, 5.8476562f), 5, 1, 3),
            (1110, HeroAction.Roll, new Vector2(6.171875f, 2.625f), 5, 1, 3),
            (1275, HeroAction.Swing, new Vector2(6.1308594f, 2.4199219f), 5, 1, 3),
            (1750, HeroAction.Hurt, new Vector2(17.386719f, 3.3457031f), 4, 1, 2),
            (1790, HeroAction.Swing, new Vector2(16.511719f, 3.3242188f), 4, 1, 2),
            (1910, HeroAction.Swing, new Vector2(19.966797f, 5.736328f), 4, 1, 1),
            (1994, HeroAction.Walk, new Vector2(19.960938f, 5.7558594f), 4, 1, 0),
        ];

        Assert.Equal(expected, expected.Select(expectedMoment =>
        {
            Moment moment = moments[expectedMoment.Step - 1];
            return (expectedMoment.Step, moment.Action, moment.Feet, moment.HitsLeft, moment.BeatenCount, moment.EnemyCount);
        }));
    }

    [Fact]
    public void EveryStepIsExactlyTheSameEachTime()
    {
        Assert.Equal(PlayFight(), PlayFight());
    }

    /// <summary>
    /// Saves the fight in <c>artifacts</c>. Comparing the file from Windows with the one from macOS shows whether a fight goes the same
    /// way on both.
    /// </summary>
    [Fact]
    public void TheExactFightIsSavedForComparingComputers()
    {
        List<Moment> moments = PlayFight();
        string path = Path.Combine(SavedSchema.FindRepository(), "artifacts", "recorded-runs", "DeepSett-fight.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        IEnumerable<string> lines = moments
            .Select((moment, index) => (Step: index + 1, Moment: moment))
            .Where(line => line.Step % StepsPerLine == 0 || line.Step == moments.Count)
            .Select(line => $"step {line.Step} {line.Moment}");
        File.WriteAllText(path, string.Join('\n', lines) + "\n");

        Assert.StartsWith($"step {moments.Count} ", File.ReadLines(path).Last());
    }

    private static List<Moment> PlayFight()
    {
        using TemporaryDataFolder folder = new();
        folder.DrawArea(Rows);
        using HeadlessGame<DeepSettGame> game = HeadlessGame.Start(start => new DeepSettGame(start), data: folder.Data);
        game.Play("press menu-select");
        List<Moment> moments = [];
        game.Play(
            File.ReadAllText(Path.Combine(TestData.Recordings, "fight.txt")), afterStep: () => moments.Add(Moment.Of(game.Game.Run)));
        return moments;
    }

    /// <summary>How the fight stood after a step, with every digit.</summary>
    private readonly record struct Moment(HeroAction Action, Vector2 Feet, int HitsLeft, int BeatenCount, int EnemyCount, string Enemies)
    {
        public static Moment Of(AreaRun run)
        {
            IEnumerable<string> enemies = run.Enemies.All.Select(enemy => string.Create(
                CultureInfo.InvariantCulture,
                $"{enemy.Kind} {enemy.State} {enemy.HitsLeft} ({enemy.Walker.Feet.X}, {enemy.Walker.Feet.Y})"));
            return new Moment(
                run.Hero.Action, run.Hero.Feet, run.Hero.HitsLeft, run.BeatenCount, run.Enemies.All.Count, string.Join("; ", enemies));
        }

        public override string ToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{Action} ({Feet.X}, {Feet.Y}) {HitsLeft} hits left, beaten {BeatenCount}: {Enemies}");
        }
    }
}
