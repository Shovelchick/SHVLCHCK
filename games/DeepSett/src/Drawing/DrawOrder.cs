namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>
/// Puts everything that stands on the ground into the order in which it must be drawn. The view is slanted, so what stands lower on
/// the picture is nearer to the viewer and covers what is behind it.
/// </summary>
/// <remarks>It keeps its lists from one picture to the next, so it makes no garbage once it has been full.</remarks>
/// <typeparam name="T">What to draw.</typeparam>
internal sealed class DrawOrder<T>
{
    private readonly List<Entry> entries = [];

    /// <summary>Gets how many things there are.</summary>
    public int Count => entries.Count;

    /// <summary>Gives a thing. After <see cref="Sort"/>, 0 is the farthest one.</summary>
    public T this[int index] => entries[index].Item;

    /// <summary>Forgets everything, for the next picture.</summary>
    public void Clear()
    {
        entries.Clear();
    }

    /// <param name="item">What to draw.</param>
    /// <param name="frontEdge">
    /// Where the lower edge of the ground is that the thing covers with its feet, in tiles from the bottom of the area. The height of
    /// its picture does not count.
    /// </param>
    public void Add(T item, float frontEdge)
    {
        entries.Add(new Entry(item, frontEdge, entries.Count));
    }

    /// <summary>Puts the farthest thing first. Of two that are equally far away, the one that was added later is in front.</summary>
    public void Sort()
    {
        entries.Sort(static (first, second) =>
        {
            int byDistance = second.FrontEdge.CompareTo(first.FrontEdge);

            // The sorting of .NET can swap equal entries, and then they would flicker from one picture to the next.
            return byDistance != 0 ? byDistance : first.Number.CompareTo(second.Number);
        });
    }

    private readonly record struct Entry(T Item, float FrontEdge, int Number);
}
