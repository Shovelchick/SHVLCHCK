using Shvlchck.Games.DeepSett.Drawing;

namespace Shvlchck.DeepSett.Tests.Drawing;

public sealed class DrawOrderTests
{
    [Fact]
    public void WhatStandsLowerIsDrawnLater()
    {
        DrawOrder<string> order = new();
        order.Add("near", 1f);
        order.Add("far", 7.5f);
        order.Add("nearest", -2f);
        order.Add("middle", 1.01f);

        order.Sort();

        Assert.Equal(["far", "middle", "near", "nearest"], List(order));
    }

    /// <summary>Two things that are equally far away must not change places from one picture to the next.</summary>
    [Fact]
    public void EquallyFarThingsKeepTheirOrder()
    {
        DrawOrder<int> order = new();

        for (int item = 0; item < 200; item++)
        {
            order.Add(item, item % 2);
        }

        order.Sort();

        IEnumerable<int> all = Enumerable.Range(0, 200);
        Assert.Equal([.. all.Where(item => item % 2 == 1), .. all.Where(item => item % 2 == 0)], List(order));
    }

    [Fact]
    public void ItCanBeUsedAgainWithoutGarbage()
    {
        DrawOrder<int> order = new();
        Fill(order);

        long before = GC.GetAllocatedBytesForCurrentThread();
        Fill(order);

        Assert.Equal(before, GC.GetAllocatedBytesForCurrentThread());
        Assert.Equal(100, order.Count);
    }

    private static void Fill(DrawOrder<int> order)
    {
        order.Clear();

        for (int item = 0; item < 100; item++)
        {
            order.Add(item, item * 7 % 13);
        }

        order.Sort();
    }

    private static List<T> List<T>(DrawOrder<T> order)
    {
        return [.. Enumerable.Range(0, order.Count).Select(index => order[index])];
    }
}
