using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Menus;
using Shvlchck.Games.Breakout.Rules;

namespace Shvlchck.Games.Breakout.Sounds;

/// <summary>Plays the tune, and a sound for everything that happens.</summary>
internal sealed class SoundPlayer
{
    private readonly SoundMixer mixer;
    private readonly SoundsFile file;
    private readonly EffectChooser chooser;
    private readonly Dictionary<EffectSound, Sound> sounds;
    private readonly Sound tune;

    /// <summary>Reads all the sounds.</summary>
    /// <exception cref="ShvlchckException">
    /// Thrown when a file is missing or damaged.
    /// </exception>
    public SoundPlayer(GameData data, SoundMixer mixer, Field playingField)
    {
        this.mixer = mixer;
        file = data.Read(SoundsFile.FileName, SoundsFile.Format);
        chooser = new EffectChooser(file, playingField);
        tune = ReadSound(data, file.Music.File);

        EffectSounds effects = file.Effects;
        EffectSound[] all =
        [
            effects.Paddle, effects.Wall, effects.BrickHit, effects.BrickBroken, effects.BallLost,
            effects.LevelWon, effects.GameWon, effects.GameLost, effects.MenuMove, effects.MenuSelect,
        ];
        sounds = all.Distinct().ToDictionary(effect => effect, effect => ReadSound(data, effect.File));
    }

    /// <summary>Plays what the last step needs. Call this once after every step.</summary>
    public void Play(GameFlow flow)
    {
        mixer.MusicVolume = ToLoudness(flow.Records.Settings.MusicVolume);
        mixer.EffectsVolume = ToLoudness(flow.Records.Settings.EffectsVolume);
        mixer.PlayMusic(tune, flow.Screen == GameScreen.Paused ? file.Music.PausedVolume : file.Music.Volume);

        foreach (MatchEvent matchEvent in flow.MatchEvents)
        {
            Play(chooser.Choose(matchEvent));
        }

        if (chooser.Choose(flow.MenuEvent) is EffectChoice menuChoice)
        {
            Play(menuChoice);
        }
    }

    /// <summary>Ears notice changes of quiet sounds more, so half the volume is a quarter of the loudness.</summary>
    internal static float ToLoudness(int percent)
    {
        float part = percent / 100f;
        return part * part;
    }

    private static Sound ReadSound(GameData data, string name)
    {
        return Sound.FromWav(data.ReadBytes(name), name);
    }

    private void Play(EffectChoice choice)
    {
        mixer.PlayEffect(sounds[choice.Sound], choice.Sound.Volume, choice.Pan, choice.Pitch);
    }
}
