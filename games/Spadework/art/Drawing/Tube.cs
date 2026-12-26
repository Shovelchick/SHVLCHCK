using System.Numerics;
using Shvlchck.Games.Spadework.Art.Files;

namespace Shvlchck.Games.Spadework.Art.Drawing;

/// <summary>A round shape along a line with joints, such as an arm.</summary>
/// <param name="joints">The places of the joints. The place along the tube is 0 at the first, 1 at the second and so on.</param>
/// <param name="getThickness">
/// Gives the distance between the line and the edge for a place along the tube, in front (true) or behind (false). Front is to
/// the right of a tube that hangs down.
/// </param>
/// <param name="hasRoundStart">Whether light falls on the start as on the end of a finger. Otherwise something covers it.</param>
internal sealed class Tube(IReadOnlyList<Vector2> joints, Func<float, bool, float> getThickness, bool hasRoundStart = true)
{
    /// <summary>Finds where a place is in the tube, or gives null when it is outside.</summary>
    public TubePlace? Find(Vector2 place)
    {
        TubePlace? best = null;
        float bestDistance = 1f;

        for (int index = 0; index + 1 < joints.Count; index++)
        {
            (Vector2 way, Vector2 direction) = GetWay(index);
            float length = MathF.Max(way.Length(), 0.001f);
            float share = Math.Clamp(Vector2.Dot(place - joints[index], direction) / length, 0f, 1f);
            Vector2 fromLine = place - joints[index] - (way * share);
            float across = Vector2.Dot(fromLine, GetFront(direction));
            float thickness = getThickness(index + share, across >= 0f);
            float distance = fromLine.Length() / thickness;

            if (distance <= bestDistance)
            {
                bool isHiddenStart = !hasRoundStart && index == 0 && share == 0f;
                Vector2 normal = isHiddenStart ? GetFront(direction) * across : fromLine;
                bestDistance = distance;
                best = new TubePlace(index + share, normal / thickness);
            }
        }

        return best;
    }

    /// <summary>Gives the place of a point that is described by where it is on the tube.</summary>
    /// <param name="along">The place along the joints.</param>
    /// <param name="across">From -1 at the back to 1 at the front.</param>
    public Vector2 GetPlace(float along, float across)
    {
        int index = Math.Clamp((int)along, 0, joints.Count - 2);
        (Vector2 way, Vector2 direction) = GetWay(index);
        return joints[index] + (way * (along - index)) + (GetFront(direction) * across * getThickness(along, across >= 0f));
    }

    private static Vector2 GetFront(Vector2 direction)
    {
        return new Vector2(-direction.Y, direction.X);
    }

    /// <summary>Two joints can be seen at the same place, when a bone points at the viewer. It then counts as hanging down.</summary>
    private (Vector2 Way, Vector2 Direction) GetWay(int index)
    {
        Vector2 way = joints[index + 1] - joints[index];
        return (way, way.Length() > 0.001f ? Vector2.Normalize(way) : -Vector2.UnitY);
    }
}

/// <summary>A place in a tube.</summary>
/// <param name="Along">The place along the joints.</param>
/// <param name="Normal">Which way the round surface faces in the picture. It is short where the surface faces the viewer.</param>
internal readonly record struct TubePlace(float Along, Vector2 Normal);

/// <summary>Reads the lists of numbers that describe how thick a part is.</summary>
internal static class ThicknessTable
{
    /// <summary>Gives a column of the table at a place, between the entries before and after it.</summary>
    public static float Get(IReadOnlyList<IReadOnlyList<float>> table, float along, int column)
    {
        for (int index = 1; index < table.Count; index++)
        {
            if (along < table[index][0])
            {
                float share = Math.Clamp((along - table[index - 1][0]) / (table[index][0] - table[index - 1][0]), 0f, 1f);
                return float.Lerp(table[index - 1][column], table[index][column], share);
            }
        }

        return table[^1][column];
    }

    /// <summary>Finds the material at a place.</summary>
    public static string GetMaterial(IReadOnlyList<Band> bands, float along)
    {
        return bands.LastOrDefault(band => band.From <= along, bands[0]).Material;
    }
}
