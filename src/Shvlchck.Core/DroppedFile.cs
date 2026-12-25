using Shvlchck.Core.Input;

namespace Shvlchck.Core;

/// <summary>A file that the player dragged onto the window. <see cref="InputState.DroppedFiles"/> has it in one step.</summary>
/// <remarks>
/// It is the only way for a game to read a file from outside its data and the player's files, because the player chose it.<br/>
/// Anything can be dragged onto a window, so expect files that the game cannot use, and tell the player instead of stopping.
/// </remarks>
public sealed class DroppedFile
{
    /// <summary>The size in bytes of the largest file that <see cref="ReadBytes"/> reads. The game waits while it reads.</summary>
    public const int LargestSize = 64 * BytesPerMegabyte;

    private const int BytesPerMegabyte = 1024 * 1024;

    /// <param name="path">The whole path of the file.</param>
    internal DroppedFile(string path)
    {
        Path = path;
        Name = System.IO.Path.GetFileName(System.IO.Path.TrimEndingDirectorySeparator(path));
    }

    /// <summary>Gets the whole path of the file.</summary>
    public string Path { get; }

    /// <summary>Gets the name of the file with its ending, such as "castle.txt".</summary>
    /// <remarks>It can have characters that a font does not have, so ask the font's <c>CanDraw</c> method before you draw it.</remarks>
    public string Name { get; }

    /// <summary>Reads the whole file as it is now. When it changes later, another call gives the new contents.</summary>
    /// <returns>The bytes of the file.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown with the code SHV4004 when it is a folder, is larger than <see cref="LargestSize"/>, does not exist any more or cannot
    /// be opened.
    /// </exception>
    public byte[] ReadBytes()
    {
        if (Directory.Exists(Path))
        {
            throw CreateError("It is a folder. Drag a single file onto the window.");
        }

        try
        {
            // The program that made the file may still have it open.
            using FileStream stream = new(Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);

            if (stream.Length > LargestSize)
            {
                throw CreateError($"It is larger than {LargestSize / BytesPerMegabyte} MB. Use a smaller file.");
            }

            byte[] contents = new byte[stream.Length];
            stream.ReadExactly(contents);
            return contents;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            throw CreateError($"{exception.Message} Close other programs that use it, then drag it onto the window again.", exception);
        }
    }

    private ShvlchckException CreateError(string reason, Exception? cause = null)
    {
        return new ShvlchckException(InputErrorCodes.DroppedFileFailed, $"Could not read the file '{Path}'. {reason}", cause);
    }
}
