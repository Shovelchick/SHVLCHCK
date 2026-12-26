using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Animation;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Hero;
using Shvlchck.Games.Spadework.Rules;

namespace Shvlchck.Games.Spadework.Playback;

/// <summary>Plays a sound for what happens in a level and in the menus. It never changes the game.</summary>
internal sealed class SoundPlayer
{
    private const int Seed = 1;

    private readonly SoundsFile file;
    private readonly SoundMixer mixer;
    private readonly Dictionary<string, Sound> sounds;
    private readonly int stepsBetweenFootsteps;

    /// <summary>Its own, because the numbers of the game must stay the same with and without sound.</summary>
    private readonly RandomNumbers random = new(Seed);

    private int stepsSinceFootstep;

    /// <summary>Reads all the sounds.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="file">What is heard, and how loud.</param>
    /// <param name="mixer">What plays it.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    /// <exception cref="ShvlchckException">Thrown when a sound is missing or damaged.</exception>
    public SoundPlayer(GameData data, SoundsFile file, SoundMixer mixer, int stepsPerSecond)
    {
        this.file = file;
        this.mixer = mixer;
        stepsBetweenFootsteps = (int)MathF.Round(file.SecondsBetweenSteps * stepsPerSecond);
        stepsSinceFootstep = stepsBetweenFootsteps;

        SoundEntry[] all =
        [
            file.Step, file.MenuMove, file.MenuSelect, .. Enum.GetValues<RoomEventKind>().Select(kind => Find(file, kind)),
        ];
        sounds = all.Select(entry => entry.File).Distinct().ToDictionary(name => name, name => Sound.Load(data, name));
    }

    /// <summary>Gives the sound of something that happens in a level.</summary>
    public static SoundEntry Find(SoundsFile file, RoomEventKind kind)
    {
        return kind switch
        {
            RoomEventKind.Jumped => file.Jump,
            RoomEventKind.Landed => file.Land,
            RoomEventKind.DigStarted => file.Swing,
            RoomEventKind.LooseEarthDug => file.Dig,
            RoomEventKind.HardGroundHit => file.Clank,
            RoomEventKind.CreatureStomped => file.Stomp,
            RoomEventKind.Hurt => file.Hurt,
            RoomEventKind.Beaten => file.Beaten,
            RoomEventKind.Fell => file.Fall,
            RoomEventKind.SeedCollected => file.Seed,
            RoomEventKind.GoldenEggCollected => file.GoldenEgg,
            RoomEventKind.CheckpointReached => file.Checkpoint,
            RoomEventKind.LevelFinished => file.Exit,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "It has no sound."),
        };
    }

    public void PlayMenu(bool hasMoved, bool hasChosen)
    {
        if (hasChosen)
        {
            Play(file.MenuSelect);
        }
        else if (hasMoved)
        {
            Play(file.MenuMove);
        }
    }

    /// <summary>Plays what the last step of the level needs. Call this once after every step of it.</summary>
    /// <param name="room">The level after the step.</param>
    /// <param name="hero">The hero's animation after the step, which says when a foot touches the ground.</param>
    public void PlayRoom(RoomRun room, AnimationPlayer hero)
    {
        bool hasLanded = false;

        for (int index = 0; index < room.Events.Current.Count; index++)
        {
            RoomEventKind kind = room.Events.Current[index].Kind;
            hasLanded |= kind == RoomEventKind.Landed;
            Play(Find(file, kind));
        }

        stepsSinceFootstep++;

        // A landing has its own sound, and its animation puts a foot down too.
        if (hasLanded)
        {
            stepsSinceFootstep = 0;
        }
        else if (stepsSinceFootstep >= stepsBetweenFootsteps && room.Character.IsOnGround && TouchesGround(hero))
        {
            stepsSinceFootstep = 0;
            float pitch = random.NextFloat(1f - file.StepPitchRange, 1f + file.StepPitchRange);
            mixer.PlayEffect(sounds[file.Step.File], file.Step.Volume, pitch: pitch);
        }
    }

    private static bool TouchesGround(AnimationPlayer hero)
    {
        for (int index = 0; index < hero.Moments.Count; index++)
        {
            if (hero.Moments[index] == HeroMoment.FootDown)
            {
                return true;
            }
        }

        return false;
    }

    private void Play(SoundEntry entry)
    {
        mixer.PlayEffect(sounds[entry.File], entry.Volume);
    }
}
