using System.Numerics;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.Games.MarbleRun;

/// <summary>What a marble can hit.</summary>
internal enum HitKind
{
    Ground,
    Wall,
    Platform,
    Marble,
    Bumper,
}

/// <summary>What a marble touched in a step, and how hard.</summary>
/// <param name="Kind">What it touched.</param>
/// <param name="Place">Where.</param>
/// <param name="Normal">The direction from there to the marble. Its length is 1.</param>
/// <param name="Strength">How much it changed the speed of the marble. It is small while the marble only rolls or lies.</param>
internal readonly record struct Hit(HitKind Kind, Vector3 Place, Vector3 Normal, float Strength)
{
    /// <summary>A surface that pushes the marble up more than sideways is something that it rolls on.</summary>
    private const float LeastUpwardPushOfGround = 0.5f;

    public static Hit From(in Contact contact)
    {
        return new Hit(GetKind(contact), contact.Place, contact.Normal, contact.Strength);
    }

    /// <summary>Finds the hardest hit of one kind in a step, because the physics can touch the same wall several times.</summary>
    /// <returns>The hit, or null when the marble did not touch anything of this kind.</returns>
    public static Hit? FindHardest(IReadOnlyList<Contact> contacts, HitKind kind)
    {
        Hit? hardest = null;

        for (int index = 0; index < contacts.Count; index++)
        {
            Hit hit = From(contacts[index]);

            if (hit.Kind == kind && !(hit.Strength <= hardest?.Strength))
            {
                hardest = hit;
            }
        }

        return hardest;
    }

    private static HitKind GetKind(in Contact contact)
    {
        if (contact.OtherBall is not null)
        {
            return HitKind.Marble;
        }

        if (contact.MovingSurface is not null)
        {
            return HitKind.Platform;
        }

        if (contact.Surface?.Kick > 0f)
        {
            return HitKind.Bumper;
        }

        return contact.Normal.Y >= LeastUpwardPushOfGround ? HitKind.Ground : HitKind.Wall;
    }
}
