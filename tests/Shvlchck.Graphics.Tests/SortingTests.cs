using Shvlchck.Graphics.Rendering;

namespace Shvlchck.Graphics.Tests;

public sealed class SortingTests
{
    [Fact]
    public void KeysGoFromLowLayersToHighOnes()
    {
        int[] layers = [int.MinValue, -2, -1, 0, 1, 2, int.MaxValue];

        for (int index = 1; index < layers.Length; index++)
        {
            // Even the last thing of the lower layer comes before the first thing of the higher one.
            Assert.True(
                SortEntry.CreateSeeThroughKey(layers[index - 1], float.MinValue) < SortEntry.CreateSolidKey(layers[index]));
        }
    }

    [Fact]
    public void SolidThingsComeBeforeSeeThroughThings()
    {
        Assert.True(SortEntry.CreateSolidKey(3) < SortEntry.CreateSeeThroughKey(3, float.PositiveInfinity));
    }

    [Fact]
    public void FarThingsComeBeforeNearOnes()
    {
        float[] distances = [float.MaxValue, 100f, 1.5f, 1.4999f, 0f, -0.001f, -1f, -70f, float.MinValue];

        for (int index = 1; index < distances.Length; index++)
        {
            Assert.True(
                SortEntry.CreateSeeThroughKey(0, distances[index - 1]) < SortEntry.CreateSeeThroughKey(0, distances[index]));
        }
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 10)]
    [InlineData(1000, 5)]
    [InlineData(1000, 1_000_000)]
    [InlineData(5000, int.MaxValue)]
    public void SortsLikeTheOneInDotNetAndKeepsTheOrderOfEqualKeys(int count, int differentKeys)
    {
        Random random = new(Seed: 7);
        SortEntry[] entries =
            [.. Enumerable.Range(0, count).Select(index => new SortEntry((ulong)random.Next(differentKeys) << 20, index))];
        SortEntry[] expected = [.. entries.OrderBy(entry => entry.Key)];

        new RadixSorter().Sort(entries);

        Assert.Equal(expected, entries);
    }

    [Fact]
    public void TheSameSorterCanBeUsedForLongAndShortLists()
    {
        RadixSorter sorter = new();
        SortEntry[] longList = [.. Enumerable.Range(0, 300).Select(index => new SortEntry((ulong)(300 - index), index))];
        SortEntry[] shortList = [new(5, 0), new(3, 1), new(ulong.MaxValue, 2), new(4, 3)];

        sorter.Sort(longList);
        sorter.Sort(shortList);

        Assert.Equal(Enumerable.Range(1, 300).Select(key => (ulong)key), longList.Select(entry => entry.Key));
        Assert.Equal([1, 3, 0, 2], shortList.Select(entry => entry.ItemIndex));
    }
}
