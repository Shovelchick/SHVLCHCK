using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Graphics;

namespace Shvlchck.Spadework.Tests;

/// <summary>Runs through the real long level, with the real numbers, the way a player would.</summary>
public sealed class LongLevelTests
{
    private const string FileName = "levels/long-level.json";

    /// <summary>A person needs about a minute for the way.</summary>
    private const int MostSteps = 90 * 60;

    [Fact]
    public void TheGameStartsInIt()
    {
        using GameData data = GameData.Open(typeof(SpadeworkGame).Assembly);

        Assert.Equal([FileName, "levels/test-room.json"], LevelListFile.Read(data));
    }

    [Fact]
    public void ItIsLargerThanThePictureAndHasEveryKindOfTile()
    {
        using GameData data = GameData.Open(typeof(SpadeworkGame).Assembly);
        ViewLook view = LookFile.Read(data).View;
        TileMap map = Level.Read(data, FileName, TestData.ReadRules(data)).Map;

        Assert.True(map.Columns > 5 * view.TilesWide);
        Assert.True(map.Rows > 2 * view.TilesHigh);
        Assert.Equal(
            Enum.GetValues<TileShape>(),
            Enumerable.Range(0, map.Columns)
                .SelectMany(column => Enumerable.Range(0, map.Rows).Select(row => map.GetShape(column, row)))
                .Distinct()
                .Order());
    }

    /// <summary>
    /// This shows that every gap and every step can be jumped, that the platforms lead on to the exit, and that the camera does its work in a real run: the hero is always
    /// on the picture, and the picture never leaves the level.
    /// </summary>
    [Fact]
    public void SomeoneCanRunFromTheStartToTheExit()
    {
        using HeadlessGame<SpadeworkGame> game = HeadlessGame.Start(start => new SpadeworkGame(start));
        SpadeworkGame spadework = game.Game;
        TileMap map = spadework.Room.Level.Map;
        Vector2 halfView = new(10f, 5.625f);
        AutomaticPlayer player = new(game);

        while (!spadework.Room.IsFinished && game.StepCount < MostSteps)
        {
            player.Step();

            Vector2 center = spadework.View.Center;
            Vector2 fromCenter = Vector2.Abs(spadework.Room.Character.Feet - center);
            Assert.True(fromCenter.X < halfView.X && fromCenter.Y < halfView.Y, $"She is off the picture at {spadework.Room.Character.Feet}.");
            Assert.InRange(center.X, halfView.X, map.Columns - halfView.X);
            Assert.InRange(center.Y, halfView.Y, map.Rows - halfView.Y);
        }

        Assert.True(spadework.Room.IsFinished, $"She did not get past {spadework.Room.Character.Feet}.");
        Assert.Equal((0, 0), (spadework.Room.FallCount, spadework.Room.BeatenCount));
    }
}
