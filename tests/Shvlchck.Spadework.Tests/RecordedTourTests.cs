using System.Globalization;
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Spadework;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Spadework.Tests;

/// <summary>Plays a recorded tour through the test room, and writes down exactly how it went.</summary>
/// <remarks>
/// The recording has its own copies of the room and of the numbers, so new numbers for the real game do not break these tests.
/// Changing how the character moves does. When the change is right, correct the expected places.
/// </remarks>
public sealed class RecordedTourTests
{
    private const int StepsPerLine = 30;

    /// <summary>The character is always on a whole subpixel, so its places are exact.</summary>
    [Fact]
    public void TheTourGoesTheWayItDidWhenItWasRecorded()
    {
        List<Moment> moments = PlayTour();

        // On the high ledge, on the block, against the wall at the top, on the right ledge, past the corner, and at the end.
        (int Step, Vector2 Feet)[] expected =
        [
            (135, new Vector2(2.439453125f, 7f)),
            (220, new Vector2(11.349609375f, 6f)),
            (292, new Vector2(19.6875f, 8f)),
            (450, new Vector2(18.212890625f, 4f)),
            (735, new Vector2(10.6875f, 5.25f)),
            (moments.Count, new Vector2(0.3125f, 1f)),
        ];

        Assert.Equal(expected, expected.Select(moment => (moment.Step, moments[moment.Step - 1].Feet)));
    }

    [Fact]
    public void EveryStepIsExactlyTheSameEachTime()
    {
        Assert.Equal(PlayTour(), PlayTour());
    }

    /// <summary>
    /// Saves the tour in <c>artifacts</c>. Comparing the file from Windows with the one from macOS shows whether the character
    /// moves the same way on both.
    /// </summary>
    [Fact]
    public void TheExactTourIsSavedForComparingComputers()
    {
        List<Moment> moments = PlayTour();
        string path = Path.Combine(SavedSchema.FindRepository(), "artifacts", "recorded-runs", "Spadework.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        IEnumerable<string> lines = moments
            .Select((moment, index) => (Step: index + 1, Moment: moment))
            .Where(line => line.Step % StepsPerLine == 0 || line.Step == moments.Count)
            .Select(line => $"step {line.Step} {line.Moment}");
        File.WriteAllText(path, string.Join('\n', lines) + "\n");

        Assert.StartsWith($"step {moments.Count} ", File.ReadLines(path).Last());
    }

    private static List<Moment> PlayTour()
    {
        using GameData data = GameData.OpenFolder(TestData.Folder);
        using HeadlessGame<SpadeworkGame> game = HeadlessGame.Start(start => new SpadeworkGame(start), data: data);
        game.EnterFirstLevel();
        List<Moment> moments = [];

        game.Play(File.ReadAllText(Path.Combine(TestData.Recordings, "tour.txt")), afterStep: () =>
        {
            RoomRun room = game.Game.Room;
            moments.Add(new Moment(room.Character.Feet, room.Character.Speed, room.Character.IsOnGround));
        });
        return moments;
    }

    /// <summary>Where the character was after a step, with every digit.</summary>
    private readonly record struct Moment(Vector2 Feet, Vector2 Speed, bool IsOnGround)
    {
        public override string ToString()
        {
            return string.Create(
                CultureInfo.InvariantCulture,
                $"feet ({Feet.X}, {Feet.Y}) speed ({Speed.X}, {Speed.Y}) {(IsOnGround ? "on the ground" : "in the air")}");
        }
    }
}
