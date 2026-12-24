using System.Numerics;
using Shvlchck.Audio;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.Games.MarbleRun.Playback;

/// <summary>Plays a sound when the marble hits something hard enough. Each kind of thing has its own.</summary>
internal sealed class HitSounds
{
    private readonly HitSettings settings;
    private readonly SoundMixer mixer;
    private readonly KindOfHit[] kinds;

    /// <param name="settings">The sounds, and how the strength of a hit changes them.</param>
    /// <param name="mixer">What plays them.</param>
    /// <param name="load">Gives the sound of an entry.</param>
    public HitSounds(HitSettings settings, SoundMixer mixer, Func<SoundEntry, Sound> load)
    {
        this.settings = settings;
        this.mixer = mixer;
        kinds =
        [
            new KindOfHit(HitKind.Ground, settings.Ground, load(settings.Ground)),
            new KindOfHit(HitKind.Wall, settings.Wall, load(settings.Wall)),
            new KindOfHit(HitKind.Platform, settings.Platform, load(settings.Platform)),
            new KindOfHit(HitKind.Marble, settings.Marble, load(settings.Marble)),
            new KindOfHit(HitKind.Bumper, settings.Bumper, load(settings.Bumper)),
        ];
    }

    /// <summary>Plays the hits of one step.</summary>
    /// <param name="contacts">What the marble touched in the step.</param>
    /// <param name="right">The direction on the ground that is right on the screen.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Step(IReadOnlyList<Contact> contacts, Vector3 right, float seconds)
    {
        foreach (KindOfHit kind in kinds)
        {
            kind.SecondsToWait -= seconds;

            if (kind.SecondsToWait <= 0f
                && Hit.FindHardest(contacts, kind.Kind) is Hit hit
                && hit.Strength >= settings.WeakestHit)
            {
                Play(kind, hit, right);
                kind.SecondsToWait = settings.SecondsBetween;
            }
        }
    }

    private void Play(KindOfHit kind, in Hit hit, Vector3 right)
    {
        float strength = Math.Min(1f, (hit.Strength - settings.WeakestHit) / (settings.StrongestHit - settings.WeakestHit));
        float volume = kind.Entry.Volume * float.Lerp(settings.QuietestShare, 1f, strength);

        // The normal points away from what was hit, so a wall on the right pushes to the left.
        float pan = Math.Clamp(-Vector3.Dot(hit.Normal, right) * settings.SideWidth, -1f, 1f);
        mixer.PlayEffect(kind.Sound, volume, pan);
    }

    /// <summary>One thing that can be hit, with its sound.</summary>
    private sealed class KindOfHit(HitKind kind, SoundEntry entry, Sound sound)
    {
        public HitKind Kind { get; } = kind;

        public SoundEntry Entry { get; } = entry;

        public Sound Sound { get; } = sound;

        /// <summary>Gets or sets how long this kind stays silent. A marble that rattles would sound like a machine.</summary>
        public float SecondsToWait { get; set; }
    }
}
