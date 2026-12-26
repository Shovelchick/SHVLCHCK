namespace Shvlchck.Games.DeepSett.Art.Puppets;

/// <summary>A side to which the person looks in the picture. They follow each other around: down, right, up and left.</summary>
/// <param name="Index">Which one it is, from 0 for down to 15.</param>
internal readonly record struct View(int Index)
{
    /// <summary>How many there are.</summary>
    public const int Count = 16;

    private const int StepsPerSide = 4;

    private static readonly string[] SideNames = ["down", "right", "up", "left"];

    /// <summary>Gets down, right, up and left.</summary>
    public static IReadOnlyList<View> Four { get; } = [.. Enumerable.Range(0, Count / StepsPerSide).Select(side => new View(side * StepsPerSide))];

    /// <summary>Gets all of them.</summary>
    public static IReadOnlyList<View> All { get; } = [.. Enumerable.Range(0, Count).Select(index => new View(index))];

    /// <summary>Gets how far she is turned to her left from looking down, in degrees.</summary>
    public float Degrees => Index * 360f / Count;

    /// <summary>Gets how much she is seen from the front or from behind. 0 is exactly from the side, and 1 not at all.</summary>
    public float FrontShare
    {
        get
        {
            float towardViewer = Angle.Cos(Degrees);
            return towardViewer * towardViewer;
        }
    }

    /// <summary>Gets the end of the name of an animation, such as <c>down</c>, or <c>down-1</c> for one step from there to the right.</summary>
    public string Name
    {
        get
        {
            int steps = Index % StepsPerSide;
            string side = SideNames[Index / StepsPerSide];
            return steps == 0 ? side : $"{side}-{steps}";
        }
    }

    /// <summary>Gets the nearest one of the four sides. Exactly between two of them it is down or up, as in the game.</summary>
    public View NearestSide
    {
        get
        {
            int steps = Index % StepsPerSide;
            int side = Index / StepsPerSide;
            bool isUpOrDown = side % 2 == 0;
            bool goesOn = steps > StepsPerSide / 2 || (steps == StepsPerSide / 2 && !isUpOrDown);
            return new View((goesOn ? side + 1 : side) * StepsPerSide % Count);
        }
    }
}
