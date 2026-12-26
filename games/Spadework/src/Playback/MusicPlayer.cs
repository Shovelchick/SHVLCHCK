using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Music;

namespace Shvlchck.Games.Spadework.Playback;

/// <summary>Plays the song and changes it to fit the game. It never changes the game.</summary>
internal sealed class MusicPlayer
{
    private const int Seed = 1;

    private readonly MusicFile file;
    private readonly SoundMixer mixer;
    private readonly SongPlayer player;

    /// <summary>Its own, because the numbers of the game must stay the same with and without music.</summary>
    private readonly RandomNumbers random = new(Seed);

    /// <summary>Reads the song. Nothing is heard before the first <see cref="Step"/>.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="file">The song, and what belongs to what.</param>
    /// <param name="mixer">What plays it.</param>
    /// <exception cref="ShvlchckException">
    /// Thrown when the song is missing or damaged, or has no state with one of the names.
    /// </exception>
    public MusicPlayer(GameData data, MusicFile file, SoundMixer mixer)
    {
        this.file = file;
        this.mixer = mixer;
        Song song = Song.Load(data, file.Song);
        CheckStates(song, file.States);
        player = new SongPlayer(song, file.States.Calm);
    }

    /// <summary>Gets what the song was last asked to fit to.</summary>
    public MusicMood Mood { get; private set; }

    /// <summary>Gets the state that the song was asked for in the last step, or null when it was not asked.</summary>
    public string? RequestedState { get; private set; }

    /// <summary>Gets the short tune that the song was asked for in the last step, or null.</summary>
    public SongStinger? RequestedStinger { get; private set; }

    /// <summary>Gives the state of the song that fits.</summary>
    public static string FindState(MusicStates states, MusicMood mood)
    {
        return mood switch
        {
            MusicMood.Calm => states.Calm,
            MusicMood.EnemyNear => states.EnemyNear,
            MusicMood.NearlyBeaten => states.NearlyBeaten,
            MusicMood.LevelFinished => states.LevelFinished,
            _ => throw new ArgumentOutOfRangeException(nameof(mood), mood, "It has no state."),
        };
    }

    /// <summary>Gives the short tune for something that happens in a level, or null for none.</summary>
    public static SongStinger? FindStinger(MusicStingers stingers, RoomEventKind kind)
    {
        return kind switch
        {
            RoomEventKind.GoldenEggCollected => stingers.GoldenEgg,
            RoomEventKind.CheckpointReached => stingers.Checkpoint,
            RoomEventKind.Hurt => stingers.Hurt,
            RoomEventKind.Beaten => stingers.Beaten,
            RoomEventKind.LevelFinished => stingers.LevelFinished,
            _ => null,
        };
    }

    /// <summary>Goes on by one step. The song is asked for a state only when the mood is another one.</summary>
    /// <param name="mood">What the music should fit to.</param>
    /// <param name="events">What happened in the level in this step, or null when it stood still.</param>
    /// <param name="isBehindMenu">Whether the music is quieter, because the player reads a menu.</param>
    public void Step(MusicMood mood, RoomEvents? events, bool isBehindMenu)
    {
        mixer.PlayMusic(player, isBehindMenu ? file.MenuVolume : file.Volume);
        RequestedState = null;
        RequestedStinger = null;

        if (mood != Mood)
        {
            ChangeMood(mood);
        }

        if (events is not null)
        {
            PlayStingers(events);
        }
    }

    public void ReportState(GameState state)
    {
        state.Add("mood", Mood);
        state.Add("state", player.State);
        state.Add("nextState", player.NextState);
        state.Add("stinger", player.Stinger?.ToString());
        state.Add("nextStinger", player.NextStinger?.ToString());
        state.Add("section", player.Position.Section);
        state.Add("hasEnded", player.HasEnded);
    }

    /// <summary>Without this, a wrong name would be an error only when the hero is nearly beaten for the first time.</summary>
    private static void CheckStates(Song song, MusicStates states)
    {
        foreach (MusicMood mood in Enum.GetValues<MusicMood>())
        {
            string name = FindState(states, mood);

            if (!song.StateNames.Contains(name))
            {
                throw DataMistake.In(
                    MusicFile.FileName, $"The song has no state '{name}'. {song.Name} has {string.Join(", ", song.StateNames)}.");
            }
        }
    }

    private void ChangeMood(MusicMood mood)
    {
        if (Mood == MusicMood.LevelFinished)
        {
            // The song has ended, or is about to.
            player.GoTo(SongSection.Intro);
        }

        Mood = mood;
        RequestedState = FindState(file.States, mood);
        player.SetState(RequestedState);

        if (mood == MusicMood.LevelFinished)
        {
            player.End();
        }
    }

    private void PlayStingers(RoomEvents events)
    {
        for (int index = 0; index < events.Current.Count; index++)
        {
            if (FindStinger(file.Stingers, events.Current[index].Kind) is SongStinger stinger)
            {
                RequestedStinger = stinger;
                player.PlayStinger(stinger, random);
            }
        }
    }
}
