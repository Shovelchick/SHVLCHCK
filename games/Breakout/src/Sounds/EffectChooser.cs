using Shvlchck.Audio;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Menus;
using Shvlchck.Games.Breakout.Rules;

namespace Shvlchck.Games.Breakout.Sounds;

/// <summary>How to play a sound.</summary>
/// <param name="Sound">The file and its volume.</param>
/// <param name="Pan">Where it is heard, from -1 for left to 1 for right.</param>
/// <param name="Pitch">How high it is, where 2 is an octave higher.</param>
internal readonly record struct EffectChoice(SoundEntry Sound, float Pan = 0f, float Pitch = 1f);

/// <summary>Decides which sound belongs to what happens.</summary>
internal sealed class EffectChooser(SoundsFile file, Field playingField)
{
    private const float SemitonesPerOctave = 12f;

    private int bricksInARow;

    public EffectChoice Choose(MatchEvent matchEvent)
    {
        float pan = Math.Clamp(matchEvent.X / playingField.Right, -1f, 1f) * file.SideWidth;

        switch (matchEvent.Kind)
        {
            case MatchEventKind.PaddleHit:
                bricksInARow = 0;
                return new EffectChoice(file.Effects.Paddle, pan);

            case MatchEventKind.WallHit:
                return new EffectChoice(file.Effects.Wall, pan);

            case MatchEventKind.BrickHit:
                return new EffectChoice(file.Effects.BrickHit, pan, RaisePitch());

            case MatchEventKind.BrickBroken:
                return new EffectChoice(file.Effects.BrickBroken, pan, RaisePitch());

            case MatchEventKind.BallLost:
                bricksInARow = 0;
                return new EffectChoice(file.Effects.BallLost, pan);

            case MatchEventKind.LevelWon:
                bricksInARow = 0;
                return new EffectChoice(file.Effects.LevelWon);

            case MatchEventKind.GameWon:
                bricksInARow = 0;
                return new EffectChoice(file.Effects.GameWon);

            default:
                bricksInARow = 0;
                return new EffectChoice(file.Effects.GameLost);
        }
    }

    /// <summary>Gives the sound of a menu, or null when nothing happened there.</summary>
    public EffectChoice? Choose(MenuEvent menuEvent)
    {
        return menuEvent switch
        {
            MenuEvent.Moved => new EffectChoice(file.Effects.MenuMove),
            MenuEvent.Chosen => new EffectChoice(file.Effects.MenuSelect),
            _ => null,
        };
    }

    /// <summary>Gives the pitch for the next brick. The first one after the paddle has its normal pitch.</summary>
    private float RaisePitch()
    {
        float semitones = Math.Min(bricksInARow * file.SemitonesPerBrick, file.MostSemitones);
        bricksInARow++;
        return MathF.Pow(2f, semitones / SemitonesPerOctave);
    }
}
