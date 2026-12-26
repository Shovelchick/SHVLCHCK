using Shvlchck.Games.Spadework.Drawing;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Spadework.Tests.TileMaps;

namespace Shvlchck.Spadework.Tests.Drawing;

public sealed class DecorationChooserTests
{
    /// <summary>With a chance of 1 it grows wherever it has room, so this shows where that is.</summary>
    [Theory]
    [InlineData(1, new[] { 0, 1, 3, 6 })]
    [InlineData(2, new[] { 0 })]
    public void ItNeedsFlatHardGroundAndAir(int tilesWide, int[] expectedColumns)
    {
        // Loose earth is at column 2, a hill at 4 and 5, and a ledge at 7.
        Terrain terrain = new(MapDrawing.ReadLevel(
            "....db.=",
            "##%#####"));
        DecorationChooser chooser = Create(("bush", false, tilesWide, 1f));

        Assert.Equal(expectedColumns, Enumerable.Range(0, 8).Where(column => chooser.Find(terrain, column, row: 0) is not null));
    }

    [Fact]
    public void WhatHangsNeedsAirBelowTheCeiling()
    {
        Terrain terrain = new(MapDrawing.ReadLevel(
            "####",
            "#..=",
            "####"));
        DecorationChooser chooser = Create(("vine", true, 1, 1f));

        Assert.Equal([1, 2], Enumerable.Range(0, 4).Where(column => chooser.Find(terrain, column, row: 2) is not null));
    }

    [Fact]
    public void TheFirstKindThatWantsToGrowDoes()
    {
        Terrain terrain = new(MapDrawing.ReadLevel("....", "####"));
        DecorationChooser chooser = Create(("never", false, 1, 0f), ("wide", false, 3, 1f), ("small", false, 1, 1f));

        IEnumerable<int?> widths = Enumerable.Range(0, 4).Select(column => chooser.Find(terrain, column, 0)?.Entry.TilesWide);

        // The ground goes on beside the level, so there is room for the wide one everywhere.
        Assert.Equal([3, 3, 3, 3], widths);
    }

    /// <summary>A plant that is somewhere else in the next picture would jump.</summary>
    [Fact]
    public void ALevelAlwaysLooksTheSame()
    {
        Terrain terrain = new(MapDrawing.ReadLevel(new string('.', 1000), new string('#', 1000)));

        PlacedDecoration?[] first = Find(Create(("grass", false, 1, 0.3f)));
        PlacedDecoration?[] second = Find(Create(("grass", false, 1, 0.3f)));

        Assert.Equal(first.Select(Describe), second.Select(Describe));
        PlacedDecoration[] placed = [.. first.OfType<PlacedDecoration>()];
        Assert.InRange(placed.Length, 250, 350);
        Assert.All(placed, decoration => Assert.InRange(decoration.Shift, -5, 5));
        Assert.InRange(placed.Count(decoration => decoration.IsMirrored), placed.Length / 3, placed.Length * 2 / 3);

        PlacedDecoration?[] Find(DecorationChooser chooser)
        {
            return [.. Enumerable.Range(0, 1000).Select(column => chooser.Find(terrain, column, 0))];
        }

        static (int Shift, bool IsMirrored)? Describe(PlacedDecoration? decoration)
        {
            return decoration is PlacedDecoration placed ? (placed.Shift, placed.IsMirrored) : null;
        }
    }

    private static DecorationChooser Create(params (string Name, bool Hangs, int TilesWide, float Chance)[] kinds)
    {
        TilePieceEntry piece = new() { X = 0, Y = 0, Width = 22, Height = 20, Left = 5, Top = 48, Columns = 1, Rows = 1 };
        TileMaterialEntry empty = new()
        {
            Bodies = new Dictionary<string, TilePieceEntry>(),
            Tops = new Dictionary<string, TilePieceEntry>(),
            Bottoms = new Dictionary<string, TilePieceEntry>(),
        };
        TilePicturesEntry pictures = new()
        {
            Picture = "art/tiles.png",
            PixelsPerTile = 32,
            Ground = empty,
            LooseEarth = empty,
            Ledge = empty,
            Decorations = kinds.ToDictionary(
                kind => kind.Name,
                kind => new DecorationEntry { Hangs = kind.Hangs, TilesWide = kind.TilesWide, TilesHigh = 1, Piece = piece }),
        };
        DecorationsLook look = new()
        {
            MostShift = 8,
            Kinds = [.. kinds.Select(kind => new DecorationChance { Name = kind.Name, Chance = kind.Chance })],
        };
        return new DecorationChooser(look, pictures);
    }
}
