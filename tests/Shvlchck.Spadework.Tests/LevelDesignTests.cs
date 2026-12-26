using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.TileMaps;

namespace Shvlchck.Spadework.Tests;

/// <summary>What must hold in every level that players have, however it is changed.</summary>
public sealed class LevelDesignTests
{
    public static TheoryData<string> PlayerLevels => new("levels/meadow.json", "levels/millrace.json", "levels/summit.json");

    [Fact]
    public void PlayersHaveThreeLevelsAndNoTestLevel()
    {
        using GameData data = GameData.Open(typeof(SpadeworkGame).Assembly);
        LevelListFile list = LevelListFile.Read(data);

        Assert.Equal(PlayerLevels.Select(level => level.Data), list.Levels);
        Assert.Equal(["levels/long-level.json", "levels/test-room.json"], list.TestLevels);
    }

    /// <summary>Every shape of ground, every mark, and platforms that go to the side and up.</summary>
    [Fact]
    public void TogetherTheLevelsUseEveryKindOfPiece()
    {
        using GameData data = GameData.Open(typeof(SpadeworkGame).Assembly);
        RoomRules rules = TestData.ReadRules(data);
        List<Level> levels = [.. PlayerLevels.Select(fileName => Level.Read(data, fileName.Data, rules))];

        IEnumerable<TileShape> shapes = levels.SelectMany(level => Enumerable.Range(0, level.Map.Columns)
            .SelectMany(column => Enumerable.Range(0, level.Map.Rows).Select(row => level.Map.GetShape(column, row))));
        Assert.Equal(Enum.GetValues<TileShape>(), shapes.Distinct().Order());

        string[] pieces =
        [
            LevelMark.Start, LevelMark.LooseEarth, LevelMark.Seed, LevelMark.BuriedSeed, LevelMark.BuriedGoldenEgg,
            LevelMark.Spikes, LevelMark.Checkpoint, LevelMark.Exit, .. LevelMark.Creatures.Keys,
        ];
        Assert.Empty(pieces.Except(levels.SelectMany(level => level.Map.Marks).Select(mark => mark.Name)));
        Assert.Contains(levels.SelectMany(level => level.Contents.Platforms), platform => platform.Way.X != 0f);
        Assert.Contains(levels.SelectMany(level => level.Contents.Platforms), platform => platform.Way.Y != 0f);
    }

    [Theory]
    [MemberData(nameof(PlayerLevels))]
    public void SheCanGetToEverySeedTheEggTheExitAndEveryBitOfLooseEarth(string fileName)
    {
        using GameData data = GameData.Open(typeof(SpadeworkGame).Assembly);
        RoomRules rules = TestData.ReadRules(data);
        Level level = Level.Read(data, fileName, rules);
        LevelReach reach = new(level, rules, data.ReadGameFile().StepsPerSecond, level.Map.Copy());

        reach.Explore(level.Start, digs: true);

        Assert.True(reach.ReachesExit, "She cannot get to the exit.");
        Assert.True(level.Contents.GoldenEgg is not null && reach.ReachesGoldenEgg, "She cannot get to the golden egg.");
        List<Vector2> missedSeeds = [.. level.Contents.Seeds.Where((_, index) => !reach.Seeds.Contains(index))];
        List<(int, int)> missedEarth = [.. FindLooseEarth(level).Where(tile => reach.Map.GetShape(tile.Column, tile.Row) != TileShape.Empty)];
        Assert.Empty(missedSeeds);
        Assert.Empty(missedEarth);
    }

    /// <summary>
    /// She never has to start the level again because she walked or jumped somewhere. It is looked at with all earth in place
    /// for everything that she can get to without digging, and with all earth gone.
    /// </summary>
    [Theory]
    [MemberData(nameof(PlayerLevels))]
    public void ThereIsNoPlaceThatSheCannotLeave(string fileName)
    {
        using GameData data = GameData.Open(typeof(SpadeworkGame).Assembly);
        RoomRules rules = TestData.ReadRules(data);
        Level level = Level.Read(data, fileName, rules);
        TileMap dugMap = level.Map.Copy();

        foreach ((int column, int row) in FindLooseEarth(level))
        {
            dugMap.SetShape(column, row, TileShape.Empty);
        }

        LevelReach reach = new(level, rules, data.ReadGameFile().StepsPerSecond, dugMap);
        reach.Explore(level.Start, digs: false);

        Assert.Empty(reach.FindTraps());
    }

    /// <summary>
    /// Someone who holds down and dig digs as deep as the loose earth goes. From there she must still be able to get to a
    /// checkpoint, the start or the exit, without digging again.
    /// </summary>
    [Theory]
    [MemberData(nameof(PlayerLevels))]
    public void SheGetsOutOfEveryHoleThatSheCanDig(string fileName)
    {
        using GameData data = GameData.Open(typeof(SpadeworkGame).Assembly);
        RoomRules rules = TestData.ReadRules(data);
        int stepsPerSecond = data.ReadGameFile().StepsPerSecond;
        Level level = Level.Read(data, fileName, rules);
        List<string> stuck = [];

        foreach (Vector2 place in FindPlacesAboveLooseEarth(level, rules))
        {
            TileMap map = level.Map.Copy();
            Vector2 bottom = DigAsDeepAsItGoes(level, map, rules, stepsPerSecond, place);
            LevelReach reach = new(level, rules, stepsPerSecond, map);
            bool isOut = reach.Explore(
                bottom,
                digs: false,
                feet => feet == level.Start || level.Contents.Checkpoints.Any(checkpoint => Vector2.Distance(feet, checkpoint) < 2f));

            if (!isOut && !reach.ReachesExit)
            {
                stuck.Add($"dug from {place} to {bottom}");
            }
        }

        Assert.Empty(stuck);
    }

    private static IEnumerable<(int Column, int Row)> FindLooseEarth(Level level)
    {
        return Enumerable.Range(0, level.Map.Columns)
            .SelectMany(column => Enumerable.Range(0, level.Map.Rows).Select(row => (column, row)))
            .Where(tile => level.LooseEarth.Contains(tile.column, tile.row));
    }

    /// <summary>The middle of every loose tile that has room above it for her.</summary>
    private static IEnumerable<Vector2> FindPlacesAboveLooseEarth(Level level, RoomRules rules)
    {
        CharacterSize size = rules.Feel.Size;
        return FindLooseEarth(level)
            .Select(tile => new Vector2(tile.Column + 0.5f, tile.Row + 1))
            .Where(place => TileBox.Fits(level.Map, size.TilesWide, size.TilesHigh, place));
    }

    private static Vector2 DigAsDeepAsItGoes(Level level, TileMap map, RoomRules rules, int stepsPerSecond, Vector2 from)
    {
        PlatformerCharacter character = new(map, rules.Feel, from, stepsPerSecond);
        Digger digger = new(map, level.LooseEarth, rules.Play.Digging, rules.Feel.Size, new RoomEvents(), stepsPerSecond);
        CharacterInput down = new(0f, IsJumpPressed: false, IsJumpHeld: false, Down: 1f);

        for (int step = 0; step < 10 * stepsPerSecond; step++)
        {
            character.Step(digger.Step(character, new HeroInput(down, IsDigPressed: step == 0, IsDigHeld: true)));
            digger.StepOverHole(character);
        }

        return character.Feet;
    }
}
