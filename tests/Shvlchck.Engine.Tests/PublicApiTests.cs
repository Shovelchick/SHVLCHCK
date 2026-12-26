using System.Reflection;
using Shvlchck.Animation;
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.Menus;
using Shvlchck.Music;
using Shvlchck.Physics;
using Shvlchck.TileMaps;

namespace Shvlchck.Engine.Tests;

/// <summary>Guards the rules for what games can see. SDL3 can be replaced only if no game depends on it.</summary>
public sealed class PublicApiTests
{
    private const BindingFlags VisibleMembers =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    private static readonly Assembly CoreLibrary = typeof(Color).Assembly;
    private static readonly Assembly PlatformLibrary = Assembly.Load("Shvlchck.Platform");
    private static readonly Assembly AudioLibrary = typeof(SoundMixer).Assembly;
    private static readonly Assembly GraphicsLibrary = typeof(Frame).Assembly;
    private static readonly Assembly EngineLibrary = typeof(Game).Assembly;
    private static readonly Assembly AnimationLibrary = typeof(AnimationSheet).Assembly;
    private static readonly Assembly MenusLibrary = typeof(MenuPainter).Assembly;
    private static readonly Assembly MusicLibrary = typeof(Song).Assembly;
    private static readonly Assembly PhysicsLibrary = typeof(PhysicsWorld).Assembly;
    private static readonly Assembly TileMapsLibrary = typeof(TileMap).Assembly;

    [Fact]
    public void PlatformLibraryShowsNothingToGames()
    {
        Assert.Empty(PlatformLibrary.GetExportedTypes());
    }

    [Fact]
    public void NoPublicMemberUsesSdlOrPointers()
    {
        Assembly[] libraries =
        [
            CoreLibrary, AudioLibrary, PlatformLibrary, GraphicsLibrary, EngineLibrary, MenusLibrary, MusicLibrary,
            PhysicsLibrary, AnimationLibrary, TileMapsLibrary,
        ];

        IEnumerable<string> leaks =
            from type in libraries.SelectMany(library => library.GetExportedTypes())
            from usedType in GetTypesInSignatures(type).Append(type)
            where IsSdlOrPointer(usedType)
            select $"{type.FullName} uses {usedType.FullName}";

        Assert.Empty(leaks);
    }

    [Fact]
    public void LibrariesDependOnEachOtherInOneDirection()
    {
        Assert.Empty(GetEngineReferences(CoreLibrary));
        Assert.Equal(["Shvlchck.Core"], GetEngineReferences(AudioLibrary));
        Assert.Equal(["Shvlchck.Core"], GetEngineReferences(PlatformLibrary));
        Assert.Equal(["Shvlchck.Core", "Shvlchck.Platform"], GetEngineReferences(GraphicsLibrary));
        Assert.Equal(
            ["Shvlchck.Audio", "Shvlchck.Core", "Shvlchck.Graphics", "Shvlchck.Platform"],
            GetEngineReferences(EngineLibrary));

        // Only games know these, so a game without animations, menus, songs, physics or tile maps does not carry them.
        Assert.Equal(["Shvlchck.Core", "Shvlchck.Graphics"], GetEngineReferences(AnimationLibrary));
        Assert.Equal(["Shvlchck.Core", "Shvlchck.Graphics"], GetEngineReferences(MenusLibrary));
        Assert.Equal(["Shvlchck.Audio", "Shvlchck.Core"], GetEngineReferences(MusicLibrary));
        Assert.Equal(["Shvlchck.Core"], GetEngineReferences(PhysicsLibrary));
        Assert.Equal(["Shvlchck.Core"], GetEngineReferences(TileMapsLibrary));
    }

    private static IEnumerable<string> GetEngineReferences(Assembly library)
    {
        return library.GetReferencedAssemblies()
            .Select(reference => reference.Name!)
            .Where(name => name.StartsWith("Shvlchck.", StringComparison.Ordinal))
            .Order(StringComparer.Ordinal);
    }

    private static IEnumerable<Type> GetTypesInSignatures(Type type)
    {
        IEnumerable<Type> methodTypes = type.GetMethods(VisibleMembers)
            .Where(IsVisibleToGames)
            .SelectMany(method => method.GetParameters().Select(parameter => parameter.ParameterType).Append(method.ReturnType));

        IEnumerable<Type> constructorTypes = type.GetConstructors(VisibleMembers)
            .Where(IsVisibleToGames)
            .SelectMany(constructor => constructor.GetParameters().Select(parameter => parameter.ParameterType));

        IEnumerable<Type> fieldTypes = type.GetFields(VisibleMembers)
            .Where(field => field.IsPublic || field.IsFamily || field.IsFamilyOrAssembly)
            .Select(field => field.FieldType);

        return methodTypes.Concat(constructorTypes).Concat(fieldTypes);
    }

    private static bool IsVisibleToGames(MethodBase method)
    {
        return method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly;
    }

    private static bool IsSdlOrPointer(Type type)
    {
        return type.IsPointer
            || type.IsFunctionPointer
            || type == typeof(nint)
            || type == typeof(nuint)
            || type.Name.Contains("Sdl", StringComparison.OrdinalIgnoreCase);
    }
}
