namespace Shvlchck.Core;

/// <summary>Describes one value in a data file, and says what is allowed. Every property of a data type needs it.</summary>
/// <remarks>
/// The JSON schema and the error messages are made from this.<br/>
/// On a list, the limits are for each value in the list.
/// </remarks>
/// <param name="description">What the value means, with its unit if it has one.</param>
[AttributeUsage(AttributeTargets.Property)]
public sealed class DataValueAttribute(string description) : Attribute
{
    /// <summary>Gets what the value means.</summary>
    public string Description { get; } = description;

    /// <summary>Gets or sets the smallest number allowed. Leave it out for no limit.</summary>
    public double Minimum { get; set; } = double.NaN;

    /// <summary>Gets or sets the largest number allowed. Leave it out for no limit.</summary>
    public double Maximum { get; set; } = double.NaN;

    /// <summary>Gets or sets a regular expression that text must match. Set <see cref="PatternMeaning"/> too.</summary>
    public string? Pattern { get; set; }

    /// <summary>
    /// Gets or sets what the pattern allows, in words that fit after "It must be", such as "three numbers with dots
    /// between them, such as 0.1.0".
    /// </summary>
    public string? PatternMeaning { get; set; }

    /// <summary>
    /// Gets or sets the kind of file that the text names, such as ".png". The file must be in the data folder, and the
    /// text is its path from there, such as "art/ball.png".
    /// </summary>
    public string? FileExtension { get; set; }
}
