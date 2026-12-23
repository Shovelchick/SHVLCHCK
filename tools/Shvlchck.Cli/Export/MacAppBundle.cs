using System.Xml.Linq;
using Shvlchck.Cli.External;

namespace Shvlchck.Cli.Export;

/// <summary>Makes a Mac application, which is a folder that players see as one icon.</summary>
internal sealed class MacAppBundle(IProgramRunner programs)
{
    /// <summary>Stands in for the publisher until exports read a game's own details from game.json.</summary>
    private const string IdentifierPrefix = "com.shovelchick";

    /// <summary>Signs with no identity, which costs nothing and is the least that Apple Silicon accepts.</summary>
    private const string AdHocIdentity = "-";

    /// <summary>Creates the bundle in the folder, signs it, and returns its path.</summary>
    public async Task<string> CreateAsync(string executablePath, ExportedProgram program, string folder)
    {
        string bundlePath = Path.Combine(folder, $"{program.Name}.app");
        string contentsFolder = Path.Combine(bundlePath, "Contents");
        string executableFolder = Path.Combine(contentsFolder, "MacOS");
        Directory.CreateDirectory(executableFolder);
        File.Copy(executablePath, Path.Combine(executableFolder, program.Name));
        await File.WriteAllTextAsync(Path.Combine(contentsFolder, "Info.plist"), DescribeProgram(program));

        // Any change after signing breaks the signature, so this comes last.
        await programs.RunAsync("codesign", "--force", "--sign", AdHocIdentity, bundlePath);
        await programs.RunAsync("codesign", "--verify", "--strict", bundlePath);
        return bundlePath;
    }

    internal static string DescribeProgram(ExportedProgram program)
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
                    Text("CFBundleName", program.Name),
                    Text("CFBundleDisplayName", program.Name),
                    Text("CFBundleExecutable", program.Name),
                    Text("CFBundleIdentifier", $"{IdentifierPrefix}.{ToIdentifier(program.Name)}"),
                    Text("CFBundleShortVersionString", program.Version),
                    Text("CFBundleVersion", program.Version),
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
