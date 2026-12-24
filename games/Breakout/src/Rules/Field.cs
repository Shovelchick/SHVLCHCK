using Shvlchck.Games.Breakout.Files;

namespace Shvlchck.Games.Breakout.Rules;

/// <summary>
/// Turns the sizes in <c>field.json</c> and <c>rules.json</c> into places. The middle of the picture is at 0, and Y points up.
/// </summary>
internal sealed class Field
{
    private readonly FieldFile file;

    /// <summary>Works out the places, and checks that everything fits.</summary>
    /// <exception cref="Core.ShvlchckException">
    /// Thrown when the paddle or the bricks do not fit.
    /// </exception>
    public Field(FieldFile file, RulesFile rules)
    {
        this.file = file;
        ViewHeight = file.Height + file.WallThickness + file.StatusHeight;
        Bottom = -ViewHeight / 2f;
        Top = Bottom + file.Height;
        PaddleY = Bottom + rules.PaddleAboveBottom;
        PaddleThickness = rules.PaddleThickness;
        BallRadius = rules.BallSize / 2f;

        float heightForBricks = Top - file.SpaceAboveBricks - (PaddleY + (PaddleThickness / 2f)) - file.SpaceBelowBricks;
        MostRows = (int)MathF.Max(0f, heightForBricks / file.BrickHeight);
        ThrowIfSomethingDoesNotFit(rules);
    }

    public float Width => file.Width;

    public float Left => -file.Width / 2f;

    public float Right => file.Width / 2f;

    public float Top { get; }

    /// <summary>The bottom of the picture. A ball that is completely below this is lost.</summary>
    public float Bottom { get; }

    /// <summary>The middle between the bottom and the top wall.</summary>
    public float MiddleY => (Top + Bottom) / 2f;

    public float WallThickness => file.WallThickness;

    /// <summary>The height of the whole picture, with the score.</summary>
    public float ViewHeight { get; }

    /// <summary>The least width to show, from the margin beside one wall to the other.</summary>
    public float ViewWidth => file.Width + (2f * (file.WallThickness + file.SideMargin));

    /// <summary>The middle of the area for the score.</summary>
    public float StatusY => Top + file.WallThickness + (file.StatusHeight / 2f);

    public int Columns => file.BrickColumns;

    public int MostRows { get; }

    public float BrickWidth => file.Width / file.BrickColumns;

    public float PaddleY { get; }

    public float PaddleThickness { get; }

    public float BallRadius { get; }

    /// <summary>Gives the place of a brick. The first row is at the top, and the first column is on the left.</summary>
    public Box GetBrickBox(int row, int column)
    {
        float left = Left + (column * BrickWidth);
        float top = Top - file.SpaceAboveBricks - (row * file.BrickHeight);
        return new Box(left, top - file.BrickHeight, left + BrickWidth, top);
    }

    private void ThrowIfSomethingDoesNotFit(RulesFile rules)
    {
        if (rules.PaddleWidth > Width)
        {
            throw DataMistake.In(
                RulesFile.FileName, $"'paddleWidth' is {rules.PaddleWidth}, but the field is only {Width} wide. Make the paddle narrower.");
        }

        if (MostRows == 0)
        {
            throw DataMistake.In(
                FieldFile.FileName,
                "No row of bricks fits between the top wall and the paddle. Raise 'height', or lower 'spaceAboveBricks', "
                    + "'spaceBelowBricks' or 'brickHeight'.");
        }
    }
}
