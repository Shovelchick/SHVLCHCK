using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Tests.Shared;

namespace Shvlchck.DeepSett.Tests;

public sealed class SchemaTests
{
    /// <summary>When a record of a data file changes, this fails and says how to save its schema again.</summary>
    [Fact]
    public void TheSavedSchemasAreCurrent()
    {
        SavedSchema.AssertAreCurrent(
            (AreaFile.Format.CreateSchema(), "games/DeepSett/src/schemas/area.schema.json"),
            (AreasFile.Format.CreateSchema(), "games/DeepSett/src/schemas/areas.schema.json"),
            (CameraFile.Format.CreateSchema(), "games/DeepSett/src/schemas/camera.schema.json"),
            (EnemiesFile.Format.CreateSchema(), "games/DeepSett/src/schemas/enemies.schema.json"),
            (FightFile.Format.CreateSchema(), "games/DeepSett/src/schemas/fight.schema.json"),
            (GroundsFile.Format.CreateSchema(), "games/DeepSett/src/schemas/grounds.schema.json"),
            (HeroFile.Format.CreateSchema(), "games/DeepSett/src/schemas/hero.schema.json"),
            (LookFile.Format.CreateSchema(), "games/DeepSett/src/schemas/look.schema.json"),
            (MenusFile.Format.CreateSchema(), "games/DeepSett/src/schemas/menus.schema.json"),
            (ThingsFile.Format.CreateSchema(), "games/DeepSett/src/schemas/things.schema.json"),
            (WalkFile.Format.CreateSchema(), "games/DeepSett/src/schemas/walk.schema.json"));
    }
}
