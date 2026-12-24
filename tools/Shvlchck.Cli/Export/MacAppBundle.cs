using System.Xml.Linq;
using Shvlchck.Cli.External;

namespace Shvlchck.Cli.Export;

/// <summary>Makes a Mac application, which is a folder that players see as one icon.</summary>
internal sealed class MacAppBundle(IProgramRunner programs)
{
    private const string IconFileName = "Icon.icns";

    /// <summary>Signs with no identity, which costs nothing and is the least that Apple Silicon accepts.</summary>
    private const string AdHocIdentity = "-";

    /// <summary>Creates the bundle in the folder, signs it, and returns its path.</summary>
    public async Task<string> CreateAsync(string executablePath, GameDetails game, string folder)
    {
        string bundlePath = Path.Combine(folder, $"{game.FileName}.app");
        string contentsFolder = Path.Combine(bundlePath, "Contents");
        string executableFolder = Path.Combine(contentsFolder, "MacOS");
        Directory.CreateDirectory(executableFolder);
        File.Copy(executablePath, Path.Combine(executableFolder, game.FileName));
        await File.WriteAllTextAsync(Path.Combine(contentsFolder, "Info.plist"), DescribeProgram(game));

        if (game.Icon is not null)
        {
            string resourcesFolder = Path.Combine(contentsFolder, "Resources");
            Directory.CreateDirectory(resourcesFolder);
            await File.WriteAllBytesAsync(Path.Combine(resourcesFolder, IconFileName), GameIcon.ToMacIcon(game.Icon));
        }

        // Any change after signing breaks the signature, so this comes last.
        await programs.RunAsync("codesign", "--force", "--sign", AdHocIdentity, bundlePath);
        await programs.RunAsync("codesign", "--verify", "--strict", bundlePath);
        return bundlePath;
    }

    internal static string DescribeProgram(GameDetails game)
    {
        XDocument document = new(
            new XDeclaration("1.0", "UTF-8", null),
            new XDocumentType("plist", "-//Apple//DTD PLIST 1.0//EN", "http://www.apple.com/DTDs/PropertyList-1.0.dtd", null),
            new XElement(
                "plist",
                new XAttribute("version", "1.0"),
                new XElement(
                    "dict",
                    Text("CFBundleInfoDictionaryVersion", "6.0"),
                    Text("CFBundlePackageType", "APPL"),
                    Text("CFBundleName", game.Title),
                    Text("CFBundleDisplayName", game.Title),
                    Text("CFBundleExecutable", game.FileName),
                    Text("CFBundleIdentifier", $"com.{ToIdentifier(game.Publisher)}.{game.Id}"),
                    Text("CFBundleShortVersionString", game.Version),
                    Text("CFBundleVersion", game.Version),
                    game.Icon is null ? [] : Text("CFBundleIconFile", IconFileName),
                    Text("LSMinimumSystemVersion", ExportPlatform.OldestMacOSVersion),
                    // Without this, macOS draws the window at half its resolution and stretches it.
                    new XElement("key", "NSHighResolutionCapable"),
                    new XElement("true"))));

        return $"{document.Declaration}\n{document}\n";
    }

    private static XElement[] Text(string key, string value)
    {
        return [new XElement("key", key), new XElement("string", value)];
    }

    /// <summary>Apple allows only letters, digits, hyphens and periods.</summary>
    private static string ToIdentifier(string name)
    {
        IEnumerable<char> allowed = name.ToLowerInvariant().Select(
            character => char.IsAsciiLetterOrDigit(character) ? character : '-');
        return string.Concat(allowed);
    }
}
