using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>Moves and draws the little squares of all bursts.</summary>
/// <param name="mostAtOnce">The most squares at once.</param>
/// <param name="stepsPerSecond">How many steps make one second.</param>
/// <param name="pixelsPerTile">How many pixels of the art are one tile.</param>
internal sealed class EffectCloud(int mostAtOnce, int stepsPerSecond, int pixelsPerTile)
{
    private const int Seed = 1;

    /// <summary>The slowest and shortest ones have this part of the full values, so that a burst is a cloud and not a ring.</summary>
    private const float LeastShare = 0.4f;

    private readonly Particle[] particles = new Particle[mostAtOnce];
    private readonly float stepSeconds = 1f / stepsPerSecond;

    /// <summary>Its own, because the numbers of the game must stay the same with and without effects.</summary>
    private readonly RandomNumbers random = new(Seed);

    /// <summary>Gets how many squares there are now.</summary>
    public int Count { get; private set; }

    /// <summary>Starts a burst.</summary>
    /// <param name="burst">What it looks like.</param>
    /// <param name="place">Where it begins, in tiles.</param>
    public void Add(Burst burst, Vector2 place)
    {
        for (int number = 0; number < burst.Count && Count < particles.Length; number++)
        {
            Vector2 start = place + new Vector2(random.NextFloat(-burst.Spread, burst.Spread), 0f);
            Vector2 velocity = new(
                random.NextFloat(-burst.Speed, burst.Speed), burst.UpwardSpeed * random.NextFloat(LeastShare, 1f));
            Color color = number % 2 == 1 ? burst.OtherColor ?? burst.Color : burst.Color;
            float seconds = burst.Seconds * random.NextFloat(LeastShare, 1f);
            particles[Count] = new Particle(burst, color, seconds, start, start, velocity, Age: 0f);
            Count++;
        }
    }

    public void Clear()
    {
        Count = 0;
    }

    /// <summary>Moves everything on for one step.</summary>
    public void Step()
    {
        int kept = 0;

        for (int index = 0; index < Count; index++)
        {
            Particle particle = particles[index];
            float age = particle.Age + stepSeconds;

            if (age < particle.Seconds)
            {
                Vector2 velocity = particle.Velocity - new Vector2(0f, particle.Burst.Gravity * stepSeconds);
                particles[kept] = particle with
                {
                    PreviousPlace = particle.Place,
                    Place = particle.Place + (velocity * stepSeconds),
                    Velocity = velocity,
                    Age = age,
                };
                kept++;
            }
        }

        Count = kept;
    }

    /// <param name="frame">The picture to draw on.</param>
    /// <param name="plainSquare">One white pixel, which becomes each square.</param>
    /// <param name="blend">How far the drawn moment is between the last two steps, from 0 to 1.</param>
    public void Draw(Frame frame, SpriteSheet plainSquare, float blend)
    {
        for (int index = 0; index < Count; index++)
        {
            Particle particle = particles[index];
            float share = particle.Age / particle.Seconds;

            frame.Draw(new Sprite(plainSquare)
            {
                Position = new Vector3(Vector2.Lerp(particle.PreviousPlace, particle.Place, blend), 0f),
                Size = new Vector2((float)particle.Burst.Pixels / pixelsPerTile),
                Tint = particle.Color with { Alpha = particle.Color.Alpha * (1f - (share * share)) },
                Layer = DrawLayer.Effects,
            });
        }
    }

    private readonly record struct Particle(
        Burst Burst, Color Color, float Seconds, Vector2 PreviousPlace, Vector2 Place, Vector2 Velocity, float Age);
}
