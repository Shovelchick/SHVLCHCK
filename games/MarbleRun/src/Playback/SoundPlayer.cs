using System.Numerics;
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.Games.MarbleRun.Playback;

/// <summary>Plays the tune, the rolling marble, and a sound for everything that happens. It never changes the game.</summary>
internal sealed class SoundPlayer
{
    private readonly GameData data;
    private readonly SoundMixer mixer;
    private readonly SoundsFile file;
    private readonly float warningSeconds;
    private readonly HitSounds hits;
    private readonly Sound tune;
    private readonly Dictionary<SoundEntry, Sound> eventSounds;

    /// <summary>Reads all the sounds.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="file">What is heard, and how loud.</param>
    /// <param name="mixer">What plays it.</param>
    /// <param name="warningSeconds">How many of the last seconds are heard.</param>
    /// <exception cref="ShvlchckException">
    /// Thrown when a sound is missing or damaged.
    /// </exception>
    public SoundPlayer(GameData data, SoundsFile file, SoundMixer mixer, float warningSeconds)
    {
        this.data = data;
        this.file = file;
        this.mixer = mixer;
        this.warningSeconds = warningSeconds;
        tune = Sound.Load(data, file.Music.File);
        hits = new HitSounds(file.Hits, mixer, Load);
        Rolling = new RollingSound(file.Rolling, Sound.Load(data, file.Rolling.File), mixer);

        EventSounds events = file.Events;
        SoundEntry[] all =
        [
            events.Fall, events.Checkpoint, events.LastSecond, events.Finish, events.Lose, events.MenuMove, events.MenuSelect,
        ];
        eventSounds = all.Distinct().ToDictionary(entry => entry, Load);
    }

    public RollingSound Rolling { get; }

    /// <summary>Plays what the last step needs. Call this once after every step.</summary>
    /// <param name="flow">The game after the step.</param>
    /// <param name="right">The direction on the ground that is right on the screen.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Step(GameFlow flow, Vector3 right, float seconds)
    {
        mixer.PlayMusic(tune, flow.Menu is null ? file.Music.Volume : file.Music.MenuVolume);
        PlayMenu(flow);

        // Behind most menus everything stands still, and what the marble touched last would be heard in every step.
        if (!flow.IsMoving)
        {
            Rolling.Step(speed: 0f, seconds);
            return;
        }

        CourseAttempt attempt = flow.Series.Attempt;
        Rolling.Step(attempt.Run.RollingSpeed, seconds);
        hits.Step(attempt.Run.Marble.Contacts, right, seconds);

        for (int index = 0; index < attempt.Events.Count; index++)
        {
            if (Choose(attempt.Events[index], attempt) is SoundEntry entry)
            {
                Play(entry);
            }
        }
    }

    private void PlayMenu(GameFlow flow)
    {
        if (flow.HasChosenInMenu)
        {
            Play(file.Events.MenuSelect);
        }
        else if (flow.HasMovedInMenu)
        {
            Play(file.Events.MenuMove);
        }
    }

    private SoundEntry? Choose(AttemptEvent attemptEvent, CourseAttempt attempt)
    {
        return attemptEvent switch
        {
            AttemptEvent.Fall => file.Events.Fall,
            AttemptEvent.Checkpoint => file.Events.Checkpoint,
            AttemptEvent.Finish => file.Events.Finish,
            AttemptEvent.Lose => file.Events.Lose,
            AttemptEvent.NewSecond when attempt.SecondsLeft <= warningSeconds => file.Events.LastSecond,
            _ => null,
        };
    }

    private void Play(SoundEntry entry)
    {
        mixer.PlayEffect(eventSounds[entry], entry.Volume);
    }

    private Sound Load(SoundEntry entry)
    {
        return Sound.Load(data, entry.File);
    }
}
