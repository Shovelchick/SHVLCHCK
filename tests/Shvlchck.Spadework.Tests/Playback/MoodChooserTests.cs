using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Playback;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Spadework.Tests.Platforming;
using Shvlchck.Spadework.Tests.Rules;

namespace Shvlchck.Spadework.Tests.Playback;

/// <summary>What the music should fit to in a level.</summary>
public sealed class MoodChooserTests
{
    private const int StepsBeforeCalm = TestFeel.StepsPerSecond / 2;

    [Theory]
    [InlineData(4f, 0f, "EnemyNear")]
    [InlineData(3.9f, 10f, "Calm")]
    [InlineData(10f, 2f, "EnemyNear")]
    [InlineData(10f, 1.9f, "Calm")]
    public void ACreatureIsNearInsideBothDistances(float tilesToEachSide, float tilesUpAndDown, string expected)
    {
        // The upper beetle stands two tiles above her. The one on her own height, four tiles to the side, is only in the first two cases.
        bool isOnHerHeight = tilesUpAndDown is 0f or 10f;
        RoomPlayer player = isOnHerHeight
            ? new RoomPlayer(".S..#B#", "#######")
            : new RoomPlayer(".....", ".#B#.", ".###.", ".....", "..S..", "#####");
        MoodChooser moods = CreateChooser(tilesToEachSide, tilesUpAndDown: isOnHerHeight ? tilesUpAndDown : tilesUpAndDown + 1f);

        moods.Step(player.Room);

        Assert.Equal(expected, moods.Mood.ToString());
    }

    [Fact]
    public void ACreatureThatSheJumpedOnIsNotNear()
    {
        RoomPlayer player = new(".S.", "...", "...", "...", "#B#", "###");
        MoodChooser moods = CreateChooser(tilesToEachSide: 10f, tilesUpAndDown: 10f, secondsBeforeCalm: 0f);
        moods.Step(player.Room);
        Assert.Equal(MusicMood.EnemyNear, moods.Mood);

        player.HoldUntil(() => player.Count(RoomEventKind.CreatureStomped) == 1);
        moods.Step(player.Room);

        Assert.Equal(MusicMood.Calm, moods.Mood);
    }

    [Fact]
    public void ItGetsCalmOnlyAWhileAfterTheLastCreatureWasNear()
    {
        RoomPlayer player = new("#B#S....................", "########################");
        MoodChooser moods = CreateChooser(tilesToEachSide: 4f);
        moods.Step(player.Room);
        Assert.Equal(MusicMood.EnemyNear, moods.Mood);

        player.HoldUntil(() => player.Feet.X > 8f, direction: 1f);

        for (int step = 0; step < StepsBeforeCalm; step++)
        {
            moods.Step(player.Room);
            Assert.Equal(MusicMood.EnemyNear, moods.Mood);
        }

        moods.Step(player.Room);
        Assert.Equal(MusicMood.Calm, moods.Mood);
    }

    /// <summary>The beetle walks to and fro over the edge of what is near.</summary>
    [Theory]
    [InlineData(5f, 1, 1)]
    [InlineData(0f, 5, 1000)]
    public void ACreatureAtTheEdgeDoesNotMakeTheMusicFlap(float secondsBeforeCalm, int fewestChanges, int mostChanges)
    {
        RoomPlayer player = new(".S..#...B#", "##########");
        MoodChooser moods = CreateChooser(tilesToEachSide: 5.5f, secondsBeforeCalm: secondsBeforeCalm);
        MusicMood before = moods.Mood;
        int changes = 0;

        for (int step = 0; step < 30 * TestFeel.StepsPerSecond; step++)
        {
            player.Hold(1);
            moods.Step(player.Room);
            changes += moods.Mood == before ? 0 : 1;
            before = moods.Mood;
        }

        Assert.InRange(changes, fewestChanges, mostChanges);
    }

    [Fact]
    public void BeingNearlyBeatenCountsMoreThanACreatureAndEndsAtTheCheckpoint()
    {
        RoomPlayer player = new("...............", "#B#............", "###S...^^^^^^^^", "###############");
        MoodChooser moods = CreateChooser(tilesToEachSide: 100f, tilesUpAndDown: 100f);
        List<MusicMood> heard = [];

        player.HoldUntil(() => Look(player.Room.BeatenCount == 1), direction: 1f);

        Assert.Equal([MusicMood.EnemyNear, MusicMood.NearlyBeaten, MusicMood.EnemyNear], heard);

        bool Look(bool isDone)
        {
            moods.Step(player.Room);

            if (heard.Count == 0 || heard[^1] != moods.Mood)
            {
                heard.Add(moods.Mood);
            }

            return isDone;
        }
    }

    [Fact]
    public void SheIsNeverNearlyBeatenWhenTheFileSaysSo()
    {
        RoomPlayer player = new("...........", ".S...^^^^^^", "###########");
        MoodChooser moods = CreateChooser(nearlyBeatenHitsLeft: 0);

        player.HoldUntil(() => player.Room.Health.HitsLeft == 1, direction: 1f);
        moods.Step(player.Room);

        Assert.Equal(MusicMood.Calm, moods.Mood);
    }

    [Fact]
    public void TheExitCountsMoreThanEverythingElse()
    {
        RoomPlayer player = new(".S..E#B#", "########");
        MoodChooser moods = CreateChooser(tilesToEachSide: 10f, nearlyBeatenHitsLeft: 100);
        moods.Step(player.Room);
        Assert.Equal(MusicMood.NearlyBeaten, moods.Mood);

        player.HoldUntil(() => player.Room.IsFinished, direction: 1f);
        moods.Step(player.Room);

        Assert.Equal(MusicMood.LevelFinished, moods.Mood);
        moods.Reset();
        Assert.Equal(MusicMood.Calm, moods.Mood);
    }

    private static MoodChooser CreateChooser(
        float tilesToEachSide = 5f, float tilesUpAndDown = 5f, float secondsBeforeCalm = 0.5f, int nearlyBeatenHitsLeft = 1)
    {
        MusicFile file = new()
        {
            Song = "",
            Volume = 1f,
            MenuVolume = 1f,
            States = new MusicStates { Calm = "", EnemyNear = "", NearlyBeaten = "", LevelFinished = "" },
            Stingers = new MusicStingers(),
            EnemyNear = new NearDistance { TilesToEachSide = tilesToEachSide, TilesUpAndDown = tilesUpAndDown },
            SecondsBeforeCalm = secondsBeforeCalm,
            NearlyBeatenHitsLeft = nearlyBeatenHitsLeft,
        };
        return new MoodChooser(file, TestFeel.StepsPerSecond);
    }
}
