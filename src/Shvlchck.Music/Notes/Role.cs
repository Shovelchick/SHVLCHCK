namespace Shvlchck.Music.Notes;

/// <summary>What a part does in a song. The order decides the order in which the parts are mixed.</summary>
internal enum Role
{
    Drums,
    Bass,
    Harmony,
    Melody,
    Percussion,
    Pad,
    CounterMelody,
}

/// <summary>Facts about the roles.</summary>
internal static class Roles
{
    public static IReadOnlyList<Role> All { get; } = Enum.GetValues<Role>();

    /// <summary>The pitch of a drum note chooses the drum, so it never moves with the key or the octave.</summary>
    public static bool IsDrums(this Role role)
    {
        return role is Role.Drums or Role.Percussion;
    }
}
