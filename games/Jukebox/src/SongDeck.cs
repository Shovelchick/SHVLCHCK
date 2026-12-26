using Shvlchck.Core;
using Shvlchck.Music;

namespace Shvlchck.Games.Jukebox;

/// <summary>Has the song that plays, and changes it for another one of the jukebox or for a file of the player.</summary>
internal sealed class SongDeck
{
    private readonly GameData data;
    private readonly MusicFile music;
    private readonly LookFile look;
    private readonly DrawableText drawable;
    private float messageSecondsLeft;

    /// <summary>Starts with the first song of the jukebox.</summary>
    /// <exception cref="ShvlchckException">
    /// Thrown when the jukebox has no songs, or one of them has a mistake.
    /// </exception>
    public SongDeck(GameData data, MusicFile music, LookFile look, DrawableText drawable)
    {
        if (music.Songs.Count == 0)
        {
            throw DataMistake.In(MusicFile.FileName, "'songs' is empty. Add at least one song.");
        }

        this.data = data;
        this.music = music;
        this.look = look;
        this.drawable = drawable;
        Title = music.Songs[0].Title;
        Player = CreatePlayer(Song.Load(data, music.Songs[0].File));
    }

    public SongPlayer Player { get; private set; }

    /// <summary>The name of the song, which the font can draw.</summary>
    public string Title { get; private set; }

    /// <summary>Why the last file of the player does not play, or null. It goes away after a while.</summary>
    public string? Message { get; private set; }

    /// <summary>Changes to a song of the jukebox.</summary>
    /// <param name="index">Its number in the data file, counted from 0.</param>
    public void Play(int index)
    {
        Play(Song.Load(data, music.Songs[index].File), music.Songs[index].Title);
    }

    /// <summary>Changes to a file of the player. If it cannot be played, the song goes on and there is a message.</summary>
    public void Play(DroppedFile file)
    {
        try
        {
            Play(Song.Load(file), MakeTitle(file));
        }
        catch (ShvlchckException problem)
        {
            string name = drawable.Convert(file.Name, look.UnnamedSong, look.LongestFileName);
            Message = look.DropWords.Describe(problem.Code, name);
            messageSecondsLeft = look.MessageSeconds;
        }
    }

    /// <summary>Lets the time of the message go by.</summary>
    public void Step(float seconds)
    {
        messageSecondsLeft -= seconds;

        if (messageSecondsLeft <= 0f)
        {
            Message = null;
        }
    }

    private void Play(Song song, string title)
    {
        Player = CreatePlayer(song);
        Title = title;
        Message = null;
    }

    private SongPlayer CreatePlayer(Song song)
    {
        return new SongPlayer(song, music.State);
    }

    /// <summary>The ending is the same for every project, so it says nothing.</summary>
    private string MakeTitle(DroppedFile file)
    {
        return drawable.Convert(Path.GetFileNameWithoutExtension(file.Name), look.UnnamedSong, look.LongestFileName);
    }
}
