using System.Numerics;
using Shvlchck.Games.Spadework.Creatures;
using Shvlchck.Games.Spadework.Files;

namespace Shvlchck.Games.Spadework.Playback;

/// <summary>Watches a level and says what the music should fit to. It never changes the level.</summary>
/// <param name="file">When a creature is near, and how long to wait.</param>
/// <param name="stepsPerSecond">How many steps make one second.</param>
internal sealed class MoodChooser(MusicFile file, int stepsPerSecond)
{
    private readonly int stepsBeforeCalm = (int)MathF.Round(file.SecondsBeforeCalm * stepsPerSecond);

    /// <summary>Counts down while no creature is near.</summary>
    private int stepsUntilCalm;

    public MusicMood Mood { get; private set; }

    /// <summary>Gets calm at once, because the hero is not in a level any more.</summary>
    public void Reset()
    {
        Mood = MusicMood.Calm;
    }

    /// <summary>Looks at the level. Call this once after every step of it.</summary>
    public void Step(RoomRun room)
    {
        MusicMood mood = FindMood(room);

        // At the edge, a creature is near and far in turns. The music must not change with each of them.
        if (mood == MusicMood.Calm && Mood == MusicMood.EnemyNear && stepsUntilCalm > 0)
        {
            stepsUntilCalm--;
            return;
        }

        Mood = mood;
        stepsUntilCalm = stepsBeforeCalm;
    }

    private MusicMood FindMood(RoomRun room)
    {
        if (room.IsFinished)
        {
            return MusicMood.LevelFinished;
        }

        if (room.Health.HitsLeft <= file.NearlyBeatenHitsLeft)
        {
            return MusicMood.NearlyBeaten;
        }

        return IsAnyCreatureNear(room) ? MusicMood.EnemyNear : MusicMood.Calm;
    }

    private bool IsAnyCreatureNear(RoomRun room)
    {
        // A foreach over this list would make garbage.
        for (int index = 0; index < room.Creatures.All.Count; index++)
        {
            Creature creature = room.Creatures.All[index];
            Vector2 distance = Vector2.Abs(creature.Feet - room.Character.Feet);

            if (creature.IsAlive && !creature.IsGone
                && distance.X <= file.EnemyNear.TilesToEachSide && distance.Y <= file.EnemyNear.TilesUpAndDown)
            {
                return true;
            }
        }

        return false;
    }
}
