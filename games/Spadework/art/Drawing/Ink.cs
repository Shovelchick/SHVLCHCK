using Shvlchck.Games.Spadework.Art.Files;

namespace Shvlchck.Games.Spadework.Art.Drawing;

/// <summary>What a pixel is made of. It gets its color last, so every picture has only the colors of the file.</summary>
/// <param name="Material">The name of the material.</param>
/// <param name="Tone">How bright it is.</param>
internal readonly record struct Ink(string Material, Tone Tone)
{
    /// <summary>Gives the same material with less light, for what is on the far side of the body.</summary>
    public Ink Darken()
    {
        return this with { Tone = Tone is Tone.Light ? Tone.Middle : Tone is Tone.Middle ? Tone.Dark : Tone };
    }
}
