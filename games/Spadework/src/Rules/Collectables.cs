using System.Numerics;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework.Rules;

/// <summary>The seeds and the golden egg of a level, and which of them the hero has.</summary>
internal sealed class Collectables
{
    private readonly TileMap map;
    private readonly TouchSizes sizes;
    private readonly LevelContents contents;
    private readonly bool[] isSeedCollected;

    /// <param name="map">The map as it is now. Something in loose earth can be collected after the earth is dug away.</param>
    /// <param name="contents">Where everything is.</param>
    /// <param name="sizes">How near she must come.</param>
    public Collectables(TileMap map, LevelContents contents, TouchSizes sizes)
    {
        this.map = map;
        this.contents = contents;
        this.sizes = sizes;
        isSeedCollected = new bool[contents.Seeds.Count];
    }

    /// <summary>Gets how many seeds she has.</summary>
    public int SeedCount { get; private set; }

    /// <summary>Gets whether she has the golden egg.</summary>
    public bool HasGoldenEgg { get; private set; }

    /// <summary>Says whether a seed is there and can be seen.</summary>
    /// <param name="index">The place of the seed in the list of the level.</param>
    public bool IsSeedVisible(int index)
    {
        return !isSeedCollected[index] && !IsBuried(contents.Seeds[index]);
    }

    /// <summary>Says whether a seed is still in the level, also when earth covers it.</summary>
    /// <param name="index">The place of the seed in the list of the level.</param>
    public bool IsSeedLeft(int index)
    {
        return !isSeedCollected[index];
    }

    /// <summary>Gets whether the golden egg is there and can be seen.</summary>
    public bool IsGoldenEggVisible => contents.GoldenEgg is Vector2 place && !HasGoldenEgg && !IsBuried(place);

    /// <summary>Collects everything that the hero touches.</summary>
    /// <param name="hero">Where she is.</param>
    /// <param name="events">Gets what happens.</param>
    public void Collect(TouchArea hero, RoomEvents events)
    {
        for (int index = 0; index < isSeedCollected.Length; index++)
        {
            Vector2 place = contents.Seeds[index];

            if (hero.Overlaps(TouchArea.At(place, sizes.Seed)) && IsSeedVisible(index))
            {
                isSeedCollected[index] = true;
                SeedCount++;
                events.Add(RoomEventKind.SeedCollected, place);
            }
        }

        if (IsGoldenEggVisible && hero.Overlaps(TouchArea.At(contents.GoldenEgg!.Value, sizes.GoldenEgg)))
        {
            HasGoldenEgg = true;
            events.Add(RoomEventKind.GoldenEggCollected, contents.GoldenEgg.Value);
        }
    }

    private bool IsBuried(Vector2 place)
    {
        return map.GetShape((int)MathF.Floor(place.X), (int)MathF.Floor(place.Y)) != TileShape.Empty;
    }
}
