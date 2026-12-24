using Shvlchck.Audio;
using Shvlchck.Core;

namespace Shvlchck.Games.Pong;

/// <summary>A sound and how loud it is played.</summary>
internal sealed class LoadedSound(GameData data, SoundEntry entry)
{
    private readonly Sound sound = Sound.Load(data, entry.File);

    public void Play(SoundMixer mixer)
    {
        mixer.PlayEffect(sound, entry.Volume);
    }
}

/// <summary>All sounds of the game.</summary>
internal sealed class SoundSet(GameData data, SoundsFile file)
{
    public LoadedSound Paddle { get; } = new(data, file.Paddle);

    public LoadedSound Wall { get; } = new(data, file.Wall);

    public LoadedSound Point { get; } = new(data, file.Point);

    public LoadedSound Miss { get; } = new(data, file.Miss);

    public LoadedSound Win { get; } = new(data, file.Win);

    public LoadedSound Lose { get; } = new(data, file.Lose);
}
