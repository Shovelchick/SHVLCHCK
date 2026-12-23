namespace Shvlchck.Games.Breakout.Rules;

/// <summary>The sizes and places that every level shares. The middle of the picture is at 0, and Y points up.</summary>
internal static class Field
{
    public const float Left = -13f;
    public const float Right = 13f;
    public const float Top = 7f;

    /// <summary>A ball that is completely below this is lost.</summary>
    public const float Bottom = -9f;

    public const float Width = Right - Left;

    public const int Columns = 13;
    public const int MostRows = 9;
    public const float BrickWidth = Width / Columns;
    public const float BrickHeight = 1f;

    /// <summary>Leaves room for the ball between the top wall and the first row.</summary>
    public const float FirstRowTop = 5.5f;

    public const float PaddleY = -7.5f;
    public const float PaddleHeight = 0.6f;
    public const float BallRadius = 0.3f;

    /// <summary>Gives the place of a brick. The first row is at the top, and the first column is on the left.</summary>
    public static Box GetBrickBox(int row, int column)
    {
        float left = Left + (column * BrickWidth);
        float top = FirstRowTop - (row * BrickHeight);
        return new Box(left, top - BrickHeight, left + BrickWidth, top);
    }
}
