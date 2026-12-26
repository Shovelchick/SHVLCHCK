# Making a game with SHVLCHCK: a guide for AI models

You have not seen this engine before, so do not guess names from other engines. This page has what you need for a small game. Read all of it once before you write code.

SHVLCHCK is a set of C# libraries (.NET 11) for 2D and 3D games on Windows and macOS. It has no editor. A game is a normal C# program with a folder of JSON files, pictures and sounds next to it.

- Run the commands as this page shows them from the repository folder, the one with `Shvlchck.slnx`. A game in a folder of its own has [other commands](#where-the-game-is).
- Do not add packages or other libraries, and do not change the engine in `src/` to make a game work. If something is missing, say so.
- `AGENTS.md` has the rules for the folder that it is in. That of the repository also counts for the games in it.

## Where the game is

A game is in one of two places, and works the same in both:

- **In a folder of its own**, anywhere on the computer. Choose this unless you were asked to add a game to the engine's repository. The folder has an `AGENTS.md` and a file `engine-folder.txt` with the path of the engine. Never change anything in the engine's folder. If you cannot read it, or the engine lacks something, say so.
- **In the engine's repository**, in `games/<Name>`, like the games that come with the engine.

This makes a game in a folder of its own. Run it in the engine's folder, and everything else in the game's folder. The folder must be new or empty:

```sh
dotnet run --project tools/Shvlchck.Cli -- new StarCatch "C:/Games/Star Catch"
```

This guide shows the paths and commands of a game in the repository. For a game in a folder of its own, change them like this:

| In this guide | In the folder of the game |
|---|---|
| `dotnet run --project tools/Shvlchck.Cli -- check games/StarCatch` | `dotnet run --project engine -- check .` The other commands change in the same way |
| `dotnet run --project games/StarCatch/src` | `dotnet run --project src` |
| `dotnet test --project tests/Shvlchck.StarCatch.Tests` | `dotnet test` |
| `games/StarCatch/src/`, `games/StarCatch/docs/`, `games/StarCatch/release/` | `src/`, `docs/`, `release/` |
| `tests/Shvlchck.StarCatch.Tests/` | `tests/` |
| `artifacts/` | `artifacts/`, also in the game's folder |
| A `ProjectReference` to one of the engine's libraries | Nothing. The game already has all of them, and adding one is an error |
| `"$schema": "../../../../schemas/input.schema.json"` in `data/` | `"$schema": "../../engine/schemas/input.schema.json"` |
| A line in `games/README.md` | Nothing |

All other paths, such as `src/Shvlchck.Engine`, `schemas/` and `games/Breakout`, are in the engine's folder. Read them there.

## Commands

If the build says that SDL3 is missing, run this once: `dotnet run --project tools/Shvlchck.Cli -- setup`

```sh
dotnet run --project tools/Shvlchck.Cli -- new StarCatch
dotnet run --project games/StarCatch/src
dotnet run --project tools/Shvlchck.Cli -- check games/StarCatch
dotnet run --project tools/Shvlchck.Cli -- run games/StarCatch --steps 120 --screenshots end
dotnet test --project tests/Shvlchck.StarCatch.Tests
dotnet run --project tools/Shvlchck.Cli -- export games/StarCatch
```

1. **new** makes a small game that works: a title screen, a round in which you steer a ball around a field until the time is up, a pause menu and a result screen. It is a skeleton with no goal. Change it into your game step by step, starting with the rules in `Match.cs`.
2. **dotnet run** opens the window. This is for people. You cannot see it, and it does not end by itself.
3. **check** reads all data files without starting the game, and lists every mistake with its file and line.
4. **run** plays the game without a window. This is how you see what your game does.
5. **dotnet test** runs the game's tests. Plain `dotnet test` runs those of the whole repository.
6. **export** makes the game for players, as a zip in `games/StarCatch/release/`. It takes a minute or more. On Windows it needs Visual Studio with "Desktop development with C++". [Exporting a game](Exporting.md) has the details.

## Work in small steps

1. Change one thing in the rules, the picture or the data.
2. Use **run** with written input that reaches the change. Read the state that it prints, and open the screenshots and look at them.
3. Write a test for the rule.
4. Use **check** after changing data.

A run without a window lists which sounds started, but it cannot tell you how the game sounds or feels. Say in your report that a person has to try that.

## Play without a window

```sh
dotnet run --project tools/Shvlchck.Cli -- run games/StarCatch --input play.txt --steps 600 --seed 7 --screenshots 0,60,end
```

| Option | Meaning |
|---|---|
| `--steps <number>` | How many steps to play. 60 steps are usually one second. Without it, as many as the input has |
| `--input <file>` | What the player does: a script (`.txt`) or a recording (`.json`). After its end the player does nothing |
| `--seed <number>` | What the random numbers follow from. It is 0 if you leave it out |
| `--screenshots <steps>` | After how many steps to save a picture. 0 is before the first step, and `end` is after the last one |
| `--size <size>` | The size of the pictures, such as `640x360`. Without it, the size of the window |
| `--output <folder>` | Where to save. Without it, `artifacts/runs/<Name>`, which is emptied first |

Give `--steps`, `--input` or both. The command prints the final state as JSON, and saves it in `state.json` together with the state at each screenshot. The pictures are next to it, such as `step-60.png`. The command also prints how often each sound file started. The list `sounds` in `state.json` has every effect and all music that started, with the step, file, volume, pan and pitch. A sound that goes on has `isLoop`, and `stoppedStep` once it was stopped. Its volume, pan and pitch are those at its start. The steps are counted like the screenshots, so a sound of step 60 belongs to what `step-60.png` shows, and 0 is while the game loads. The same program, data, seed and input give the same `state.json` every time on the same computer.

| Exit code | Meaning |
|---|---|
| 0 | All went well |
| 1 | A problem that is not in the game's code, such as a mistake in a data file or script |
| 2 | Wrong options |
| 3 | The game's code threw an error, or one step took longer than 30 seconds. The message names the step |
| 4 | The game does not build. The errors of the compiler follow |

A script has one instruction on each line. The names are the actions in the game's `data/input.json`:

```text
# Everything after a # is a comment.
wait 30 steps
press menu-select
hold move-left for 45 steps
hold move-right and move-up for 10 steps
hold move-left at 0.5 for 20 steps
move mouse to 640 360
wait 1 step
lose focus
wait 1 step
```

- A new game starts on its title screen, where "Play" is already selected. So a script starts with `press menu-select`.
- `press` takes two steps: one with the key down and one with it up. All other keys are up during both.
- `at 0.5` is a stick that is pushed halfway.
- `move mouse` takes no step, so another instruction must follow. The numbers are pixels from the left and from the top.
- `drop file songs/castle.txt` is the player dragging a file onto the window. The path starts at the folder of the script, or is a whole one, and can have spaces. It takes no step either. [Files that the player drags onto the window](#files-that-the-player-drags-onto-the-window) says what a game does with it.
- `lose focus` is the player switching to another window. It takes no step either. In the next step, `input.WasFocusLost` is true, and a game that can be paused should pause then. It must not go on by itself when the player comes back.

A person can also record a game with `dotnet run --project games/StarCatch/src -- --record my-game.json`, and `--play my-game.json` shows it again. Runs, recordings and tests always start like a new player. They never read or change the player's real files.

## The files of a game

```sh
games/StarCatch/
  docs/manual.md        explains the game and its controls to players
  release/              the exported game, made by the export command
  src/
    Program.cs          starts the game
    StarCatchGame.cs    connects the rules and menus to the input, picture and sound
    GameFlow.cs         which screen is shown: title, playing, paused or result
    Match.cs            the rules of one round, without any drawing
    DataFiles.cs        the C# types of the data files
    data/               game.json, input.json, menus.json and everything a person may want to tune
    schemas/            made from DataFiles.cs, see "Data files"
    sounds/             descriptions of the sounds, see "Make sounds"
tests/Shvlchck.StarCatch.Tests/
```

Keep everything that is needed to work on the game in `src/`. Change the manual when the game or its controls change. Add every new game to `games/README.md`, with one line about it and links to its manual, source and download. A test fails until it is there. It is in `tests/Shvlchck.Samples.Tests`, so the game's own tests do not run it. This guide names a game's files from there, such as `data/input.json`. The commands of `tools/Shvlchck.Cli` take `games/StarCatch`, but `dotnet run` needs `games/StarCatch/src`.

`Program.cs` only starts the game. Do not open windows or read arguments yourself:

<!-- from games/Starter/src/Program.cs -->
```csharp
return GameRunner.Run(args, start => new StarterGame(start));
```

This is a complete game class. The names `move-left` and `move-right` are in its `input.json`:

<!-- from tests/Shvlchck.Samples.Tests/Guide/SquareGame.cs -->
```csharp
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>A square that starts at a random place and moves with the player.</summary>
internal sealed class SquareGame(GameStart start) : Game
{
    private const float UnitsPerSecond = 6f;

    private SpriteSheet? white;
    private float x = start.Random.NextFloat(-5f, 5f);
    private float previousX;

    // Once, before the first step. Textures, fonts and sounds are made here.
    protected override void Load(GameDevices devices)
    {
        Image pixel = new(1, 1);
        pixel.SetPixel(0, 0, Color.White);
        white = new SpriteSheet(devices.Graphics.CreateTexture(pixel), pixelsPerUnit: 1f);
    }

    // Always the same number of times per second. Everything that changes the game belongs here.
    protected override void Update(StepTime time, InputState input)
    {
        previousX = x;
        x += (input.GetStrength("move-right") - input.GetStrength("move-left")) * UnitsPerSecond * time.StepSeconds;
    }

    // Once for each picture, which can be more or less often than Update. It must not change the game.
    protected override void Draw(Frame frame)
    {
        frame.Clear(new Color(0.1f, 0.1f, 0.2f));
        frame.Draw(new Sprite(white!) { Position = new Vector3(float.Lerp(previousX, x, frame.Blend), 0f, 0f) });
    }

    // For the run command and for tests.
    protected override void ReportState(GameState state)
    {
        state.Add("x", x);
    }
}
```

In a real game the speed and the colors belong in a data file. `GameStart` gives the constructor four things: `Data`, `PlayerFiles`, `Random` and `IsExported`. The last one is true in the game that players have. Use it to turn off what only helps while you make the game, such as a key that reads the data files again.

## The main ideas

- **Steps and pictures are separate.** `Update` runs a fixed number of times per second, usually 60. `Draw` runs as often as the screen shows a new picture. Keep the place from the step before, and draw at `float.Lerp(previous, current, frame.Blend)`, or movement looks rough.
- **A game repeats exactly.** Everything must follow from the input, the seed and the data. Never use `System.Random`, `DateTime`, `Stopwatch`, threads or the order of a `HashSet` in the rules.
- **Rules know nothing about pictures.** Put them in classes of their own, such as `Match`, so that tests can use them.
- **The world has units, not pixels.** X points right, Y points **up**, and Z points toward the viewer. A new `Camera` looks at 0,0 and shows 10 units from bottom to top, so Y goes from -5 to 5. The width depends on the window: at 16:9, X goes from about -8.9 to 8.9.
- **The screen has pixels.** For `DrawOnScreen` and the mouse, 0,0 is the top left corner and Y points **down**.
- **Numbers belong in data files.** Every size, place, speed, time, color and count that a person may want to change goes in `data/`, not in the code.

## Draw

Pictures are PNG files. Draw several parts of one picture instead of loading many pictures. A white or gray part can have any color with `Tint`:

<!-- from games/Starter/src/StarterGame.cs -->
```csharp
Texture picture = graphics.CreateTexture(Image.Load(data, look.Picture));
```

<!-- from games/Starter/src/StarterGame.cs -->
```csharp
frame.Draw(new Sprite(parts)
{
    Region = look.PlayerPart.Pixels,
    Position = new Vector3(Vector2.Lerp(match.PreviousPosition, match.Position, blend), 0f),
    Size = new Vector2(rules.PlayerSize),
    Tint = look.PlayerColor,
    Layer = 1,
});
```

- `Position` is the **center** of a sprite. `Rotation` is counterclockwise, in radians.
- Without `Size`, the pixels and the sheet's `pixelsPerUnit` decide the size.
- Of two sprites with the same Z, the one that is drawn later covers the other. A higher `Layer` always covers a lower one.
- For pixel art, use `CreateTexture(image, TextureFilter.Pixelated)` and turn on [pixel art](#pixel-art).

This game shows a camera, the mouse, and text in the world and on the screen:

<!-- from tests/Shvlchck.Samples.Tests/Guide/AimGame.cs -->
```csharp
internal sealed class AimGame(GameStart start) : Game
{
    private readonly Camera camera = new()
    {
        Target = new Vector3(100f, 50f, 0f),
        ViewHeight = 20f,
        MinimumViewWidth = 30f,
    };

    private Font? font;
    private Vector2 aim;

    protected override void Load(GameDevices devices)
    {
        font = Font.Load(start.Data, "fonts/plain.json", devices.Graphics);
    }

    protected override void Update(StepTime time, InputState input)
    {
        if (input.MousePosition is Vector2 mouse && camera.ScreenToWorld(mouse, input.ScreenSize) is Vector3 place)
        {
            aim = new Vector2(place.X, place.Y);
        }
    }

    protected override void Draw(Frame frame)
    {
        frame.UseCamera(camera);

        // In the world: units, Y points up, and the camera moves it.
        frame.Draw(new Text(font!, "Here")
        {
            LineHeight = 1f,
            Position = new Vector3(aim, 0f),
            Alignment = TextAlignment.Center,
        });

        // On the screen: pixels from the top left, Y points down, and no camera moves it.
        float lineHeight = frame.ScreenSize.Height * 0.06f;
        frame.DrawOnScreen(new Text(font!, $"X {aim.X:0.0}, Y {aim.Y:0.0}")
        {
            LineHeight = lineHeight,
            Position = new Vector3(lineHeight, lineHeight, 0f),
        });
    }

    protected override void ReportState(GameState state)
    {
        state.Add("aim", aim);
    }
}
```

- The `Position` of a text is the **top** of its first line, and `Alignment` says what X is. `\n` starts a new line, and so does `WrapWidth`. `Measure()` gives the size.
- The font of a new game has the characters of a US keyboard, without accented letters. Any other character is an error. `font.CanDraw(text)` finds out.
- The player can make the window larger. Work with `frame.ScreenSize`, never with fixed pixel sizes.
- The width of the world changes with the shape of the window. To keep a whole field visible in every window, set `ViewHeight` to the height of the field and `MinimumViewWidth` to its width. In a narrow window the camera then shows more height. Without `MinimumViewWidth`, the sides are cut off there.

3D uses the same world and the same frame. Sprites and models can be mixed:

<!-- from tests/Shvlchck.Samples.Tests/Guide/CrateGame.cs -->
```csharp
private readonly Camera camera = new()
{
    View = CameraView.Perspective,
    Rotation = Quaternion.CreateFromYawPitchRoll(yaw: -0.35f, pitch: -0.3f, roll: 0f),
};
```

<!-- from tests/Shvlchck.Samples.Tests/Guide/CrateGame.cs -->
```csharp
crate = devices.Graphics.CreateMesh(MeshData.CreateBox(new Vector3(3f)));
ball = devices.Graphics.CreateMesh(MeshData.CreateBall(radius: 0.5f));
```

<!-- from tests/Shvlchck.Samples.Tests/Guide/CrateGame.cs -->
```csharp
frame.Draw(new MeshInstance(crate!, picture!) { Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, smoothTurn) });
```

The picture is on every side of a box, and goes around a ball once, like a map of the world on a globe. `new MeshData(vertices, indices)` makes any other shape.

### A camera that follows

`FollowCamera` looks at something from above and follows it smoothly. The numbers can be a data file, because `FollowCameraSettings` can be the type of a property:

<!-- from tests/Shvlchck.Samples.Tests/Guide/BallGame.cs -->
```csharp
private readonly FollowCamera camera = new(
    new FollowCameraSettings
    {
        DegreesDown = 35f,
        DegreesAround = 0f,
        Distance = 20f,
        DegreesOfView = 40f,
        SecondsBehind = 0.15f,
        SecondsBehindInHeight = 0.4f,
    },
    target: Vector3.Zero);
```

In `Update`, follow after everything has moved. `RightOnScreen` and `UpOnScreen` are directions on the ground. They turn what the player presses into a push, so that right is right on the screen however the camera is turned:

<!-- from tests/Shvlchck.Samples.Tests/Guide/BallGame.cs -->
```csharp
float right = input.GetStrength("move-right") - input.GetStrength("move-left");
World.Step(camera.RightOnScreen * right, time.StepSeconds);
camera.Follow(World.Ball.Position, time.StepSeconds);
```

In `Draw`:

<!-- from tests/Shvlchck.Samples.Tests/Guide/BallGame.cs -->
```csharp
frame.UseCamera(camera.GetCamera(frame.Blend));
```

`JumpTo` looks at another place right away, such as after a fall.

### Light and shadows

Without a light, everything has exactly its own colors. `UseLight` lights the models of the whole picture, and they throw shadows:

<!-- from tests/Shvlchck.Samples.Tests/Guide/ForestGame.cs -->
```csharp
private readonly Light sun = new()
{
    // The way that the light travels: a little to the right, down, and away from the viewer.
    Direction = new Vector3(0.5f, -1f, -0.3f),
    Color = new Color(1f, 0.95f, 0.85f),
    Strength = 0.8f,
    AmbientStrength = 0.25f,
};
```

<!-- from tests/Shvlchck.Samples.Tests/Guide/ForestGame.cs -->
```csharp
frame.UseCamera(Camera);
frame.UseLight(sun);
```

- There is one light in a picture, for all layers. Like the camera, the last one given counts. `AmbientStrength` and `AmbientColor` are the softer light from everywhere, which also reaches the shadows.
- Where both strengths together are 1, a surface that faces the light has its own color. More makes it brighter, up to white.
- `IsLit = false` on a `MeshInstance` keeps its own color, for things that glow. It also throws no shadow.
- A shape of your own needs nothing extra: the engine works out which way its triangles face, and the sides have sharp edges. For a round shape, set `Normal` of each `MeshVertex` to the direction away from the surface.
- Shadows are drawn around the `Target` of the camera. `ShadowDistance` says how far, in units, and is twice the height of the view when you leave it out. Farther shadows are less sharp.
- Shadows show how high something is. A shadow needs ground below it: over a gap there is none to see.
- Sprites and texts are never lit, and see-through models throw no shadow.

### Smooth edges

The slanted edges of 3D shapes have small steps. Add `"smoothEdges": true` to `data/game.json` to smooth them, in the window and in screenshots. The graphics card then works harder. Without the value it is off, which suits 2D games.

It changes nothing about texts, menus, the outlines inside the pictures of sprites, or shadows. A graphics card that cannot do it gives a warning, and the game goes on without it.

### Pixel art

Without help, enlarged pixel art shimmers when the camera moves, and thin lines show between tiles. `pixelArt` in `data/game.json` prevents both. `pixelsPerUnit` says how many pixels of your pictures make one unit of the world:

<!-- from tests/Shvlchck.Samples.Tests/Guide/pixel-art-game/game.json -->
```json
"stepsPerSecond": 60,
"pixelArt": { "pixelsPerUnit": 16 }
```

The pictures need `TextureFilter.Pixelated`, and the same number as `pixelsPerUnit`. The usual filter would blur them:

<!-- from tests/Shvlchck.Samples.Tests/Guide/PixelArtGame.cs -->
```csharp
tiles = new SpriteSheet(devices.Graphics.CreateTexture(PaintTile(), TextureFilter.Pixelated), TilePixels);
```

Then draw as in any other game. The camera wishes for 20 by 11.25 tiles here, which are 320 by 180 pixels of the art:

<!-- from tests/Shvlchck.Samples.Tests/Guide/PixelArtGame.cs -->
```csharp
// 20 by 11.25 tiles of 16 pixels are 320 by 180 pixels of the art.
private readonly Camera camera = new() { ViewHeight = 11.25f, MinimumViewWidth = 20f };
```

<!-- from tests/Shvlchck.Samples.Tests/Guide/PixelArtGame.cs -->
```csharp
protected override void Draw(Frame frame)
{
    camera.Target = new Vector3(float.Lerp(previousX, x, frame.Blend), 0f, 0f);
    frame.UseCamera(camera);
    frame.Clear(new Color(0.2f, 0.25f, 0.35f));

    // Only the tiles in view, and one more on each side.
    float halfWidth = (camera.GetViewSize(frame.ScreenSize).X / 2f) + 1f;
    int first = (int)MathF.Floor(camera.Target.X - halfWidth);
    int last = (int)MathF.Ceiling(camera.Target.X + halfWidth);

    for (int column = first; column <= last; column++)
    {
        for (int row = -4; row < 0; row++)
        {
            frame.Draw(new Sprite(tiles!) { Position = new Vector3(column + 0.5f, row + 0.5f, 0f) });
        }
    }

    // Texts on the screen are not pixel art. They stay sharp in every window.
    float lineHeight = frame.ScreenSize.Height * 0.06f;
    frame.DrawOnScreen(new Text(font!, $"X {x:0.0}")
    {
        LineHeight = lineHeight,
        Position = new Vector3(lineHeight, lineHeight, 0f),
    });
}
```

- **Every pixel of the art becomes 1, 2, 3 or more whole pixels of the window.** The engine chooses the number that fits `ViewHeight` and `MinimumViewWidth` best. So the camera shows more of the world than you wished in most windows, and up to a tenth less in some. A window with fewer pixels than the wished view shows less, because the art cannot get smaller than its own size.
- **There are no bars at the sides.** A window of another shape shows more of the world. Draw something there, and ask `camera.GetViewSize(frame.ScreenSize)` how much is visible.
- **Do not round positions yourself.** The engine puts the view and the sprites on whole pixels of the window, and movement stays smooth. `ScreenToWorld` and `WorldToScreen` fit what the player sees.
- **Put things that move together with the camera at the same blend.** Use `frame.Blend` for both, or a character trembles while the camera follows it.
- Texts, menus and everything else from `DrawOnScreen` keep the window's own size and stay sharp.
- Sprites with a `Rotation`, or with a `Size` that is no whole multiple of their pixels, are drawn too, but their pixels are not all alike. Pixel art needs the flat camera without a `Rotation`.

For levels that are larger than the window, see [2D levels](#2d-levels).

### Sprites that stand in a 3D world

A sprite faces the positive Z direction and looks squashed from above. `Facing` changes that. This tree stands upright and turns only around the vertical axis:

<!-- from tests/Shvlchck.Samples.Tests/Guide/ForestGame.cs -->
```csharp
frame.Draw(new Sprite(sprites!)
{
    Region = new PixelRegion(128, 0, 128, 128),
    Position = placeOnGround + new Vector3(0f, TreeHeight / 2f, 0f),
    Size = new Vector2(TreeHeight),
    Facing = SpriteFacing.Upright,
});
```

| `Facing` | For | Shadow |
|---|---|---|
| `Front`, the default | 2D games, and pictures on a wall that faces the viewer | None |
| `Upright` | Trees, people and signs that stand on the ground | Yes, except from light straight above |
| `Camera` | Sparks, stars and signs in the air. It always shows its whole picture | None |

`Position` is the middle of the sprite, so lift it by half its height to stand it on the ground.

### Free what is no longer needed

Textures and meshes stay on the graphics card until the game ends. A game with many levels can free those of the last one:

<!-- from tests/Shvlchck.Samples.Tests/Guide/LevelBackground.cs -->
```csharp
/// <summary>Call it from Update when a level starts, and not from Draw.</summary>
public void Show(string pictureName)
{
    Picture?.Dispose();
    Picture = graphics.CreateTexture(Image.Load(data, pictureName));
}
```

Drawing something that was freed is an `ObjectDisposedException`, and so is freeing something that is already on the picture. Tests and the `run` command find this too.

## Input

The code asks for actions, never for keys. `data/input.json` connects the two:

<!-- from games/Starter/src/data/input.json -->
```json
{
  "$schema": "../../../../schemas/input.schema.json",
  "formatVersion": 1,
  "actions": {
    "move-left": ["keyLeft", "keyA", "gamepadLeft", "gamepadLeftStickLeft"],
    "move-right": ["keyRight", "keyD", "gamepadRight", "gamepadLeftStickRight"],
    "move-up": ["keyUp", "keyW", "gamepadUp", "gamepadLeftStickUp"],
    "move-down": ["keyDown", "keyS", "gamepadDown", "gamepadLeftStickDown"],
    "pause": ["keyEscape", "keyP", "gamepadStart"],
    "menu-up": ["keyUp", "keyW", "gamepadUp", "gamepadLeftStickUp"],
    "menu-down": ["keyDown", "keyS", "gamepadDown", "gamepadLeftStickDown"],
    "menu-left": ["keyLeft", "keyA", "gamepadLeft", "gamepadLeftStickLeft"],
    "menu-right": ["keyRight", "keyD", "gamepadRight", "gamepadLeftStickRight"],
    "menu-select": ["keyEnter", "keypadEnter", "keySpace", "gamepadSouth", "gamepadStart"],
    "menu-back": ["keyEscape", "keyBackspace", "gamepadEast"],
    "menu-click": ["mouseLeft"]
  }
}
```

The names are your own, apart from `pause` and those that start with `menu-`, which [menus](#menus) need.

- `input.WasPressed("jump")` is true only in the first step of a press of an action named `jump`. Use it for jumping and shooting.
- `input.IsDown("jump")` is true in every step while it is held.
- `input.GetStrength("move-left")` is from 0 to 1, for movement that a stick can control.
- The names of all keys, mouse buttons and gamepad buttons are in `schemas/input.schema.json`. The left mouse button is `mouseLeft`.
- To end the game, call `Close()` on `devices.Window`. `IsFullScreen` switches between full screen and a window.

### Files that the player drags onto the window

A game reads only its own data and the player's settings and saves. The one exception is a file that the player drags onto the window. `DroppedFiles` has it for one step:

<!-- from tests/Shvlchck.Samples.Tests/Guide/DropGame.cs -->
```csharp
foreach (DroppedFile file in input.DroppedFiles)
{
    try
    {
        devices!.Mixer.PlayMusic(new SongPlayer(Song.Load(file)));
        message = "Playing";
    }
    catch (ShvlchckException)
    {
        message = "This file cannot be played";
    }
}
```

Players drag anything, so always catch `ShvlchckException` and tell them. `Song.Load` takes a project of the Soundtrack Editor with any file name. Its error codes say why one cannot be played, and [Troubleshooting](../TROUBLESHOOTING.md) lists them. For other kinds of files, `file.ReadBytes()` gives the contents, up to 64 MB. `Name` and `Path` can have characters that the font does not have. `src/DrawableText.cs` in `games/Jukebox` changes them so that they can be drawn.

The file is read when you ask, so one that is dragged again is read again. Keep the `DroppedFile` if you want to read it later. A recording holds only the path.

## Menus

The library `Shvlchck.Menus` has menus for the keyboard, the mouse and a gamepad, and settings for two volumes and full screen. A new game already uses it, in `GameFlow.cs` and `data/menus.json`. To change a text, place, size or color of a menu, change `menus.json`. A new line or screen also needs an action or a value in `GameScreen`. For a game without it, add the second of these lines to its `.csproj` file:

<!-- from games/MarbleRun/src/MarbleRun.csproj -->
```xml
<ProjectReference Include="../../../src/Shvlchck.Engine/Shvlchck.Engine.csproj" />
<ProjectReference Include="../../../src/Shvlchck.Menus/Shvlchck.Menus.csproj" />
```

A menu needs these actions in `data/input.json`, with exactly these names. A new game has them:

<!-- from tests/Shvlchck.Samples.Tests/Guide/menu-game/input.json -->
```json
    "pause": ["keyEscape", "keyP", "gamepadStart"],
    "menu-up": ["keyUp", "keyW", "gamepadUp", "gamepadLeftStickUp"],
    "menu-down": ["keyDown", "keyS", "gamepadDown", "gamepadLeftStickDown"],
    "menu-left": ["keyLeft", "keyA", "gamepadLeft", "gamepadLeftStickLeft"],
    "menu-right": ["keyRight", "keyD", "gamepadRight", "gamepadLeftStickRight"],
    "menu-select": ["keyEnter", "keypadEnter", "keySpace", "gamepadSouth", "gamepadStart"],
    "menu-back": ["keyEscape", "keyBackspace", "gamepadEast"],
    "menu-click": ["mouseLeft"]
```

What the lines of your menus can do is an enum of your own. The texts, places, sizes and colors are in a data file:

<!-- from tests/Shvlchck.Samples.Tests/Guide/MenusFile.cs -->
```csharp
internal sealed record MenusFile
{
    public static DataFormat<MenusFile> Format { get; } = new(
        "menus", version: 1, "The menus of the game.", MenusFileJson.Default.MenusFile);

    [DataValue("The sizes and colors that all menus share.")]
    public required MenuStyle Style { get; init; }

    [DataValue("The first screen.")]
    public required MenuScreen<MenuAction> Title { get; init; }
}

[JsonConverter(typeof(DataEnumConverter<MenuAction>))]
internal enum MenuAction
{
    Play,
    Quit,
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(MenusFile))]
internal sealed partial class MenusFileJson : JsonSerializerContext;
```

<!-- from tests/Shvlchck.Samples.Tests/Guide/menu-game/menus.json -->
```json
{
  "$schema": "../schemas/menus.schema.json",
  "formatVersion": 1,
  "style": {
    "font": "fonts/plain.json",
    "designWidth": 1280,
    "designHeight": 720,
    "shade": "#10231cc0",
    "heading": { "lineHeight": 110, "color": "#ffffff" },
    "note": { "lineHeight": 36, "color": "#d5e6da" },
    "item": { "lineHeight": 42, "color": "#d5e6da" },
    "selectedColor": "#ffffff",
    "selectedRowColor": "#3f8f6ccc",
    "rowWidth": 680,
    "rowHeight": 56,
    "rowMargin": 24,
    "slider": { "width": 240, "height": 16, "rightSpace": 100, "emptyColor": "#ffffff30", "fullColor": "#ffd257" },
    "volumeStep": 10,
    "on": "On",
    "off": "Off"
  },
  "title": {
    "heading": "My Game",
    "headingTop": 130,
    "noteTop": 250,
    "itemsTop": 300,
    "items": [
      { "text": "Play", "action": "play" },
      { "text": "Music", "setting": "musicVolume" },
      { "text": "Full screen", "setting": "fullScreen" },
      { "text": "Quit", "action": "quit" }
    ]
  }
}
```

A line has either an `action`, which your code does, or a `setting`, which the menu shows, changes and saves by itself. The settings are `musicVolume`, `effectsVolume` and `fullScreen`. All places are in a screen of `designWidth` by `designHeight`, which fits itself into every window.

The settings of a new player are in `data/settings.json`:

<!-- from tests/Shvlchck.Samples.Tests/Guide/menu-game/settings.json -->
```json
{
  "$schema": "../../../../schemas/settings.schema.json",
  "formatVersion": 1,
  "musicVolume": 50,
  "effectsVolume": 80,
  "isFullScreen": false
}
```

This is a whole game with a title screen:

<!-- from tests/Shvlchck.Samples.Tests/Guide/MenuGame.cs -->
```csharp
internal sealed class MenuGame : Game
{
    private readonly GameData data;
    private readonly MenusFile menus;
    private readonly SettingsKeeper settings;
    private GameDevices? devices;
    private MenuPainter? painter;

    // Null while the game is played.
    private Menu<MenuAction>? menu;

    public MenuGame(GameStart start)
    {
        data = start.Data;
        menus = data.Read("menus.json", MenusFile.Format);
        settings = new SettingsKeeper(
            new SafePlayerFiles(start.PlayerFiles), data.Read(PlayerSettings.FileName, PlayerSettings.Format));
        menu = new Menu<MenuAction>(menus.Title, menus.Style, settings);
    }

    protected override void Load(GameDevices devices)
    {
        this.devices = devices;
        painter = new MenuPainter(menus.Style, Font.Load(data, menus.Style.Font, devices.Graphics), devices.Graphics);
        ApplySettings();
    }

    protected override void Update(StepTime time, InputState input)
    {
        MenuInput menuInput = MenuInput.Read(input);

        if (menu is null)
        {
            // Your game goes on here. Without a menu, only pausing counts.
            if (menuInput.IsPausePressed || menuInput.WasFocusLost)
            {
                menu = new Menu<MenuAction>(menus.Title, menus.Style, settings);
            }

            return;
        }

        switch (menu.Step(menuInput).Chosen)
        {
            case MenuAction.Play:
                menu = null;
                break;

            case MenuAction.Quit:
                devices!.Window.Close();
                break;
        }

        ApplySettings();
    }

    protected override void Draw(Frame frame)
    {
        frame.Clear(new Color(0.18f, 0.49f, 0.36f));

        if (menu is not null)
        {
            painter!.Draw(frame, menu);
        }
    }

    protected override void ReportState(GameState state)
    {
        menu?.ReportState(state);
        settings.Current.ReportState(state.AddGroup("settings"));
    }

    private void ApplySettings()
    {
        PlayerSettings current = settings.Current;
        devices!.Mixer.MusicVolume = current.MusicLoudness;
        devices.Mixer.EffectsVolume = current.EffectsLoudness;

        if (devices.Window.IsFullScreen != current.IsFullScreen)
        {
            devices.Window.IsFullScreen = current.IsFullScreen;
        }
    }
}
```

- Make a new `Menu` for each screen that opens. It remembers which line is selected.
- Step a menu **or** the game in one `Update`, never both, or the button that chooses "Play" also does something in the game.
- `MenuInput` also has `IsBackPressed`, `IsPausePressed` and `WasFocusLost`. The menu does not use them, because only your game knows where back leads.
- `Step` gives a `MenuResponse`. `HasMoved` and `HasChosen` are for sounds.
- To put a number into the text below the heading, give `painter.Draw` a `note`. `painter.Write` draws more texts, such as high scores.
- To make lines in code, such as one for each level, use `menus.Title with { Items = [...] }`. The `Value` of a line is a second text at its right end.
- In a script, use `press menu-down` and `press menu-select`.

## 2D levels

Three parts help a game with levels that are larger than the window. Use only what you need:

| Part | What it does | Line for the `.csproj` file |
|---|---|---|
| `Shvlchck.TileMaps` | Reads levels made of tiles, and moves boxes through them | The first one below |
| `Shvlchck.Animation` | Plays animations from a picture with many frames | The second one |
| `LevelCamera` and `ScrollingBackground` in `Shvlchck.Graphics` | A view that follows a character, and pictures behind the level that scroll more slowly | None, every game has them |

<!-- from games/Spadework/src/Spadework.csproj -->
```xml
<ProjectReference Include="../../../src/Shvlchck.TileMaps/Shvlchck.TileMaps.csproj" />
```

<!-- from games/Spadework/src/Spadework.csproj -->
```xml
<ProjectReference Include="../../../src/Shvlchck.Animation/Shvlchck.Animation.csproj" />
```

The next examples are parts of one small game, `tests/Shvlchck.Samples.Tests/Guide/LevelGame.cs`. A chick walks and jumps through a level that is seen from the side.

### A level from text

A map is a drawing in a data file. Each character is one tile, one unit wide and high, and the legend says what it is:

<!-- from tests/Shvlchck.Samples.Tests/Guide/level-game/level.json -->
```json
"legend": {
  ".": { "shape": "empty" },
  "#": { "shape": "solid" },
  "=": { "shape": "ledge" },
  "d": { "shape": "steepUpRight" },
  "b": { "shape": "steepUpLeft" },
  "S": { "shape": "empty", "mark": "start" }
},
```

<!-- from tests/Shvlchck.Samples.Tests/Guide/level-game/level.json -->
```json
"...............===....#.........",
".........d##b.........#.........",
"...S....d####b........#.........",
"################################",
```

`TileMapEntry` is the type for it in your own record, and so is `LevelCameraSettings` for the camera:

<!-- from tests/Shvlchck.Samples.Tests/Guide/LevelFile.cs -->
```csharp
[DataValue("The ground.")]
public required TileMapEntry Map { get; init; }

[DataValue("How the view follows the character.")]
public required LevelCameraSettings Camera { get; init; }
```

Load the map in the constructor of the game. `level.Map` is only the text, and `TileMap.Load` checks it. A mistake in the drawing names its line and column:

<!-- from tests/Shvlchck.Samples.Tests/Guide/LevelGame.cs -->
```csharp
LevelFile level = start.Data.Read("level.json", LevelFile.Format);
map = TileMap.Load(start.Data, "level.json", level.Map);

TileMark startMark = map.Marks.First(mark => mark.Name == "start");
walker = new TileBox(map, width: 0.6f, height: 0.8f, startMark.BottomCenter);
```

- The shapes are `empty`, `solid`, `ledge` and six slopes. A ledge holds only from above. `steepUpRight` goes up by a whole tile and `gentleUpRightLow` and `gentleUpRightHigh` by half a tile each, and the same exists with `Left`.
- A `mark` is a name of your own, such as for the start, a coin or an enemy. `map.Marks` lists the tiles that have one. The engine does nothing else with it.
- Column 0 is at the left and **row 0 at the bottom**. The lower left corner of the map is at 0,0 in the world, so the tile in column 3 and row 2 has its middle at 3.5,2.5.
- Beside the map is a wall. Above and below it is nothing, so whoever falls into a pit goes on falling. Look at `BottomCenter.Y` and put them back with `PlaceAt`.
- `map.SetShape(column, row, TileShape.Empty)` changes a tile while the game runs, such as for digging or a door. `map.Copy()` keeps the level as it was, to start it again.

The map draws nothing. Draw a sprite for each tile in view, and use `GetShape`, which also works beside the map:

<!-- from tests/Shvlchck.Samples.Tests/Guide/LevelGame.cs -->
```csharp
// Only the tiles in view, and one more on each side.
Vector2 middle = new(view.Target.X, view.Target.Y);
Vector2 halfView = view.GetViewSize(frame.ScreenSize) / 2f;
TileRange visible = TileRange.Find(middle - halfView, middle + halfView).Grow(1);

for (int column = visible.FirstColumn; column <= visible.LastColumn; column++)
{
    for (int row = visible.FirstRow; row <= visible.LastRow; row++)
    {
        TileShape shape = map.GetShape(column, row);

        if (shape != TileShape.Empty)
        {
            frame.Draw(new Sprite(tiles!)
            {
                Region = new PixelRegion((int)shape * TilePixels, 0, TilePixels, TilePixels),
                Position = new Vector3(column + 0.5f, row + 0.5f, 0f),
            });
        }
    }
}
```

### A character that walks on it

`TileBox` is a box that moves through the map. Say how far it goes in this step, and it stops at walls, walks up and down slopes and stands on ledges. **It has no speed and no gravity.** Those are yours, so that each game can feel its own way:

<!-- from tests/Shvlchck.Samples.Tests/Guide/LevelGame.cs -->
```csharp
walker.MoveSideways(direction * WalkSpeed * seconds, staysOnGround: walker.IsOnGround);
```

<!-- from tests/Shvlchck.Samples.Tests/Guide/LevelGame.cs -->
```csharp
upSpeed = walker.IsOnGround && wantsToJump ? JumpSpeed : MathF.Max(upSpeed - (Gravity * seconds), -FastestFall);
bool isFree = upSpeed > 0f ? walker.MoveUp(upSpeed * seconds) : walker.MoveDown(-upSpeed * seconds);

if (!isFree)
{
    upSpeed = 0f;
}
```

- `BottomCenter` is the place of its feet. The middle of the lower side stands on a slope, and the corners reach into it a little.
- A box can have any size. One that is wider than 1 tile rests on the highest ground below it, like a crate, so its corners never reach into a slope.
- `TryDropThroughLedge` falls through a ledge. `HasGroundAhead` tells an enemy when to turn around. `MoveUp` can slip past a corner that the head only just hits.
- `MovingLedge` is a platform. Give its boxes the list of them, and in each step move the platforms first, then call `RideMovingLedge` for a box that stands, and `LiftOntoMovingLedge` after the box has moved and did not rise.
- After `SetShape` a box can be inside new ground. Then `IsFree` is false and it cannot move. Use `TileBox.Fits` before you close a door.
- `games/Spadework/src/Platforming` has a character with everything that good jumps need, such as jumping a moment too late.

Seen from above, nothing falls. Close the map on all sides, and move in both directions:

<!-- from tests/Shvlchck.Samples.Tests/Guide/TopDownWalk.cs -->
```csharp
// Seen from above, the map needs a wall on all four sides.
map.IsSolidAboveAndBelow = true;

// The box is only around the feet, so the head can cover the wall behind.
Walker = new TileBox(map, width: 0.6f, height: 0.4f, start);
```

<!-- from tests/Shvlchck.Samples.Tests/Guide/TopDownWalk.cs -->
```csharp
// Each direction on its own, so that somebody who walks against a wall at an angle goes on along it.
Walker.MoveSideways(way.X, staysOnGround: false);

if (way.Y > 0f)
{
    Walker.MoveUp(way.Y);
}
else
{
    Walker.MoveDown(-way.Y);
}
```

Slopes and ledges are for the view from the side. Do not use them in such a map.

Make `way` no longer than the speed allows, or walking diagonally is faster than walking straight: when its length is more than 1 before it is multiplied by the speed, divide it by its length. Draw things in the order of the lower edges of their boxes, the highest place first, so that whoever stands lower on the screen covers what is behind. `games/DeepSett` does both, and helps the player around corners.

### An animation

One picture has all frames of a character, in cells of the same size. A file names the picture and lists the cells of each animation. Cell 0 is at the top left, and they count like words on a page:

<!-- from tests/Shvlchck.Samples.Tests/Guide/level-game/walker.json -->
```json
{
  "formatVersion": 1,
  "picture": "art/walker.png",
  "pixelsPerUnit": 16,
  "frame": { "width": 12, "height": 14, "originX": 6, "originY": 14 },
  "animations": {
    "stand": { "framesPerSecond": 1, "repeats": true, "moments": [], "cells": [0] },
    "walk": {
      "framesPerUnit": 2,
      "usualUnitsPerSecond": 6,
      "repeats": true,
      "moments": [{ "name": "step", "frame": 0 }],
      "cells": [1, 2]
    },
    "jump": { "framesPerSecond": 1, "repeats": true, "moments": [], "cells": [1] }
  }
}
```

Load it in the constructor, with the names of the animations that the code needs. The picture for the graphics card is made in `Load`:

<!-- from tests/Shvlchck.Samples.Tests/Guide/LevelGame.cs -->
```csharp
animations = AnimationSheet.Load(start.Data, "walker.json", "stand", "walk", "jump");
player = new AnimationPlayer(animations, "stand", stepsPerSecond);
```

<!-- from tests/Shvlchck.Samples.Tests/Guide/LevelGame.cs -->
```csharp
picture = new AnimationPicture(animations, devices.Graphics);
```

In `Update`, call `Play` only when something else should show, and `Step` once in every step:

<!-- from tests/Shvlchck.Samples.Tests/Guide/LevelGame.cs -->
```csharp
float distance = walker.BottomCenter.X - previousFeet.X;
string name = !walker.IsOnGround ? "jump" : distance != 0f ? "walk" : "stand";

if (player.Animation.Name != name)
{
    player.Play(name);
}

player.Step(distance);
```

In `Draw`:

<!-- from tests/Shvlchck.Samples.Tests/Guide/LevelGame.cs -->
```csharp
Vector2 feet = Vector2.Lerp(previousFeet, walker.BottomCenter, frame.Blend);
frame.Draw(picture!.CreateSprite(player.GetCellBetweenSteps(frame.Blend), feet, isMirrored: facesLeft));
```

- `originX` and `originY` are the point between the feet, in pixels from the top left of a frame. `CreateSprite` puts this point at the place that you give it.
- `framesPerSecond` plays by time. `framesPerUnit` plays by the distance that you pass to `Step`, so that feet do not slide over the ground.
- `player.Moments` has the names of the moments that this step reached. Play the sound of a step there. `HasEnded` says that an animation without `repeats` is over, and `next` in the file names one that follows by itself.
- Seen from above, a character has the same movement from several sides, such as `walk-down` and `walk-right`. When it turns while it walks, call `player.ContinueAs("walk-right")` instead of `Play`. It then goes on in the same place of its step, and the feet do not slide. Both animations need the same timing and number of frames. `src/Animating` in `games/DeepSett` chooses between 16 sides.
- `sheet.Picture` is the picture with all frames, for a game that needs a copy in another color. `games/DeepSett` makes a white one for the flash of a hit, in `src/Drawing/FigurePicture.cs`.
- To judge animations, a person needs to see each one slowly. `AnimationViewer` shows one after the other at any speed or frame by frame. The game reads the keys, calls its `Step` once in every step, and draws the cell of its `Player`. Both `games/Spadework` and `games/DeepSett` have such a screen, for development only.
- The file can have `"$schema"` with the path to `schemas/animations.schema.json`, which explains every value. The **check** command then checks the file too.

### A camera for a level

`LevelCamera` waits while the character moves a little, looks ahead when it runs, and never shows what is beside the level:

<!-- from tests/Shvlchck.Samples.Tests/Guide/level-game/level.json -->
```json
"camera": {
  "waitingArea": { "width": 1, "up": 3, "down": 0.5 },
  "lookAhead": { "distance": 2, "secondsBehind": 0.4 },
  "heightAboveFeet": 1.5,
  "secondsBehind": 0.15,
  "secondsBehindInHeight": 0.3,
  "edgeSpace": 2
}
```

<!-- from tests/Shvlchck.Samples.Tests/Guide/LevelGame.cs -->
```csharp
Camera view = new() { ViewHeight = 11.25f, MinimumViewWidth = 20f };
camera = new LevelCamera(level.Camera, view, new Vector2(map.Columns, map.Rows), walker.BottomCenter, stepsPerSecond);
```

`stepsPerSecond` is `start.Data.ReadGameFile().StepsPerSecond`. Call `Follow` once in `Update`, after everything has moved:

<!-- from tests/Shvlchck.Samples.Tests/Guide/LevelGame.cs -->
```csharp
camera.Follow(walker.BottomCenter, input.ScreenSize, walker.IsOnGround);
```

A `ScrollingBackground` is made in `Load`, from pictures that repeat to both sides. `Speed` is 0 for something that never moves, such as clouds far away, and 1 for something that moves like the level:

<!-- from tests/Shvlchck.Samples.Tests/Guide/LevelGame.cs -->
```csharp
background = new ScrollingBackground([new BackgroundLayer(PaintHills(), Speed: 0.5f)], TilePixels, devices.Graphics);
```

<!-- from tests/Shvlchck.Samples.Tests/Guide/LevelGame.cs -->
```csharp
Camera view = camera.GetCamera(frame.Blend, frame.ScreenSize);
frame.UseCamera(view);
frame.Clear(background!.Air);
background.Draw(frame, view, layer: -1);
```

- `JumpTo` looks at another place right away, such as after a fall.
- Seen from above, leave `isOnGround` out. The view then follows up and down as it does to the sides. Looking ahead works only to the sides, so set its `distance` to 0.

### What these parts cannot do

- Boxes do not notice each other. Compare their places yourself, such as for an enemy that touches the player.
- There are no walls between two tiles, no ceilings with a slope, and no tiles that turn or have another size.
- A map has one layer. Draw more of them from maps or marks of your own.
- All frames of an animation sheet have the same size and are in one picture.
- Backgrounds repeat only to the sides. Above them is the color that `frame.Clear` was given, so give it `Air`.

## Physics

The library `Shvlchck.Physics` moves balls. They roll, slide, bounce, spin and push each other on a ground of any shape. Only balls move freely: there are no falling boxes, no people that walk and no 2D physics. A new game does not have the library. Add this line to the `.csproj` file of your game, and `using Shvlchck.Physics;` to the code:

<!-- from games/MarbleRun/src/MarbleRun.csproj -->
```xml
<ProjectReference Include="../../../src/Shvlchck.Physics/Shvlchck.Physics.csproj" />
```

| Type | What it is |
|---|---|
| `PhysicsWorld` | Holds everything. Call `Step` once in each `Update` |
| `Ball` | A ball. Read where it is, and push it |
| `Surface` | Triangles that balls touch. Make it with a `SurfaceBuilder`. It never moves |
| `SurfaceMaterial` | How a surface feels: `Friction`, `RollingResistance` and `Bounciness`. It can be a property of your data files |
| `MovingSurface` | A surface that your game moves, such as a platform |
| `Area` | An upright box that notices balls and pushes nothing, such as a finish |
| `Contact` | A push that a ball got from something, for sounds and sparks |

The next examples are parts of one small class. In a real game its numbers belong in a data file.

### A ball on a floor with a slope

<!-- from tests/Shvlchck.Samples.Tests/Guide/BallWorld.cs -->
```csharp
private static readonly SurfaceMaterial Wood = new() { Friction = 0.7f, RollingResistance = 0.02f, Bounciness = 0.3f };
```

A surface is made of triangles whose corners run counterclockwise, seen from the side that balls touch. This is the same as for a mesh, so use one `MeshData` for both:

<!-- from tests/Shvlchck.Samples.Tests/Guide/BallWorld.cs -->
```csharp
// Two triangles for the floor and two for the slope. They share the corners 1 and 2, so they are connected.
public static MeshData GroundShape { get; } = new(
    [
        CreateCorner(-10f, 0f, 5f), CreateCorner(4f, 0f, 5f), CreateCorner(4f, 0f, -5f), CreateCorner(-10f, 0f, -5f),
        CreateCorner(10f, 2f, 5f), CreateCorner(10f, 2f, -5f),
    ],
    [0, 1, 2, 0, 2, 3, 1, 4, 5, 1, 5, 2]);
```

<!-- from tests/Shvlchck.Samples.Tests/Guide/BallWorld.cs -->
```csharp
// The same shape is drawn and touched, so the two always fit together.
private static Surface CreateSurface(MeshData shape)
{
    SurfaceBuilder builder = new();

    for (int index = 0; index < shape.Indices.Length; index += 3)
    {
        builder.AddTriangle(
            shape.Vertices[shape.Indices[index]].Position,
            shape.Vertices[shape.Indices[index + 1]].Position,
            shape.Vertices[shape.Indices[index + 2]].Position,
            Wood);
    }

    return builder.Build();
}
```

Add everything to the world once:

<!-- from tests/Shvlchck.Samples.Tests/Guide/BallWorld.cs -->
```csharp
private readonly PhysicsWorld world = new() { Gravity = new Vector3(0f, -20f, 0f) };
private readonly Area goal = new(new Vector3(9f, 2f, -5f), new Vector3(10f, 5f, 5f));
private float platformTime;

public BallWorld()
{
    world.Add(CreateSurface(GroundShape));
    world.Add(Platform);
    world.Add(Ball);
    world.Add(goal);
    Ball.PlaceAt(Start);
}
```

<!-- from tests/Shvlchck.Samples.Tests/Guide/BallWorld.cs -->
```csharp
public Ball Ball { get; } = new(radius: 0.5f, highestSpeed: 30f);

public MovingSurface Platform { get; } = new(CreateSurface(PlatformShape), PlatformNearEnd);
```

- Put everything fixed that a ball rolls across into **one** surface, with triangles that share whole edges and exactly equal corners. Then a ball never bumps into the seams. In this example the floor and the slope are one shape.
- Balls fall through the back of a triangle. If one falls through the floor, the corners run the wrong way around.
- `PlaceAt` puts a ball somewhere else, where it lies still. Never do this in every step. The position is the **center**, so add the radius to stand it on the ground.
- `Build(kickSpeed: 9f)` makes a bumper, which pushes away every ball that hits it.
- `BallBounciness` and `BallFriction` of the world are for balls that hit each other.

### Pushes, a moving platform and an area

<!-- from tests/Shvlchck.Samples.Tests/Guide/BallWorld.cs -->
```csharp
public void Step(Vector3 direction, float seconds)
{
    Ball.Push = direction * PushStrength;
    Platform.NextPosition = GetPlatformPlace(platformTime + seconds);

    world.Step(seconds);

    // The platform waits while it would crush the ball. Its timetable has to wait too.
    platformTime += seconds * Platform.MovedShare;

    foreach (AreaEvent areaEvent in world.AreaEvents)
    {
        if (areaEvent.Area == goal && areaEvent.IsEntry)
        {
            GoalCount++;
        }
    }

    if (Ball.Position.Y < LowestPlace)
    {
        Ball.PlaceAt(Start);
    }
}
```

<!-- from tests/Shvlchck.Samples.Tests/Guide/BallWorld.cs -->
```csharp
// It goes to and fro, and starts and stops gently. The ball slides on a platform that starts with a jerk.
private static Vector3 GetPlatformPlace(float time)
{
    float evenShare = MathF.Abs((time / SecondsPerWay % 2f) - 1f);
    float gentleShare = evenShare * evenShare * (3f - (2f * evenShare));
    return Vector3.Lerp(PlatformFarEnd, PlatformNearEnd, gentleShare);
}
```

- `Push` works like gravity: it makes the ball that much faster in each second, until you change it. For one shove, such as a jump, add to `Velocity` once.
- `NextPosition` is where the platform is after the **next** step, not where it goes in the end. Set it in every step. A platform cannot turn or tilt.
- `MovedShare` is below 1 when the platform had to wait for a ball. Without the line above, it would hurry afterwards.
- To let balls roll onto a platform, make its top exactly as high as the ground and leave no gap.
- An area notices the **center** of a ball. `AreaEvents` has only what happened in the last step, and `BallsInside` of the area has who is in it now.
- `Contacts` of a ball lists the pushes of the last step, with `Position`, `Normal` and `Strength`. `Strength` is large for a hard hit and small for rolling. The same floor can be in the list several times. `OtherBall` and `MovingSurface` say what it was.

Draw between the last two steps, like everything that moves:

<!-- from tests/Shvlchck.Samples.Tests/Guide/BallGame.cs -->
```csharp
frame.Draw(new MeshInstance(platform!, white!)
{
    Position = Vector3.Lerp(World.Platform.PreviousPosition, World.Platform.Position, frame.Blend),
});
frame.Draw(new MeshInstance(ball!, stripes!)
{
    Position = Vector3.Lerp(World.Ball.PreviousPosition, World.Ball.Position, frame.Blend),
    Rotation = Quaternion.Slerp(World.Ball.PreviousRotation, World.Ball.Rotation, frame.Blend),
});
```

### What the physics cannot do

- Nothing can be removed from a world. For a new level, make a new `PhysicsWorld`.
- Platforms go through the ground and through each other, and balls never push them.
- It is made for some dozens of balls. A big heap of them takes much time and never lies completely still.
- It cannot tell what is at a place or along a line.

## Data files

Each kind of file is a C# record. `DataFormat` reads and checks it, and a mistake in a file names the line and how to fix it. This is a complete kind of file, with a list by name, a choice and a value that can be left out:

<!-- from tests/Shvlchck.Samples.Tests/Guide/EnemiesFile.cs -->
```csharp
/// <summary>The contents of <c>enemies.json</c>.</summary>
internal sealed record EnemiesFile
{
    public static DataFormat<EnemiesFile> Format { get; } = new(
        "enemies", version: 1, "The enemies of each kind.", EnemiesJson.Default.EnemiesFile);

    [DataValue("The enemies by name.")]
    public required IReadOnlyDictionary<string, Enemy> Enemies { get; init; }
}

internal sealed record Enemy
{
    [DataValue("How many hits it takes.", Minimum = 1, Maximum = 100)]
    public required int Health { get; init; }

    [DataValue("How it moves.")]
    public required EnemyMovement Movement { get; init; }

    [DataValue("The color.")]
    public required Color Color { get; init; }

    // Not required, and nullable: a file can leave it out.
    [DataValue("How many points it gives. 0 if it is left out.", Minimum = 0)]
    public int? Points { get; init; }
}

[JsonConverter(typeof(DataEnumConverter<EnemyMovement>))]
internal enum EnemyMovement
{
    Walks,
    FliesInCircles,
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(EnemiesFile))]
internal sealed partial class EnemiesJson : JsonSerializerContext;
```

<!-- from tests/Shvlchck.Samples.Tests/Guide/enemies.json -->
```json
{
  "$schema": "../schemas/enemies.schema.json",
  "formatVersion": 1,
  "enemies": {
    "slime": { "health": 1, "movement": "walks", "color": "#4caf50" },
    "bat": { "health": 2, "movement": "fliesInCircles", "color": "#7e57c2cc", "points": 50 }
  }
}
```

Read it in the constructor with `start.Data.Read("enemies.json", EnemiesFile.Format)`. To add a kind of file to a new game:

1. Add the record to `DataFiles.cs`, and a `[JsonSerializable]` line for it to the JSON class at the end of that file.
2. Add a line to `SavedSchema.AssertAreCurrent` in the test `TheSavedSchemasAreCurrent`.
3. Run the test. It fails, and its message has one command for each schema that is not saved yet. Run them all, then the test again. Do the same after every change to a record.
4. Write the file in `data/`, and run **check**.

Names of data files have only lowercase letters, digits, hyphens and dots, such as `levels/first-level.json`. For a value that names another file, add `FileExtension = ".png"` to its `[DataValue]`, and **check** also looks whether that file exists. Properties can be `string`, `bool`, `int`, `float`, `double`, `Color`, an enum, another record, a list, or a dictionary with `string` keys. A place in the world is two `float` properties, because `Vector2` is not in the list.

The engine has two records for parts of your own files. Use them as the type of a property, as `EnemiesFile` uses `Enemy`:

| Record | In the file | In the code |
|---|---|---|
| `PicturePart` in `Shvlchck.Graphics` | `{ "x": 4, "y": 4, "width": 128, "height": 64 }` | `Region = look.BasketPart.Pixels` |
| `SoundEntry` in `Shvlchck.Audio` | `{ "file": "sounds/hit.wav", "volume": 0.8 }` | `Sound.Load(data, sounds.Hit.File)` and `mixer.PlayEffect(hit, sounds.Hit.Volume)` |

## What is kept for the player

`start.PlayerFiles` reads and writes settings, high scores and saves with the same kind of record. They need no schema file. `SafePlayerFiles` makes sure that a damaged file or a full disk never stops the game. A file that cannot be read, or does not exist yet, is `null`. A new game keeps the settings this way, through `SettingsKeeper`. This keeps a best score:

<!-- from tests/Shvlchck.Samples.Tests/Guide/BestScore.cs -->
```csharp
private readonly SafePlayerFiles files;

public BestScore(PlayerFiles files)
{
    // A damaged file or a full disk must not keep the player from playing.
    this.files = new SafePlayerFiles(files);
    Points = this.files.Read(BestScoreFile.FileName, BestScoreFile.Format)?.Points ?? 0;
}

public int Points { get; private set; }

/// <summary>Keeps the score if it is the best one.</summary>
public void Offer(int points)
{
    if (points <= Points)
    {
        return;
    }

    Points = points;
    files.Write(BestScoreFile.FileName, new BestScoreFile { Points = points }, BestScoreFile.Format);
}
```

`Write` returns whether it worked, and `Problem` says what went wrong last, so that the game can tell the player. `MenuPainter.DrawProblem` shows it on a menu.

## Random numbers

`start.Random` has `NextInteger(1, 6)`, which includes both ends, `NextFloat(-5f, 5f)`, `NextBool(chance: 0.2f)`, `Pick(list)` and `Shuffle(list)`. Use it only in `Update` and in the constructor. For something that is only drawn, such as sparks, make a second one with `new RandomNumbers(seed: 1)`, so that pictures never change the game.

## Sound

Sounds are WAV files. Load them with `Sound.Load(data, "sounds/hit.wav")` in `Load`, keep `devices.Mixer`, and play them in `Update`:

<!-- from games/Starter/src/StarterGame.cs -->
```csharp
if (Flow.HasBumped)
{
    loaded.Mixer.PlayEffect(loaded.BumpSound);
}
```

`PlayEffect` also takes a `volume`, a `pan` from -1 for left to 1 for right, and a `pitch`. `PlayMusic(sound)` repeats a piece until `StopMusic()`. It can be called in every step. `EffectsVolume` and `MusicVolume` are for the player's settings.

Music can have an intro that plays only once. The WAV file itself says which part repeats, with loop points that a music program writes in its `smpl` chunk. The code stays the same: `PlayMusic` plays from the start of the file, then repeats only that part. Without loop points, the whole file repeats. Loop points that cannot be right are an error, which **check** finds too.

For a sound that goes on, such as an engine or a rolling ball, use `PlayLoop`. It repeats the file, or the part between its loop points, until you stop it, and gives a `SoundLoop` whose `Volume`, `Pan` and `Pitch` you can set in every step without clicks. Keep it in a field, and call `Stop` when the sound should end:

<!-- from tests/Shvlchck.Samples.Tests/Guide/WheelGame.cs -->
```csharp
if (speed > 0f)
{
    float share = speed / FastestSpeed;
    spinLoop ??= mixer!.PlayLoop(spinSound!, volume: 0f);
    spinLoop.Volume = share;
    spinLoop.Pitch = 0.5f + share;
}
else
{
    spinLoop?.Stop();
    spinLoop = null;
}
```

After `Stop`, the object does nothing any more, so start a new loop for the next time. At most 32 loops play at once, and one more is an error, because it nearly always means that a game forgot to stop them. The end of what repeats has to fit its beginning, or each repeat clicks. The **sounds** command takes care of that with `"repeats": true`.

To check in a test that a sound plays, look at `PlayedSounds` of `HeadlessGame`. It has the same list that **run** writes:

<!-- from tests/Shvlchck.Pong.Tests/PongGameTests.cs -->
```csharp
Assert.Contains(
    game.PlayedSounds, sound => sound is { File: "sounds/paddle.wav", Volume: > 0f } && sound.Step == game.StepCount);
```

`Step` is the step in which the sound started, and `StepCount` is the number of steps so far, so this finds a sound of the last step. Music that the game asks for in every step is in the list only when it starts. The volumes in the list do not include `EffectsVolume` and `MusicVolume`. A loop has `IsLoop`, and its `StoppedStep` is `null` while it still plays.

### Play a song of the Soundtrack Editor

A project file of the [Soundtrack Editor](https://github.com/SHVLCHCK/SHVLCHCK_SNDTRKEDTR) can play as it is. The engine makes the sound from its notes, exactly as the editor does. Only games that ask for the library `Shvlchck.Music` have it, so add it to the project of the game:

<!-- from games/Jukebox/src/Jukebox.csproj -->
```xml
<ProjectReference Include="../../../src/Shvlchck.Music/Shvlchck.Music.csproj" />
```

Copy the project file into `data/songs/`, and give it a name in lowercase that ends in `.song`. Nothing in it needs to be changed, and **check** lists its mistakes. In a data file, a value that names a song has `FileExtension = ".song"`. Make the player in `Load`, with `using Shvlchck.Music;` at the top of the file:

<!-- from tests/Shvlchck.Samples.Tests/Guide/SongGame.cs -->
```csharp
player = new SongPlayer(Song.Load(start.Data, "songs/test1.song"));
devices.Mixer.PlayMusic(player);
```

A player can also drag a project onto the window. [Files that the player drags onto the window](#files-that-the-player-drags-onto-the-window) shows how to play it.

The song plays its intro once, and then sections A, B, A and C again and again. `StopMusic()` stops it, and playing the same `SongPlayer` again goes on from there. For a new start, make a new one. To show something with the music, ask the player in `Update`:

<!-- from tests/Shvlchck.Samples.Tests/Guide/SongGame.cs -->
```csharp
position = player!.Position;
drums = player.GetLoudness(SongLayer.Drums);
```

`Position` has the `Section`, the `Bar` in it and the `Beat` from 1 to 4. Bars count from 1 too. `GetLoudness` goes from 0 to 1 for each of the seven layers, and most stay far below 1. Without a window, the song moves on by the time of each step, so tests and `state.json` always have the same position. In a window it follows the speakers, so two runs differ a little. Use it for what the player sees, and never in the rules.

A song can change with the game. Every song has the states `exploration`, `combat`, `low health`, `safe`, `stealth`, `chase`, `boss` and `paused`, and the editor can add more. `song.StateNames` lists them. A state decides which layers are heard and how muffled the song is. Name the first one when you make the player, and change it whenever you want. This can be in every step:

<!-- from tests/Shvlchck.Samples.Tests/Guide/TreasureGame.cs -->
```csharp
player = new SongPlayer(Song.Load(start.Data, "songs/test1.song"), "exploration");
```

<!-- from tests/Shvlchck.Samples.Tests/Guide/TreasureGame.cs -->
```csharp
player!.SetState(enemyDistance < FightDistance ? "combat" : "exploration");
```

A stinger is a short tune for something that happens. It plays over the song, in its key, and the song is quieter until it is over. Most have three versions, and none is heard twice in a row, so give it the random numbers of the game:

<!-- from tests/Shvlchck.Samples.Tests/Guide/TreasureGame.cs -->
```csharp
player.PlayStinger(SongStinger.ItemGet, start.Random);
```

| Call | What it does | When |
|---|---|---|
| `SetState("combat")` | Fades layers in and out, and changes the filter | Next bar |
| `PlayStinger(SongStinger.Victory, start.Random)` | Plays a short tune over the song. `SongStinger` has all 15 | Next beat |
| `GoTo(SongSection.Break)` | Goes to a section. After the break, the song goes on with section A | Next bar |
| `End()` | Plays the outro and ends the song. `HasEnded` says when | Next bar |
| `GoTo(SongSection.Intro)` | Starts the song again, also after its end | Next bar, or at once after the end |

A new call takes the place of one of the same kind that still waits. `State` and `Stinger` are what is heard now, and `NextState`, `NextSection` and `NextStinger` are what waits. Each of them can be `null`. In a data file, `SongStinger` and `SongSection` are names such as `"levelUp"`. A state that the song does not have is the error `SHV7003`.

### Make sounds

You cannot record sounds, but you can describe simple ones. Put a JSON file for each in `src/sounds` of the game, beside `data` and not in it, so that it is not exported. This one is a bumper, whose pitch goes up:

<!-- from games/MarbleRun/src/sounds/bumper.json -->
```json
{
  "$schema": "../../../../schemas/sound.schema.json",
  "formatVersion": 1,
  "seconds": 0.45,
  "loudness": 0.7,
  "tones": [
    { "kind": "triangle", "volume": 1, "seconds": 0.45, "pitch": 260, "endPitch": 720, "fadeOut": 0.4 },
    { "kind": "square", "volume": 0.25, "seconds": 0.18, "pitch": 520, "endPitch": 1040, "fadeOut": 0.18 }
  ]
}
```

Then run this, which writes `src/data/sounds/bumper.wav`:

```sh
dotnet run --project tools/Shvlchck.Cli -- sounds games/StarCatch
```

A sound is one or more `tones` at the same time. Each has a `kind`, which is `sine`, `triangle`, `square` or `noise`, and either a `pitch` in Hertz, which can move to an `endPitch`, or `notes` such as `"E5 A5 C#6"` with `secondsPerNote`. `schemas/sound.schema.json` explains every value. The same description always makes the same file. `games/MarbleRun/src/sounds` has 14 examples, among them a short tune. Say in your report that a person has to listen to the sounds, and which file to change when one is wrong.

The engine does not make pictures. The new game brings one. Draw others with a program of your own and keep it in the repository, as `games/MarbleRun/art` does. `games/Spadework/art` draws a person who moves, from key poses in text files, small creatures made of parts, and tiles, plants and backgrounds that repeat without a seam. `games/DeepSett/art` draws the same person with round parts, seen from 16 sides, for a game seen from above, and also animals, villagers, houses, trees, and ground with edges that fit in every shape. What both use is in `tools/Shvlchck.PixelArt`. [An animation](#an-animation) says how to play pictures with many frames.

## Report the state

Override `ReportState` and add what someone who cannot see the picture needs: the screen, the score, and where things are. It is what **run** prints, and it must not change the game:

<!-- from games/Starter/src/StarterGame.cs -->
```csharp
protected override void ReportState(GameState state)
{
    state.Add("screen", Flow.Screen);
    Flow.Menu?.ReportState(state);
    state.Add("note", Flow.GetNote());
    state.Add("secondsLeft", Flow.Match.SecondsLeft);
    state.Add("position", Flow.Match.Position);
    state.Add("bumps", Flow.Match.Bumps);
    state.Add("playerFileProblem", playerFiles.Problem);
    Settings.ReportState(state.AddGroup("settings"));
}
```

`state.AddGroup("player")` gives a group for values that belong together, and `state.AddList` a list, such as of all enemies. `state.Add` also takes an enum, such as the screen that is shown.

## Export

The file gets its name, publisher, version and icon from `game.json`. A new game has no icon. Make a PNG of 1024 by 1024 pixels and add `"icon": "art/icon.png"`.

An exported game must let the player read the licenses of the software inside it. A new game does this with the line "Licenses" on its title screen, and a key works too. Keep `devices.Window` in `Load`, and call `ShowLicenses` in `Update`:

<!-- from games/Starter/src/StarterGame.cs -->
```csharp
if (Flow.AreLicensesRequested)
{
    loaded.Window.ShowLicenses();
}
```

An exported game ignores all options, and the **run** command always plays the normal build. Look for mistakes there, before you export.

## Test

`HeadlessGame` plays the real game in a test. It needs no graphics card unless you ask for `canTakeScreenshots: true`:

<!-- from tests/Shvlchck.Starter.Tests/StarterGameTests.cs -->
```csharp
[Fact]
public void TheTitleScreenWaitsUntilThePlayerChoosesPlay()
{
    using HeadlessGame<StarterGame> game = Start();
    game.Play("wait 60 steps");
    Assert.Equal(GameScreen.Title, game.Game.Flow.Screen);

    game.Play("press menu-select");

    Assert.Equal(GameScreen.Playing, game.Game.Flow.Screen);
    Assert.Null(game.Game.Flow.Menu);
}
```

`Start` is a method of the test:

<!-- from tests/Shvlchck.Starter.Tests/StarterGameTests.cs -->
```csharp
private static HeadlessGame<StarterGame> Start(PlayerFiles? playerFiles = null)
{
    return HeadlessGame.Start(start => new StarterGame(start), playerFiles: playerFiles);
}
```

- `game.Game` is your game class, `Play` runs a script, and the next `Play` goes on from there. `HeadlessGame.Start` also takes a `seed` for the random numbers.
- `GetState()` gives what `ReportState` added, and `PlayedSounds` lists the sounds that started. `TakeScreenshot()` gives an `Image`, and `SavePng` saves it.
- `HeadlessGame.Start(..., isExported: true)` plays the game as players get it, with `GameStart.IsExported` set.
- Test the rules, not the numbers of the data files, so that tuning the game does not break its tests.
- A script cannot react to what happens. To play like a person, loop in a test: look at `game.Game`, then `Play` a script of one step, such as `hold move-up for 1 step`.

## Common mistakes

| Mistake | What to do instead |
|---|---|
| Things move at another speed than planned | Multiply speeds with `time.StepSeconds` in `Update`, and nowhere else |
| Things tremble while they stand still, such as in a menu or after the game | Set the previous place to the current one in **every** step, also when nothing moves |
| Something flies across the picture when it is put somewhere else | Set the previous place too |
| The sides of the field are cut off in a narrow window | Set `MinimumViewWidth` of the camera to the width of the field |
| Pixel art is blurred, shimmers, or has thin lines between tiles | Use `TextureFilter.Pixelated`, and turn on `pixelArt` in `data/game.json`. See [Pixel art](#pixel-art) |
| Things are upside down or outside the picture | In the world Y points up and 0,0 is the middle. On the screen Y points down and 0,0 is the top left |
| Moving or counting in `Draw` | `Draw` only shows. Do it in `Update` |
| Making a texture, font or sound in `Update` or `Draw` | Make it once, in `Load`, or in `Update` when a new level starts. Free the old ones with `Dispose` |
| `ObjectDisposedException` when drawing | A texture or mesh was used after `Dispose`. Forget it when you free it, and never free anything in `Draw` |
| A model is black or very dark | The light comes from the other side, or `AmbientStrength` is 0. `Direction` is the way that the light travels, so Y is negative for a sun |
| A ball falls through the floor | The corners of the triangles run the wrong way around. Seen from above, they must run counterclockwise |
| A ball flies away when the player pushes | `Push` and `Velocity` were mixed up. `Push` goes on in every step, and `Velocity` is changed once |
| A platform jumps to the end of its way | `NextPosition` is the place after one step. Give it a place a little farther along in each step |
| A character sinks into the ground or shakes on a slope | Move a `TileBox` through the map, and draw at its `BottomCenter`. Pass `IsOnGround` to `MoveSideways` |
| An animation stays at its first frame | `Play` begins it again. Call it only when the name changes |
| A map is upside down in the code | Row 0 is the lowest row, which is the last line of the drawing |
| `protected internal override` does not build | Write `protected override` |
| "There is no action named ..." | Add the action to `data/input.json`. The names must match exactly |
| A new record does not build, because the JSON class has no property for it | Add `[JsonSerializable(typeof(YourFile))]` |
| A test says that a schema does not match | Run the command in its message |
| Two runs differ | Something does not follow from the input, the seed and the data. See "The main ideas" |
| A script does nothing | A title screen or menu may wait for a press first |

## What the engine does not have

Do not look for these. Write a small version in your game, or leave it out:

- Physics for anything but [balls](#physics). [Tile maps](#2d-levels) stop boxes at walls, but nothing falls, pushes or bounces by itself.
- Scenes, entities, components, particles, and finding a way through a level.
- More than one light, lamps, lit sprites, model files such as glTF, shaders made by a game, and letters from TTF files.
- MP3 and OGG files, stopping one effect early that does not repeat, and choosing which sound belongs to what happens.
- Menus with columns or pages, buttons in the middle of a game, and text fields. `games/Jukebox` draws buttons of its own.
- The mouse wheel, typing text, vibration, hiding the mouse pointer, changing keys inside the game, and several players with gamepads of their own.
- Networks, phones, browsers and Linux.

## Larger examples

- `games/Breakout` holds Fixin' (formerly Breakout), a complete game with menus, levels, settings and high scores.
- `games/MixedScene` mixes sprites with a 3D model.
- `games/MarbleRun` rolls a ball over a 3D course with moving platforms, a bumper and other balls, in a light with shadows. It uses `Shvlchck.Physics` in `src/CourseRun.cs`, a camera that follows the ball, and courses that are readable in a text editor. Its menus, in `src/GameFlow.cs` and `src/data/menus.json`, have a title, a choice of course with best times, settings, pause and results. Its sounds follow what happens on the course, in `src/Playback`, and its dust and sparks are in `src/Drawing/ParticleCloud.cs`.
- `games/Jukebox` plays songs of the Soundtrack Editor, also those that the player drags onto the window. It has a button for each state, stinger and section, and shows where the song is, how loud each layer is and what waits. `src/SongDeck.cs` changes the song or explains why a file cannot be played, and `src/DrawableText.cs` changes names from the player so that the font can draw them. Its buttons are in the game itself, in `src/ButtonPanel.cs` and `src/ButtonPainter.cs`, and work with the mouse, the keyboard and a gamepad.
- `games/Spadework` is a complete 2D platformer in pixel art with three levels. It uses `Shvlchck.TileMaps`, `Shvlchck.Animation`, `LevelCamera` and `ScrollingBackground`. Its menus, in `src/GameFlow.cs` and `src/data/menus.json`, open one level after the other and keep what the player finished, in `src/Progress.cs`. Its sounds are in `src/Playback`, and so is its music: `MoodChooser` says what the song should fit to, and `MusicPlayer` asks for the states and stingers that `src/data/music.json` names. Its dust and sparks are in `src/Drawing/RoomEffects.cs`. It has tiles that choose their edges from their neighbors in `src/Drawing/TileEdges.cs`, running and jumping in `src/Platforming`, and a screen that shows all animations, for whoever draws them, in `src/Drawing/AnimationScreenPainter.cs`. The rules are in `src/Rules` and `src/Creatures`, apart from the drawing. `RoomEvents` lists what happened in each step, and `RoomReport` shows how a state report can describe a level without the picture.
- `games/DeepSett` is the start of a role-playing game seen from above, with a village, a forest and a burrow in pixel art, a finished hero, villagers and three kinds of enemy to fight. Moving in every direction is in `src/Walking/Walker.cs`, with speeding up, stopping, sliding along walls and help around corners. `src/Animating/HeroAnimator.cs` chooses her picture from 16 sides, so that her feet do not slide and no animation delays the controls. `src/Walking/WayFinder.cs` finds the way around walls for any number of walkers. The fight is in `src/Fighting`, apart from keys and pictures: `AreaRun` plays one step, `FightEvents` lists what happened in it, and `FightReport` describes it for a state report, with a small drawing of the surroundings. Its numbers are in `src/data/fight.json` and `src/data/enemies.json`, and `tests/Shvlchck.DeepSett.Tests/Fighting` has an automatic player that fights. `src/Drawing/GroundLayout.cs` puts ground, water and walls together from quarters of tiles, so that their edges fit in every shape, and a mark such as `path` looks different in each place. `src/Animating/EnemyAnimator.cs` chooses the pictures of the enemies, so that a warning always ends when the attack begins. `src/Drawing/DrawOrder.cs` decides what covers what. A development key reads the data files again and shows mistakes in them while the game goes on, in `src/DeepSettGame.cs`.
- `docs/TROUBLESHOOTING.md` explains every error code, such as `SHV3001`.
- Every public type and method has a comment in `src/`. Read it when you are not sure what a method does. A build also puts the comments in XML files next to the program, such as `games/StarCatch/src/bin/Debug/net11.0/Shvlchck.Engine.xml`.
