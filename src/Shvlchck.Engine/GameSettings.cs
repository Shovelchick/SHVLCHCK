namespace Shvlchck.Engine;

/// <summary>How a game starts.</summary>
public sealed record GameSettings
{
    /// <summary>Gets the text in the window's title bar.</summary>
    /// <exception cref="ArgumentException">
    /// Thrown when the title is empty.
    /// </exception>
    public required string Title
    {
        get;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(Title));
            field = value;
        }
    }

    /// <summary>Gets the width of the window's drawing area when it opens. The player can resize it.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the width is less than 1.
    /// </exception>
    public int WindowWidth
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 1, nameof(WindowWidth));
            field = value;
        }
    } = 1280;

    /// <summary>Gets the height of the window's drawing area when it opens. The player can resize it.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the height is less than 1.
    /// </exception>
    public int WindowHeight
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 1, nameof(WindowHeight));
            field = value;
        }
    } = 720;

    /// <summary>Gets how many simulation steps make one second of game time, from 1 to 1000.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the number is less than 1 or more than 1000.
    /// </exception>
    public int StepsPerSecond
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 1, nameof(StepsPerSecond));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 1000, nameof(StepsPerSecond));
            field = value;
        }
    } = 60;
}
