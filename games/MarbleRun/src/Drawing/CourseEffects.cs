using System.Numerics;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.MarbleRun.Drawing;

/// <summary>Shows dust and sparks for what happens to the marble. It never changes the game.</summary>
internal sealed class CourseEffects(EffectsFile file)
{
    private readonly ParticleCloud particles = new(file.MostAtOnce);
    private float distanceSinceDust;

    /// <summary>Gets how many little pictures there are now.</summary>
    public int Count => particles.Count;

    /// <summary>Shows what the last step needs. Call this once after every step.</summary>
    /// <param name="flow">The game after the step.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Step(GameFlow flow, float seconds)
    {
        if (flow.HasJumped)
        {
            particles.Clear();
        }

        // Behind most menus everything stands still.
        if (!flow.IsMoving)
        {
            return;
        }

        CourseAttempt attempt = flow.Series.Attempt;
        particles.Step(seconds);
        AddDust(attempt.Run, seconds);
        AddHits(attempt.Run);

        for (int index = 0; index < attempt.Events.Count; index++)
        {
            if (Choose(attempt.Events[index]) is Burst burst)
            {
                particles.Add(burst, GetFoot(attempt.Run));
            }
        }
    }

    /// <param name="frame">The picture to draw on.</param>
    /// <param name="sheet">The picture file of the effects.</param>
    /// <param name="blend">How far the drawn moment is between the last two steps, or 1 while everything stands still.</param>
    public void Draw(Frame frame, SpriteSheet sheet, float blend)
    {
        particles.Draw(frame, sheet, blend);
    }

    private void AddDust(CourseRun run, float seconds)
    {
        if (run.RollingSpeed <= file.DustSpeed)
        {
            distanceSinceDust = 0f;
            return;
        }

        distanceSinceDust += run.RollingSpeed * seconds;

        if (distanceSinceDust >= file.DustDistance)
        {
            particles.Add(file.Dust, GetFoot(run));
            distanceSinceDust -= file.DustDistance;
        }
    }

    private void AddHits(CourseRun run)
    {
        AddHit(run, HitKind.Ground, file.Landing);
        AddHit(run, HitKind.Platform, file.Landing);
        AddHit(run, HitKind.Wall, file.Hit);
        AddHit(run, HitKind.Marble, file.Hit);
        AddHit(run, HitKind.Bumper, file.Bumper);
    }

    private void AddHit(CourseRun run, HitKind kind, Burst burst)
    {
        if (Hit.FindHardest(run.Marble.Contacts, kind) is Hit hit && hit.Strength >= file.WeakestHit)
        {
            particles.Add(burst, hit.Place);
        }
    }

    private Burst? Choose(AttemptEvent attemptEvent)
    {
        return attemptEvent switch
        {
            // The marble is back on the course in the same step.
            AttemptEvent.Fall => file.Return,
            AttemptEvent.Checkpoint => file.Checkpoint,
            AttemptEvent.Finish => file.Finish,
            _ => null,
        };
    }

    /// <summary>The lowest point of the marble, where it touches the ground.</summary>
    private static Vector3 GetFoot(CourseRun run)
    {
        return run.Marble.Position - new Vector3(0f, run.Marble.Radius, 0f);
    }
}
