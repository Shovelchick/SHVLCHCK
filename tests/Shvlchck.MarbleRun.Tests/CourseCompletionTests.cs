using Shvlchck.Engine;
using Shvlchck.Games.MarbleRun;

namespace Shvlchck.MarbleRun.Tests;

/// <summary>
/// Proves that each course of the real game can be won in time. The routes follow the courses, so a change to a course may need
/// a change to its route here.
/// </summary>
public sealed class CourseCompletionTests(ITestOutputHelper output)
{
    private static readonly Waypoint[] FirstRoll =
    [
        Waypoint.Tile(2, 31, speed: 6f), Waypoint.Tile(15, 31, speed: 6f), Waypoint.Tile(15, 21, speed: 6f),
        Waypoint.Tile(3, 21, speed: 6f), Waypoint.Tile(3, 11, speed: 6f), Waypoint.Tile(15, 11, speed: 6f),
        Waypoint.Tile(15, 2, speed: 6f), Waypoint.Tile(6.5f, 2, speed: 5f),
    ];

    private static readonly Waypoint[] MovingGround =
    [
        Waypoint.Stop(4f, 77.5f),
        Waypoint.Stop(4f, 74f).After(0, 4f, 0f, 74f),
        Waypoint.Stop(4f, 65f).After(0, 4f, 0f, 70f),
        Waypoint.Tile(2, 29), new(9f, 60f), new(13f, 60.5f), new(17f, 57.5f), new(21f, 60.5f),
        Waypoint.Stop(28.5f, 58f),
        Waypoint.Stop(32f, 58f).After(1, 32f, 0f, 58f),
        Waypoint.Stop(37f, 58f).After(1, 32f, 2f, 58f),
        new(37f, 50f), new(35f, 43f), new(37f, 37f), new(37f, 31f), new(37f, 25f),
        Waypoint.Stop(23.5f, 24f),
        Waypoint.Stop(20f, 24f).After(2, 20f, 0f, 24f),
        Waypoint.Stop(11f, 24f).After(2, 16f, 0f, 24f),
        new(4f, 24f) { Speed = 5f }, new(4f, 8f) { Speed = 5f }, new(8f, 7f), new(13f, 8.5f) { Speed = 5f },
        new(16f, 5.5f) { Speed = 5f }, new(20f, 7f),
    ];

    private static readonly Waypoint[] TheEdge =
    [
        new(5f, 83f), new(5f, 76f) { Speed = 4f }, Waypoint.Stop(5f, 69f), new(13f, 69f) { Speed = 4f },
        Waypoint.Stop(21f, 69f),
        Waypoint.Stop(23f, 69f).After(0, 23f, 0f, 69f),
        Waypoint.Stop(32f, 69f).After(0, 29f, 0f, 69f),
        new(31f, 63f) { Speed = 4f }, new(33f, 61f) { Speed = 4f }, new(31f, 57f) { Speed = 4f },
        new(32f, 54f) { Speed = 4f }, new(32f, 44f) { Speed = 9f }, Waypoint.Stop(32f, 39f),
        new(27f, 39f) { Speed = 3f }, new(15f, 39f) { Speed = 3f }, Waypoint.Stop(7f, 37f),
        Waypoint.Stop(7f, 35f).After(1, 7f, 0f, 35f),
        Waypoint.Stop(7f, 23f).After(1, 7f, 0f, 27f),
        Waypoint.Stop(7f, 13f), new(19f, 13f) { Speed = 4f }, new(27f, 13f) { Speed = 4f }, new(31f, 13f) { Speed = 4f },
    ];

    [Fact]
    public void AnAutomaticPlayerFinishesAllThreeCoursesInTime()
    {
        using HeadlessGame<MarbleRunGame> game = HeadlessGame.Start(start => new MarbleRunGame(start));
        AutomaticPlayer player = new(game);
        Waypoint[][] routes = [FirstRoll, MovingGround, TheEdge];
        Assert.Equal(routes.Length, game.Game.Series.Count);
        game.Play(TestData.StartFirstCourse);

        for (int index = 0; index < routes.Length; index++)
        {
            Assert.Equal(index, game.Game.Series.Index);
            var picture = game.Game.Picture!;
            player.Play(routes[index]);
            output.WriteLine(
                $"{game.Game.Series.Attempt.Course.Name}: {player.GetSecondsUsed():0.0} of "
                    + $"{game.Game.Series.Attempt.Course.Seconds} seconds");

            if (index < routes.Length - 1)
            {
                // The first line of the menu starts the next course, with new meshes, and those of the last one are freed.
                game.Play("wait 60 steps\npress menu-select");
                Assert.True(picture.IsDisposed);
                Assert.False(game.Game.Picture!.IsDisposed);
            }
        }

        WriteSounds(game.PlayedSounds);
        Assert.Equal(GameScreen.Finished, game.Game.Flow.Screen);
        Assert.True(game.Game.Series.IsLast);
        Assert.All(Enumerable.Range(0, routes.Length), index => Assert.NotNull(game.Game.Flow.GetBestTime(index)));
    }

    /// <summary>Helps to tune how hard a hit must be until it is heard.</summary>
    private void WriteSounds(IReadOnlyList<PlayedSound> sounds)
    {
        foreach (IGrouping<string, PlayedSound> group in sounds.GroupBy(sound => sound.File))
        {
            output.WriteLine(
                $"{group.Key}: {group.Count()} times, volume {group.Min(sound => sound.Volume):0.00} to "
                    + $"{group.Max(sound => sound.Volume):0.00}");
        }
    }
}
