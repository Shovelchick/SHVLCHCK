using Shvlchck.Core;

namespace Shvlchck.Menus;

/// <summary>What the player reads when their files are damaged or cannot be saved, for data files.</summary>
/// <remarks>Draw it with <see cref="MenuPainter.DrawProblem"/>.</remarks>
public sealed record PlayerFileTexts
{
    /// <summary>Gets the text for <see cref="PlayerFileProblem.Unreadable"/>.</summary>
    [DataValue("Appears when something that was kept for the player is damaged.")]
    public required string Unreadable { get; init; }

    /// <summary>Gets the text for <see cref="PlayerFileProblem.NotSaved"/>.</summary>
    [DataValue("Appears when something could not be saved.")]
    public required string NotSaved { get; init; }

    /// <summary>Gets where the top of the text is.</summary>
    [DataValue("Where the top of the text is.", Minimum = 0, Maximum = 10000)]
    public required float Top { get; init; }

    /// <summary>Gets the size and color.</summary>
    [DataValue("The size and color.")]
    public required TextStyle Style { get; init; }
}
