using Shvlchck.Graphics;

namespace Shvlchck.Samples.MixedScene;

/// <summary>Reads the pictures that are built into the program.</summary>
internal static class EmbeddedArt
{
    public static Image Read(string fileName)
    {
        // The project file gives the pictures these names.
        using Stream stream = typeof(EmbeddedArt).Assembly.GetManifestResourceStream("Art/" + fileName)
            ?? throw new InvalidOperationException($"The picture '{fileName}' was not built into the program.");

        byte[] contents = new byte[stream.Length];
        stream.ReadExactly(contents);
        return Image.FromPng(contents, fileName);
    }
}
