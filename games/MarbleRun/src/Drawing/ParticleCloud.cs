using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.MarbleRun.Drawing;

/// <summary>Moves and draws the little pictures of all bursts.</summary>
/// <param name="mostAtOnce">The most little pictures at once.</param>
internal sealed class ParticleCloud(int mostAtOnce)
{
    /// <summary>The slowest ones have this part of the full speed, so that a burst is a cloud and not a ring.</summary>
    private const float SlowestShare = 0.4f;

    private const int Seed = 1;

    private readonly Particle[] particles = new Particle[mostAtOnce];

    /// <summary>Its own, because the numbers of the game must stay the same with and without effects.</summary>
    private readonly RandomNumbers random = new(Seed);

    /// <summary>Gets how many little pictures there are now.</summary>
    public int Count { get; private set; }

    /// <summary>Starts a burst.</summary>
    /// <param name="burst">What it looks like.</param>
    /// <param name="place">Where it begins.</param>
    public void Add(Burst burst, Vector3 place)
    {
        for (int number = 0; number < burst.Count && Count < particles.Length; number++)
        {
            (float sine, float cosine) = MathF.SinCos(random.NextFloat(0f, MathF.Tau));
            float speed = burst.Speed * random.NextFloat(SlowestShare, 1f);
            float upwardSpeed = burst.UpwardSpeed * random.NextFloat(SlowestShare, 1f);
            Vector3 velocity = new(cosine * speed, upwardSpeed, sine * speed);
            particles[Count] = new Particle(burst, place, place, velocity, Age: 0f);
            Count++;
        }
    }

    /// <summary>Removes everything, for example because the marble is suddenly somewhere else.</summary>
    public void Clear()
    {
        Count = 0;
    }

    /// <summary>Moves everything on for one step.</summary>
    public void Step(float seconds)
    {
        int kept = 0;

        for (int index = 0; index < Count; index++)
        {
            Particle particle = particles[index];
            float age = particle.Age + seconds;

            if (age < particle.Burst.Seconds)
            {
                Vector3 velocity = particle.Velocity - new Vector3(0f, particle.Burst.Gravity * seconds, 0f);
                particles[kept] = new Particle(
                    particle.Burst, particle.Position, particle.Position + (velocity * seconds), velocity, age);
                kept++;
            }
        }

        Count = kept;
    }

    /// <param name="frame">The picture to draw on.</param>
    /// <param name="sheet">The picture file of the effects.</param>
    /// <param name="blend">How far the drawn moment is between the last two steps, or 1 while everything stands still.</param>
    public void Draw(Frame frame, SpriteSheet sheet, float blend)
    {
        for (int index = 0; index < Count; index++)
        {
            Particle particle = particles[index];
            Burst burst = particle.Burst;
            float share = particle.Age / burst.Seconds;

            frame.Draw(new Sprite(sheet)
            {
                Region = burst.Part.Pixels,
                Position = Vector3.Lerp(particle.PreviousPosition, particle.Position, blend),
                Size = new Vector2(float.Lerp(burst.Size, burst.EndSize, share)),
                Facing = SpriteFacing.Camera,
                Tint = burst.Color with { Alpha = burst.Color.Alpha * (1f - share) },
            });
        }
    }

    private readonly record struct Particle(
        Burst Burst, Vector3 PreviousPosition, Vector3 Position, Vector3 Velocity, float Age);
}
