❰ [Back to repository main page](../../README.md)

<div align="center">

  <img src="../../.github/logo/SHVLCHCK-Logo-Small.png" alt="SHVLCHCK">

  <h1>Engine Design</h1>

</div>

This document says what SHVLCHCK is, how it will be built, and the steps to build it. It was written on 2026-12-23, before any engine code existed, so everything under [Design](#design) is a plan until a step proves it. Steps 1 to 38b are done. On Windows they have proven the window, the game loop, the project layout, the single-file export, drawing 2D and 3D together, light and shadows, loading data from outside the engine, input, sound and text. The first game, Breakout, is complete, with menus, sounds and high scores, and is exported as one file that players can start. A second one, Paddle Duel, was built by an AI model that knew only the guide. The code that both shared is now in the engine. In the third one, Marble Run, a marble rolls over three 3D courses against the clock, with physics of our own, light and shadows, smooth edges, sounds and scenery. It uses the same menus as Breakout, which are now in the engine, and so is its physics. Music can have an intro that plays only once. The engine also plays a project of the Soundtrack Editor live, with the same samples as the editor, and can change it while it plays. [The jukebox](#the-jukebox) shows it: it plays any project that the player drags onto its window, and is exported too. The fourth game, [Spadework](#the-platformer), is a platformer with three levels in crisp [pixel art](#pixel-art). Its tile maps, animations and camera are now in the engine, and it is exported too. The next game is [Deep Sett](#the-honey-badger-rpg), an RPG that is seen from above, which steps 34 to 46 build. Its hero already runs and fights in a village, a forest and a burrow in pixel art. Since step 38b, a game can also have [a folder of its own](#what-step-38b-settled) outside the repository. After it comes [Roadworks](#the-racing-game), a 3D racing game, in steps 47 to 53.

| CONTENTS |
|---|
| [What we are building](#what-we-are-building) |
| [Decisions](#decisions) |
| [Design](#design) |
| [What the first two games taught us](#what-the-first-two-games-taught-us) |
| [The marble game](#the-marble-game) |
| [The jukebox](#the-jukebox) |
| [The platformer](#the-platformer) |
| [The honey badger RPG](#the-honey-badger-rpg) |
| [The racing game](#the-racing-game) |
| [Risks](#risks) |
| [Open questions](#open-questions) |
| [How the steps work](#how-the-steps-work) |
| [Rules for every step](#rules-for-every-step) |
| [Steps](#steps) |
| [Sources](#sources) |

***

## What we are building

SHVLCHCK is an open source game engine for Windows and macOS desktops. It is a set of C# libraries, closer to MonoGame than to Unity or Godot, and it has no editor. An AI model writes most of the games made with it.

| Goal | How the design meets it | Proven in |
|---|---|---|
| Code first | Games are ordinary C# programs that use the engine's libraries | Step 1 |
| AI first | Runs without a window, repeatable results, screenshots, exact error messages, a guide written for AI | Steps 7 and 9 |
| Windows and Apple Silicon Macs | SDL3 underneath, with our own layer over it | Steps 1, 2 and 8 |
| 2D first, with real 3D | Sprites and models share one world, one camera and one depth buffer | Step 3 |
| Many genres | Each game proves one new technology, and the reusable parts move into the engine | Step 12 onward |
| Modular | A few libraries with one-way dependencies | Step 1 |
| Information kept outside the engine | Settings, levels, art and text live in data folders and JSON | Step 4 |
| Games start as "GameName", in one file when possible | Each game is exported as its own program with its data inside | Steps 2 and 8 |

### Not planned for now

- An editor.
- Linux, phones, consoles and browsers. The design avoids blocking Linux later.
- C# mods for exported games.
- Networking.
- Copying code from other projects. `AGENTS.md` has the rule.

***

## Decisions

| Decision | Status | Reason |
|---|---|---|
| Apache 2.0 license | Decided, may change | Easiest to change before other people contribute code |
| .NET 11 and C# 15 | Decided | Both were released in November 2026 |
| Not built on MonoGame | Decided | We build most of the technology ourselves |
| SDL3 for windows, input, sound output and graphics access | Decided | It covers Windows and macOS through one interface, and we can replace it because games never see it |
| Breakout is the first game | Decided | Small, but it needs drawing, input, sound, text, data and export |
| Features move into the engine once a game proves them | Decided | Keeps one-off code out of the engine |
| Exported games read their packed data in place and never unpack it | Decided | An update can never run with old data |
| No C# mods in exported games | Decided | Exported games are compiled to native code, which cannot load new C# |
| Code names use `Shvlchck` | Decided | Matches the engine's name, SHVLCHCK |
| "Open Anyway" on Macs is acceptable | Decided | Avoids the $99 a year Apple account |
| Everything that changes how a game plays or looks is in data files, where possible | Decided | csb wants to tune games without touching code |
| Everything needed to work on a game is in `games/<Name>/src/`, with its data and build output | Decided | Its manual and its download are next to it |
| Exported games are committed as zips in `games/<Name>/release/` | Decided | Visitors can download the sample games next to their source. Git keeps every committed version, so a zip is replaced only when it is worth it |
| Pixel art is drawn at the size of the window, on whole pixels, and other windows show more of the world instead of bars | Decided, step 27 | [Pixel art](#pixel-art) has the reasons |
| Game logic stays in C#, and JSON holds only data | Proposed | Stops JSON turning into a second programming language |
| The marble game comes after Breakout and Pong | Decided | It needs physics and mixed 2D and 3D together, and no real game has tested that mix yet |
| The marble game's physics moves into the engine when the game is finished | Done, step 19 | Racing and other 3D games will need it |
| A small platformer, Spadework, comes after the jukebox | Decided | Platformers, metroidvanias and RPGs all need tile maps, a camera that scrolls and animated sprites |
| The platformer's animated sprites, tile maps, 2D collisions and camera move into the engine when the game is finished | Done, step 33 | Later 2D games will use them |
| A top-down RPG, Deep Sett, comes after the platformer | Decided | csb chose it. It needs saving in the middle of a game, conversations and scrolling lists, which other games can use later |
| A 3D racing game, Roadworks, comes after Deep Sett | Decided on 2026-12-26 | csb chose it. It has three courses of our own, no real map data for now and no split screen. [The rest of its plan](#the-racing-game) is proposed |
| Games can also be made outside the engine's folder | Done, step 38b | Other people and other AI models can then use the engine without changing it |
| Steps start from Sonnet at low effort, and use Opus and higher effort wherever there is a reason | Decided on 2026-12-26 | [How the steps work](#how-the-steps-work) has csb's rules |

***

## Design

### Repository layout

```text
src/
  Shvlchck.Core/        time, random numbers, input state, data loading, packs, errors
  Shvlchck.Platform/    SDL3 calls, windows, input devices, sound device
  Shvlchck.Graphics/    textures, sprites, meshes, cameras, text
  Shvlchck.Audio/       sounds, music, mixing
  Shvlchck.Music/       songs of the Soundtrack Editor, only for games that ask for them
  Shvlchck.Physics/     balls and what they touch, only for games that ask for it
  Shvlchck.Menus/       menus and the player's settings, only for games that ask for them
  Shvlchck.TileMaps/    levels made of tiles and boxes that move through them, only for games that ask for them
  Shvlchck.Animation/   pictures with many frames, only for games that ask for them
  Shvlchck.Engine/      the game loop, and the one library a game starts from
tools/
  Shvlchck.Cli/         setup, new, check, run, sounds, song, pack, export and shaders commands
  Shvlchck.SongReferences/  makes the reference files of the music tests with a copy of the editor, not in the solution
build/                  build settings shared by every program made with the engine, also those outside this repository
games/                  games, and small test programs that each show one feature
  README.md             a list of all of them, with links to their manuals, sources and downloads
  Starter/              the game that the new command copies
  Breakout/
    docs/               manual.md, which explains the game to players
    release/            the exported game for visitors to download, one zip for each system
    src/                everything needed to work on the game: the project, the code, the schemas and the build output
      data/             everything a person or an AI might want to change
tests/
```

A game keeps everything that is needed to work on it in its `src/` folder, and next to it are its manual and its download. People who read about the engine find a sample game, its source and the finished program in one place. A game with [a folder of its own](#what-step-38b-settled) has the same `src/`, `docs/` and `release/`, and its tests in `tests/`. The `check`, `run`, `pack` and `export` commands accept the short form, such as `games/Breakout`, and name everything after the project and never after the folder. `dotnet run` does not know the short form and needs `games/Breakout/src`. The samples in this document are the test programs Window, MixedScene and ManySprites. They were in a folder of their own until csb asked for everything to be in one place.

Dependencies go one way. `Core` depends on nothing else here. `Platform` and `Audio` depend on `Core`, `Graphics` depends on `Core` and `Platform`, and `Engine` depends on all of them. `Menus` depends on `Core` and `Graphics`, and nothing depends on it: [a game that wants menus](#menus) names it in its project. `Physics` depends only on `Core`, and [a game that wants it](#physics) names it in the same way. So does one that wants [`TileMaps`](#what-step-33-settled), which depends only on `Core`, or `Animation`, which depends on `Core` and `Graphics`. [`Music`](#what-step-21-settled) may use `Core` and `Audio`, and a game names it too. A library is split only when a game would really want one half without the other. A voice library will be added when a game needs it.

`Core`, `Audio` mixing and every game's rules must run without a window, graphics card or sound device, so that tests can cover them.

### Names

Namespaces, projects, packages and commands start with `Shvlchck`. If the engine's name has to appear in a program, it comes from one place in the code.

### SDL3

- Use the stable 3.4 series, pinned to 3.4.22, which was the newest stable release on 2026-12-24.
- Move to SDL 3.6, but not yet. Only a beta exists, 3.5.2 from 2026-12-19, and 3.6.0 is expected in January 2027. Nothing in its notes is something the engine needs now. The reason to move is that the old series probably stops getting fixes: 3.2 got its last release on the day 3.4.0 came out. Wait for the first bug-fix release of 3.6, and make the move on its own and not within another step, so that a new problem has only one possible cause. On Windows, 3.6 can read gamepads through Microsoft GameInput by default, so try a real gamepad after the move. SDL's developers also say that 3.6 can look for gamepads on a thread of its own, with the setting `SDL_JOYSTICK_ASYNC`. Try it then, because the engine could stop [leaving out DirectInput](#why-directinput-is-left-out). It also needs both checksums, the tests of the structure layouts, and an export on Windows and on a real Mac.
- Write our own small set of bindings for only the SDL functions we call, internal to `Shvlchck.Platform` and `Shvlchck.Graphics`. Building SDL3 into an exported game needs control over how it is linked, which is why we do not start from a ready-made binding package. Tests check the size and layout of every structure we pass to SDL.
- No SDL type appears in the public API. `Shvlchck.Platform` has no public types at all, and a test keeps it that way.
- During development, SDL3 is a normal separate library next to the program. Only exporting builds it in. The `export` command builds that version from the official source of the same release, and keeps it in `artifacts/native/sdl3-static/`.
- The `setup` command downloads the pinned version, checks it and puts it in `artifacts/native/sdl3/`, which git ignores. Every fresh copy of the repository needs it once before building, including an automatic build. The command is `dotnet run --project tools/Shvlchck.Cli -- setup`.
- The version number is in `src/Shvlchck.Platform/Sdl3/SdlVersion.cs`, and the checksums are in `tools/Shvlchck.Cli/Setup/Sdl3Package.cs` and `tools/Shvlchck.Cli/Export/Sdl3Source.cs`. Change them together.

### Game loop and time

Each frame runs in this order: read input, run zero or more simulation steps, update sound, draw, present.

The simulation runs in fixed steps, 60 a second unless the game's settings say otherwise. Drawing happens as often as the display allows and blends between the last two steps. After a stall the loop runs at most five steps and drops the rest, so a slow moment never snowballs.

A game is a class that inherits `Game`. Its `Program.cs` has one line, `return GameRunner.Run(args, start => new MyGame(start));`. The `GameStart` holds the game's data, the player's files, the random numbers, and whether the game was exported. The engine opens the window and calls these methods:

- `Load` makes the game's textures, meshes, fonts and sounds. It runs once, at the start, and a game can leave it out. It gets the `GameDevices`: the graphics card, the sound mixer and the window. Through the window a game can switch to full screen or end itself.
- `Update` runs one simulation step. It gets the step's number and length, and what the player does in that step.
- `Draw` draws one picture and gets a `Frame`, whose `Blend` value says how far the picture is between the last two steps.
- `ReportState` adds what someone who cannot see the picture needs to know, such as the score and the places of things. A game can leave it out.

During development, the options after the program's name decide how it runs. Without any, it opens a window. `--record` and `--play` are described under [Input](#input), and `--headless` under [AI first](#ai-first).

While the window is minimized the game and its sound pause. It does not catch up on that time afterwards. When the window loses focus, the engine runs on and tells the game in one step, with `InputState.WasFocusLost`, so that a game with a pause opens it. It is part of the input, so a recording holds it.

Game code gets the time, random numbers and input from the engine and never from the system. `RandomNumbers` always gives the same numbers for the same seed, on every system. A game in a window gets a new seed each time, and a run without a window uses 0 unless it is told another. The same build, starting number and recorded input must then give the same result on the same machine. We do not promise identical results between Windows and macOS, because floating-point math can differ. The [physics](#physics) tries for it, and [What step 13 settled](#what-step-13-settled) says what we know about .NET.

### Input

A game's code knows only the names of actions, such as "move-left". Its `data/input.json` connects each action to keys, mouse buttons, gamepad buttons and stick directions:

```json
{
  "$schema": "../../../../schemas/input.schema.json",
  "formatVersion": 1,
  "actions": {
    "move-left": ["keyLeft", "keyA", "gamepadLeft", "gamepadLeftStickLeft"],
    "launch": ["keySpace", "mouseLeft", "gamepadSouth"]
  }
}
```

Step 5 built this. What it settled:

- **`InputState`** answers three questions about an action: `IsDown`, `WasPressed` and `GetStrength`, which goes from 0 to 1 for a stick that is pushed only partly. It also has the place of the mouse and the size of the picture. An unknown action is an error that lists the actions the game has.
- **Keys go by their place on the keyboard,** named after the letters of a US keyboard, so "keyA" is in the same place on every keyboard.
- **Short presses count.** A key that is pressed and let go between two steps is still down for one step.
- **All connected gamepads** control the same player. Several players on one computer wait for a game that needs them.
- **Recordings** hold the seed and the actions of each step, not the keys. They still work after `input.json` connects other keys, but only with the same program and data. They are JSON and list only what changed.
- **Recording and playing back** work in a window with `--record <file>` and `--play <file>`, for every game. Runs and tests without a window can use the same recordings.
- **Scripts** are written input, such as `hold move-left for 30 steps`. They work wherever a recording does. Step 7 added them.
- **Files that the player drags onto the window** are in `InputState.DroppedFiles` for one step. Step 24 added them. A `DroppedFile` has the path and reads the file when the game asks. Nothing else lets game code read outside its data and the player's files, and only the engine can make a `DroppedFile`.
- **Recordings and scripts keep the path of such a file and not its contents.** Copying the contents would put the player's files into a recording and make it large. So a recording with a dropped file plays the same only while that file is there and unchanged, and one that is gone is an error before the game starts. In a script, `drop file castle.txt` drops a file. A path that is not whole starts at the folder of the recording or script, so tests can keep the files beside it. This works in a window and without one.
- **Not there yet:** changing keys inside a game, the mouse wheel, typing text, vibration, and hiding or holding on to the mouse pointer.

#### Why DirectInput is left out

SDL looks for gamepads on Windows in three ways: HIDAPI, XInput and DirectInput. On csb's PC, DirectInput hung again and again on 2026-12-24, and every game window then waited about 40 seconds. `InputDevices` now tells SDL to leave out DirectInput and nothing else.

| One window test while DirectInput really hung | Time |
|---|---|
| Everything on | 42 s |
| HIDAPI off | 42 s |
| DirectInput off | 2 s |

- **Why not in the background?** SDL 3.4 allows its gamepad part to be started only on the main thread. SDL also holds a lock during the whole search, and reading events needs the same lock. On another thread the window would open and then freeze just as long.
- **It helps during the game too.** SDL searches again when a device is plugged in or unplugged, also on the main thread. Without DirectInput, that search cannot hang there either.
- **What is lost:** gamepads that neither XInput nor HIDAPI knows. These are mostly old or uncommon ones. SDL's HIDAPI knows PlayStation, Nintendo Switch, Stadia, Steam and some 8BitDo gamepads, among others, and XInput finds Xbox gamepads and all that act like one.
- **A way back.** SDL prefers an environment variable to what a program sets, so `SDL_JOYSTICK_DIRECTINPUT=1` turns it on again.
- **Tests** put a DirectInput of their own in its place, inside the test program only, which is slow on purpose. They show that SDL would wait for it, that a window never asks it, and that a gamepad plugged in later works.
- **Measured:** with this slow DirectInput set to 40 seconds, Marble Run opened its window, ran for half a second and closed in 42.3 seconds before the change and in 2.3 after it. When nothing hangs, it takes just under 3 seconds before and after. The PC had restarted by then, so the change has not been tried while the real DirectInput hangs.

#### Why SDL makes no list of keyboards and mice

On 2026-12-26, a closed game went on in the background for about 17 seconds. When its video part starts on Windows, SDL lists all keyboards and mice on a thread of its own, and asks each one for its maker and its name. When the video part stops, SDL waits for that thread. One mouse on csb's PC, a Corsair Scimitar RGB Elite, answered neither question, and Windows gave up only after 5 seconds. Windows sees it as a mouse and as a keyboard, so this made four times 5 seconds, counted from the start of the game.

`PlatformSession` now turns the list off with the setting `SDL_WINDOWS_DETECT_DEVICE_HOTPLUG`.

| Measured on 2026-12-26 while the mouse did not answer | With the list | Without it |
|---|---|---|
| Closing Spadework's download, 4 seconds after its start | 16.1 s | 0.2 s |
| Closing Paddle Duel, run from source, 4 seconds after its start | 16.6 s | 0.2 s |
| A run of Paddle Duel without a window that saves one picture | 22.6 s | 3.5 s |

- **What is lost:** the names and the number of the keyboards and mice, which the engine never used. SDL itself uses the list only to decide whether typing text needs a keyboard on the screen. Think of this when the engine gets typing of text.
- **What still works:** keys, mouse movement and mouse buttons reached a real window just as before. The search for gamepads does not use this list.
- **SDL's documentation does not list the setting.** It is in the source of 3.4.22 and, on 2026-12-26, in the newest source too. A test starts and stops the real video part and fails when SDL lists a keyboard or mouse again, so it notices when a new version drops the setting.
- **A way back:** the environment variable `SDL_WINDOWS_DETECT_DEVICE_HOTPLUG=1` turns the list on again.


### Drawing 2D and 3D together

- **One world.** X points right, Y points up and Z points toward the viewer. Models in the common glTF format use the same directions. Sprites are flat shapes placed in this world, and each sprite sheet says how many pixels make one unit.
- **Screen space** is separate and is for text and menus. It starts at the top left with Y pointing down, and is measured in pixels. `Frame.DrawOnScreen` draws there, always on top of the whole world. The mouse and `Camera.WorldToScreen` use the same places.
- **Following** something with a camera is `FollowCamera` in `Graphics`, which step 19 moved out of the marble game. It keeps its angle, stays a little behind and says which way is up on the screen.
- **One camera type** with a flat (orthographic) or perspective view. A 2D game uses the flat view and never has to think about Z. `ViewHeight` says how much of the world is visible from bottom to top. `MinimumViewWidth`, which a game can leave out, is a width that is always visible: in a narrow window the camera then shows more height. Drawing and the mouse follow the same rule.
- **One depth buffer.** In each draw layer, the solid models are drawn first. The sprites and see-through models follow from back to front, and the depth buffer hides the parts that are behind a solid model. All sprites count as see-through, because their edges usually are.
- **Draw layers.** A higher layer always covers a lower one, whatever the positions are, so a 2D game can force the order. Sprites in the same layer with the same Z cover the ones drawn before them.
- **Graphics access** goes through SDL3's GPU interface, which uses Direct3D 12 on Windows and Metal on macOS. On Windows it needs Windows 10 or newer.
- **Shaders** are written once in HLSL and converted ahead of time for each system with SDL_shadercross. The converted files are kept in the repository, so only someone changing a shader needs the converter. The `shaders` command builds the converter and runs it, and a test fails when a shader changed but was not converted again. [DEVELOPMENT.md](DEVELOPMENT.md#change-a-shader) has the versions.
- **Drawing without a window** uses the same code and writes to an image instead of the screen. This is how an AI takes screenshots.

Step 3 proved this on Windows with the MixedScene sample. What it settled:

- **Sprites** face the positive Z direction unless a game chooses another `Facing`, which step 15 added. They turn within their own plane, around their center.
- **Batches.** Sprites that follow each other in the drawing order and use the same texture are drawn with one command. A game with many sprites should put them on few sheets.
- **Two see-through things that pass through each other** are drawn whole, one after the other, so the overlap can look wrong. A sprite passing through a solid model is right.
- **Screen and world.** `Camera.WorldToScreen` gives the pixel of a place in the world. `Camera.ScreenToWorld` gives the place under a pixel at a chosen Z, which is 0 for most 2D games. Both can answer that there is no such place.
- **PNG.** Our own reader handles every kind of color, interlacing and transparency in the PNG standard. It ignores color profiles.
- **Colors** are mixed in the same values that image files store, as most 2D programs do. Only the light itself is calculated in another way, as [Light and shadows](#light-and-shadows) explains.
- **Speed.** On csb's PC (GeForce RTX 4070), 180,000 moving see-through sprites stay above 60 pictures a second in a normal release build, and 150,000 in an exported one. Drawing makes no garbage. The processor is the limit, and most of its time goes to putting the sprites in order.
- **Not there yet:** model files, and smaller copies of textures for things that are far away. [Smooth edges](#smooth-edges) came with step 18b, and [pixel art](#pixel-art) with step 27.

### Light and shadows

Step 15 built this, and the marble game uses all of it.

**The light**

- `Frame.UseLight` takes a `Light`: one light with a direction, a color and a strength, and a softer light from everywhere with a color and a strength of its own. It works like the camera: one for the whole picture and all layers, and the last one given counts.
- A picture without a light is drawn exactly as before. The shaders and the shadow picture for light are not even made until a game uses one.
- Every mesh is lit unless `MeshInstance.IsLit` is false. Sprites, texts and everything on the screen always keep their own colors.
- `MeshVertex.Normal` says which way a surface faces, and may be left out. The engine then uses the way that each triangle faces, which gives sharp edges. Simple meshes are therefore written as before. `MeshData.CreateBall` sets it, so that a ball looks round.

**How colors are mixed**

- The light is calculated on a scale that follows the amount of real light. The shader turns the stored color into that scale, multiplies it with the light, and turns it back. In the stored values, half the light would look much too dark, and two lights together would not add up correctly.
- What is see-through is still mixed with the picture behind it in the stored values. Changing that would change every game that exists, and saved pictures must stay the same.
- A full light of 1 shows exactly the color in the file. More makes it brighter, up to white.

**Shadows**

- Before the picture, everything that throws a shadow is drawn as the light sees it, into one shadow picture of 2048 by 2048 pixels that holds only distances. A lit surface looks there whether something is nearer to the light. The edge is softened over 3 by 3 places.
- The shadow picture covers a ball around the `Target` of the camera. Its radius is `Light.ShadowDistance`, or twice the height of the view. Shadows fade out in the last tenth.
- **They are steady while the camera moves**, because the size of the area never changes, its directions follow only from the light, and it moves only by whole pixels of the shadow picture. A test moves the camera and compares.
- Something between the light and the area throws its shadow into it, also from farther away.
- **Layers make no difference for shadows.** A layer decides only what covers what on the screen. A thing in a higher layer still has its place in the world, so its shadow falls where it should.
- Solid lit meshes and upright sprites throw shadows, and every lit mesh shows them. Unlit and see-through meshes, other sprites and texts throw none.

**Sprites that turn**

- `Sprite.Facing` is `Front` as always, `Camera` for one that always shows its whole picture, or `Upright` for one that stands and turns only around the vertical axis. All of them turn with the direction of the camera and not with their place, so a row of trees stays in line.
- **Order.** They are see-through things like all sprites, so they go from back to front after the solid models of their layer. The distance is measured along the middle of the view to the plane of the sprite. That is exact between sprites with the same facing. Between different facings, and for things very close to each other, it can be wrong.
- **Light.** They are not lit, because a flat picture has its light painted on already, and a tree would turn dark whenever the camera turned.
- **Shadow.** An upright sprite stands broadside to the light when the shadow is drawn, so its shadow has the shape of the picture and does not change when the camera turns. Pixels that are less than half visible throw none. Light from straight above gives it no shadow. The other two kinds throw none, because their shadow would turn or be a line.

**Freeing**

- `Texture` and `Mesh` have `Dispose` and `IsFreed`. Drawing a freed one, or freeing one that is already on the picture, is an `ObjectDisposedException` that says what to do. It is found without a graphics card too, so `run` and tests notice it.

**What it costs** on csb's PC (GeForce RTX 4070, optimized build, without a window, so the screen does not limit it):

| | Before | After |
|---|---|---|
| Marble game at 1280 by 720 | About 20,000 pictures a second | About 16,000 |
| Marble game at 2560 by 1440 | About 21,000 | About 13,600 |
| MixedScene, which uses no light | About 17,800 | About 17,500 |
| 180,000 sprites, no light | 78 | 75 |

One picture of the lit marble game takes about 0.07 milliseconds, and a screen with 60 pictures a second leaves 16.7 for it. Drawing still makes no garbage. The sprites are a little slower because each one now also says how it faces.

**What it cannot do:** lamps, more than one light, shiny surfaces, lit sprites and shadows of see-through things. Shadows far from the target of the camera are missing. The shaders are converted for Metal, but they have never drawn anything on a Mac.

### Smooth edges

Step 18b built this. A game turns it on with `"smoothEdges": true` in its `game.json`, and Marble Run does. The engine knows it before anything is drawn, so the window, the `run` command and `HeadlessGame` all show the same.

- **Four samples.** The graphics card keeps four samples for each pixel of the world and mixes them at the end, which is called 4x MSAA. Only the edges of triangles get more exact. The color of a surface is still calculated once for each pixel.
- **Off, nothing changes.** Everything is drawn straight on the picture as before, and all saved pictures are the same byte for byte.
- **Layers.** Each layer above a solid model starts a new pass. The samples are kept from pass to pass and mixed only in the last pass of the world.
- **Texts and menus on the screen are drawn after that**, straight on the finished picture with one sample. They are flat pictures without edges of shapes, so they stay exactly as sharp as without smoothing, cost nothing extra, and see-through ones cover the finished picture. A test compares every byte.
- **Colors at the edges.** With four samples, the middle of a pixel can be outside the triangle, and the shader then read the other side of the texture. A test showed it. The shaders for meshes now ask for a point that is always inside (`centroid`). With one sample that is the middle, as before.
- **The shadow picture** keeps one sample, because it is read as a texture.
- **What it does not smooth:** the outlines inside the pictures of sprites, and the edges of shadows. Where a wall covers a sprite, the line is smooth.
- **Graphics cards.** The engine asks whether the card can keep four samples for the kind of color and the kind of depth it needs. If not, the game goes on without smooth edges and writes one warning, `SHV2006`.
- **In the code,** `Canvas` starts the passes and knows about the samples, and `EdgeSmoothing` decides.

**What it costs** on csb's PC (GeForce RTX 4070, optimized build, without a window), measured in the first course after step 18:

| | Before this step | Now, turned off | Now, turned on |
|---|---|---|---|
| Marble game at 1280 by 720 | About 12,500 pictures a second | About 12,400 | About 10,600 |
| Marble game at 2560 by 1440 | About 8,100 | About 8,100 | About 4,900 |
| MixedScene at 1280 by 720 | About 18,200 | About 18,000 | Not measured |

At 2560 by 1440 one picture takes about 0.2 milliseconds instead of 0.12. The numbers cannot be compared with the table in [Light and shadows](#light-and-shadows), because the game has much more scenery now and the measurement was written anew. Smoothing makes no garbage. It needs about 32 more bytes of the card's memory for each pixel of the picture, and more while several pictures are being drawn at once. It has not been tried on a weak graphics card, or on a Mac.

### Pixel art

Step 27 built this. A game turns it on with `"pixelArt": { "pixelsPerUnit": 32 }` in its `game.json`, and Spadework does. The number says how many pixels of the pictures make one unit of the world. As with smooth edges, the window, the `run` command and `HeadlessGame` all show the same.

**The decision: the world is drawn straight at the size of the window, and everything in it is moved to whole pixels.** Every pixel of the art covers 1, 2, 3 or more pixels of the window, the same number everywhere.

The usual other way is to draw a small picture of 640 by 360 pixels first and to enlarge it. It was not chosen, for three reasons:

- **Movement is smoother.** In a small picture, everything moves in steps of one pixel of the art, which are 3 pixels of the window at 1920 by 1080. Ours moves in steps of one pixel of the window.
- **Nothing else changes.** Layers, 3D shapes, light and smooth edges work as before, and no second picture has to be drawn and copied.
- **Texts in the world stay sharp too.** Only the pictures are coarse.

The price is that a turned sprite has slanted edges as fine as the window, instead of coarse ones as on an old console.

**What is moved to whole pixels**

- **The view.** The lower left corner of what the camera shows is rounded to a pixel of the window. `ScreenToWorld` and `WorldToScreen` calculate with this rounded view, so they fit the picture.
- **Straight sprites with a `Pixelated` picture.** Their place is rounded as it was wished on the picture, before the view was rounded. So a character that moves together with the camera does not tremble, and two tiles that touch still touch. Turned sprites, smooth pictures, texts and 3D shapes stay where they are.
- **Never exactly in the middle.** A place that is half a pixel off could be rounded to either side, and a tiny error would then open a gap between two tiles. So the view is moved by less than a visible amount, to a place where this cannot happen.

**Windows of other sizes and shapes**

- **They show more of the world, and there are no bars.** `ViewHeight` and `MinimumViewWidth` say what the game wishes to show. The art is enlarged by the largest whole number at which this fits, and the rest of the window shows more of the level.
- **Up to a tenth of the wished view may be missing.** The title bar makes a maximized window a little lower than the display. At 1920 by 1009, the art would otherwise be enlarged 2 times instead of 3, and look much smaller than on the whole display.
- **The art is never made smaller.** A window with fewer pixels than the wished view shows less of the world.
- A game asks `Camera.GetViewSize` how much is visible, for example to stop at the edges of a level.

| Window | Enlarged | Pixels of the art in view, when 640 by 360 are wished |
|---|---|---|
| 1280 by 720 | 2 times | 640 by 360 |
| 1920 by 1009, maximized | 3 times | 640 by 336 |
| 2560 by 1080 | 3 times | 853 by 360 |
| 2560 by 1440 | 4 times | 640 by 360 |
| 1000 by 1000 | 1 time | 1000 by 1000 |

The last one shows the weak side: a window that is not wide enough for 2 times shows the art at its own size, which is small.

**Off, nothing changes.** Nine games were drawn before and after in two window sizes, and all 54 pictures were the same byte for byte. It works only with the flat camera that is not turned. With another camera, the game is drawn as without it.

**In the code,** `PixelArtGrid` chooses the enlargement and rounds, `CameraPose` uses it for the view, and `SpriteBuffer` for the sprites.

**What it costs** on csb's PC (GeForce RTX 4070, optimized build, without a window), measured in Spadework's long level while she runs and jumps, with up to 258 sprites in the picture:

| Picture | Pictures a second | One picture |
|---|---|---|
| 1280 by 720 | About 8,000 | 0.12 to 0.13 milliseconds |
| 1920 by 1080 | About 7,500 | 0.13 milliseconds |
| 2560 by 1440 | About 7,500 | 0.13 milliseconds |

A screen with 60 pictures a second leaves 16.7 milliseconds. Drawing makes no garbage once the lists have grown large enough. The size hardly matters, because the processor is the limit. Spadework was not measured without pixel art, so the table does not say what the rounding alone costs. It has not been tried on a weak graphics card, or on a Mac.

### Data outside the engine

Each game has a `data/` folder next to its project. During development the game reads it directly, so changing a file and restarting is enough. An exported game reads the same files from a pack inside the program. The starting file is `data/game.json`:

```json
{
  "$schema": "../../../../schemas/game.schema.json",
  "formatVersion": 1,
  "id": "breakout",
  "title": "Breakout",
  "publisher": "Shovelchick",
  "version": "0.1.0",
  "window": { "width": 1280, "height": 720 },
  "stepsPerSecond": 60
}
```

- **Everything a person might tune.** Sizes, positions, speeds, timings, colors and counts are in data files, also for things that are only drawn. A number stays in the code only when it is part of how the code works. csb decided this after playing Breakout.
- **Strict.** An unknown name, a missing value or a wrong type is an error that gives the file, the line, what was expected and how to fix it. Nothing is silently replaced with a default. A value can be left out only when its C# type can be null.
- **Described.** Each kind of file has a JSON schema generated from the C# type that reads it, so the description cannot drift from the code. Editors and AI models can both use it.
- **Versioned.** Each file has a `formatVersion`, so a later engine can recognize an older file.
- **Checked.** `check` reads all of a game's data and lists every problem at once, without starting the game.
- **Small files.** One file per level, item or character, in clearly named folders, instead of one huge settings file.
- **Exact names.** File names are lowercase, and the wrong case is an error on every system, so a game cannot work on Windows and fail elsewhere.

JSON is read with .NET's source-generated reader, because exported games cannot use the reflection-based one.

Player settings, high scores and saves go in the player's own folder: `%APPDATA%` on Windows and `~/Library/Application Support` on macOS, in folders named after the publisher and the game's `id`. They never go next to the game.

Step 4 built this. What it settled:

- **One checker.** A game and the `check` command use the same code. `check` does not know a game's C# types, so it reads the schema that each file names in `$schema`. Every JSON file in a data folder therefore needs a `$schema`. Rules that no schema can express, such as "each level has at least one brick", belong in the game's own tests.
- **A new kind of file** is a C# record whose properties have a `[DataValue]` description, plus one `DataFormat`. [DEVELOPMENT.md](DEVELOPMENT.md#add-a-kind-of-data-file) shows how.
- **Schemas** are in `schemas/` for the engine and in a `schemas/` folder next to each game's `data/`. A test fails when one is out of date, and gives the command that updates it.
- **References.** A value can be the name of another data file. A name with no file behind it is an error on the line that has it.
- **Pictures and sounds.** `check` also reads every PNG and WAV file completely.
- **Broken JSON.** When a file is not JSON at all, only its first mistake is listed, because everything after it would be a guess. The other files are still checked.
- **Packs** have a checksum for the index and one for each file, so any damage is noticed. Only the index stays in memory, and a file is read when the game asks for it.
- **Saves** are written next to the old file, which is then replaced in one step. A save that cannot be read is kept with `.unreadable` after its name when a new one is written.
- **Colors** are text such as `"#2b2b2b"`, or `"#2b2b2b80"` for one that is half see-through. Step 5 added them.
- **Not there yet:** listing or deleting player files, and reading a very large file in parts.

### Exporting a game

Exporting turns a game into its own program with its own name, icon and version. The player never sees the engine's name unless the game shows it.

1. `check` runs, and any data problem stops the export.
2. The `data/` folder becomes one pack file, with an index that lets the game read any entry in place.
3. The game is compiled to native code with .NET's Native AOT, with SDL3 built in as a static library.
4. The pack is embedded in the program during the build. On Windows the result is one `.exe`, and on macOS the program is inside the `.app`, which players see as one item.
5. A game is moved into `games/<Name>/release/`, as `<Name>.zip` for Windows and `<Name>-macOS.zip` for a Mac. A game outside the repository gets a `release/` in its own folder.

The Windows version is built on Windows and the Mac version on a Mac, because Native AOT does not build one from the other. The development commands are left out of exported games.

Step 2 proved part 3 on Windows with the Window sample. Building SDL3 in works, so the fallback of an `.exe` plus `SDL3.dll` is not needed there. GitHub's Mac has built and signed the Mac version of the sample, but nobody has started it on a real Mac yet. What step 2 settled:

- The command is `dotnet run --project tools/Shvlchck.Cli -- export <program folder>`, and the result went in `artifacts/export/` until the games got their `release/` folders. Step 4 added parts 1, 2 and 4.
- `dotnet publish` alone would leave the data out, so the build refuses it and names the export command.
- A program can be exported when its folder imports `build/Shvlchck.Game.props` and `build/Shvlchck.Game.targets`, the way `games/` does.
- The export stops if the build makes any other file that the program may need, so a second file can never be forgotten.
- Exported Windows programs open no console window.
- On a Mac, the oldest supported version is macOS 14, the same as .NET 11. SDL3, the program and the `.app` all say so.

Step 8 did the rest with Breakout. What it settled, and [Exporting.md](../man/Exporting.md) explains it for people who make games:

- **`game.json` names the game.** The file, its properties and its icon come from `title`, `publisher`, `version` and `icon`, read from the pack that goes into the program. The icon is one PNG of 1024 by 1024 pixels, and the export makes the Windows and Mac formats from it.
- **Development options are gone.** A switch that the export sets removes their code while compiling. An exported game ignores all arguments. Since step 25, `GameStart.IsExported` tells a game the same, so that it can turn off keys that only help while making it.
- **A problem shows a message.** It says what the player can do and has the error text for the people who made the game. It needs neither a window nor a graphics card.
- **Licenses.** The export puts the licenses of the engine, SDL3 and .NET into the program. `GameWindow.ShowLicenses` opens them in the player's text program, because they are too long for a game's own screen. Every game has to offer this itself.
- **Not there yet:** a warning when a game never offers its licenses, and signing with a certificate. The program also has the paths of the folders it was built in.

A very large game may need its pack as a separate file.

### AI first

No AI model has seen this engine before, so these are core features:

- **One way to do each thing**, with small and predictable names, so that a model does not have to guess.
- **Errors that say how to fix the problem**, not only what went wrong.
- **Runs that check themselves.** One command runs a game without a window for a set number of steps with recorded input, then saves screenshots and the game's state as JSON.
- **A guide for AI** at `docs/man/AI-Guide.md`. It is short enough to read in one go, and every example in it is built by the tests.
- **A real test.** In step 9, a model that knows only the guide has to build a small game.

Step 7 built this. What it settled:

- **The `run` command** builds a game, starts it as a separate program with `--headless` and shows what it says. A game that crashes completely can therefore still be reported. The exit code tells a mistake in the data (1) from wrong options (2), a mistake in the game's code (3) and one that keeps it from building (4).
- **A step that takes longer than 30 seconds** ends the run, because it is most likely an endless loop.
- **`state.json`** holds the seed, the number of steps and what the game reported at the end and at each screenshot, and every sound that started. Two equal runs give the same file, byte for byte, so it has no times or dates in it.
- **Runs, recordings and tests** start like a new player. They keep the player's files in memory, so they never read or change the real ones.
- **`HeadlessGame`** plays the real game in a test, in the same way as the run command. A graphics card is needed only for screenshots.
- **Sounds can be checked without hearing them.** Since step 12, `HeadlessGame.PlayedSounds` and the list `sounds` in `state.json` have the step, file, volume, pan and pitch of every effect and all music that started. The volume leaves out the player's own settings. Music that a game asks for in every step is listed only when it starts. Nothing is collected while a person plays.
- **The `new` command** copies `games/Starter` and its tests, and changes the names. Starter is built and tested like everything else, so a new game cannot be out of date.
- **A prompt for people** is at `docs/man/New-Game-Prompt.md` since step 38b. A person fills in five lines and gives it to any AI model, which makes the game in a folder of its own.
- **The guide's examples** are parts of files that the tests build, and a test compares them word for word.

### Sound and text

Our own mixer combines sounds, and SDL3 sends the result to the speakers. WAV comes first, because Breakout needs only short sounds. Compressed music waits for a game that needs it.

Text uses fonts stored as an image plus a JSON file. Reading TTF files directly waits for a game with a lot of text.

Step 6 built both. What it settled for sound:

- **`SoundMixer`** plays effects and one piece of music, which repeats. Each effect has a volume, a left-right position and a pitch. Effects and music also have a volume of their own, for the player's settings.
- **`SoundEntry`** is the data record for a sound file with its volume, which any game can use in its own files. Choosing which sound to play stays in the game.
- **Up to 64 effects** play at once. One more takes the place of an older one, so a game never has to count them.
- **Loud moments** are squeezed instead of cut off, so many sounds at once do not crackle.
- **WAV files** can be mono or stereo with 8, 16, 24 or 32 bits, at any common speed. The mixer works at 48,000 samples a second.
- **No sound device** is not an error. The game writes one warning to the console and goes on in silence. Tests and screenshots use the mixer without a device.
- **Not there yet:** compressed files, fading from one piece of music to another, and stopping one effect early that does not repeat.

Step 18 added sounds that go on:

- **`SoundMixer.PlayLoop`** repeats a sound until the game stops it, and gives a `SoundLoop`. Its volume, place and pitch can be set in every step. Each glides to its new value within a sixtieth of a second, and stopping fades out, so nothing clicks. After its end the object does nothing, so a late call is harmless.
- **Loops have their own 32 places,** so many short effects never push out a rolling sound. One loop too many is an error, because a game that starts so many has forgotten to stop them.
- **Tests and `state.json` say when a loop stopped,** as `StoppedStep` and `stoppedStep`. The volume, place and pitch listed are those at its start. A game reports later values itself, as Marble Run does with `rollingSound`.
- **The `sounds` command** makes WAV files from descriptions in the game's `src/sounds`. A sound is a few tones or noise, each with a start, a length, fades and a pitch that can move, or notes. That was enough for a short tune too, so no other code makes sounds. It is no music program.

Step 20 added loop points:

- **The file says what repeats,** in its `smpl` chunk, which many music programs write. `PlayMusic` plays from the start of the file, and repeats only the loop. `PlayLoop` does the same, because both use the same code. `PlayEffect` plays the whole file once. Without loop points, everything repeats as before.
- **The end in the file belongs to the loop.** The Soundtrack Editor writes it that way, and the engine reads it that way. Between two samples, the last one of the loop blends into its first one, so a file with another speed has no gap either.
- **Only the first loop counts.** The number of repeats in the file is ignored, because the game decides when music ends.
- **Impossible loop points are an error,** which the `check` command also finds: outside the file, an end before the start, a damaged description, or a loop that is also played backward.
- **Games, tests and `state.json` got nothing new.** Music starts and stops as before, and no game needs to know where it repeats.

Step 22 added music that is made while it plays. [What step 22 settled](#what-step-22-settled) says how it passes the mixer.

And for text:

- **`Text`** has a font, words, a position, a line height and a color, and can be wrapped and aligned. The same type is drawn on the screen or in the world, and `Measure` says how large it is.
- **A missing character** is an error that names it, because an empty box would go unnoticed. `Font.CanDraw` asks first.
- **Characters are drawn as sprites,** so text needs no shader of its own. One font picture serves all sizes and gets softer when it is much larger than it was made.
- **Not there yet:** letters that move closer together in pairs, several colors in one text, outlines, and languages that join letters or are written from right to left.

### Menus

Step 17 moved the menus from Breakout into the engine, when Marble Run needed them too.

**They are a library of their own, `Shvlchck.Menus`.** Menus need input and data from `Core`, and text and pictures from `Graphics`. They could have been a part of `Graphics` or `Engine`, but then every game would have them, and Paddle Duel shows that a game can do without. A game adds one line to its project. The library does not know `Engine`, `Audio` or the window, so the game applies the settings to them itself, in three lines.

- **`Menu`** knows which line is selected. `Step` takes a `MenuInput` and answers what the player chose. It draws nothing, so tests need no graphics card.
- **A line has an action or a setting.** An action is a value of an enum that each game makes for itself, so `check` finds a misspelled one. A setting is one of the engine's: two volumes and full screen. The menu shows, changes and saves it without code of the game.
- **Texts, places, sizes and colors** are in each game's `data/menus.json`, as `MenuScreen` and `MenuStyle`. Places are in a screen of a size that the game chooses, and `MenuPainter` fits it into every window.
- **Which screen comes next stays in the game.** After the menus and settings had moved, what Breakout's `GameFlow` had in common with other games was one `switch` and the memory of where the settings were opened from. A class for that would be harder to understand than the code it saves.
- **Settings** are in `PlayerSettings`, and `SettingsKeeper` keeps them for the player. A game ships those of a new player in `data/settings.json`. All games share `schemas/settings.schema.json`. Volumes go from 0 to 100, and their loudness is the square of that, so that a slider sounds even.
- **`SafePlayerFiles` is in `Core`,** because a game without menus needs it too. A damaged file or a full disk gives a warning, and the game goes on.
- **Not there yet:** columns, pages, scrolling, text fields and settings of a game's own.

### Physics

Step 19 moved the physics of the marble game into the engine, as the library `Shvlchck.Physics`. [What step 13 settled](#what-step-13-settled) and [What step 14 settled](#what-step-14-settled) say how it works and what it cannot do, and [What step 19 settled](#what-step-19-settled) what changed with the move. [The guide](../man/AI-Guide.md#physics) has examples, and [a specialist file](../../.github/agents/SHVLCHCK-Physics.agent.md) has the rules for changing it.

| Type | What it is for |
|---|---|
| `PhysicsWorld` | Holds everything, and moves it by one step |
| `Ball` | A ball: where it is, how it moves, what pushes it and what it touches |
| `Surface` | Triangles that balls touch. A bumper is a surface with a `KickSpeed` |
| `SurfaceBuilder` | Makes a `Surface` from triangles, and finds out which edges are only seams |
| `SurfaceMaterial` | Friction, rolling resistance and bounciness, which can be read from a data file |
| `MovingSurface` | A surface that the game moves, such as a platform |
| `Area` | A box that notices balls and pushes nothing |
| `AreaEvent` | A ball that entered or left an area in the last step |
| `Contact` | A push that a ball got in the last step: where, how strong and from what |

***

## What the first two games taught us

Step 11 compared Breakout and Paddle Duel, which is in `games/Pong`. The rule for moving code is unchanged: a feature moves when a second game needs it. The two games have less in common than this plan expected, because Paddle Duel needed no menus, settings, saved files or mouse.

### Code that another game would reuse

| Code | Decision | Reason |
|---|---|---|
| Showing a whole field in a window of any shape | Step 12 | Both games have the same calculation. Breakout's mouse control needs it too |
| `PicturePart`, the data for a rectangle in a picture | Step 12 | Breakout, Paddle Duel, Starter and Space Rocks have the same copy |
| The data for a sound file with its volume | Step 12 | Both games have it under different names |
| Breakout's menus: choosing, mouse, sliders, places and drawing | Step 17 | Paddle Duel has only fixed screens with one key for each action. The marble game is the second game that needs real menus |
| Settings for volume and full screen, and turning a volume into loudness | Step 17 | Only Breakout has them. They belong to the menus |
| Reading and writing the player's files without ever stopping the game | Step 17 | Breakout and Starter have it in different forms, and the marble game will show which one fits |
| Following something with the camera, and 3D physics | Step 19 | They did not exist yet, and the marble game had to prove them first |
| Collisions of a ball in 2D | Stays | The two are different: Breakout checks a moving point against boxes, and Paddle Duel only checks when the ball passes a paddle. The marble game needs neither. A third 2D game would decide it |
| Choosing which sound to play, and drawing one part of a picture | Stays | A few lines, and each game wants something else |
| High scores, levels, rules, the computer player and the order of the screens | Stays | They are the game itself |

Step 19 moved the camera and the physics on 2026-12-24, and [Physics](#physics) says how. Step 17 moved the three before them on the same day, and [Menus](#menus) says how. Starter now uses the shared way to read and write files. Space Rocks, which kept its own copy, was removed on 2026-12-24. Step 12 moved the first three on 2026-12-24. They are now `Camera.MinimumViewWidth`, `PicturePart` in `Shvlchck.Graphics` and `SoundEntry` in `Shvlchck.Audio`.

### Problems found while building Paddle Duel

The numbers are those in [Engine feedback](Engine-Feedback.md).

| # | Problem | Decision | Reason |
|---|---|---|---|
| 1 | Sound cannot be checked | Fix now, step 12 | AI models write the games and cannot hear them. Step 18 depends on it |
| 6 | One test run for each changed schema | Fix now, step 12 | Small, and every new kind of data file meets it |
| 8 | Each game fits its field into the window | Fix now, step 12 | The same as the first line of the table above |
| 9 | A comment above the wrong test | Fix now, step 12 | `new` copies the mistake into every game |
| 10 | A gamepad test failed once | Look for the cause now, step 12 | A test that fails by chance teaches people to ignore failures |
| 2 | No help with making sounds and pictures | Fix later, step 18 | The marble game needs about ten sounds, which shows what a command has to do. Pictures can wait for a game that needs more of them |
| 7 | The game that `new` copies is a whole other game | Fix later, after step 17 | It should show the engine's menus, which do not exist before that. No new game is made between steps 13 and 19 |
| 3 | A run cannot react to the game | Leave | A test can already look at the game and play one step at a time, with a strength for each direction. That is enough for the automatic player of step 16. A second way to do it would be one too many |
| 4 | The guide left things out | Leave | The guide is corrected. Its readers can find the comments in the XML files |
| 5 | A game cannot add its own checks to `check` | Leave | `check` reads schemas and does not run the game's code. The game's tests find these mistakes. A game that lets players make levels would change this |

Step 12 fixed the first five. A real gamepad on the PC can change what the engine's gamepad tests read, which most likely caused problem 10, so those tests now see only their own pretend gamepads.

### What was wrong in this plan

- **Menus** were said to be needed by both games and to move in step 12. Only Breakout has real ones, so they move in step 17.
- **Rolling a marble** was one step with the physics, all moving pieces, the camera and the whole course format. It is now steps 13 and 14, so csb can judge the rolling before anything else depends on it.
- **Finishing the game** was one step with menus, a change to the mixer, all sounds and all art. It is now steps 17 and 18.
- **Missing parts** were not mentioned. The engine has no ball shape, and its meshes do not say which way a surface faces, which light needs. Steps 13 and 15 now say so.
- **Comparing Windows and Mac** was left to a workflow whose two jobs cannot see each other's results. Step 13 added a job that could. It was removed with GitHub's Mac job on 2026-12-24.
- **"Every example in the guide is tested"** was not the whole truth. The tests did not notice that its example name, `SpaceRocks`, had become a real game, so the first command failed. The guide now uses `StarCatch`, and step 12 adds the test.

The steps after 13 have new numbers. The old steps 14, 15, 16 and 17 are now 15, 16, 17 with 18, and 19.

***

## The marble game

csb chose this game on 2026-12-23. It comes after Breakout and Pong, and steps 13 to 19 build it, with a small step 18b that csb asked for on 2026-12-24. Its main technology is physics, which counts as proven when csb says that the rolling feels good, and the tests of steps 13 and 14 pass. The project is called `MarbleRun` and the game Marble Run. That was a working name at first, and csb kept it on 2026-12-24.

The player rolls a marble to the finish before time runs out.

| Part | Plan |
|---|---|
| Courses | Three short ones, each finished in about a minute by a good player: one to learn, one with moving pieces, one hard |
| Falling off | The marble returns to the last checkpoint, and the clock keeps running |
| Obstacles | Slopes, gaps, walls, bumpers, moving platforms, and loose marbles that can be pushed |
| Controls | Push the marble with the keyboard or a gamepad stick. Up on the stick is always up on the screen |
| View | Slanted from above. The camera follows the marble but does not turn |
| Look | 3D courses with light and shadows, and 2D sprites for scenery and effects |
| Kept for the player | Best time for each course, and settings |
| Data | Each course is one JSON file with a grid of heights and slopes that is readable in a text editor. Every speed, size, color and time is in data files too |

**Not in this game:** a course editor, several players, stacked boxes, joints, vehicles, 3D model files, animated sprites and tile maps.

### What the engine gains from it

| Addition | Where it is built | Step |
|---|---|---|
| Menus with keyboard, mouse and gamepad, and settings | Moved from Breakout into the engine | 17, done |
| A ready-made ball shape, `MeshData.CreateBall` | In the engine | 13, done |
| Physics: rolling, slopes, walls, bouncing, moving platforms, marbles hitting each other, and areas that notice what enters them | In the game first, then its own library, `Shvlchck.Physics` | 13, 14 and 19, done |
| Light from one direction, with shadows | In the engine, because games cannot add shaders | 15, done |
| Sprites that face the camera | In the engine | 15, done |
| Freeing textures and meshes before the game ends | In the engine | 15, done |
| A camera that follows something smoothly | In the game first, then the engine | 13 and 19, done |
| Sounds that go on, change while they play, and stop | In the engine's mixer | 18, done |
| Making simple sounds from a description in JSON | In the engine's tools | 18, done |
| Smooth edges of 3D shapes | In the engine | 18b, done |

The course format and the code that turns a course into a 3D shape stay in the game until a second game needs them.

### What the reference projects teach us

These ideas come from the documentation and the most relevant source files of each project, not from all of their code. We write our own version, as always.

| Project | What it is | What we take from it |
|---|---|---|
| Box3D (C, MIT) | A new 3D physics engine by the author of Box2D | The main reference. How to treat the seams of a surface, tests that find ghost collisions, slowing down by rolling as a value of its own, bounces that cannot add energy, and the same results on Windows and Mac |
| Jolt Physics (C++, MIT) | The physics of Horizon Forbidden West and Death Stranding 2 | Marking in advance which edges are real and which are only seams. Its clearly written limits, listed below |
| ReactPhysics3D (C++, zlib) | A smaller, simpler engine | An easy first read about how contacts are solved. It cannot stop fast objects from passing through thin walls, so it is no example for that |
| jitterphysics2 (C#, MIT) | A 3D physics engine in our own language | How the same ideas look in C# |

This changed four things in step 13, and all four are built:

1. **The whole floor of a course is one connected surface.** Jolt's method fails when neighboring tiles are separate objects or their corners do not meet.
2. **Fast marbles are handled with several small moves per step.** Jolt stops a fast object where it hits and loses the rest of the step. On a rolling marble that could show as a stutter.
3. **Rolling resistance is a value of its own**, next to friction. It decides how soon a marble comes to rest.
4. **The physics aims for the same result on Windows and Mac.** Box3D and Jolt both manage it. We try it because it is cheap now and hard to add later, but we do not promise it until a comparison with a Mac has shown it. GitHub's Mac job and the comparison with it were removed on 2026-12-24. Until there is a [long-term answer](../ROADMAP.md#to-revisit), run the tests on both and compare the [recorded runs](DEVELOPMENT.md#automatic-builds).

Box3D also moves things with a belt by giving a surface a speed. That would be a small addition, but conveyor belts are not in the plan unless csb wants them.

### What step 13 settled

**How the physics works**

- It knows balls and surfaces made of triangles, and nothing else. A step is cut into at least four small moves, and into more for a fast ball, so that no move is longer than an eighth of the radius. All balls make their small moves together.
- A place on a surface pushes a ball only if nothing beside it is nearer to the ball. This one rule covers floors, seams, crests, valleys, walls and cliffs. Edges that bend by less than 0.006 degrees count as seams and are left out.
- A ball may come closer in a move until it just touches, so it never gets inside a surface and loses no time. After every move the ball has at most the energy it had before, plus what gravity and the push gave it on its way.
- A slope holds a resting marble as long as it rises less than the rolling resistance: with 0.05, up to 5 units over a distance of 100.
- Numbers inside the physics have double precision. A step on the test course takes about 0.004 milliseconds of the 16.7 that it has.

**What it needs from a course**

- Everything the marble rolls across is one `Surface`. Triangles are connected where their corners have exactly the same numbers, and an edge must not end in the middle of another one. `CourseShapeBuilder` takes care of that for tiles and walls, also where two slopes cross, and a test looks for holes in 300 random courses.
- Triangles push only from their front.

**Whether .NET calculates the same on Windows and Mac**

- The source of .NET 11 rounds after every single addition and multiplication on both kinds of processors, unless code asks for both in one operation. On csb's PC the machine code confirms it. On a Mac nobody has looked yet.
- Some methods may give another last digit on another processor: `float.Lerp`, `Vector3.Transform`, `Vector3.Reflect` and the multiplication of two `Quaternion` values. Others, such as `Vector3.Dot`, do not today, but nothing promises it. The physics therefore has its own small types, `PreciseVector` and `PreciseRotation`. The only function it takes from the system is the square root, which is always rounded exactly.
- Sine and cosine come from the operating system. The physics uses neither, and a test keeps it that way. The direction of a push needs them once, when the game starts, to find where up on the screen is. The result is rounded to fewer digits.

### What step 14 settled

**Moving surfaces**

- A `MovingSurface` is a `Surface` with a place. It moves without turning. The game says in each step where it goes, and it never leaves that way. Several platforms, and the ground, do not notice each other.
- **Lying still on a platform is on purpose not real.** A real marble on a platform that starts to move would roll backward and keep only 2/7 of the movement. Here a platform that changes its speed takes the marble along, so one at rest keeps its place, and one that rolls goes on as if the platform stood still. The friction limits this: with the current data, a platform can change its speed by 20 units per second in one second before a marble slides. Two tiles in a little over one second are fine. On a surface without friction, nothing is taken along.
- **A platform waits instead of crushing a marble.** When a marble has no way out, for example between a platform and a wall, the platform stands still until the way is free. `MovedShare` says how much of its way it made, and the platform's timetable waits by the same share, so it does not hurry afterwards. It also waits when the squeeze would shoot the marble away faster than a hit could.
- An edge of a platform that is level with the ground beside it is left out, so a marble rolls onto it without a bump.

**Balls, bumpers and areas**

- Balls that can touch each other in a small move are solved together as a group. All are made of the same stuff, so one with twice the radius is eight times as heavy. The energy of the whole group is limited like that of one ball in step 13.
- A bumper is a surface with a kick: a ball that hits it leaves with at least this speed. A ball that only lies beside it is left alone.
- An `Area` is a box that notices the center of a ball. It looks at the whole way of each small move, so it also reports a ball that flies in and out again. `PhysicsWorld.AreaEvents` lists every entry and exit of the last step. Since step 16, they notice the checkpoints and the finish.
- Each contact of a ball now says what it touched, which step 18 needs for its sounds.

**The game**

- A course file can have the lists `bumpers`, `platforms` and `looseMarbles`. All three can be left out, and checkpoints and a finish can be added in the same way. Every mistake that a schema cannot find names the file, the piece and what to do.
- When the marble falls, only the marble returns, and everything else goes on. The restart key puts everything back. A loose marble that falls returns to its own place as soon as that is free.
- On a platform, the push of the player is measured against the platform's own speed, so steering feels the same as on the ground.

**What it costs:** a step on the test course with three marbles takes about 0.01 milliseconds of the 16.7 that it has, and 0.004 of that were there before. Marbles that lie in a heap cost much more: 8 in one heap take about 0.7 milliseconds.

**What the physics cannot do**

- Only balls move freely. There are no boxes that tumble, joints or vehicles, and platforms cannot turn, tilt or swing.
- A ball can never slow a platform down or push it. It can only make it wait.
- Platforms move right through the ground and through each other. A course is checked only at the points of a path, not between them.
- A platform that starts or stops too suddenly leaves its marbles behind.
- A marble that bounces to and fro between a wall and a platform that comes closer gets faster with each bounce. That is real, and ends at the speed of the platform divided by 1 minus the bounciness.
- A large heap of balls never comes to rest completely. 8 of them still crept by about 0.0001 units per second, which nobody can see.
- Areas are boxes that stand straight, and they notice the center of a ball and not its rim.

### What step 15 settled

[Light and shadows](#light-and-shadows) describes the engine's part. In the game:

- `look.json` has the light: where it is, its color and strength, the softer light, and how far shadows are drawn. `CourseMesh` gives every part its plain color and no longer darkens anything.
- A course file can have the list `scenery`. Each entry has a flat tile and a kind, and `look.json` describes the kinds: the part of the picture, the height and the facing. Scenery stops nothing. The test course has four trees and two stars.
- **A shadow needs ground below it.** The marble's shadow shows well how high it is and where it lands. The platform of the test course moves only over a gap, where nothing is below, so its shadow is not visible and cannot show where it will be. Ground a few units below a gap would catch it.

### What step 16 settled

**The rules**

- `CourseAttempt` adds the clock, the checkpoints and the finish to the marble and its course. `CourseSeries` puts the courses in order, and `ScreenText` says what the screen reads. None of them knows keys, the camera or drawing.
- The clock starts with the first push, so a player can look at the course first.
- Only a checkpoint that is farther on counts, so rolling back never costs progress.
- After a finish, or when the time is up, the marble brakes. A finish that is reached in the last step counts.
- The next course starts after 4 seconds, or at once with the `continue` action. After the last one, `continue` starts over. `restart` begins the course again with all its time.

**Courses**

- Version 2 of the course format adds `name`, `seconds`, `finish`, `checkpoints` and `pitHeight`. `rules.json` lists the courses, and `hud.json` has the words, colors and sizes of the text.
- A pit is low ground in its own color. It answers what step 15 found: every platform and jump now has ground below it, so their shadows show how high they are. A marble has fallen half a unit above a pit, so it never rolls around down there.
- Scenery may stand on a checkpoint or the finish. Bumpers and loose marbles may not, because a marble returns there.
- Neither the engine nor the physics had to change.

**Proof that each course can be won**

An automatic player follows a fixed route through each course, brakes, waits for platforms and never falls. It needed 32 of 90 seconds on First Roll, 60 of 110 on Moving Ground and 54 of 120 on The Edge. That shows that each course can be won, not that it is easy or fun for a person. Only csb can tell that.

Most tests of the whole game run on a test course of their own, so tuning the real courses does not break them. Only the automatic player follows the real ones.

### What step 17 settled

[Menus](#menus) describes the engine's part. In the game:

- The screens are a title, the choice of a course, the settings, pause, and a result after a finish or a loss. `GameFlow` leads from one to the next and knows no keys, camera or drawing. `Do` and `GoBack` in it say where everything leads.
- **Every course can be chosen from the start.** Nothing has to be unlocked.
- **A result screen replaces the automatic next course** of step 16 and its `continue` action. "Next course" is the first line, so one press goes on. The marble still rolls to a stop behind the screen, which ignores buttons for half a second, so that steering chooses nothing by mistake. `secondsBeforeGoingOn` in `rules.json` is that time.
- **Everything stands still during a pause,** and is drawn at the last step instead of between the last two. Otherwise it would tremble.
- **Best times** are in `best-times.json` in the player's folder, by the name of the course's file, so a course can get another name or place in the order. Only a shorter time replaces one. A course that changes a lot keeps its old best times, because nothing notices that it changed.
- The licenses are a line in the settings, and no longer a key.
- The two recorded runs of the physics are the same in every digit as before. The recorded game through three small courses has new presses for the menus, and ends in the same place with the same time left.

### What step 18 settled

[Sound and text](#sound-and-text) describes the engine's part. In the game:

- **The rolling sound** follows the speed of the marble compared with what it touches, so it is silent on a platform that carries the marble. It gets louder and higher with speed, and stops in the air, at rest, in menus and during a pause.
- **Hits** are as loud as they are strong, and come from the side where they happened. What was touched decides the sound: ground, wall, platform, marble or bumper. Light touches make none.
- **`CourseAttempt.Events`** lists what happened in the last step, such as a fall or a checkpoint. Sounds and effects both read it, so neither has to guess from the state of the game.
- **All sounds are described in `src/sounds`,** and `data/sounds/sounds.json` says which one belongs to what and how loud it is. Tests make them again and compare.
- **Scenery** stands in the pit and on small islands, and no longer on the way or in the finish. A test looks at every tile of the way through the camera, from every place where the marble can be near it, and fails when something hides it. The pit is now a dark green forest floor instead of dark red.
- **Dust and sparks** are sprites that face the camera, with random numbers of their own. A test plays the same input with and without them, and the marble ends in exactly the same place. They stay in the game until a second game needs particles.
- **The art is drawn by code** in `games/MarbleRun/art`, which the game does not need, and a test compares the pictures with it.
- The recorded game through three small courses still ends in the same place with the same time left.

### What step 18b settled

[Smooth edges](#smooth-edges) describes the engine's part. In the game only `game.json` changed. Trees and the edges of shadows are as before, and csb decides from enlarged pictures whether they need a step of their own.

### What step 19 settled

**The library**

- `Shvlchck.Physics` depends on `Core` only, and a game names it in its project, like the menus. Nine types are public. A game that does not name it does not carry it.
- **Names changed** for a reader who knows only the guide. `MoveTo` sounded as if a platform would travel to its goal by itself, so it is now `NextPosition`, which a game sets in every step. `Place` is now `PlaceAt`, a `Contact` has a `Position` like everything else, and a bumper has a `KickSpeed`.
- `Gravity` has to be given. A world without it would look broken, and no value fits every game.
- Wrong values are refused where they come in: numbers that are not finite, a bounciness above 1, and adding the same thing twice.
- **The camera** went to `Shvlchck.Graphics` as `FollowCamera`, because it knew nothing about the game. Its settings can be read from a data file. `UpOnScreen` and `RightOnScreen` turn the player's input into a direction in the world.
- The course format, the code that builds courses and the timetable of platforms stay in the game.

**Proof that nothing changed**

- Both recorded runs have the same digits as before, and the pictures and reports of Marble Run, Breakout and Paddle Duel are the same byte for byte.

**What a game has to know,** found while writing the examples of the guide:

- A platform that starts with a jerk slides away under its ball. The example starts and stops gently.
- `MovedShare` is easy to forget. Without it, a platform hurries after it has waited.

**The download:** `Marble Run.exe` has 13.5 MB, and its zip 7.2 MB. Its icon comes from the same art program as the scenery.

### Risks of this game

| Risk | What we do about it |
|---|---|
| Rolling does not feel good. No test can measure that | csb played step 13 and said that it looks great. csb can try the platforms, bumpers and loose marbles on the three courses, and tune them in `data/feel.json` and in the course files |
| The marble bumps on the invisible seams between flat tiles, a well-known problem in physics engines called ghost collisions | Solved in step 13 for one connected surface, and in step 14 for a platform that is level with the ground beside it |
| A fast marble passes through a thin floor or wall | Step 13 tests it from 144 directions, also at 400 units per second, which is 13 times the speed in the data. Step 14 does the same for platforms that move toward the marble |
| The physics grows into a general 3D physics engine | Only what the table above lists is built. Boxes that tumble wait for a game that needs them |
| It is hard to see how high the marble is | Its shadow shows it since step 15, but only where there is ground below |
| Courses that nobody can finish | Since step 16, an automatic player in the tests finishes each one in time |

***

## The jukebox

The third game, planned on 2026-12-25. csb agreed to it in outline, looked over steps 20 to 24 on the same day and said that the plan looks good.

It is a small program that opens the project files of the Soundtrack Editor (repository `SHVLCHCK_SNDTRKEDTR`, by csb) and plays them live, with buttons for the game states and stingers, and bars for the layers. The project is called `Jukebox`. The editor stays a program of its own. Rebuilding it with SHVLCHCK is not part of this plan.

| Part | Plan |
|---|---|
| Songs | A few that ship with it, and any project that the player drags onto the window |
| Playing | Live, from the notes in the file: intro once, then A, B, A and C again and again, with the break and the outro on request |
| States | A button for each state in the project. It brings layers in and out and can muffle the sound |
| Stingers | A button for each of the 15, over the music and in its key and tempo |
| Screen | A bar for each of the 7 layers, the state, the section, the bar and the beat |
| Sound | **Exactly as in the editor**, for the synth styles. A project in the Realistic style plays with its synth sounds, as the editor does without a SoundFont, until SoundFonts are added |

**Not in this game:** composing, choosing moods and remixes, editing, exporting, SoundFonts and packs of recorded stems. A remix or mood that was chosen in the editor is heard, because the file holds the notes that it made.

### What the engine gains from it

| Addition | Where it is built | Step |
|---|---|---|
| Music with loop points, so that an intro plays only once | `Shvlchck.Audio` | 20 |
| Music that a library makes while it plays | `Shvlchck.Audio` | 22, done |
| A new library, `Shvlchck.Music`, that reads and plays the editor's projects, only for games that ask for it | In the engine, because csb agreed that the engine plays these songs | 21 to 23, done |
| A file that is dragged onto the window | `Shvlchck.Platform`, `Shvlchck.Core` and `Shvlchck.Engine` | 24, done |

Loop points help games that play a WAV file from the editor. The jukebox itself does not need them, because it plays from the notes. They come first as csb agreed.

### Sounding exactly like the editor

csb said on 2026-12-25 that a song played with SHVLCHCK must sound exactly as it was made in the editor, that the engine may take over the editor's playing code, and that a new editor will be built with SHVLCHCK some day.

| Part of the sound | How it matches |
|---|---|
| Notes, synth voices, drums, layers, states, stingers and the equalizer | csb's own code, brought over |
| Reverb, echo and chorus | The editor's own, which csb wrote in place of those of the package `NAudio.Core`. The engine brings them over, and uses no outside package |
| The low-pass filter | csb's own code, brought over like the rest. It is written from a public formula, the Audio EQ Cookbook by Robert Bristow-Johnson, and names him |
| The engine's mixer | It bends loud peaks of everything that it mixes, and the editor has already done that to its music. Music that a library makes passes the mixer unchanged |

**The proof** is a test that compares samples with what the editor's own code made from the same project, with the same changes at the same moments and in blocks of the same size. The samples must be equal on Windows. It is not tried on a Mac. When the editor changes how it sounds, the references are made again.

**The last step to the speakers differs.** The editor turns each sample into 16 bits and cuts off the rest. The engine hands its samples to SDL as they are. The difference is far too small to hear, and tests compare before that step.

### What step 21 settled

Step 21 built `Shvlchck.Music` on 2026-12-25. Both songs that csb saved give the same samples as the editor's own code, and so did 200 random songs over all six styles with random tempos, octaves, moods, remixes, mixers and equalizers. 3,000 random moods and remixes gave the same notes, tempo and fingerprint.

- **One public type:** `Song`, with `Song.Load` and `Name`. Step 22 added the others. The mixer, notes and settings stay internal until a game needs them.
- **The engine's own checker reads the files.** It learned that files of another program name their version differently, can say `null` for a missing value and have defaults. Files of the engine and its games are checked as before.
- **Every mistake is error `SHV7001`,** with the line. It covers what the editor refuses, and a few files that the editor reads by accident, such as a note without a start.
- **What is missing is filled in as in the editor:** the break, parts, instruments, mixer settings, states and layer thresholds. The one exception is a file without stingers. The editor puts its built-in ones in, and the engine asks to open and save the song there, because every file that the editor saves with format number 5 has them.
- **`SongRenderer`** plays all layers at full volume, as the editor does in its state "boss". Step 23 adds volumes for the layers and the moving filter. Rendering takes no new memory.
- **Blocks are 64 samples,** and end early at each note, beat and section. Where a call to `Render` ends, a block ends too, so the length of each call could change the samples. Step 22 found no song where it does.
- **The `song` command** writes a WAV file with the intro and two passes of the loop. For csb's two songs, the sound and the loop points in it are the same bytes as in the file that the editor's code exports.
- **Rendering is fast.** On csb's PC, 198 seconds of music took 1.9 seconds, and 100 seconds of a fuller song took 1.6 seconds. That is about 1 to 2 percent of one processor core while it plays.
- **The tests compare a checksum for each quarter of a second** with what the editor's code made, for one small song for each style. Off Windows, or on another kind of processor, they compare only the loudness, because sines can differ there in the last bit. This was tried only on csb's PC.
- **When the editor's sound changes on purpose,** `tools/Shvlchck.SongReferences` makes the references again with a copy of the editor. Its `Program.cs` says how.

### What step 22 settled

Step 22 built the first part of the jukebox on 2026-12-25. It plays Test1, a song by csb, who agreed that it ships with the game. What the mixer gives the sound device is the same as what the editor's player renders, sample for sample, also in the exported program.

**The mixer**

- **`LiveMusic`** in `Shvlchck.Audio` is the public type for music that is made while it plays, and `SoundMixer.PlayMusic` takes it like a sound from a file. Only the engine's own libraries can make one, so its inner parts can still change. It always has its next samples ready, which also warms up the code while the game loads.
- **Alone and at full volume, its samples are not touched.** When another sound joins in, the mixer bends the sum so that it stays below the limit. The bending begins at the size of the music's own sample, or at 0.8 if that is more. So a quiet effect changes almost nothing, no sound jumps in or out, and games without such music sound as before.
- **Stopping fades out** within a hundredth of a second, and the music keeps its place. Playing the same player again goes on from there and fades in. A beginning does not fade, because that would change the samples.
- **It is made while the mixer's lock is held.** That is simple, and short enough. A game that starts an effect at that moment waits a fraction of a millisecond.

**Following the song**

- **`SongPlayer`** plays a `Song`. `Position` gives section, bar and beat as one `SongPosition`, so the three always fit together. `GetLoudness` gives how loud a `SongLayer` is. Bars and beats count from 1.
- **The position comes from the beats that the renderer has counted,** and belongs to the next sample that the sound device gets. The player renders the same slices as the editor: at most 256 samples, up to the end of a block of 512, and never across a beat.
- **The loudness is the largest sample of the last 1,024 to 1,536,** which is longer than a step at 60 steps a second, so no short drum is missed. How fast a bar falls and how quiet it can show is the game's choice, in its data.
- **Without a window or a sound device,** the engine moves the music on before each step, by exactly the time of that step. It renders the samples and throws them away, so the loudness is right too. With speakers, the position follows them, so the rules of a game must not depend on it.

**Songs in a game's data**

- **They end in `.song`,** such as `songs/test1.song`, and are the editor's file without a change. `Song.Load` refuses another ending with `SHV7002`, because `check` looks for mistakes only in files with this one. `check` lists every mistake with its line, and says how to rename a file that still has the editor's ending.

**Measured on csb's PC**

- The sound device asks for 512 samples at a time, which last 10.7 milliseconds. Making them takes 0.11 milliseconds on average for Test1 in the exported program, which is 1.1 percent of that time. 99 of 100 calls take less than 0.17, and the longest of 9,600 took 0.35. A fuller song took 0.17 on average and 0.42 at most.
- When started from the source, the average is 0.5 to 0.7 milliseconds, and the longest call was 4.
- **The length of the calls made no difference** in any song that was tried: Test1, Test2, the six reference songs, and one song at 29 tempos gave the same samples in the editor's player and in its export. The engine still follows the player's slices, and the tool for the references says so when the two ever differ.

### What step 23 settled

Step 23 made songs change with the game on 2026-12-25, and gave the jukebox a button for every change. With the same changes at the same moments, the engine gives the same samples as the editor's player.

**The names that games use**

- **`SongPlayer`** has `SetState`, `GoTo`, `End` and `PlayStinger`. `State`, `Stinger` and `HasEnded` say what is heard now, and `NextState`, `NextSection` and `NextStinger` what waits. `Song.StateNames` lists the states of a song, and `SongStinger` the 15 stingers. Data files can name stingers and sections.
- **States are names and not an enum,** because a project can have its own. A name that the song does not have is the error `SHV7003`, which lists the right ones.
- **A player that is given no state plays every layer,** as in step 22. The jukebox starts in "exploration", as the editor does.

**When a change happens**

- **States and sections wait for the next bar, and stingers for the next beat.** The editor's player can do more: at once, or with the next phrase of four bars, for which its own buttons for the sections wait. The engine has one rule for each kind until a game needs another.
- **A new request takes the place of one of the same kind.** All that waits for the same moment starts in the editor's order: the section, then the state, then the stinger. So a stinger gets the chord of the new section.
- **After the end nothing waits,** because there are no more beats. A section starts the song again. The editor ignores a section then and has to load the song anew.
- **It is timed by samples.** The player ends each slice at a beat, so a change lands on the first sample of it. A game that asks just as a beat begins gets the next one.

**Stingers**

- **They have a band of their own** with the instruments, mixer and effects of the song. So the state changes neither their layers nor their filter. The editor does the same.
- **The game's random numbers choose the version,** when the game asks. The version that was heard last is left out. Each request takes one number, whatever was played before, so the numbers after it are the same in every run. This holds in a window too, where the music follows the speakers.
- **All versions on all seven chords are written when the player is made.** That takes a few milliseconds, and playing makes no garbage.

**The jukebox**

- **It draws its buttons itself,** because the menus of the engine have one column and take over the whole screen. One class finds the button under the mouse or in the direction of a key, and another draws. If a second game wants such buttons, they can move into `Shvlchck.Menus`.
- **The buttons for the states come from the song,** and those for stingers and sections from `buttons.json`. A text that is too long for its button gets smaller. There is room for 8 states in two columns. Since step 24, a song with more has pages.

**The proof**

- `tools/Shvlchck.SongReferences` now also changes songs while the editor's player plays them. It writes what it did and a checksum for each quarter of a second. The tests do the same with `SongPlayer` and the mixer. Six songs get 20 changes each, among them states, a break, a stinger over another one and changes after the end. A seventh plays all three versions of the editor's 15 stingers.
- The samples are equal. The only difference that was ever seen is in echoes that are far too quiet to hear: where the editor gives -0, the engine's mixer gives 0. The tool writes 0 for both.

**Measured on csb's PC,** with a test program that was not exported: Test1 takes 0.10 milliseconds for each 512 samples as before, and 0.18 while stingers play all the time. The fullest reference song takes 0.26 and 0.42. The sound device gives 10.7. A song that has ended goes on being calculated in silence. After about three minutes this takes up to twice as long, because the numbers get so small that processors are slow with them. That is still little, and a game can stop the music.

### What step 24 settled

Step 24 let the jukebox open any project on 2026-12-25 and released it.

**In the engine**

- **A dragged file is input,** like a key. [Input](#input) says what a game gets, and what recordings and scripts do with it.
- **`Song.Load` takes a dropped file with any name.** Players drag anything, so it first looks at what the file is. Something else (`SHV7004`), an older project (`SHV7005`) and a newer one (`SHV7006`) have codes of their own, so a game can show words of its own for each. Damage stays `SHV7001`, and a file that cannot be read is `SHV4004`. Songs in a game's data still end in `.song` and give the same errors as before.
- **Damage never ends the game.** A test changes a song at random and expects either a song that plays or one of these errors. It was tried once with 5,000 damaged copies and runs with 200 each time.

**In the jukebox**

- **The mixer's quick change is enough.** The old song fades out within a hundredth of a second and the new one starts at once. A longer crossing would play two keys and two speeds over each other, which sounds like a mistake.
- **Each song starts anew in "exploration",** with new buttons, whatever the last one did. The same file dragged again is read again. When several files are dragged at once, the first one plays.
- **A message takes the place of the line about what waits** for ten seconds, while the song goes on. A dragged file closes the menu, which would cover the message or the name of the song.
- **States have pages.** With more than 8, the last place has a button for the next page. It is colored when a state on another page plays or waits. The arrow keys, the mouse and a gamepad reach it like any other.
- **Names from the player are changed to what the font can draw.** Accents are left out, other characters become a question mark, and a name with nothing to draw is called "State 9" or "Your file". Long names are cut, and long lines get smaller.
- **The menu is that of the engine.** It has the songs that ship with the jukebox, the volume, full screen and the licenses, and the music goes on behind it. The volume starts at 100, where a song is exactly as in the editor.
- **The icon is drawn by a program,** like the one of Marble Run, with the same two files of drawing code. If a third game wants them, they need a place of their own.

**Measured on csb's PC,** with a program that was not exported: reading Test1 and making its player takes about 20 milliseconds, and Test2 about 36. The first song after the start takes up to 280, because .NET compiles the code then. An exported program is compiled already. The game stands still for that time, and the music goes on.

**The exported program** is one `Jukebox.exe` of 10.6 MB in a zip of 4.1 MB. On csb's PC it ran alone in an empty folder and left nothing there. A test program sent its window the message that Windows sends for a dragged file, with a song of 13 states and a name in German and Chinese, a text file and csb's Test2. The two songs played, and the text file showed its message while the song went on. Nobody has dragged a file with the mouse yet, and nothing was tried on a Mac.

### What it depends on

The editor was looked at again on 2026-12-25, in version 0.9.13.0 with format number 5, after csb had rewritten it without NAudio and made the three fixes. Its libraries Core, Audio and Runtime use no outside packages, and a project holds all three versions of each stinger. Steps 21 to 24 are written for that version. Nothing is left to wait for.

### Ideas that are not in it

| Idea | Why not |
|---|---|
| Start music layers in step together | All layers are played from one place in the music, so they cannot drift apart. Recorded stems would need it |
| A music clock | The player says its bar and beat, which is what the screen needs. A clock for any music waits for a game that needs it |
| Reload a game's data while it runs | Dragging a project onto the window again loads it anew, which is enough to try a change from the editor |
| SoundFonts | A sampler is a large piece of its own. It can follow when the small version works |

***

## The platformer

The fourth game, planned on 2026-12-25. csb agreed that a small platformer comes after the jukebox, answered [five questions](#csbs-answers) about it and approved the plan on the same day. Steps 25 to 33 build it. Since step 30 it has three levels, in which its hero digs, rides platforms, jumps on creatures and collects seeds on the way to each exit. [What step 25 settled](#what-step-25-settled) is about how she moves, [What step 26 settled](#what-step-26-settled) about how she is drawn, [What step 27 settled](#what-step-27-settled) about the camera, [What step 28 settled](#what-step-28-settled) about the world around her, [What step 29 settled](#what-step-29-settled) about the rules, [What step 30 settled](#what-step-30-settled) about the levels, [What step 31 settled](#what-step-31-settled) about the menus and sounds, [What step 32 settled](#what-step-32-settled) about the music, and [What step 33 settled](#what-step-33-settled) about what moved into the engine.

The game is called **Spadework**: it means digging, and also the hard work that comes first. csb left the name to Claude and asked for a title without a subtitle. A web search on 2026-12-25 found no well-known game with it, only books and small apps. It was not a trademark search. The project is called `Spadework` too.

A woman with a shovel works her way through a few short levels, collecting seeds on the way to the exit of each.

| Part | Plan |
|---|---|
| Levels | Three, each two to four minutes for a new player: one to learn, one with moving pieces and enemies, one hard. A small test room for tuning |
| Moves | Run, jump (a longer press jumps higher) and dig |
| Digging | Some blocks are loose earth and look different. The shovel breaks only those, in front of her or below, to open a way or find a secret. They come back when the level restarts. Hard ground and rock never break |
| Ground | Flat ground, walls, slopes, ledges you can jump up through, and moving platforms |
| Danger | Spikes, pits and two or three kinds of simple enemy. Jumping on an enemy removes it. A few hits or one fall sends her back to the last checkpoint |
| To collect | Seeds, and one hidden golden egg in each level |
| Look | Pixel art with a background that scrolls more slowly. A view of 640 by 360 pixels, tiles of 32 by 32, and a hero two tiles (64 pixels) tall |
| Animation | Very fluid, which csb asked for |
| Controls | Keyboard or gamepad. The mouse works in menus |
| Kept for the player | Finished levels, most seeds and eggs found, and settings |
| Music | A song in the format of the Soundtrack Editor, which Claude wrote at csb's request. It changes when an enemy is near and when she is nearly beaten |
| Data | Each level is one JSON file with a map in rows of characters. Every speed, size, color and time is in data files |

**Not in this game:** a level editor, several players, attacks other than stomping, unlockable abilities, conversations, an inventory, a map screen, bosses, water, ladders and wall jumps. Unlockable abilities and a connected world are what would turn it into a metroidvania, later.

### The hero

csb's picture is the reference: [hero-reference.png](platformer/hero-reference.png). She has dark hair in a loose ponytail, a grey-brown work shirt with rolled-up sleeves, grey-blue cargo trousers, a wide belt with a square buckle, heavy laced boots, and a long shovel with a D-shaped grip over her shoulder.

**Original work.** The hero is from csb's picture, and the levels and the art are ours. Shovel Knight is a well-known platformer with a shovel, so digging here only changes the level. The shovel is not a weapon and not a pogo stick, and nothing of that game is looked at for art, levels or music.

### How she is animated

Pixel pictures typed by hand, one character for each pixel, would give only a few frames, and they would not match each other well. So she is built as a **puppet**:

- She is made of parts: head, ponytail, body, upper and lower arms and legs, boots and shovel.
- A pose says where the joints are. An animation is a few key poses with times, in a text file.
- A program draws every frame in between as pixel art and saves them as ordinary sprite sheets. The game only plays pictures.
- Running can have 24 frames instead of 6 or 8. The legs follow the distance she covers, so her feet do not slide. The ponytail and the shovel swing a little behind.
- Turning, taking off and landing have short animations of their own, and no animation ever delays the controls.

So csb changes her colors, shapes and poses, and not single pixels of one frame. She is 64 pixels tall, so that small movements show and the picture's details survive.

The weakness of a puppet is that it can look stiff, like a paper doll. Step 26 exists so that csb judges this early. If it is not good enough, the fallback is frames drawn by an artist, which the same game code can play. Only csb can choose that.

### csb's answers

Given on 2026-12-25.

| Question | Answer |
|---|---|
| Who is the hero? | The woman in csb's picture |
| What does it look like? | Pixel art drawn by code is fine for this game |
| Is there digging? | Yes, soft blocks |
| Do animation, tile maps, 2D collisions and the camera move into the engine at the end? | Yes |
| How should she move? | Very fluidly |

csb's part besides: a song for the game (before step 32), which csb then asked Claude to write, and playing it after steps 25, 26, 28 and 30, because only a person can tell how movement looks and feels.

### What the engine gains from the platformer

| Addition | Where it is built | Step |
|---|---|---|
| Crisp pixel art in a window of any size | In the engine at once, because games cannot do it themselves | 27 |
| 2D collisions with a tile map: walls, floors, slopes, ledges, moving platforms | In the game first, then the engine | 25, 29, 33 |
| Levels made of tiles, read from data | In the game first, then the engine | 25, 33 |
| A 2D camera that scrolls, looks ahead and stops at the level's edges | In the game first, then the engine | 27, 33 |
| Animated sprites described in data | In the game first, then the engine | 26, 33 |
| Music that follows what happens | Already there after step 23. This is its first use in a real game | 32 |

The puppet program that draws the frames stays with the game's art. Enemies, digging, seeds, checkpoints and the level rules stay in the game.

**What the engine already has** and needs no change for: sprites with draw layers and mirroring, many sprites drawn fast, input with keyboard and gamepad, menus and settings, sounds and loops, saved files, tests that play without a window, and export.

### Ideas from other projects

Ideas only, written our own way, and recorded in `docs/dev/Inspiration.md`. The folders are under `D:\Repositories\SHVLCHCK_DEV`. Step 25 read two files of Nez and the article by Maddy Thorson. The guide by Rodrigo Monteiro could not be opened, because its page refuses programs. Step 26 read parts of MonoGame.Aseprite, Aether.Extras and three.js. Step 27 read how the cameras of Nez and Godot follow something, and how MonoGame.Extended fits a picture into a window.

| Source | What to look for |
|---|---|
| `Engine\Nez` (`Nez.Portable`) | How a character moves through a tile map with slopes and one-way ledges |
| `Extension\Monogame-Extended` | Tile maps, 2D collision and camera bounds |
| `SpriteAndAnimation\monogame-aseprite` | How animations are described as named sets of frames with their own times |
| `Extension\Aether.Extras` and `Extension\three.js` | How joints are posed and blended between key poses |
| Maddy Thorson, [Celeste & TowerFall Physics](https://maddymakesgames.com/articles/celeste_and_towerfall_physics) | Moving in whole steps, and platforms that carry and push |
| Rodrigo Monteiro, [The guide to implementing 2D platformers](https://www.gamedev.net/tutorials/programming/general-and-gameplay-programming/the-guide-to-implementing-2d-platformers-r2936/) | The kinds of platformer collision and the usual traps of slopes |

### Risks of the platformer

| Risk | What we do about it |
|---|---|
| Moving and jumping do not feel good. No test can measure that | Step 25 builds only that, and csb plays it before anything is built on it. Every value is in one data file |
| She looks stiff, or art drawn by code looks poor | Step 26 is only her and her movement, and csb judges it before the world is drawn |
| She catches on corners, seams and the tops of slopes | Tests walk and jump her over every kind of join, from both sides |
| Pixel art shimmers or shows thin gaps between tiles while the camera moves | Solved in the engine by step 27, as [Pixel art](#pixel-art) explains. Tests look for gaps in every picture of a run, and saved pictures cover five window sizes |
| A level cannot be finished | An automatic player in the tests finishes each one |
| Digging lets the player get stuck | One button starts the level again. Tests dig every soft block of each level and check that she is never inside a block. A hole can still be too deep to jump out of, and the button is for that |

### What step 25 settled

Step 25 made Spadework with the `new` command on 2026-12-25, took the star-catching game out, and built moving in one test room. [The manual](../../games/Spadework/docs/manual.md) has the controls and says what to change first.

**Moving through tiles** (`src/TileMaps/` in the game, and since step 33 the library `Shvlchck.TileMaps`)

- **Whole subpixels.** Places are whole numbers, 512 for each tile, which is 16 for each pixel. The box moves one subpixel at a time and looks before each one, first to the side and then up or down. So it passes through nothing at any speed, a seam is at the same place for both tiles, and it stops exactly at a wall. The parts of a move that are smaller are saved for the next one.
- **The middle of the box walks on slopes, and its whole width on flat ground.** So it stands on the last bit of an edge, and on a slope its middle is exactly on the line of the ground. Its lower corners reach into the slope a little.
- **One rule for joins.** A tile beside the box is a wall, unless a slope below the middle leads onto it. This is found by comparing the heights of the two tiles at the side that they share, so no pair of tiles needs a rule of its own.
- **Speed counts to the side.** Walking up or down a slope is as fast across the screen as on flat ground.
- **A ledge holds only a box whose lower side is exactly at its top.** Nothing has to remember where the box came from.
- **Beside the map is a wall, and above and below it is nothing.** Falling out of the room leads back to the start.
- **A box is at most one tile wide,** because the rule for joins looks only at the next tile. Step 35 gave [wider boxes](#what-step-35-settled) a rule of their own.

**Maps**

- **A level is one JSON file** with a `legend` and `rows`. A character can also have a `mark`, which is a name that only the game understands. The start is one, and soft earth, spikes and seeds can be others, so the format has room for them.
- **A gentle slope is two tiles,** a low half and a high half. One without the other is a mistake.
- **Each mistake has its line and column.** The schema cannot check a drawing, so the game does when it reads the file, and the `run` command shows the mistakes. `check` does not know them.

**The character** (`src/Platforming/`)

- **A jump is a height and two times,** to the top and back down. The speeds and the gravity follow from them, and steps are added up exactly, so the height is right with any number of steps per second. A tap has a height of its own, and everything between follows from how long the button is held.
- **The helps** are the ones that csb asked for: a jump shortly after an edge, a jump pressed shortly before landing, and a slip past a corner. Someone who runs slips only forward, because slipping back would lead under the corner again. A tap before landing makes a low jump.
- **Down and jump drop through a ledge.** On anything solid they jump. A stick has to point down far enough, so that a thumb that is a little too low does not drop.

**In the game**

- **`feel.json` has every value of moving,** and the picture is made from the same heights as the ground, so what the player sees is what holds the box.
- **F5 reads the data again** and starts the room anew. With a mistake, the message is on the screen and the game goes on with the old values. An exported game does not have the key. The engine had no way to tell a game that it was exported, so `GameStart.IsExported` is new, and `HeadlessGame.Start` can set it for a test.
- **The folders `TileMaps` and `Platforming` know nothing about the game,** because they were meant for the engine. In step 33 `TileMaps` moved there, and `Platforming` stayed. A test looks for names of the rest of the game in them. `JsonPlaceFinder`, which finds the line and column of a mistake, went to `Shvlchck.Core`.

**How it was tested:** a box walks over every three pieces of ground in a row, in both directions and in three widths, and is compared with the line of the ground at every subpixel. More than 300,000 steps of random buttons in the test room and in 160 random maps never leave the character in the ground, according to a separate calculation. A recorded tour of 15 seconds uses every kind of tile and every help. The rules were then broken on purpose in 12 ways, and the tests noticed all that made a difference. One that they missed led to a stricter check, and one that changed nothing led to a simpler rule.

**What only csb can say** is whether it feels good. The starting values are guesses from arithmetic. An exported Spadework has not been made yet.

### What step 26 settled

Step 26 drew the hero on 2026-12-25 and put her into the test room. [The manual](../../games/Spadework/docs/manual.md#change-how-she-looks-and-moves) says how to change a color or a pose.

**The puppet** (`games/Spadework/art`)

- **Text files say everything.** `hero/colors.json` has four tones for each material, `hero/puppet.json` the sizes and shapes, and `hero/motions/` one file for each movement. A key pose names only what it changes, and can copy a pose from another movement so that the two fit together.
- **She has a little depth.** Every joint has a place to the front, up and to the side, and the program works out what is seen. So the shoulders and hips turn against each other while she runs, and she can turn around through a view from the front.
- **Feet and hands are placed, and knees and elbows follow.** A foot that is marked as planted moves back exactly as fast as the ground. Between other keys, a curve goes on smoothly and never past a key.
- **The ponytail and the shovel are springs.** They follow what the body does, so nobody has to pose them. A movement says what usually comes before it, so they already swing at its first frame.
- **Pixels are decided at the final size.** Each part is a shape, and a pixel is in it or not. A pixel knows its material and tone, and gets its color last. A thin line separates parts that cover each other, and the outline goes around everything. Nothing is turned or shrunk as a picture.
- **One frame for each step of the game.** She has 22 movements with 656 frames, 642 of them different. Running has 64, because its frames follow the distance: one for every 2 pixels. The picture has 1280 by 4320 pixels and is a file of about 360 KB.
- **The blade is behind her.** In csb's picture it is in front and the grip is behind. With the blade behind, it does not hide her face, and running and digging can begin from the same grip.

**The animations** (`src/Animation/` in the game)

- **An animation is a list of frames in a picture,** with frames for each second or for each unit of distance, whether it repeats, what comes next, and named moments. The art program writes the file, but a person could too, for frames from an artist.
- **A step always shows the same frame.** The player counts whole steps, so a test can ask for any of them. A step that goes over several frames reports every moment on its way.
- **Between two steps the frame of the distance fits the place** where she is drawn, so a planted foot also stays in place on a screen with more than 60 pictures a second.
- **The folder knows nothing about the game,** because it was meant for the engine, and moved there in step 33. The test that looks at the other folders covers it too.

**In the game**

- **The animations only watch.** `HeroAnimator` looks at the character after each step and chooses. It changes nothing, so it cannot delay the controls, and the picture answers in the same step as the character. The recorded tour of step 25 ends at the same places.
- **Feet decide what fits.** Moments name the foot that is in front, and braking, taking off and running on begin with the right one. All ways to turn have the same frame for the view from the front, so a turn can become another or go back in the middle.
- **`hero.json` has when which animation shows,** such as how fast a landing must be to bend the knees.
- **F6 opens the development screen** and F5 also reads the pictures again. Like F5, F6 does not exist in an exported game. Digging and being hit were only in this screen until step 29.
- **The air of the test room is lighter now,** because her hair and outline were hard to see before the dark one.
- **Pictures load faster.** Her picture took more than a second to load during development. The decoder now copies rows that are already in the engine's own format, and her frames have less empty space, so it takes a tenth of that.

**How it was tested:** tests draw all her frames again and compare them with the saved ones, check that a foot on the ground moves exactly with it, that no hand, foot, hip or head jumps between two frames or into the next movement, and that nothing is cut off. Others play every way to move with the real animations, and 4,000 random changes of the buttons. The code was then broken on purpose in 13 ways. The tests missed four, which led to three more tests.

**Where she looks stiff**

- On a slope her feet stay level, so one is in the ground a little and the other above it.
- Braking, turning and taking off begin at once, so from some frames of the run a leg changes its place within one frame. That is the price of controls without delay.
- The arm that holds the shovel hardly swings while she runs.
- In the middle of a turn, the blade passes in front of her face for a few frames, on its way to the other shoulder.
- The ponytail is lively, and can whip up more than real hair when she starts or falls.
- While she rises, and in a long fall, she holds one pose, in which little more than the hair moves.

**What only csb can say** is whether she moves well. csb played it on 2026-12-25 and says that she moves great.

### What step 27 settled

Step 27 gave Spadework a long level, a camera and a background on 2026-12-25. [Pixel art](#pixel-art) has what it added to the engine. [The manual](../../games/Spadework/docs/manual.md#change-the-camera) says what to change first.

**The camera** (`src/Scrolling/` in the game, and since step 33 `LevelCamera` in `Shvlchck.Graphics`)

- **It follows an area, not the character.** She can move within 1.5 tiles without moving the view. When she leaves the area, she pushes it along.
- **It looks ahead to the side that she last pushed to,** by 4 tiles, and gets there softly. Turning on the spot changes nothing, and it does not go back when she stops.
- **It belongs to the ground, not to her feet.** The view keeps the height of the last ground, so a jump does not move it. New ground moves it softly. In the air it follows only when she is higher than a jump can take her, or falls below the last ground.
- **She is never lost.** In a long fall, the view keeps up so that she stays at least 3 tiles away from the edge of the picture.
- **The edges of the level come last,** after everything soft, so nothing outside can show for even one step. A level that is smaller than the view stands in the middle and at the bottom.
- **It moves in steps, like the game,** and is blended in between with the same blend as the character. A smooth value reaches its goal in the same time with any number of steps per second.
- **The folder knows nothing about the game,** because it was meant for the engine, and moved there in step 33. It gets only the place of the feet, whether they are on the ground, and the size of the view. The test that looks at the other folders covers it too.

**The picture**

- **Only tiles in view are drawn.** `TileRange` works out which ones, and a test counts them. The long level has 5,440 tiles, and a window of 1280 by 720 needs at most 258 sprites.
- **Two layers of hills scroll at 0.2 and 0.5 of the speed.** Each is one picture that repeats to the side, drawn by the game from a few numbers in `look.json`. Step 28 replaced them with real pictures. A test looks for gaps between two copies in every picture of a run.
- **The air is see-through now,** so that the hills show. Its faint grid is gone since step 28.
- **The help and the messages are texts on the screen,** at the size of the window.

**The levels**

- **`levels.json` lists them,** and the first one is where the game starts. F7 goes to the next one. Like F5 and F6, it does not exist in an exported game.
- **The long level is 160 by 34 tiles,** which is 8 views wide and 3 high. It has every kind of tile, pits, a tower of ledges that leads to an island in the sky, a mountain, a drop of 16 tiles, a cave and hills.

**How it was tested:** tests check each rule of the camera, and 5,000 random moves, also far beyond the edges, never show anything outside a level. An automatic player, who only runs and jumps, goes from the start to the end of the long level in 23 seconds. She is in every picture and falls into no pit. Saved pictures cover five window sizes. The tour of step 25 still ends at the same places.

**A small leak was found.** A test of the whole picture showed that each step made 40 to 80 bytes of garbage, from going through a list of moments in `AnimationPlayer` since step 26. It makes none now.

**What only csb can say** is whether the camera feels right. Its values are guesses, and nobody has watched it in a window yet.

### What step 28 settled

Step 28 drew the world on 2026-12-25. [The manual](../../games/Spadework/docs/manual.md#change-how-the-world-looks) says how to change a color.

**The pictures** (`art/Scenery/` in the game, described in `art/world/`)

- **One program draws the hero and the world.** The world has its own text files: colors, tiles, decorations and backgrounds. Like the hero, everything is drawn in four tones of a material, with light from the upper right.
- **A tile is a body with edges on top of it.** The body is a pattern that repeats after 4 by 4 tiles, so it has no seam and the same stone is not in every tile. Grass, walls, lower edges and corners are pieces of their own.
- **The depth of the grass is measured straight down from the line of the ground.** So the grass of a slope fits that of the next tile, whatever its shape. On a steep slope it reaches into the tile below.
- **Loose earth is light, warm and full of clods,** and nothing grows on it. It has a line all around it, also toward hard ground, so its shape is always clear. A test asks for at least twice the contrast of hard ground.
- **The backgrounds are pale and hazy.** The hero has an almost black line around her, and a test asks for a contrast of more than 4.5 between that line and every color behind the level.
- **The far picture is 1024 by 896 pixels,** with the sky, clouds and two rows of hills. The near one is 896 by 224, with hills and trees, and see-through above. Above the far picture, the air has the color of its upper left corner, so a window of any height shows one sky.

**The game**

- **The edges are chosen while drawing, from the neighbors as they are at that moment.** `TileEdges` does it. Nothing is stored, so a tile that is dug away changes the edges around it by itself.
- **Loose earth is a mark in the legend,** `loose-earth`, on a solid tile. The levels use `%` for it. Moving does not know about it. On any other shape it is an error with file, line and column.
- **Plants grow by themselves.** Where they stand follows only from the place and the chances in `look.json`, so a level always looks the same and nobody has to draw them into it. They need flat hard ground and enough air, and are drawn behind the ground and the hero.
- **The ground goes on outside a level that is smaller than the window.** That is only a picture and holds nobody.
- **The help has a shadow,** because it now stands in front of a bright sky.
- `TilePictures` and `HillPicture` are gone, with their numbers in `look.json`.

**What step 29 has to know:** hard ground that is uncovered by digging gets grass on top, like all other ground. If that looks wrong, it needs an upper edge without grass. `Level.LooseEarth` says which tiles can be dug. Step 29 kept the grass, which looks right in the pictures.

**How it was tested:** tests draw all pictures again and compare them with the saved ones, look for seams in the backgrounds and the ground, and compare the drawn slopes with the ground that holds her. Each case of the edges has a small map. The saved pictures at five window sizes are new, and the tour of step 25 and the run of the automatic player end as before.

**What only csb can say** is whether the world looks good.

### What step 29 settled

Step 29 gave her things to do on 2026-12-26. [The manual](../../games/Spadework/docs/manual.md#what-there-is) says what each thing does and which numbers to change.

**Digging** (`Digger` in `src/Rules`)

- **Digging only takes tiles away,** one at a time, from a copy of the level's map. So it can never leave her inside a block. The level itself never changes, and starting again makes a new copy.
- **In front of her, the tile at her chest goes first, then the one at her feet.** Two swings open a way that she can walk through.
- **Until the blade hits, she stands still, and a jump calls the swing off.** After the hit she can run at once. So digging has weight, but never holds her when she must get away.
- **While she digs below her, she moves toward the middle of the tile.** Otherwise she would often hang on the edge of the hole.
- **A hole can be too deep to jump out of.** R, or the start button, begins the level again. Step 31 can put the same into the pause menu.
- Hard ground that digging uncovers gets grass on top. The edges change by themselves, as step 28 planned.

**Platforms** (`MovingLedge` and `TileBox` in `src/TileMaps`, `MovingPlatform` in `src/Rules`)

- **A moving platform is a ledge.** It holds only what comes from above and never pushes. When a wall or a ceiling stops her, the platform goes on without her. So it cannot crush her or push her into the ground, whatever its way is.
- **It moves before she does, and carries her with the same looks at the map as her own steps.**
- **She does not take its speed with her when she jumps off.** A jump is always as wide as the same jump from the ground, which is easier to judge.
- **Its place follows from the step alone,** so nothing adds up, and two platforms never drift apart.

**Hits, falls and checkpoints**

- **Three hits or one fall** bring her back to the last checkpoint with all her hits. What she dug, collected and removed stays, so nothing has to be done twice.
- **After a hit** she is thrown back for 0.3 seconds and blinks for 1.3. Nothing hurts her while she blinks, but she can still jump on creatures. She blinks about three times a second, which is meant to be gentle on the eyes.
- **A creature counts as jumped on when she comes down on it.** How both moved in the last step decides, because a frog can also come up from below.

**Creatures** (`src/Creatures`)

- **There are three:** a beetle that walks to and fro and turns at edges and walls, a frog that hops and shows it before each hop, and a bee that flies in a flat loop. None of them uses chance or looks at the hero, so a player can learn them.
- **`games/Spadework/art` draws them** from parts and a few keys for each movement, in text files in `art/pieces`. It is a simpler way than the puppet of the hero, without bones. The seeds, the egg, the spikes, the platforms, the checkpoint and the exit are made the same way. The beetle's walk has 24 frames, and the bee's flight 48.

**The rules and the picture are apart**

- **`RoomRun` has all rules and knows nothing of pictures.** `RoomAnimator` and the painters only watch it.
- **`RoomEvents` lists what happened in each step,** with its place: a jump, a landing, the start of a swing, earth dug, hard ground hit, a creature jumped on, a hit, being beaten, a fall, a seed, the egg, a checkpoint and the exit. Sounds and effects of step 31 and the music of step 32 can follow it.
- **`ReportState` has everything that the picture shows:** what she does, her hits, every seed, checkpoint, creature and platform that is left with its place, the last 12 events, and a small map of the surroundings made of characters.
- **A level file says where everything is,** with characters in the map. Mistakes such as spikes in the air, a platform that would go through the ground or a second golden egg are errors with file, line and column.
- **`rules.json` and `creatures.json` have the numbers.** The time until the blade hits is there and also in the hero's motions. A test compares the two.

**How it was tested:** tests cover each rule, dig every loose tile of both levels, and move platforms through walls, ceilings and the ground to look for her inside solid tiles. The automatic player rides both platforms, jumps over spikes and creatures and reaches the exit of the long level. The recorded tour of step 25 and the saved pictures of step 28 did not change.

**What only csb can say** is whether digging feels good, whether the hits are fair, and whether the creatures look as fluid as the hero.

### What step 30 settled

Step 30 built the levels on 2026-12-26. [The manual](../../games/Spadework/docs/manual.md#change-a-level) says how to change one.

**The levels**

- **There are three:** Meadow, 240 by 24 tiles, teaches running, jumping and digging without words and has no enemy. Millrace, 280 by 26, has five moving platforms and all three creatures. Summit, 300 by 34, is the hard one.
- **Each thing is shown somewhere safe first.** Meadow has a dent that does no harm before its pits. Millrace has a beetle in a pen that she watches from above, a lift over solid ground before a ferry over a pit, and a single spike before two.
- **Digging is taught by having no other way.** A rock hangs low over loose earth, so that she cannot jump it. Later, a wall that is too high stands behind loose earth on the ground, and the way goes below.
- **Each golden egg is buried off the way:** on a high shelf in Meadow, in a tunnel beside a shallow pit in Millrace, and on an island above the peak in Summit, behind ledges that lead back.
- **The two test levels stay,** in `testLevels` of `levels.json`. Players never get to them, and F7 reaches them.

**From level to level**

- **Jump leads on** from the screen after the exit, after one second, so that a jump that was pressed just before does not skip it. R still plays the level again. After the last level the first comes again, with its own line on the screen.
- **A level without an exit is an error,** like one without a start.
- Nothing is remembered between runs. Step 31 adds that, with a choice of level and a results screen, which replaces the line after the exit.

**How it was tested:** an automatic player follows a way through each level, with the real numbers, and another way that also gets the golden egg. It wins without a fall or a beating, in 39 seconds in Meadow, 65 in Millrace and 60 in Summit. With the egg it needs 40, 74 and 66. A second search tries walking, jumping and digging from every place she can stand: it reaches every seed, egg, exit and bit of loose earth, finds no place that she cannot leave, and none after digging as deep as holding the buttons goes.

**What only csb can say** is whether the levels are fun and fair, and whether a new player needs two to four minutes for each, which no test can tell. Meadow may be on the short side.

### What step 31 settled

Step 31 added menus, sounds and effects on 2026-12-26. [The manual](../../games/Spadework/docs/manual.md#the-menus) says how to use and change them.

**The screens**

- **They are those of Marble Run:** title, choice of level, pause, results, settings and licenses, with `Shvlchck.Menus`. A line of the level list says what was reached there, or that it is locked. Choosing a locked level plays no sound and says why.
- **The level waits behind the title and the pause,** and goes on behind the results, so that she stands at the door while the creatures walk.
- **The results come 1.2 seconds after the exit** and ignore the buttons for another 0.6 seconds, so that a late jump does not skip them. The line on the screen after the exit is gone.
- **Start pauses on the gamepad now.** R still starts the level again on the keyboard, and the pause menu does it for both.
- **There is no volume for music yet,** because there is none. `settings.json` already has it, and step 32 added its line to the settings.
- **A run without a window starts at the title,** so scripts choose a level first. The F7 key goes into a level from any screen.

**What is kept**

- `progress.json` has, for each finished level, the most seeds and whether the golden egg was ever among them. A level is known by the name of its file.
- **Only reaching the door counts.** A level opens when the one before it is finished. The test levels are not kept.

**Sounds and effects**

- Sixteen sounds come from short descriptions in `src/sounds`. `RoomEvents` gives all of them but the footsteps, which come from the `foot-down` moments of her animations, with a little random pitch.
- Dust, earth and sparks are small squares on a new layer between the hero and the texts. `effects.json` says what each event raises. Sounds and effects draw no random numbers of the game, so a run plays the same with and without them.

**What only csb can say** is how the sounds and effects feel, since Claude cannot hear them or see them move.

### What step 32 settled

Step 32 gave the platformer its music on 2026-12-26. [The manual](../../games/Spadework/docs/manual.md#change-the-music) says how to change it.

**The song** is `data/songs/spadework.song`. Claude wrote it at csb's request, and csb liked it. It has a state of its own for a finished level, and five stingers that were written for it.

**What it follows**

- **`MoodChooser` watches the level** and says one of four moods: calm, an enemy near, nearly beaten, or the level finished. The last one that fits counts. `MusicPlayer` asks the song for a state only when the mood changes, and for stingers from `RoomEvents`. `music.json` connects moods and events to states and stingers.
- **Only the way from an enemy to calm waits,** for 3 seconds. All other changes are asked for at once, and the song makes them with its next bar, up to 2.1 seconds later.
- **An enemy is near within 8 tiles to the side and 4 up or down.** That was tried with automatic runs through Millrace and Summit, which are full of creatures: the music is calm for a little more than a third of Millrace and about a quarter of Summit. With 10 and 5 tiles it was calm for less. With 7 and 4 tiles and a wait of 2 seconds it changed much more often, sometimes for less than half a second. Meadow has no creatures, so it stays calm.
- **A finished level ends the song** with its outro, under the stinger. A new level, or going back to the menus, starts it again from the intro. The song is quieter behind menus where the level stands still.
- **A wrong state name in `music.json` is an error when the game starts,** and not when she is nearly beaten for the first time.

**The rules never depend on it.** The music has its own random numbers and only reads the level. A test plays a level with the music and with nothing of it, and she takes the same way.

**The volumes** were chosen by measuring, because Claude cannot hear them. With the settings of a new player, the music is at about -26 LUFS. Most effects are about 7 to 14 dB louder than that in their loudest tenth of a second. Footsteps and the swing of the shovel are close to it, so they are the first to listen for.

**What was awkward in `Shvlchck.Music`**

- A game that names states in a data file has to compare them with `Song.StateNames` itself. Otherwise a typing mistake is found only when the state is first asked for. Reading a state by its name could belong to the library.
- After `End()`, only `GoTo(SongSection.Intro)` starts the song again. `SetState` and `PlayMusic` do not, and nothing says so where one looks first. A method such as `Restart()` would be clearer.
- `PlayStinger` and the guide ask for the random numbers of the game. A game whose rules must not depend on the music needs separate ones.
- `NextState` and `NextStinger` are empty again as soon as the beat comes, so a test cannot see from them what was asked. The game keeps that itself.
- When two stingers are asked for before the same beat, the last one plays, and a game cannot say that one matters more.

None of this kept the step from working, and the library was not changed.

**What only csb can say** is whether the changes fit what happens, and whether the sounds are easy to hear over the song.

### What step 33 settled

Step 33 moved the reusable parts of Spadework into the engine on 2026-12-26, and released the game. [2D levels](../man/AI-Guide.md#2d-levels) in the guide builds a small game with all of them.

**Where they went**

| Part | Place | Depends on |
|---|---|---|
| Tile maps, their format, and moving a box through them | `Shvlchck.TileMaps`, a new library that a game names in its project | `Core` |
| Animation sheets and playing them | `Shvlchck.Animation`, a new library that a game names in its project | `Core` and `Graphics` |
| The camera, and backgrounds that repeat and scroll more slowly | `Shvlchck.Graphics`, beside `FollowCamera` | |
| Finding the line and column of a mistake in a JSON file | `Shvlchck.Core` | |

- **The two libraries do not know each other or the camera,** so a game can use any one of them. The camera and the backgrounds went to `Graphics` because they know nothing about tiles. Native AOT leaves them out of an exported game that does not use them.
- **`TileRange` and the backgrounds moved too.** Every game with a map needs the first one. The second one has rounding in it that is easy to get wrong: without it, thin gaps show between two copies of a picture.
- **The errors have numbers of their own:** `SHV8001` for a map and `SHV9001` for animations.

**What changed for other games to use them**

- **Seen from above.** `TileMap.IsSolidAboveAndBelow` closes the map at the top and the bottom. `TileBox` never had gravity, so it needed nothing else. Moving first to the side and then up or down slides along walls by itself, and tests show it.
- **Any tile can change,** with `SetShape`. The game could only clear one. When a box is inside new ground, it stays there, and `IsFree` says so.
- **Names for a reader who knows only the guide.** `AnimationSet` is now `AnimationSheet`, `Place` is `PlaceAt` as in the physics, `Clear` is `SetShape`, and `ScrollingCamera` is `LevelCamera`. The values of the camera no longer have "tiles" in their names, because it does not need a map. So `camera.json` of Spadework has `waitingArea.width` instead of `waitingArea.tilesWide`, and so on, with the same numbers.
- **`AnimationSheet.Load` takes the names that the code needs,** so a missing animation is found when the game starts.
- **Wrong numbers are refused where they come in,** such as a distance below 0 for `MoveUp`, with what to use instead.
- **Subpixels stay inside.** The public types speak only of tiles, and `TileBox.SmallestMove` says how small a move can be.

**What stayed in the game:** the puppet program, creatures, digging, collecting, level rules, how tiles look (`TileEdges`), and running and jumping (`src/Platforming`). The part that steps through all animations for a person who judges them (`AnimationViewer`) stayed too, until [step 36](#what-step-36-settled) needed it for a second game. Running and jumping knows nothing about the game either, but one platformer is not enough to know which of its many values another one needs.

**What these parts cannot do**

- Boxes do not notice each other. One that is wider than a tile stands on slopes like a crate, since [step 35](#what-step-35-settled).
- Slopes and ledges are only for the view from the side. There are no walls between two tiles and no ceilings with a slope.
- A map has one layer and draws nothing. The game draws the tiles.
- All frames of a sheet have one size and are in one picture.
- The camera looks ahead only to the sides, and backgrounds repeat only to the sides.

**Proof that nothing changed**

- Eleven scripts were played in the game from before and after the move, six of them from the start of a level to its door and five with random buttons. The report of every step is the same, and so are all 677 pictures, byte for byte.
- The other games were run before and after, too. Their reports and pictures are the same.

**The download:** `Spadework.exe` has 13.4 MB, and its zip 5.7 MB. The icon, a shovel beside a golden egg, comes from the game's art program. The exported game was opened from an empty folder for a few seconds. It ran, but went on in the background for about 17 seconds after its window had closed, because [SDL waited for a mouse](#why-sdl-makes-no-list-of-keyboards-and-mice). The download was made again with the cure on the same day.

**What only csb can say** is whether the names are easy to understand, and on a Mac whether the exported game starts at all.

### What step 34 settled

Step 34 made the game that `new` copies smaller on 2026-12-26. It has a title screen, a round in which the player steers a ball around a field until the time is up, a pause menu and a result screen. Nothing about stars remains, which answers [problem 7 of the first game an AI built](Engine-Feedback.md).

**What is in the template**

- **`Match` has the rules of one round, and `GameFlow` says which screen follows which.** Neither knows about keys, pictures or sounds, so a new game changes its rules in one place.
- **The round ends after a time,** and the result screen shows how often the ball ran into an edge. A skeleton needs some end and some number, and a new game replaces both.
- **One sound,** the bump, which the `sounds` command makes from `src/sounds`. So a new game shows how a sound is made and played, and the volume on the title screen does something.
- **Settings are lines of the menus, not a screen of their own:** the volume of sounds and full screen. There is no music, so there is no line for it.
- **The licenses are a line on the title screen,** not the F1 key.
- **The game pauses when its window loses focus,** which the old one did not.

**Changes outside the template**

- The `new` command also replaces the heading of the title screen, so it shows the title, such as "Star Catch", and not the name in the code.
- The guide kept its example with a best score, which now is in `tests/Shvlchck.Samples.Tests/Guide/BestScore.cs` and has a test of its own.
- The guide's example level got an `input.json` of its own with a `jump` action, because the template no longer has `start`.

**What only csb can say** is how the bump sounds and whether the ball moves well.

### What step 35 settled

Step 35 made Deep Sett with the `new` command on 2026-12-26, took the template's round and sounds out, and built walking in one test area. [The manual](../../games/DeepSett/docs/manual.md) has the controls and says what to change first.

**Wide boxes in the engine** (`TileBox`)

- **A box can have any width.** One that is wider than a tile rests on the highest ground below it, like a crate, and its corners never reach into a slope. On flat ground this is no difference. The rule for boxes up to one tile wide did not change, and neither did the recorded run of Spadework.
- **A corner that is hit by exactly one subpixel is stepped over,** which is 1/512 of a tile. The rule for walking up slopes does it, also seen from above. Nobody can see it, and changing it would change Spadework, so it stays.

**Walking** (`src/Walking` in the game, which knows nothing about the game and moves into the engine in step 46)

- **Speed is one arrow, not two numbers.** Steering is never longer than 1, so walking diagonally is exactly as fast as walking straight, and a stick that is pushed a little walks slowly.
- **Getting going, stopping and turning around each have a time** in `walk.json`: 0.1, 0.07 and 0.05 seconds. The way within a step is calculated exactly, so the number of steps in a second does not change where she stops.
- **Along a wall she keeps the speed that points into it** while the player steers there, so she speeds up along the wall as fast as in the open. It is gone as soon as the player steers away.
- **Help around corners.** When she walks straight at a corner that is at most 0.35 tiles in the way, she goes aside by herself, at walking speed. So a door that is one tile wide needs no aiming. Steering diagonally turns it off, because then she slides anyway.
- **She looks to one of four sides.** Another side must be steered to clearly, so that a stick between two sides does not make her flicker.

**The slanted view**

- **The box is only at her feet:** 0.625 tiles wide and 0.375 high. The picture stands on it and is two tiles tall.
- **Everything that stands on the ground is sorted by the lower edge of its box.** The highest place on the screen is drawn first. Walls are part of this order, one tile high with a front, so she can stand half behind one.
- **What a tile looks like is a mark in the area and a drawing in `look.json`:** ovals and boxes. A mark without a drawing is a mistake that names its line.

**The area and the development keys**

- An area is a file with a name and a map. It has exactly one start. Slopes and ledges are refused, because they mean nothing seen from above.
- F5 reads all data files again. She stays where she is if there is room, and a mistake is shown while the game goes on with the old numbers. F6 shows the boxes. Both are off in exported games.

**How it was tested:** people of several sizes, up to 2.5 tiles wide, walked at many angles and speeds and at random through made-up maps and the test area, and a second, simpler calculation checked every place. A recorded walk ends the same way each time, and its exact places are saved in `artifacts/recorded-runs/DeepSett.txt`.

**What step 36 has to know:** `Walker` has the place, the velocity and the side she looks to, which is what her animations need. The plain shapes of the hero are in `look.json`, and `src/Drawing/AreaPainter.cs` draws them. There is only one speed, walking. Running needs a speed of its own, or becomes what she does at full stick.

**What only csb can say** is whether walking feels right, whether the help around corners is welcome, and whether a wall should be higher than one tile.

### What step 36 settled

Step 36 drew the hero of Deep Sett on 2026-12-26 and put her into the test area. [The manual](../../games/DeepSett/docs/manual.md#how-she-is-drawn) says how to change a color, a pose or a movement.

**A person with volume** (`games/DeepSett/art`)

- **Her parts are round solids, and the program looks at them pixel by pixel** from the side to which she is turned. The flat plates of Spadework look right only from the side. What is nearer covers what is farther, and a dark line goes between two parts and around her.
- **Movements are still key poses in text files,** with the same words as in Spadework, and one more direction, `side`. One file makes the pictures from every side. Where a step toward the viewer would look too long, `keysFromFront` has other poses for it.
- **People are seen at a slant, but the ground from straight above.** Nobody could recognize her from straight above. So her legs are stretched toward the ground until a foot moves over the picture exactly as far as the ground does, from every side.
- **The shovel lies on her right shoulder** when she does nothing with it. It then shows from every side, and both the swing and the dig start from there.
- **Both games share the tools that are the same,** in `tools/Shvlchck.PixelArt`: colors, curves between key poses, plates and tubes, sheets, and writing the animation file. The two puppets stay apart. Spadework's pictures and animation files are byte for byte what they were.

**16 sides**

- **She is drawn from 16 sides wherever she can turn:** walking, running, starting, stopping and turning. Eight are the directions of the keys, and the others make turning smooth. Everything else is drawn from four.
- **The pictures turn at their own speed,** 0.12 seconds for the other side, and always past the side that shows her face. She already moves the other way meanwhile.
- **Stopping goes on from where she is in her step.** There are four endings for running and four for walking, one for each quarter of a round.

**Which picture shows** (`src/Animating` in the game)

- **It only watches her walk.** `HeroAnimator` reads the place, the wanted velocity and the side of `Walker`, and changes nothing. So no animation can delay the controls, and the recorded walk is the same in every digit.
- **While she goes, pictures follow the way over the ground and not the time.** Feet stay in place at every speed that csb may choose later, also against a wall and while she speeds up.
- **Running is what she does at full stick.** Between 2.8 and 3.2 tiles in a second she keeps doing what she did. For keys, Shift is the key for walking.
- **The numbers are in `hero.json`,** and none of them changes where she goes.

**In the engine** (`Shvlchck.Animation`)

- **`AnimationPlayer.ContinueAs` goes on at the same place in another animation,** such as the same step from another side. `Play` would begin a new step and make her feet slide.
- **`AnimationViewer` moved here from Spadework,** with one new method that keeps the frame when a person looks at another side. The painters of both screens stay in the games, because they show different things.

**What it costs:** the two sheets are 1.8 MB, and loading them takes up to a third of a second. The art program needs about 11 seconds.

**Where she is not perfect yet**

- When she changes between walking and running, one foot can jump by up to 20 pixels in one picture, most of all when she goes up.
- When she stops, she goes on from the nearest of four places in her step, which can be up to four pictures away.
- From the side, the arm that swings looks thin while she runs, and her near eye is close to the strand of hair.
- Single pixels at her hip and on the rim of the blade come and go.
- The ponytail swings far when she stops from a run.

**What step 37 has to know**

- `swing`, `roll`, `dig`, `hurt` and `beaten` are drawn from four sides and only show on the screen with all movements (F7). They are in the sheet `hero-actions`, which has larger pictures. `HeroPicture` draws from either sheet.
- They have no `next`, because the way back to standing is in the other sheet. The game starts `stand` when `HasEnded` is true.
- The moments are in the file: `swing` at picture 3 of the swing, `ground` and `foot-down` in the roll, `dig` and `throw` in the dig, and `ground` in `beaten`. The streak of the blade is part of the pictures.
- The tip of the blade is about 23 pixels in front of her while she digs, so a hole that is a whole tile away is out of reach. Let her dig at her feet, or make her step forward.

**What only csb can say** is whether she looks like the woman of Spadework, whether she moves well from all sides, and whether running at full stick and walking with Shift is right. csb looked at her on 2026-12-26 and said that everything looks great.

### What step 37 settled

Step 37 built fighting into Deep Sett on 2026-12-26: the swing, the roll, hits, being beaten, and a rat, a boar and a toad. [The manual](../../games/DeepSett/docs/manual.md#change-how-fighting-feels) says which values change how it feels.

**The rules** (`src/Fighting` in the game)

- **`AreaRun` plays one step at a time** and knows nothing about keys and pictures. `FightEvents` lists what happened in the step, for pictures, tests and later the sounds. Random numbers come only from the game, so the same seed and input give the same fight in every digit.
- **Only the boxes on the ground count,** not the pictures above them. F6 shows them.
- **Every number is in `fight.json` or `enemies.json`.** The schemas and the loader refuse what cannot work, such as an attack with hardly any warning.

**The hero**

- **A swing hits a circle around her that is cut off just behind her,** up to 1.5 tiles away. A wall stops the blade, and water does not. Every swing has a number, and an enemy remembers the last one that hit it, so no swing hits it twice.
- **A roll starts at once, also in the middle of a swing.** Nobody should be hurt because a picture was not finished.
- **An attack touches her only once,** whether it hurt her, was dodged or came while she blinked. So an attack that she rolled through cannot hit her when the roll is over.
- **Presses are remembered** for 0.2 seconds, also while everything stands still for a moment after a blow.
- **She never has to make room.** Enemies are pushed apart and away from her, so they cannot hold her in a corner.
- **When she is beaten,** she lies there for two seconds, and the area starts again with all enemies. Saving and campfires come in step 39.

**The enemies**

- **Touching an enemy never hurts, only its attack does.** Each attack has a warning with a sign, during which the enemy stands still. Shortly before the end it no longer aims. All warnings start near enough to be on the screen, and a test checks it.
- **The kinds need different answers.** A hit stops the leap of a rat. A boar ignores hits, but runs into walls and is then dazed. A toad keeps away, and its spit can be swept away.
- **At most two attack at the same time,** whatever their number.

**Finding the way** (`src/Walking/WayFinder.cs`, which moves into the engine with `Walker` in step 46)

- It counts from the goal outward how far each tile is away. One count leads all enemies of a kind, and it is made anew only when the hero enters another tile. Corners are cut wherever the straight way is free.
- **A box may be at most 0.95 tiles wide and high.** A larger one can get stuck in gaps of one tile, which a test on random maps found. The badger is larger, so it needs open ground or a way of its own.
- Whoever follows a way goes exactly straight, with `Walker.StepTo`. With the hero's way of turning, a slow enemy swung to and fro in front of a door forever.

**The pictures follow the rules.** The streak of the blade shows exactly while the blade hits, and she is back on her feet when the roll is over, whatever times the data files give them. For this the swing has a new moment, `swing-over`. The pictures themselves did not change.

**How it was tested:** beside a test for each rule, thousands of seconds of random fights in random areas check in every step that nobody is in a wall, that nothing hurts her without a full warning before, and that no hit is counted twice. An automatic player with the reactions of a person beats the whole test area. A recorded fight is in `artifacts/recorded-runs/DeepSett-fight.txt`.

**Where it is not perfect yet**

- A rat behind a wall that is nearer to the viewer is hidden, as she is. Only its sign shows.
- An automatic player that only runs at enemies and swings also beats the test area, with about three of its five hits lost. A person aims less well, so only playing can say whether that is too easy.

**What step 38 has to know**

- `EnemyPicture` draws the plain shapes of an enemy from `look.json`, and `FighterPainter` chooses the signs, the white flash and her blinking. Animated pictures replace `EnemyPicture`. They must follow `WarningProgress` and `State` of the enemy, so that a new warning time in the data still fits.
- An enemy looks to any direction, given by `Aim`. The box on the ground of a boar is 0.95 by 0.6 tiles, of a rat 0.6 by 0.4 and of a toad 0.75 by 0.45.

**What later steps have to know**

- When digging opens a way, `WayFinder` has to count again. So far it does so only when the goal enters another tile.
- The area starts again as a whole. Step 39 has to decide whether beaten enemies stay beaten when she comes back.

**What only csb can say** is whether the fights feel fair and good, and which numbers should change.

### What step 38 settled

Step 38 drew the world of Deep Sett on 2026-12-26: a village, a forest and a burrow, the rat, the boar, the toad, the honeyguide and five villagers. [The manual](../../games/DeepSett/docs/manual.md#how-the-world-is-drawn) says how to change a color, a thing or an animal. The rules of walking and fighting did not change.

**The ground**

- **Tiles are put together from quarters.** The two neighbors at a quarter and the one across its corner decide which of five edges it has. So water, paths, soft ground and walls fit in every shape, and an area never names an edge. A test lays them in random shapes and looks for tears.
- **A place decides what a mark looks like.** `"place": "forest"` in the file of an area gives the same marks other pictures than `"village"`. A new place is a few lines in `art/world/grounds.json`.
- **The usual ground repeats only after 8 tiles,** and the other patterns after 4. With 4, one could see the repetition in the grass.
- **What stands on a tile hides its ground mark,** because a tile has one mark. The ground below it comes from its neighbors on two sides. Soft ground is never assumed, because nobody could dig there.
- **Soft ground is orange-brown clods, the same in every place.** A test measures that it differs clearly from all other ground, and another that the hero and the enemies do.

**Things and walls**

- **A thing can cover several tiles.** Its mark is at its lower left tile, and `covered` is on the others. The game refuses an area in which they do not fit the picture.
- **Walls are still one tile high.** A front shows wherever the ground goes on below.

**Animals and villagers** (`art/Figures`)

- **They use the round solids of the hero with a simpler description:** parts that hang on each other, and movements that say how far each part turns. One file for each has everything.
- **Animals are drawn from 16 sides, villagers from 4.** An animal turns its picture at its own speed, and a test checks that it looks at its goal when it attacks.
- **The pictures follow the rules.** `EnemyAnimator` only watches. The warning always ends exactly when the attack begins, whatever times `enemies.json` has.
- **Villagers turn to the hero and move their hands when she is near, and the honeyguide flies up and circles.** Both are only pictures. They do nothing yet.
- **The game reads only the pictures of those who are in the area.**

**In the engine:** `AnimationSheet.Picture` is public now, because the game makes a white copy of a picture for the flash of a hit.

**What it costs:** the pictures of the world and everybody in it are 3.5 MB, and the art program takes about 25 seconds for everything.

**Where it is not perfect yet**

- An enemy that steps back shows its usual walk, so it seems to walk forward while it goes backward.
- Ways and ponds follow the tiles, so slanted ones have steps.
- All trees of a kind look the same.
- The white copies double the memory that the pictures of the enemies need.

**What step 39 and later steps have to know**

- `data/areas.json` lists four areas: the village, in which the game begins, the forest, the burrow and the test area. Nothing connects them. F9 goes to the next one while making the game. An exported game shows only the village, which has no enemies.
- The three new areas are there to show the art. Step 43 builds the real ones.
- `GameFiles` holds what belongs to one area, and `DeepSettGame.UseFiles` changes to another. That is where moving between areas can begin.
- A villager is a mark on a solid tile, such as `baker`. Step 40 needs to give each one a conversation.
- Digging has to change marks while the game runs. `GroundLayout` reads them when an area starts, so it has to look again at the dug tile and its neighbors.

csb looked at the pictures and likes them.

### What step 38b settled

Step 38b let games live in any folder on 2026-12-26, without ever changing the engine. [The manual](../man/README.md#where-a-game-can-be) says how to use it, [the development guide](DEVELOPMENT.md#a-game-outside-the-repository) how it works, and [this page](../man/New-Game-Prompt.md) has the prompt for AI models.

- **`new <Name> <folder>`** makes the game, its tests, a solution and an `AGENTS.md` in a folder that is new or empty, outside the engine's. A new Git repository counts as empty. Without a folder, `new` does what it did before.
- **`engine-folder.txt`** in the game's folder has one line, the path of the engine. No other file has it. `new` writes a whole path, and a relative one starts at the game's folder.
- **The engine is built in the game's folder.** A `ProjectReference` to the engine writes `bin` and `obj` into it, even while packages are restored. So the game has none and gets the finished libraries from its own `artifacts/engine/`. The first build takes about 15 seconds, and later ones 1 or 2. Ready-made packages would be faster, but somebody would have to publish them for every version.
- **All libraries are always there,** so a game never has to name one. The export leaves out what is not used, and the zip of a new game has the same size as that of Starter.
- **Commands run through a small project in the game's folder,** `dotnet run --project engine -- check .`. They find out from the game where to save, and not from where the tool is.
- **SDL3 is taken from the engine when it is there,** and is only read. Otherwise `setup` and `export` put it in the game's `artifacts/native/`.
- **Schemas are copied** to `engine/schemas/` in the game's folder, so that data files do not name the engine's folder. Every build brings the copy up to date.
- **Mistakes are explained:** `SHV1006` when the engine is not there, and `SHV1007` when a game names a project of the engine.
- **Only `new` itself runs in the engine's folder.** It builds the tool there, in folders that Git ignores.

**What later steps have to know**

- A new library in `src/` is there for such games without any change. A new command must save below `Workplace.WorkFolder`, and must refuse to run if it changes the engine.
- A new file in `games/Starter` is copied to such games too. Paths in it to other places in the repository have to be changed in `New/OutsideGame.cs`.
- An editor knows the engine's names only after the first build.
- It was not tried on a Mac.

***

## The honey badger RPG

The fifth game, planned on 2026-12-26. csb agreed to the plan on the same day. It comes after Spadework, and steps 34 to 46 build it. Since step 38 its hero, [drawn from 16 sides](#what-step-36-settled), [fights](#what-step-37-settled) in [a village, a forest and a burrow](#what-step-38-settled), which are not connected yet.

**Decided by csb:** a top-down RPG, fights in real time, and Spadework's hero saving the world from a giant honey badger. csb also agreed to the three choices below. Everything else was proposed by Claude.

**The game is called Deep Sett** (a sett is a badger's burrow). A web search on 2026-12-26 showed no game with this name. It was not a trademark search.

### Decided on 2026-12-26

| Choice | Decision |
|---|---|
| The name | Deep Sett |
| Does the hero fight with her shovel? | Yes. In Spadework the shovel is never a weapon, to stay clear of the game Shovel Knight. A top-down adventure is far from that game, so here it can swing |
| Experience points and levels? | No. She grows stronger by finding things |

### The story

Holes are opening around the village. The well runs dry, the beehives vanish and fields fall in. A giant honey badger is digging toward the Heartroot, which holds the ground of the whole world together. If it gets there, everything caves in. The hero follows it through the forest and down into its burrow. She is the only one who can dig after it.

A small honeyguide bird shows the way and gives hints. Honey badgers are said to follow these birds to bees' nests, although scientists are not sure how often that happens.

### The game

About 20 minutes for a new player.

| Part | Plan | About |
|---|---|---|
| Village | Meet a few people, learn to talk, get the quest | 4 minutes |
| Forest | Two or three areas: first fights, digging for things, a side quest | 6 minutes |
| Burrow | A short dungeon with locked ways, soft earth and harder enemies | 7 minutes |
| The badger | One boss fight | 3 minutes |

| Feature | Plan |
|---|---|
| Moving | Freely in every direction. She is drawn facing down, up, left and right |
| Fighting | Swing the shovel, and roll to dodge. A roll gives a short moment in which nothing hurts |
| Digging | Marked soft ground. It hides things and opens ways |
| Health | A few hits. Honey cakes heal. Hidden golden combs add one hit for good |
| Enemies | Three kinds, each with a clear warning before it attacks |
| Talking | Text that types itself out, with a few choices. People say new things as the story moves on |
| Items | A short list: keys and quest things, honey cakes and golden combs |
| Quests | One main quest and one small side quest, with a page that says what to do next |
| Saving | By itself on entering an area and when resting at a campfire. Three save slots |
| Look | Pixel art like Spadework: 32 by 32 tiles, a view of 640 by 360, the hero 64 pixels tall |
| Controls | Keyboard or gamepad |

**Not in this game:** experience points, equipment and its numbers, money and shops, magic, a world map, day and night, a party, voices, and a 3D world. A 3D world with flat characters can come to a later version.

#### The badger fight

Its moves come from what real honey badgers are known for.

- **It digs under the ground** and bursts up. A moving mound warns of it.
- **It charges.** If she has dug a pit or it hits soft earth, it gets stuck.
- **Its thick, loose skin shrugs off blows** while it is on its feet. She can only hurt it while it is stuck. So digging wins the fight, not hitting.
- **It leaves a stink cloud** late in the fight, which takes away safe ground.

It ends with the badger beaten and driven off, not killed.

#### How she looks from above

The view is slanted, as in many classic RPGs: the ground is seen from above, and people are seen from the front, side and back. She stays the woman in [csb's picture](platformer/hero-reference.png). Spadework's puppet could not draw her from the front and from behind, because its parts are flat plates that are placed in depth. So [step 36](#what-step-36-settled) gave her a body with real volume, and kept her sizes, her colors and the way in which movements are written down. csb said on 2026-12-26 that everything looks great.

Because csb wants very fluid animation: walking and running keep 24 or more frames, her feet do not slide, the ponytail and shovel swing behind, and no animation delays the controls.

**Original work.** Story, names, art, maps and music are ours. Nothing of another game is looked at for them.

### What the engine gains

Step 33 already moved animated sprites, tile maps, moving a box through them and the camera into the engine. [What step 33 settled](#what-step-33-settled) says what they can do seen from above.

| Addition | Where it is built | Moves into the engine |
|---|---|---|
| Things in a tile map that are wider than one tile | Engine at once, in `TileBox` | Done in step 35 |
| Moving freely in every direction | Game, on top of `TileBox`, in `src/Walking` | Step 46 |
| Finding the way around walls | Game, `WayFinder` in `src/Walking` | Step 46 |
| Moving between areas, with a fade | Game | Step 46 |
| Saving in the middle of a game, with slots | Game | Step 46 |
| Conversations read from data | Game | Step 46 |
| Scrolling lists and scrolling text | Game | Step 46, into the menus library |
| One song fading into another | Engine at once, because a game cannot do it | Step 45 |
| Inventory, quests, fighting, enemies | Game | Stays, until a second game needs it |

By agreeing to this plan, csb agreed that later games will use the parts marked "Step 46".

**For the Soundtrack Editor rebuild:** the scrolling list and scrolling text are a start. The editor will still need typed text, tabs and file dialogs.

### The music csb makes

Three songs from the Soundtrack Editor, needed before step 45. Any time before that is fine.

| Song | States it needs |
|---|---|
| Village | Calm |
| Forest | Calm, and a fight |
| Burrow | Calm, a fight, and the badger |

The exact state names can be the editor's own. A data file says which is which. Stingers come from the editor's set, so there is nothing extra to make for them. Until the songs exist, the steps use a placeholder song.

### csb's part

- Playing after steps 35, 37, 42 and 43, to say how it feels.
- Judging the art after steps 36 and 38.
- Reading the conversations after step 43.
- The three songs before step 45.
- Committing between steps.

### Ideas from other projects for the RPG

Ideas only, written our own way, and recorded in `docs/dev/Inspiration.md`. None of these has been read for this plan.

| Source | What to look for |
|---|---|
| `Engine\Nez` | Collisions seen from above, and draw order by height on screen |
| `UserInterface\Gum` and `UserInterface\Myra` | Lists that scroll with a gamepad |
| [ink](https://github.com/inkle/ink) and [Yarn Spinner](https://github.com/YarnSpinnerTool/YarnSpinner) | How conversations with choices and remembered facts are written |

### Risks of the RPG

| Risk | What we do about it |
|---|---|
| She looks wrong or stiff from some side | Step 36 is only her, and csb judges it before the world is drawn. The fallback is frames by an artist, which only csb can choose |
| Fighting does not feel good | Step 37 was only fighting, with every time and distance in data. csb plays it before step 38 |
| The game is too much to build | Each step ends with something that runs. The side quest and the third enemy are the first to go |
| A quest gets stuck, for example when things are done in another order | An automatic player finishes the game in the tests, and a test checks that every remembered fact a conversation asks for can be set |
| A later update breaks old saves | Saves carry a format number from the first one |
| JSON turns into a programming language | A conversation may only ask whether a fact is set, and set facts. Everything cleverer is C# |

***

## The racing game

The sixth game, planned on 2026-12-26. It comes after Deep Sett, and steps 47 to 53 build it. Nothing of it exists yet.

**The game is called Roadworks**, after the shovel hero's line of work. A web search on 2026-12-26 showed no racing game with this name. It was not a trademark search.

| Decided by csb on 2026-12-26 | |
|---|---|
| The name | Roadworks |
| Courses | Three of our own design |
| Real streets from OpenStreetMap | Not for now. [What is known about them](#real-streets-in-a-later-game) is kept |
| Split screen for two players | Not in this game |

**Everything else in this section and in steps 47 to 53 is proposed by Claude,** and csb can change it before step 47 starts.

### The race

| Part | Plan |
|---|---|
| Tracks | Three loops of our own design, each about a minute a lap: an easy one, a hilly one, and one through a town with tight corners |
| Race | 3 laps against 3 computer drivers. Also a time trial alone against the best time |
| Cars | One kind of small open buggy, in four colors. The shovel hero drives, with the shovel strapped on the back |
| Driving | Arcade style: forgiving, with sliding in fast corners. The car cannot roll over |
| Off the road | Slower. A key puts a stuck car back on the road |
| View | Behind the car. A second, closer view on a key |
| Look | Simple solid 3D shapes with light and shadows, like Marble Run |
| Controls | Keyboard or gamepad. The triggers are tried as pedals |
| Kept for the player | Best lap and race times, and settings |

**Not in this game:** damage, car upgrades, money, traffic, weather, night, online play, split screen, a track editor, real map data, a city to drive around in, bridges, tunnels.

**Why no split screen:** the engine draws one view, and all connected gamepads steer the same player. Both would have to change, and every view draws the world again. It suits a later step of its own, once one view runs well. The camera and the cars are written so that a second one can be added.

### How the cars drive

Marble Run's physics cannot carry a car as it is. Only balls move freely there, and it has no vehicles or boxes ([what the physics cannot do](#what-step-14-settled)). What can be reused: the triangle surfaces that the ground is made of, the exact number types that keep recordings repeatable, and the fixed small moves per step.

The proposal is the usual method of arcade racers:

- The car is one body with four wheels that are not separate objects. Each wheel looks straight down for the ground.
- A spring at each wheel holds the body up, so it leans and bounces a little.
- Each wheel grips sideways up to a limit. Past the limit the car slides.
- Walls and other cars are touched by a few balls along the body.

| Missing today | Where it is built |
|---|---|
| Looking along a line for the ground, fast, on a large surface | Engine at once, in `Shvlchck.Physics` |
| A body that turns and is pushed at several points | Engine at once, in `Shvlchck.Physics` |
| Engine, gears, steering, tire grip | Game, moves to the engine in step 53 |
| A camera that turns with what it follows | Game, moves in step 53 |
| Sky and haze in the distance | Engine at once, because games cannot add shaders |
| Smaller copies of textures for far things | Only if the road flickers. Plain colors may be enough |

The first step is only driving, on a test area with gray shapes, and csb judges it before anything else is built.

### One track format

A track is a JSON file that describes the road as a line down its middle. Street maps store roads the same way, so [real streets](#real-streets-in-a-later-game) could be added later without a new format.

- A closed list of points. Each has a place, a height and a road width. One unit is one meter.
- The game smooths the line into curves and builds the road, the edges and the ground beside it from it.
- Stretches can say what the road is made of and whether there is a wall.
- Checkpoints, the start, scenery and buildings (an outline and a height) are lists in the same file.
- `check` or tests find corners too tight for the width, a road that crosses itself, and a car that could leave the world.

### Computer drivers

They drive the same car with the same physics, using only steering and pedals. Each follows the road's middle line, a little to one side, and brakes before corners by how sharp they are. A data file sets how good each one is. A mild catch-up can be turned on there, and is off at first.

### What the engine gains from the racing game

In step 53: the car (engine, gears, wheels, grip), the chase camera, and roads built from a middle line. Laps, computer drivers and buildings stay in the game until a second game needs them. csb has not been asked yet whether later games will use these parts.

### The music for the racing game

Optional until step 52: one racing song from the Soundtrack Editor, with a calm state for menus, a race state and a last-lap state. Until then a placeholder plays.

### csb's part in the racing game

- Driving after steps 47, 48 and 49, to say how it feels.
- Judging the look after step 50.
- Committing between steps.

### Ideas from other projects for the racing game

Ideas only, written our own way, and recorded in `docs/dev/Inspiration.md`. None has been read for this plan.

| Source | What to look for |
|---|---|
| `Physic\joltphysics`, `Physic\box3d` | How wheels, springs and tire grip are calculated |
| `Physic\jitterphysics2` | A turning body in C# |
| `Extension\three.js` | A camera that follows, and distance haze |

### Risks of the racing game

| Risk | What we do about it |
|---|---|
| Driving does not feel good | Step 47 is only driving, with every value in data, and csb tries it first |
| The car catches on seams or passes through walls at speed | Tests at every angle and at twice the top speed |
| A large track makes drawing or physics slow | Step 48 measures it, and draws the world in parts |
| Computer drivers get stuck | An automatic test runs many races, and a stuck car is put back on the road |

### Real streets, in a later game

Left out of this game by csb on 2026-12-26. Kept here so that it does not have to be looked up again. Checked that day; this is Claude's reading and not legal advice.

- **What the map has:** good lines for streets. Road widths and building heights are often missing, and hills are not really in it, so they would need a separate elevation source (USGS 3DEP in the United States, Copernicus GLO-30 elsewhere).
- **Getting it:** downloaded once while making the game, with the Export button on openstreetmap.org or one query to the Overpass service. The game itself would never use the network.
- **License:** usable in a game that is sold, with the credit "© OpenStreetMap contributors" and a link to the Open Database License (ODbL). Track data made from the map stays under the ODbL, not Apache 2.0, and anyone who gets the game must be able to get that data free. The game's own code is not affected.
- **Pages:** [copyright](https://www.openstreetmap.org/copyright), [ODbL](https://opendatacommons.org/licenses/odbl/1-0/) sections 4.2 to 4.7, [attribution guidelines](https://osmfoundation.org/wiki/Licence/Attribution_Guidelines), [downloading](https://wiki.openstreetmap.org/wiki/Downloading_data), [editing API policy](https://operations.osmfoundation.org/policies/api), [Copernicus license](https://documentation.dataspace.copernicus.eu/APIs/SentinelHub/Data/DEM/resources/license/License-COPDEM-30.pdf), [USGS 3DEP](https://www.usgs.gov/3d-elevation-program/about-3dep-products-services).

***

## Risks

| Risk | What we do about it |
|---|---|
| The jukebox sounds different from the editor | Steps 21 to 23 compare samples with the editor's own output, and csb listens to the same song in both |
| The editor's file format changes again, and the jukebox no longer reads new files | The reader names the format number that it knows, and says so when a file is newer |
| Music made while it plays takes too long and crackles | Step 21 makes no garbage and needs about 1 to 2 percent of a processor core. On the sound thread, it takes about 1 percent of the time that it has |
| An exported program has never been started on a real Mac. GitHub's Mac built and signed the Window sample, and ran it for 5 seconds | Someone has to try it. If SDL3 built into the program causes trouble, the `.app` can carry SDL3 as a separate library, and players still see one icon |
| "General purpose" grows without end | Nothing enters the engine unless a game needs it |
| Mac problems go unnoticed because most work happens on Windows | Run `dotnet test` and the export on a real Mac from time to time. GitHub's Mac was dropped on 2026-12-24, because it was often not free. [Revisit this](../ROADMAP.md#to-revisit) |
| Automatic builds use up GitHub's monthly allowance if the repository is private | A new push cancels the run before it |
| SDL_shadercross has no published release | The `shaders` command pins exact commits and checks their checksums, and the converted shaders stay in the repository. GitHub makes the archives of the commits itself. If it ever packs them differently, the command refuses them until someone checks the new ones |
| The Metal shaders have never drawn anything, and those for light and shadows are the most complicated ones | Nothing draws on a Mac automatically, and the tests that draw are skipped there. Save the pictures of MixedScene on a real Mac and look at them. MixedScene has no light, so look at the marble game too |
| Graphics cards draw slightly differently, so saved pictures may not match on another one | The comparison allows small differences. It has only been tried on an NVIDIA card |
| Windows warns players about unsigned programs | Accepted for now, and mentioned in the notes that ship with a game |
| `.gitignore` skips `x64/`, `artifacts/`, `Release/`, `*.obj`, `*.cache` and `*.meta` | Avoid those names for files we want to keep, and use glTF for models. `games/*/release/` is an exception and is kept |
| Each committed export makes the repository about 5 to 10 MB larger forever | Commit a new zip only for a version that visitors should have |

***

## Open questions

1. **Is the plan for [the jukebox](#the-jukebox) right?** csb said on 2026-12-25 that it looks good. Steps 21 to 24 were corrected the same day to match [the rewritten editor](#what-it-depends-on), and csb decided that the engine uses the editor's low-pass filter. Steps 21 to 24 are done, and csb has yet to compare songs and their changes by ear. Nothing about the plan is open.
2. **Are trees and shadows smooth enough next to the smooth walls?** Step 18b left them as they were. Only csb can tell whether they need a step of their own.
3. **How does Marble Run sound?** The sounds were made without hearing them. Only csb can tell which ones are wrong, and [the game's manual](../../games/MarbleRun/docs/manual.md#change-a-sound) says what to change.
4. **How do the courses play?** csb liked the rolling of step 13. Only csb can tell whether the platforms carry the marble well, the bumpers push hard enough, the loose marbles have the right weight, and whether the times are fair.
5. **Does game logic stay in C#, with JSON only for data?** The design assumes yes.
6. **How does Paddle Duel play and sound?** Only csb can tell.
7. **Should players be able to change a game's data?** The data is packed inside an exported game, so this would need a folder of replacement files in the player's own folder. It is not in the steps yet, and a game could turn it on later.

Answered on 2026-12-24: csb has an Apple Silicon Mac and will test on it later. Until then nothing has been checked on a real Mac, and macOS is not supported. csb also said that the light of step 15 looks right, and that Marble Run is a fine name.

***

## How the steps work

When a step is finished, say **"Start the next step on a new thread"** in the project chat. A new thread opens with the model, effort and prompt written here.

csb set these rules for models and effort on 2026-12-26. `AGENTS.md` has them for all other work.

| | Start with | Use more when there is a reason | Ask csb first |
|---|---|---|---|
| **Model** | Claude Sonnet 5.6 (`claude-sonnet-5-6`) | Claude Opus 5.6 (`claude-opus-5-6`) | Claude Fable 5.2 (`claude-fable-5-2`), which costs twice as much as Opus. It is an option when a step fails twice on Opus |
| **Effort** | Low | Medium or high | Anything above high |

- **Use Opus, medium and high without hesitation wherever they help.** Good reasons are a format or public name that later games keep, something new in the engine, work that touches many parts, and results that are hard to check. Saving effort is not worth doing a step again.
- **Claude Haiku 5.5** (`claude-haiku-5-5`) is for work where Sonnet and Opus are obviously too much, such as a typo or a new version number. No step here is that small.
- **Every step that is still to come says why** it has its model and its effort, also where it does not have Opus or high.
- The prompts give permission for the downloads they name. Starting a step gives that permission.

***

## Rules for every step

1. Read `AGENTS.md`, this document and the specialist files that `AGENTS.md` lists for the task. `.github/development/` is off-limits.
2. Do only the step you were given. If it turns out to be too big, finish a part that runs, then say what is left.
3. Stage the files you changed, and only those. Never commit or push, because csb does both. Another thread may be working in the same folder, so leave its changes alone.
4. Study the projects in `docs/dev/Reference-Catalog.md` for ideas, but write our own code. Record each inspiration in `docs/dev/Inspiration.md`.
5. Check your work: follow the "Code rules" in `AGENTS.md`, including tests for all the code you add or change. Build without warnings, run all the tests, then run the program. Test without a window where possible. csb uses the PC during tests, so tell them first when a check needs the screen, mouse or keyboard. If something could not be checked, say so. A sound, or how a game feels, needs csb.
6. Re-read the current file in `docs/dev/makingof/` just before adding your work to it.
7. Update this document: set the step's status, and correct any part of the design that turned out differently. When the step changes what `README.md`, `docs/man/README.md`, `docs/ROADMAP.md` or `docs/KNOWN-ISSUES.md` say, bring them up to date too. If a later step or its prompt has to change, change it here and include the new text in your final report, because the project's memory holds a copy of the steps.
8. Finish with a short report in plain words: what works now, the exact command to see it, what csb should look at, and anything csb must decide.

***

## Steps

| Step | Status | What you can see at the end | Model | Effort |
|---|---|---|---|---|
| [1. Open a window](#step-1-open-a-window) | Done | A colored window | Opus 5.6 | high |
| [2. Prove the single-file export](#step-2-prove-the-single-file-export) | Done | One `.exe` that opens the window | Opus 5.6 | high |
| [3. Draw sprites and a model together](#step-3-draw-sprites-and-a-model-together) | Done | A scene mixing 2D and 3D | Opus 5.6 | xhigh |
| [4. Load and check game data](#step-4-load-and-check-game-data) | Done | Clear errors for broken data | Opus 5.6 | medium |
| [5. Make Breakout playable](#step-5-make-breakout-playable) | Done | A playable game | Opus 5.6 | medium |
| [6. Add sound, text and menus](#step-6-add-sound-text-and-menus) | Done | A complete small game | Opus 5.6 | medium |
| [7. Let AI run and check games](#step-7-let-ai-run-and-check-games) | Done | A game that is played and pictured by one command | Opus 5.6 | high |
| [8. Export Breakout](#step-8-export-breakout) | Done | `Breakout.exe` and `Breakout.app` | Opus 5.6 | medium |
| [9. Have a new AI build a game](#step-9-have-a-new-ai-build-a-game) | Done | A second small game | Sonnet 5.6 | medium |
| [10. Write the README and manual](#step-10-write-the-readme-and-manual) | Done | A front page that explains the engine | Sonnet 5.6 | medium |
| [11. Learn from the first two games](#step-11-learn-from-the-first-two-games) | Done | The marble game's plan, corrected | Opus 5.6 | high |
| [12. Move shared code into the engine](#step-12-move-shared-code-into-the-engine) | Done | Breakout and Pong play as before, with less code of their own | Opus 5.6 | medium |
| [13. Roll a marble](#step-13-roll-a-marble) | Done | A marble to roll around a plain test course | Opus 5.6 | xhigh |
| [14. Add the moving pieces](#step-14-add-the-moving-pieces) | Done | Platforms, bumpers and loose marbles on the test course | Opus 5.6 | high |
| [15. Light the course](#step-15-light-the-course) | Done | The same course with light, shadows and standing sprites | Opus 5.6 | high |
| [16. Build the three courses](#step-16-build-the-three-courses) | Done | A game to win and lose | Sonnet 5.6 | high |
| [17. Give the game its menus](#step-17-give-the-game-its-menus) | Done | Menus, settings and best times | Opus 5.6 | medium |
| [18. Add sounds and scenery](#step-18-add-sounds-and-scenery) | Done | The finished game, with sounds and scenery | Opus 5.6 | medium |
| [18b. Smooth the edges](#step-18b-smooth-the-edges) | Done | Walls without steps along their edges | Opus 5.6 | medium |
| [19. Move the physics into the engine](#step-19-move-the-physics-into-the-engine) | Done | A finished download, and physics any game can use | Opus 5.6 | high |
| [20. Give music loop points](#step-20-give-music-loop-points) | Done | A song whose intro plays once | Opus 5.6 | medium |
| [21. Make a song's sound](#step-21-make-a-songs-sound) | Done | A WAV file that sounds like the editor's | Opus 5.6 | high |
| [22. Play it in the jukebox](#step-22-play-it-in-the-jukebox) | Done | A jukebox that plays a song, with a bar for each layer | Opus 5.6 | high |
| [23. Add states and stingers](#step-23-add-states-and-stingers) | Done | Buttons that change the music while it plays | Opus 5.6 | high |
| [24. Open your own songs and release](#step-24-open-your-own-songs-and-release) | Done | A download that plays any project dragged onto it | Opus 5.6 | medium |
| [25. Run and jump](#step-25-run-and-jump) | Done | A box that moves well in a test room | Opus 5.6 | xhigh |
| [26. Make her move](#step-26-make-her-move) | Done | The hero, fluidly animated, in the test room | Opus 5.6 | xhigh |
| [27. Scroll a level](#step-27-scroll-a-level) | Done | A large level with a camera and crisp pixels | Opus 5.6 | high |
| [28. Draw her world](#step-28-draw-her-world) | Done | Ground, soft earth and backgrounds | Opus 5.6 | medium |
| [29. Dig and dodge](#step-29-dig-and-dodge) | Done | Digging, enemies, hazards, seeds and checkpoints | Opus 5.6 | high |
| [30. Build the levels](#step-30-build-the-levels) | Done | Three levels to win | Sonnet 5.6 | high |
| [31. Add menus and sounds](#step-31-add-menus-and-sounds) | Done | A complete game | Sonnet 5.6 | high |
| [32. Let the music follow the game](#step-32-let-the-music-follow-the-game) | Done | Music that reacts to danger | Opus 5.6 | medium |
| [33. Move shared code into the engine and release](#step-33-move-shared-code-into-the-engine-and-release) | Done | A download, and 2D parts any game can use | Opus 5.6 | high |
| [34. Shrink the starter game](#step-34-shrink-the-starter-game) | Done | A new game starts small, without stars | Sonnet 5.6 | high |
| [35. Walk seen from above](#step-35-walk-seen-from-above) | Done | A woman of plain shapes walking around a test area | Opus 5.6 | high |
| [36. Draw her from above](#step-36-draw-her-from-above) | Done | The hero, fluidly animated, facing four ways | Opus 5.6 | xhigh |
| [37. Fight](#step-37-fight) | Done | Swinging, rolling and three enemies | Opus 5.6 | xhigh |
| [38. Draw the world](#step-38-draw-the-world) | Done | Village, forest, burrow, people and enemies | Opus 5.6 | medium |
| [38b. Make games outside the engine's folder](#step-38b-make-games-outside-the-engines-folder) | Done | A game in a folder of its own that uses the engine | Opus 5.6 | high |
| [39. Travel and save](#step-39-travel-and-save) | Next | Several areas, and a game you can continue | Opus 5.6 | high |
| [40. Talk](#step-40-talk) | Waiting | Conversations with choices | Opus 5.6 | high |
| [41. Carry items and quests](#step-41-carry-items-and-quests) | Waiting | Item list, quest page, digging things up | Sonnet 5.6 | high |
| [42. Fight the badger](#step-42-fight-the-badger) | Waiting | The boss | Opus 5.6 | high |
| [43. Build the adventure](#step-43-build-the-adventure) | Waiting | The whole game, start to end | Sonnet 5.6 | high |
| [44. Add menus and sounds](#step-44-add-menus-and-sounds) | Waiting | A complete game | Sonnet 5.6 | medium |
| [45. Let the music follow](#step-45-let-the-music-follow) | Waiting | Music for each place and fight | Opus 5.6 | medium |
| [46. Move shared code into the engine and release](#step-46-move-shared-code-into-the-engine-and-release) | Waiting | A download, and parts any game can use | Opus 5.6 | high |
| [47. Drive](#step-47-drive) | Waiting | A gray car on a test area with hills | Opus 5.6 | high |
| [48. Lay the tracks](#step-48-lay-the-tracks) | Waiting | Three tracks of our own with laps and a clock | Opus 5.6 | high |
| [49. Race](#step-49-race) | Waiting | Three computer drivers, countdown and places | Opus 5.6 | high |
| [50. Draw the racing world](#step-50-draw-the-racing-world) | Waiting | Cars, the hero, scenery and sky | Opus 5.6 | high |
| [51. Add racing menus and sounds](#step-51-add-racing-menus-and-sounds) | Waiting | A complete game | Sonnet 5.6 | medium |
| [52. Let the music follow the race](#step-52-let-the-music-follow-the-race) | Waiting | Music for menus, race and last lap | Sonnet 5.6 | low |
| [53. Move the car into the engine and release](#step-53-move-the-car-into-the-engine-and-release) | Waiting | A download, and parts any game can use | Opus 5.6 | high |

Status is one of Waiting, Next, In progress or Done.

The prompts and results below say how things were when each step was written or done. GitHub's Mac job, and the job that compared Windows and Mac, were removed on 2026-12-24. Mac versions are now [built and tested by hand](DEVELOPMENT.md#automatic-builds).

### Step 1: Open a window

**Model:** `claude-opus-5-6` · **Effort:** high · **Why:** the project layout, the game loop and the SDL3 layer are hard to change later.

**Result:** done on 2026-12-23. `dotnet run --project games/Window/src` opens the window on Windows, and `dotnet test` runs the tests. macOS is untested: the code and the setup command have a macOS path that has never been run. Drawing to a real window is not covered by the automatic tests, and was checked by running the sample.

```text
Do step 1 of the SHVLCHCK game engine: open a window.

SHVLCHCK is a new C# game engine in D:\Repositories\Shovelchick\SHVLCHCK. It has no engine code yet. Before you start, read AGENTS.md and docs/dev/Engine-Design.md there. Follow the design and its "Rules for every step".

Build:
- A solution for .NET 11 with the folder layout from the design. Create only the projects this step needs: Shvlchck.Core, Shvlchck.Platform, Shvlchck.Graphics, Shvlchck.Engine, Shvlchck.Cli, a sample named Window, and tests.
- A Directory.Build.props that turns on EnforceCodeStyleInBuild, so that every build checks the braces rule in .editorconfig.
- Shared build settings: nullable reference types on, warnings treated as errors, and the Native AOT compatibility checks on for the libraries.
- Our own minimal SDL3 bindings, kept internal, with tests for structure sizes and layouts.
- A "setup" command in Shvlchck.Cli that downloads the pinned SDL3 version into a folder git ignores and verifies its checksum.
- Code names that start with Shvlchck.
- The game loop from the design, with fixed steps, the limit after a stall and blending between steps. Test it with a fake clock.
- The Window sample: it opens a window through SDL3's GPU interface, slowly changes its background color, survives resizing and minimizing, and closes cleanly.

You may download SDL 3.4.22 from the official libsdl-org/SDL releases on GitHub, and xUnit with its test runner from NuGet.

Leave out sprites, sound, game data and exporting. Later steps cover them.

Done when one command, given in your report, opens the window on Windows, the tests pass, and SDL's own types do not appear in the public API. This PC cannot test macOS, so say that macOS is untested.
```

### Step 2: Prove the single-file export

**Model:** `claude-opus-5-6` · **Effort:** high · **Why:** this is the least certain part of the plan, and linking problems take patience.

**Before you start it:** Windows exports need **Desktop development with C++** in Visual Studio Community 2026. It was installed when step 2 checked on 2026-12-23.

**Result:** done on 2026-12-23 for Windows. `dotnet run --project tools/Shvlchck.Cli -- export games/Window` makes one `Window.exe` of 3.9 MB with SDL3 inside, and it runs from an empty folder with nothing beside it. On csb's PC (Windows 11, NVIDIA GeForce RTX 4070) its window appears after about 0.06 seconds and its first picture after about 0.55 seconds, measured over 10 starts. It has not been tried on a PC without developer tools. The Mac export, the `.app` and the GitHub Actions workflow are written but have not run, because they need a push first.

```text
Do step 2 of the SHVLCHCK game engine: prove that a program made with it can be exported as a single file.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md and docs/dev/Engine-Design.md there, above all "Exporting a game" and "Rules for every step". Step 1 made a sample named Window that opens a window through SDL3.

First check that Visual Studio's "Desktop development with C++" workload is installed. If it is not, stop and ask csb to add it in the Visual Studio Installer.

Build:
- An "export" command in Shvlchck.Cli that compiles a program with Native AOT for win-x64 and, on a Mac, for osx-arm64.
- SDL3 built from source as a static library and linked in with the DirectPInvoke and NativeLibrary build items. Use the same SDL version as step 1.
- On macOS, a .app bundle with an ad-hoc signature.
- A GitHub Actions workflow that builds, tests and exports on Windows and on an Apple Silicon Mac after a push to development or main, and keeps the exported programs as downloads. It must need no secrets.
- SDL's license notice in docs/NOTICES.md.
- The results in the "Still unproven" table of .github/agents/SHVLCHCK-Export.agent.md.

You may download the SDL source from the official libsdl-org/SDL releases on GitHub, and the .NET packages Native AOT needs from NuGet.

If static linking still fails after you have tried to fix the real cause, use the fallback in the design, which is the .exe plus SDL3.dll. Record what failed and why in the design document.

Done when the exported Window.exe runs on Windows from an empty folder with nothing beside it, or with only SDL3.dll if you used the fallback. Report its size and start time. The Mac build can only run after csb pushes, so tell csb where to find its result and what to check on a real Mac.
```

### Step 3: Draw sprites and a model together

**Model:** `claude-opus-5-6` · **Effort:** xhigh · **Why:** adding 3D to a 2D renderer later would mean rewriting it, so this step gets the most thought.

**Result:** done on 2026-12-23 for Windows. `dotnet run --project games/MixedScene/src` shows a turning crate with sprites behind it, in front of it and passing through it, and the space bar switches the view. Tests draw both views without a window and compare them with saved pictures. The exported `MixedScene.exe` is 4.3 MB and draws exactly the same pictures. Windows' own checks for Direct3D mistakes were not used, because its optional Graphics Tools are not installed on csb's PC. Nothing was tried on a Mac or on another graphics card.

```text
Do step 3 of the SHVLCHCK game engine: draw sprites and a 3D model in the same scene.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md and docs/dev/Engine-Design.md there, above all "Drawing 2D and 3D together" and "Rules for every step". Steps 1 and 2 made the window, the game loop and the export command.

Look at the drawing code of FNA, Monogame-Extended, Apos.Shapes and stride for ideas. docs/dev/Reference-Catalog.md says where they are.

Build in Shvlchck.Graphics:
- Loading PNG images into textures, with a decoder of our own in C#.
- Sprites with position, size, rotation, tint, a region of a sheet, a draw layer and pixels per unit, drawn in large batches.
- Simple textured meshes made in code. Loading model files comes later.
- One camera type with a flat and a perspective view, and conversion between screen and world positions.
- One depth buffer shared by sprites and meshes, with see-through things sorted from back to front.
- Shaders written in HLSL and converted ahead of time with SDL_shadercross for Direct3D 12 and Metal. Keep the converted files in the repository, and write down the exact converter version and how to run it.
- Drawing without a window into an image that can be saved as a PNG.
- A sample named MixedScene: sprites in front of, behind and passing through a turning cube, with a key that switches between the flat and perspective views.

You may download SDL_shadercross and the tools it needs from the official libsdl-org repositories, Microsoft's DirectXShaderCompiler releases and KhronosGroup's SPIRV-Cross. Make any test art yourself.

Done when MixedScene runs on Windows, a test draws it without a window and compares the picture with a saved one within a small tolerance, and you have looked at the screenshots yourself and confirmed the overlaps are right. Report how many sprites it draws at 60 frames a second, whether drawing creates garbage each frame, and whether the exported version still works.
```

### Step 4: Load and check game data

**Model:** `claude-opus-5-6` · **Effort:** medium · **Why:** every game depends on the file formats, but the design already settles most of it.

**Result:** done on 2026-12-23 for Windows. `dotnet run --project tools/Shvlchck.Cli -- check games/MixedScene` checks a sample's data. All three samples start from a `game.json`, and the pictures of MixedScene did not change. The exported `MixedScene.exe` is 7.3 MB, up from 4.3 MB. It read its data from the pack inside it, alone in another folder, and drew exactly the same pictures. A test program was stopped 25 times while it was saving, and its save was complete every time. A power failure was not tried, and nothing was tried on a Mac.

```text
Do step 4 of the SHVLCHCK game engine: load game data from outside the engine, and check it.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md and docs/dev/Engine-Design.md there, above all "Data outside the engine" and "Rules for every step". Steps 1 to 3 made the window, the game loop, the export command and drawing.

D:\Repositories\SHVLCHCK_DEV\Other\Dungine is an older engine of csb's that shows how they like to keep data outside the engine. Use it for ideas only and do not reuse its code.

Build in Shvlchck.Core, with nothing that needs a window:
- Reading JSON strictly with .NET's source-generated reader. Every error gives the file, the line, what was expected and how to fix it.
- The game.json format, with a formatVersion.
- JSON schemas generated from the C# types, saved in the repository, and a test that fails when they are out of date.
- One way to read data that works the same for a loose folder and for a pack file. File names must match exactly, including upper and lower case, on every system.
- A pack file format of our own with an index, read in place and never unpacked. A damaged pack must give a clear error.
- Reading and writing player settings and saves in the player's own folder, written so that a crash cannot leave a half-written file.
- "check" and "pack" commands in Shvlchck.Cli. "check" lists every problem at once.

Change the samples to start from a game.json file, and move the art of MixedScene from the program into its data folder. The tests in tests/Shvlchck.Samples.Tests compare MixedScene with saved pictures, which must stay the same.

The export command stops when a program needs a second file, so build each sample's pack into the program.

Done when the tests cover good data, each kind of mistake, wrong upper and lower case, and damaged packs, and an exported sample still reads its data. In your report, show csb three real error messages from deliberately broken files, and the command to try it themselves.
```

### Step 5: Make Breakout playable

**Model:** `claude-opus-5-6` · **Effort:** medium · **Why:** the game is small and well known, and the hard parts are already in place.

**Result:** done on 2026-12-23 for Windows. `dotnet run --project games/Breakout/src` starts the game with its three levels. Tests cover the bounces, scoring, winning and losing. They play 300 games with random bricks, angles and speeds in which the ball never enters a brick and always comes back, show that every level can be won, and replay a recorded game of 17,090 steps through all three levels with exactly the same result. Another recording was made with the mouse in a real window and played back there. The exported `Breakout.exe` is 7.8 MB and played the same recording alone in another folder. Real key presses in a window, a real gamepad, and how the game feels need a person, so csb has to try those. Automatic tests cover keys and gamepads with pretend ones. Nothing was tried on a Mac.

```text
Do step 5 of the SHVLCHCK game engine: make a playable Breakout-style game with it.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md and docs/dev/Engine-Design.md there, including "Rules for every step". Steps 1 to 4 made the window, the game loop, the export command, drawing and data loading.

This is the first real game, and its purpose is to prove the engine. Put it in games/Breakout. Give the games folder the same Directory.Build.props and Directory.Build.targets as the samples folder, so that games can be exported. Code that only Breakout needs stays in the game, even if it looks reusable. Step 11 decides what moves into the engine.

Build in the engine:
- Input from keyboard, mouse and gamepad, through named actions such as "move-left" that data files connect to keys and buttons. This replaces Game.KeyPressed and the Key type, which step 3 added as a stand-in. Change the MixedScene sample to use an action.
- Recording input to a file and playing it back.

Build in the game:
- A paddle, a ball, walls, and bricks that take one or more hits. Where the ball hits the paddle changes its angle. The ball must never pass through a brick or get stuck in an endless loop.
- Lives, a score, winning a level and losing the game. Show them with simple shapes for now, because text comes in step 6.
- At least three levels, each in its own JSON file, with brick types, speeds and colors in data files as well. "Add a kind of data file" in docs/dev/DEVELOPMENT.md shows how. Data files cannot hold colors yet, so teach Shvlchck.Core to read them as text such as "#2b2b2b".
- Simple original art, made by you.

Keep the rules separate from drawing, so that tests can play the game without a window.

Done when csb can play all three levels on Windows with a keyboard, mouse or gamepad, "check" passes, and tests cover the bounces, scoring, winning and losing, plus one recorded game that ends the same way every time. In your report, give the command to play, and one level file csb could edit to see a change.
```

### Step 6: Add sound, text and menus

**Model:** `claude-opus-5-6` · **Effort:** medium · **Why:** three small, separate parts with clear results.

**Result:** done on 2026-12-23 for Windows. `dotnet run --project games/Breakout/src` starts with a title screen and has settings, pause, results and five high scores that are kept. Every text, volume, place and color of the menus is in `data/menus.json` and `data/sounds/sounds.json`. The recording from step 5 still ends the same way. A second one goes through the menus, changes the volumes, pauses and loses. The exported `Breakout.exe` is 10.0 MB and played it alone in another folder. Nobody has heard the sounds yet. The numbers show that they are not too loud, start and end in silence, and that the tune repeats without a jump. Real key presses, a real gamepad and full screen in Breakout need a person. Nothing was tried on a Mac.

```text
Do step 6 of the SHVLCHCK game engine: add sound, text and menus, so that Breakout becomes a complete small game.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md and docs/dev/Engine-Design.md there, above all "Sound and text" and "Rules for every step". Step 5 made a playable Breakout in games/Breakout, and named actions for keyboard, mouse and gamepad.

For ideas, look at Duack for sound and FontStashSharp for text. docs/dev/Reference-Catalog.md says where they are.

Build in the engine:
- Shvlchck.Audio: loading WAV files, and a mixer of our own that plays many sounds at once with volume, left-right position and pitch, plus separate volumes for music and effects. SDL3 sends the result to the speakers. The mixer must be testable without a sound device, and a missing sound device must not stop the game.
- Drawing in screen space, on top of the world, which the engine cannot do yet.
- Text drawn from an image font described by a JSON file, on the screen or in the world, with measuring and wrapping.

Build in the game:
- Sounds for the paddle, walls, bricks, losing a ball and winning, plus a short looping tune. Make them all yourself with code.
- A title screen, pause, game over and a settings screen with volume and full screen. Keyboard, mouse and gamepad must all work in the menus.
- Score and lives as text instead of the bars and balls in games/Breakout/src/Drawing/StatusPainter.cs, and high scores that are still there after a restart. PlayerFiles in Shvlchck.Core keeps files in the player's own folder.

Keep every volume, size, position, color, timing and text of the menus in data files, and move what games/Breakout/src/data/art/look.json holds for the score and lives along with it.

Keep the menu code in the game. Do not build a user interface library yet.

Done when csb can start Breakout, change the volume, play, pause, lose, see a high score, and still see it after restarting. The recorded game in tests/Shvlchck.Breakout.Tests must still end the same way, or be recorded again if the title screen changes its input. Tests must cover the mixer, text measuring and high score saving. You cannot hear the result, so tell csb exactly which sounds to listen for.
```

### Step 7: Let AI run and check games

**Model:** `claude-opus-5-6` · **Effort:** high · **Why:** this is what sets the engine apart, and it needs good judgment about what another model will find confusing.

**Result:** done on 2026-12-23 for Windows. `dotnet run --project tools/Shvlchck.Cli -- run games/Breakout --input tests/Shvlchck.Breakout.Tests/Recordings/menus-and-losing.json --screenshots 0,450,end` plays 700 steps in about 0.3 seconds. Two runs gave the same state and the same pictures, byte for byte. `new` makes a small game about catching stars that builds, runs, and passes `check` and its own four tests. One trial game was exported, and its `.exe` gave the same state and picture as the normal build. Another got a new kind of data file by following the steps in the guide, but the Claude that did this had written the guide. Several names in the public API changed, and [the making of 26.12.0.3](makingof/R26.12.00.03.md) lists them with the reasons. Step 9 has the guide read by a model that does not know the engine. Nothing was tried on a Mac.

```text
Do step 7 of the SHVLCHCK game engine: let an AI run a game, check it and learn the engine without help.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md and docs/dev/Engine-Design.md there, above all "AI first" and "Rules for every step". Breakout, in games/Breakout, is complete. It starts with a title screen, so input has to choose "Play" first. tests/Shvlchck.Breakout.Tests/Recordings/menus-and-losing.json does that. Runs and recordings must not read or change the player's own settings and high scores. The engine can already record input and play it back, and GameRunner.TakeScreenshot draws a game without a window after playing part of a recording. "Input" in the design explains recordings.

AI models will write most of the games made with this engine, and none of them has seen it before.

Build:
- A "run" command in Shvlchck.Cli that plays a game without a window, faster than real time, for a chosen number of steps, with a chosen starting number and recorded or written input. It can save screenshots at chosen steps and the game's state as JSON. It exits with a clear code when something fails.
- A simple written input format, so that a model can say "hold left for 30 steps" without recording anything.
- Random numbers in Shvlchck.Core that always follow from the starting number. The engine has none yet.
- A small, clear way for a game to say what goes into its state.
- A "new" command that creates a small game that runs right away, with its data folder and one test.
- docs/man/AI-Guide.md: how to create, run, check and export a game, the main ideas, the common mistakes and complete short examples. A model should be able to read it in one go. The tests must build every example.
- A review of the public API and the error messages from the view of a model that knows only the guide. Fix confusing names now, while only Breakout depends on them.

Done when one command plays a recorded Breakout game without a window, gives the same final state every time on this PC, and saves screenshots that you have looked at. "new" must create a game that builds, runs and passes "check". In your report, list the API names you changed and why.
```

### Step 8: Export Breakout

**Model:** `claude-opus-5-6` · **Effort:** medium · **Why:** step 2 already solved the hard part, and this adds the data and the finishing touches.

**Result:** done on 2026-12-23 for Windows. `dotnet run --project tools/Shvlchck.Cli -- export games/Breakout` makes one `Breakout.exe` of 10.3 MB with its own name, icon, version and publisher. It ran alone in an empty folder that it could not write to. A newer export in the place of an older one used its new data at once and still showed the old high score. Without a usable graphics card it shows a message that says so. These runs were on a hidden desktop of csb's PC, with mouse clicks sent by a script. It has not been tried on a PC without developer tools, and the Windows warning for downloaded files has not been seen. The GitHub workflow exports Breakout for both systems, but has not run since that change. Nobody has started it on a Mac.

```text
Do step 8 of the SHVLCHCK game engine: export Breakout as a game that players can start.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md and docs/dev/Engine-Design.md there, above all "Exporting a game" and "Rules for every step". Step 2 proved the export with a small sample, and its results are recorded in the design document. Step 4 made the export check the data, pack it and build the pack into the program.

Players should start "Breakout", not the engine.

Build:
- A test of the data in the exported game: it must come from the pack inside the program, and a problem that "check" finds must stop the export. Both already work for the samples.
- The game's own name, icon, version and publisher, taken from game.json. Today the export takes the version from the project instead. Make a simple original icon.
- Exported games leave out the development options and never write next to themselves. Today an exported game still understands --headless, --record and --play, which GameArguments in src/Shvlchck.Engine reads.
- The license notices an exported game must include, available to the player.
- A clear message when the game cannot start, for example when the graphics card is not supported.
- The Mac export added to the GitHub Actions workflow.
- docs/man/Exporting.md: how to export a game, and what players see when they open an unsigned game on Windows and macOS.
- The results in the "Still unproven" table of .github/agents/SHVLCHCK-Export.agent.md.

Done when Breakout.exe runs on Windows from an empty, read-only folder, with nothing beside it unless the design document says step 2 used the SDL3.dll fallback. Replacing it with a newer export must use the new data at once and keep the high scores. Tell csb what to check on a Mac after pushing, and do not call macOS supported until csb confirms it on a real one.
```

### Step 9: Have a new AI build a game

**Model:** `claude-sonnet-5-6` · **Effort:** medium · **Why:** this tests the engine, not the model. If a mid-priced model can build a game from the guide alone, "AI first" works.

```text
Do step 9 of the SHVLCHCK game engine: build a small game using only its guide, to find out whether the guide and the engine are good enough.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Read AGENTS.md, "Rules for every step" and "Step 9" in docs/dev/Engine-Design.md, and docs/man/AI-Guide.md.

This is a test of the engine and not of you, so work like someone who has only just found it. Until the game is finished, do not read the engine's source in src/, the Breakout game in games/, or the rest of the design document. Use only the guide, the documentation comments your tools show, the JSON schemas, the error messages and the commands. When you get stuck, write down what you were trying to do, what you expected and what happened. If you truly cannot continue without reading the source, note it, read as little as possible, and carry on.

Build a Pong-style game in games/Pong for one player against the computer:
- Create it with the "new" command, which puts the project, the code and the data in games/Pong/src. Keep everything needed to work on the game in there.
- Keep speeds, sizes, positions, timings, colors, texts and the winning score in data files.
- Give it sound, a score, a title screen and a winner screen.
- Test its rules, and use the "run" command to play it without a window and look at the screenshots.
- Export it for Windows, which puts it in games/Pong/release, and correct games/Pong/docs/manual.md so that it explains your game and its controls.
- Add the game to games/README.md, with links to its manual, source and download. A test fails until it is there.

Do not change the engine while you build. When the game is finished, you may read everything. Then write docs/dev/Engine-Feedback.md, listing every problem you noted, the worst first, each with a suggested fix. Fix the mistakes in the guide, and leave engine changes for step 12.

Done when csb can play Pong on Windows, its tests and "check" pass, and the feedback is written. In your report, say plainly how often you had to read the source, and the three things that slowed you down most.
```

**Result:** done on 2026-12-24 for Windows. `games/Pong` is a game called Paddle Duel, which has its own name because Pong is another company's. Sonnet 5.6 built it from the guide without reading the engine's source. It did read the current making-of file, which it has to add to and which tells some of the history of the engine and Breakout. [Engine feedback](Engine-Feedback.md) lists ten problems; the worst are that sound cannot be checked, that nothing helps to make sounds and pictures, and that a run cannot react to the game. The guide now says what it left out. csb has not played or heard the game yet.

### Step 10: Write the README and manual

**Model:** `claude-sonnet-5-6` · **Effort:** medium · **Why:** the facts exist by now, so this is careful writing rather than design.

**Result:** done on 2026-12-24. [The front page](../../README.md), [the manual](../man/README.md), [the roadmap](../ROADMAP.md) and [the known issues](../KNOWN-ISSUES.md) are written, and the badge lists only Windows. The commands in the new documents were run on Windows in a fresh copy of the repository. The changelog, the release notes, the FAQ and the contributors page are still the repository template, so the front page does not link to the changelog or the FAQ. There is no website or demo address yet. No code changed.

```text
Do step 10 of the SHVLCHCK game engine: write its front page and manual.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md and docs/dev/Engine-Design.md there, including "Rules for every step". AGENTS.md names one specialist file for the root README and another for all other documentation. Use both.

The engine now has two small games, games/Breakout and games/Pong. The README still has a placeholder description and links that lead nowhere.

Write:
- README.md: what the engine is, who it is for, what works today, a screenshot, and how to build and play Breakout. Point visitors to games/README.md, which lists every game and test program with its manual, source and download. Say clearly that it is at an early stage. Remove Linux from the platform badge, because it is not supported yet, unless csb has said to keep it. List macOS as supported only if the design document says it was checked on a real Mac.
- docs/man/README.md: a manual that starts with making a first game, then explains drawing, input, sound, text, data and exporting. Link to docs/man/AI-Guide.md and docs/man/Exporting.md instead of repeating them.
- docs/ROADMAP.md: what is done and what comes next, taken from the design document.
- docs/KNOWN-ISSUES.md: the real ones, from the design document and docs/dev/Engine-Feedback.md.

Do not change any code. If the documentation and the code disagree, describe what the code does and report the difference.

Done when you have run every command you wrote on Windows, every link between files works, and no placeholder text is left in the files you changed. In your report, list any link that needs something from csb, such as a website address.
```

### Step 11: Learn from the first two games

**Model:** `claude-opus-5-6` · **Effort:** high · **Why:** it decides what becomes a lasting part of the engine.

**Result:** done on 2026-12-24. [What the first two games taught us](#what-the-first-two-games-taught-us) has the decisions about the code, the problems and the mistakes in this plan. Two steps were too large and are now four, so the plan ends with step 19. The step that builds the courses goes to Sonnet, because step 9 showed that it can build a game from the guide. The steps with menus and sounds stay with Opus, because they change the engine, which Sonnet has not done yet. That choice rests on tests and screenshots only: csb has not played Paddle Duel yet. The prompt below has the old numbers of the steps. No code changed.

```text
Do step 11 of the SHVLCHCK game engine: decide what the first two games taught us, and correct the plan for the marble game.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, all of docs/dev/Engine-Design.md, docs/dev/Engine-Feedback.md and the files in docs/dev/makingof/. Then read the engine and both games, games/Breakout and games/Pong.

This is a planning step. Change documents only, not code. csb has already chosen the marble game and its size. "The marble game" and steps 12 to 17 plan it. Do not reopen that choice.

Do this:
- List the code in the games that another game would reuse, such as collisions, screens or menus. For each, say whether it should move into the engine now, move later or stay, and why. Prefer moving only what both games needed.
- Sort the problems in Engine-Feedback.md into fix now, fix later and leave.
- Write both results into the prompt of step 12, so that it names exactly what to move and what to fix.
- Say which parts of the design turned out wrong, and correct them.
- Check whether SDL 3.6 has been released, and say whether we should move to it and when.
- Read steps 13 to 17 again with what you now know, and correct them where they are wrong or too large. Keep their form: what csb can see at the end, a model, an effort level, a reason and a complete prompt that makes sense to a Claude that has seen nothing else.
- Say whether steps 15 and 16 can go to claude-sonnet-5-6, judged by how step 9 went.

Done when the document is corrected and step 12 is marked Next. In your report, summarize what moves into the engine, what you changed in the plan and why, and the decisions that are csb's to make. Include the full text of every prompt you changed.
```

### Step 12: Move shared code into the engine

**Model:** `claude-opus-5-6` · **Effort:** medium · **Why:** step 11 has already decided what moves, and the tests of both games show whether anything broke.

**Result:** done on 2026-12-24 for Windows. All four games run on the moved code. Breakout lost 46 lines of C#, Paddle Duel 32, and Starter and Space Rocks 19 each. 48 pictures of the four games, in a wide, a normal and a narrow window, are the same byte for byte before and after, and Breakout's recordings end the same way. The moved camera width takes the place of `FieldCamera` in Breakout and `FitFieldIntoWindow` in Paddle Duel. [Problems found while building Paddle Duel](#problems-found-while-building-paddle-duel) says what came out about the gamepad test. Nobody has listened to the games since, and nothing was tried on a Mac.

```text
Do step 12 of the SHVLCHCK game engine: move the code that Breakout and Pong share into the engine, and fix the worst problems that building Pong found.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, including "Rules for every step" and "What the first two games taught us", which gives the reason for everything below. The problem numbers are those of docs/dev/Engine-Feedback.md.

Do these things and nothing more.

First, before you move anything:
- Pong has no recording. Add a test that plays a whole match with written input and a fixed seed, and checks how it ends.
- Save screenshots of Breakout, Pong, Starter and SpaceRocks with the "run" command, in a wide, a normal and a narrow window (--size), to compare with later.

Move into the engine:
1. A smallest width for the camera (problem 8). Today Camera in Shvlchck.Graphics has only ViewHeight. Add a width that must always be visible, which a game can leave out. The camera then shows more height when the window is narrow. It must work for drawing, WorldToScreen and ScreenToWorld, in flat and perspective views. The camera learns the shape of the picture only when it is used, so the work belongs in CameraPose. Then delete FieldCamera from Breakout, which its mouse control also uses, and FitFieldIntoWindow from Pong.
2. The data record PicturePart, a rectangle in a picture. Breakout, Pong, Starter and SpaceRocks each have the same copy. Move it to Shvlchck.Graphics, next to PixelRegion.
3. The data record for a sound file with its volume. It is EffectSound in Breakout and SoundEntry in Pong. Move one version to Shvlchck.Audio under one clear name. Choosing and playing sounds stays in the games, because Breakout also picks a pitch and a side.
The JSON files of the games stay as they are. Their schemas may get other descriptions.

Fix:
4. Sound can be checked without hearing it (problem 1). A test with HeadlessGame can ask which effects and music started, and in which step, with the file's name, volume, pan and pitch. The "run" command writes the same list to state.json, but does not print all of it. Two equal runs must still give the same file, byte for byte. Music that a game asks for in every step is listed only when it changes. Nothing is collected while a person plays. Then add a test to Breakout and to Pong that a hit is heard.
5. All schemas that changed are reported at once (problem 6). SavedSchema in tests/Shared stops at the first one. Let it take all of a game's schemas and give one message with every command to run. Use it in every test that checks several schemas.
6. The comment "When a record in DataFiles.cs changes" is above the wrong test in the tests of Starter and SpaceRocks (problem 9). Move it to the test of the schemas.
7. The test AStickHasAStrengthAndIgnoresSmallMovements failed once (problem 10). Look for the cause. One possibility that nobody has checked: InputDevices opens every gamepad that is connected to the PC and uses the strongest value of all of them, so a real one can change what the test reads. Make the gamepad tests independent of the PC they run on. If that is not the cause and you cannot find it, say so.
8. The help and the errors of tools/Shvlchck.Cli use SpaceRocks as an example of a new name, but that game exists, so the example fails. Use StarCatch, as the guide does. Add a test that no game in games/ has the name that the guide uses.

Leave these alone: menus, settings and high scores (they move in step 17), collisions, and the template of the "new" command, apart from what points 2, 5 and 6 change in it.

Design each new part for someone who knows only docs/man/AI-Guide.md: one way to do each thing, small and predictable names, and errors that say how to fix the problem. Everything a person may want to tune stays in the games' data files. Update docs/man/AI-Guide.md, its tested examples, its advice about fitting a field into the window and its list of what the engine does not have. Update docs/KNOWN-ISSUES.md too.

The games must play exactly as before. Breakout's recordings in tests/ must still end the same way.

Done when all games run on the moved code, all tests and "check" pass, and the screenshots from before and after look the same. In your report, list what moved, how much code each game lost, and what you found out about the gamepad test.
```

### Step 13: Roll a marble

**Model:** `claude-opus-5-6` · **Effort:** xhigh · **Why:** later games will be built on this physics, and its mistakes are hard to see and expensive to fix.

**Result:** done on 2026-12-24 for Windows. A marble rolls over a test course with a crest, a valley, a ramp, walls, a gap and open edges, pushed with the keyboard or a gamepad. [What step 13 settled](#what-step-13-settled) describes the physics and what was found out about .NET. Every test that the prompt asks for passes, among them 8,000 random runs. They found one mistake while it was built: a bouncing marble gained a little energy, because gravity was turned around in the bounce too. The course is drawn from the same triangles that the marble rolls on. csb played it the same day and said that it looks great. The comparison of Windows and Mac has not run, because it needs a push.

```text
Do step 13 of the SHVLCHCK game engine: make a marble that rolls well.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, including "Rules for every step" and "The marble game".

The game: roll a marble to the finish of a 3D course before time runs out. The view is slanted from above. This step makes only the rolling, on fixed ground. Moving platforms, bumpers and other marbles come in step 14, light in step 15, real courses and the clock in step 16, menus in step 17 and sounds in step 18.

Create the game with the "new" command. Use the name csb has chosen for it, or MarbleRun if there is none, and use that name wherever this prompt says MarbleRun. Remove everything that belongs to the star-catching game it is a copy of. Correct its docs/manual.md and add it to games/README.md, because a test fails until it is there. Say there that it is not finished. Its download comes in step 19.

Build the physics in games/MarbleRun/src/Physics. It may use Shvlchck.Core and nothing else, and must not know anything about this game, because step 19 moves it into the engine. Write it ourselves, in our own way. Study these for ideas first, and record what you use in docs/dev/Inspiration.md. They are in D:\Repositories\SHVLCHCK_DEV\Physic, which is read-only:
- box3d, the main one. src/mesh_contact.c decides what happens at the edges between triangles, src/height_field.c does the same for grids of heights, and src/contact_solver.c has rolling resistance and bounces that cannot add energy. shared/ghost_collisions.h and the DiagonalRoll sample in samples/sample_ghost.cpp show how to test for bumps on seams.
- joltphysics. Docs/Architecture.md has "Ghost Collisions", "Continuous Collision Detection" and "Deterministic Simulation". Jolt/Physics/Collision/ActiveEdges.h marks which edges are real.
- reactphysics3d for a simpler contact solver, and jitterphysics2 for the same subject in C#.

The physics needs:
- Balls that roll, slide, spin, bounce and fall.
- Fixed surfaces made of triangles: floors, slopes, walls and edges, with their own friction, bounciness and rolling resistance.
- One connected surface for the whole floor of a course, with shared corners. Work out once, when it is made, which edges are real and which are only seams. A ball must never be pushed by a seam.
- Several small moves within each step for a fast ball, so that it neither passes through anything nor loses time when it hits something.
- A way to skip surfaces that are far away, so that large courses stay fast.
- The same result on Windows and Mac, if that can be had cheaply. Use no sine, cosine or similar function of the system inside a step, and do not let the order of anything depend on chance. Find out whether .NET rounds the same way on both, and whether the methods of System.Numerics that you use may give different results on different processors.
Step 14 adds moving surfaces, balls that push each other and areas that notice a ball, so leave a sensible place for them but do not build them. Do not build boxes that tumble, joints or vehicles at all.

Build in the engine:
- A ball shape in MeshData, next to CreateBox, with texture coordinates. Today a box is the only ready-made shape.

Build in the game:
- Pushing the marble with the keyboard or a gamepad stick. Up is always up on the screen, whatever the angle of the view is.
- A camera that follows the marble smoothly. Its angle, distance and speed are in a data file. Keep it in a class that knows nothing about the game, because it may move into the engine as well.
- The first part of a course format in JSON: a grid of heights, slopes and gaps that a person can read in a text editor, the start and the walls. Leave room for the pieces of step 14, checkpoints and a finish.
- One plain test course with flat ground, slopes up and down, a crest, a valley, walls, a gap and an edge to fall from. A marble that falls returns to the start. Draw it in plain colors with darker sides. The marble needs a pattern, so that its rolling can be seen.
- Everything that changes how the marble feels in one data file: gravity, push, friction, rolling resistance, bounciness, size and highest speed.
- ReportState with the marble's place, speed and whether it touches the ground.

Tests must show, without a window, that:
- a marble rolling over the seams between flat tiles does not bump, change direction or lose more speed than on one large tile, along the grid and diagonally,
- no contact ever pushes in a direction that lies outside the surfaces under the marble, on flat ground, over a crest, through a valley, along a wall and at a cliff,
- a marble at the highest speed does not pass through the thinnest floor or wall, from many angles,
- a marble at rest stays at rest, and none ever gains speed from nothing,
- rolling down a slope matches the known formula for a solid ball,
- thousands of random runs never give an impossible position or an endless loop,
- the same recording always ends exactly the same way.

Let the GitHub workflow compare Windows and Mac. Its two jobs cannot see each other's results, so let each upload the exact end of the same recorded run, and let a third job compare them. A difference is reported but does not fail the build.

Done when csb can roll the marble around the test course on Windows and all of this is tested. In your report, give the command to play, how much of each step's time the physics takes, and the values csb should try first to change the feel. Ask csb to play it and say how it feels before step 14 starts, because everything after it depends on that.
```

### Step 14: Add the moving pieces

**Model:** `claude-opus-5-6` · **Effort:** high · **Why:** it extends the physics that later games will use, but step 13 has already settled the hard part.

**Result:** done on 2026-12-24 for Windows. A platform carries the marble over the gap of the test course, a bumper pushes it back, and two loose marbles can be pushed around. [What step 14 settled](#what-step-14-settled) describes how it works, what it costs and what the physics cannot do. Every test that the prompt asks for passes, and all tests of step 13 still do. The random tests found three mistakes while it was built: a rough platform got stuck on a marble that it pushed over rough ground, a marble put into another one could be pushed through the floor, and marbles that had almost stopped could lose their place altogether. A second recording uses every piece, and the workflow compares it too, but that has not run yet, because it needs a push. csb has not played with the new pieces yet.

```text
Do step 14 of the SHVLCHCK game engine: add moving platforms, bumpers and loose marbles to the marble game.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, including "Rules for every step" and "The marble game". The marble game is in games/. Its marble rolls on one test course with fixed ground, and csb has played it. If csb said how it should feel and that is not done yet, change the values in its data file first. If csb has not said anything about the feel, ask before you start.

The physics is in the game's src/Physics folder. It may use Shvlchck.Core and nothing else, and must not know anything about this game, because step 19 moves it into the engine. Write it ourselves, in our own way, and record ideas from other projects in docs/dev/Inspiration.md. Box3D in D:\Repositories\SHVLCHCK_DEV\Physic, which is read-only, is the main reference.

Add to the physics:
- Balls that push each other.
- Moving surfaces that carry a ball along, also up, down and to a stop, and that push it when they hit it from the side.
- Surfaces that push a ball away with a set strength, for bumpers.
- Areas that notice when a ball enters or leaves.
Do not build boxes that tumble, joints or vehicles.

Add to the game:
- The rest of the course format: lists of bumpers, moving platforms with their path and timing, and loose marbles. Leave room for checkpoints and a finish.
- One of each on the test course, in plain colors. Platforms are drawn between two steps as smoothly as the marble.
- What a course must have that a schema cannot say, such as a platform with at least two different points on its path, is checked when the course is read. The error names the file and says how to fix it. A test reads every course.

Tests must show, without a window, that:
- a marble at rest on a platform stays in its place on it, while the platform moves, turns around and stops,
- a marble at the highest speed does not pass through the thinnest platform, also when both move toward each other,
- a marble between a platform and a wall never ends up inside either or gets an impossible speed,
- marbles that hit each other never gain speed from nothing,
- an area reports each entry and each exit once, also for a very fast marble,
- every test of step 13 still passes, and a recording with all pieces always ends exactly the same way. Add it to the comparison between Windows and Mac.

Done when csb can use every piece on the test course on Windows. In your report, give the command to play, how much of each step's time the physics takes now, and what the physics cannot do.
```

### Step 15: Light the course

**Model:** `claude-opus-5-6` · **Effort:** high · **Why:** every later 3D game will use this lighting, and it changes the renderer that all games share.

**Result:** done on 2026-12-24 for Windows. The test course is lit, marbles, walls, the bumper and trees throw shadows, and a few test sprites stand on it. [Light and shadows](#light-and-shadows) has the decisions, their reasons and the frame rates, and [What step 15 settled](#what-step-15-settled) says what changed in the game. The saved pictures of MixedScene did not change, and 21 pictures of the seven other games and samples are the same byte for byte. Two new saved pictures show light, shadows and standing sprites. Not reached: the platform's shadow cannot show where it will be, because the platform moves only over a gap. The light has never been drawn on a Mac. csb said that it looks right.

```text
Do step 15 of the SHVLCHCK game engine: add light, shadows and standing sprites.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md and docs/dev/Engine-Design.md, above all "Drawing 2D and 3D together", "Rules for every step" and "The marble game". The marble game is in games/ and has one test course in plain colors, with a moving platform, a bumper and loose marbles. Its CourseMesh class darkens the sides of everything by itself, which real light replaces.

For ideas, look at stride and godot. docs/dev/Reference-Catalog.md says where they are.

What the renderer lacks today, all in src/Shvlchck.Graphics:
- MeshVertex has a position, texture coordinates and a color, but not which way the surface faces. Light needs that. It is a public type that MixedScene and the guide's examples use, so choose a way that keeps simple meshes simple to write.
- The shaders that color the pixels get no values from the game, such as the light's color.
- The depth buffer is cleared for each draw layer and not kept, so shadows need a drawing pass and a texture of their own. Decide what light and shadows do across layers.

Build in Shvlchck.Graphics:
- One light from a direction, like the sun, with a color, and a softer light from everywhere. Meshes can be lit or not. Decide how colors are mixed for lighting, because the engine mixes them today in the values that image files store. Write the decision and its reason in the design document.
- Shadows from that light, on every lit mesh. They must be steady while the camera moves.
- Sprites that turn to face the camera, or that stand upright and turn only around the vertical axis. Today every sprite faces the positive Z direction and looks squashed from above. Say in the design document how these sprites are put in order, and how they get along with light and shadows.
- Freeing a texture or mesh before the game ends. Using a freed one must give a clear error.

If this turns out to be too much, finish light and shadows first, and say what is left.

Games that use none of this must draw exactly as before. The saved pictures in the tests must not change.

Then use all of it in the marble game: a lit course, a shadow under everything that moves, which shows how high the marble is and where a platform will be, and a few test sprites standing on the course. Colors, light direction and strengths are in data files.

Keep the shaders in HLSL and convert them with the "shaders" command. Update docs/man/AI-Guide.md with tested examples.

Done when csb can roll the marble around the lit course on Windows, new saved pictures cover light, shadows and standing sprites, and you have looked at the screenshots yourself. Report the frame rate before and after, and whether drawing makes garbage. Say plainly that Metal is untested unless the Mac build on GitHub has drawn it.
```

### Step 16: Build the three courses

**Model:** `claude-sonnet-5-6` · **Effort:** high · **Why:** this is rules and course design inside the game, which Sonnet did well in step 9, and an automatic player proves the result. The effort is higher than in step 9, because each course needs several attempts.

**Result:** done on 2026-12-24 for Windows. The marble game has three courses with a clock, checkpoints and a finish, and its name, time and messages are on the screen. An automatic player finishes all three in time, and screenshots of all three were looked at. [What step 16 settled](#what-step-16-settled) describes the rules and the courses. The engine and the physics did not change. csb has not played the courses yet, and nothing of this has run on a Mac.

```text
Do step 16 of the SHVLCHCK game engine: turn the rolling marble into a game with three courses.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, including "Rules for every step" and "The marble game". The marble game is in games/. It has the physics, light and shadows, a course format with every kind of piece and with scenery, and one test course. "What step 14 settled" says what the physics can and cannot do, and "What step 15 settled" what shadows can show. Its Area class notices a marble at a checkpoint or finish, also a very fast one.

Build in the game:
- A clock that counts down, checkpoints and a finish. A marble that falls off returns to the last checkpoint while the clock keeps running. When time runs out, the course is lost.
- Three courses, each in its own JSON file, that a good player finishes in about a minute: one that teaches rolling, one with moving platforms and bumpers, and one that is hard. Use every kind of piece at least once.
- The next course after a finish. Free the meshes of the old course with Dispose, in Update and not in Draw, before the new ones are made.
- The time left and the name of the course as text on the screen. Menus come in step 17.
- ReportState with everything an AI needs to know without seeing the picture.

Keep the rules separate from drawing. Speeds, times, sizes and colors stay in data files.

Do not change the engine. Do not change the physics either, except to fix a clear mistake: first write a test that shows it, keep the fix small and free of anything about this game, and describe it in your report. If a course needs something the physics cannot do, design the course differently.

Tests need an automatic player that steers toward a list of points and finishes every course in time, to prove that each one can be won. It looks at the game after each step and then plays a script of one step, as the guide shows under "Test". One script line can hold two directions with different strengths, such as "hold push-up at 0.8 and push-left at 0.3 for 1 step". Also test falling, checkpoints, running out of time, and one recorded game that always ends the same way. Reading a course without a start or a finish must give an error that says how to fix it, and a test must cover it.

Use the "run" command to take screenshots of all three courses, and look at them. Check that a player can see where to go next and what is dangerous. A shadow shows how high something is only where there is ground below it, so think about lower ground under jumps and platforms.

Done when csb can play all three courses on Windows and "check" passes. In your report, give the command to play and the times the automatic player needed, and name one small change in a course file that csb could try.
```

### Step 17: Give the game its menus

**Model:** `claude-opus-5-6` · **Effort:** medium · **Why:** Breakout's menus work, but as a part of the engine their names and shape will be hard to change.

**Result:** done on 2026-12-24 for Windows. `dotnet run --project games/MarbleRun/src` starts with a title screen and has a choice of course with best times, settings, pause and results. The menus are the new library `Shvlchck.Menus`, which Breakout uses too. Breakout's C# code is 604 lines shorter, and 12 pictures of its menus and what it reports are the same byte for byte as before. Its recordings end the same way. [Menus](#menus) and [What step 17 settled](#what-step-17-settled) have the decisions. Nobody has played with the new menus by hand yet.

```text
Do step 17 of the SHVLCHCK game engine: move Breakout's menus into the engine, and use them in the marble game.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "Sound and text", "What the first two games taught us", "Rules for every step" and "The marble game". The marble game is in games/ and can be won and lost on three courses, but it has no menus. games/Breakout has menus, settings and high scores of its own. The marble game is the second game that needs them, so what both use now moves into the engine.

First list what the marble game needs: a title screen, a choice of course, pause, results, settings and licenses, all usable with keyboard, mouse and gamepad. Then move only the parts that both games use. In games/Breakout/src these are the candidates:
- Menus/Menu.cs, MenuInput.cs, MenuInputReader.cs and MenuLayout.cs, and Drawing/MenuPainter.cs: choosing with keys, mouse and gamepad, volume sliders, places and drawing.
- The parts of Files/MenusFile.cs that say how a menu looks and what its items are. Texts, colors, sizes and places stay in each game's data files.
- The part of Menus/GameFlow.cs that is the same in every game, such as going from a screen to the next and back. It is mixed with Breakout's rules today, so separate it or leave it.
- The safe reading and writing in Menus/PlayerRecords.cs: a damaged file or a full disk gives a warning and never stops the game. Starter's BestScore.cs has a small version of the same.
- The settings for the two volumes and full screen, with SoundPlayer.ToLoudness, which turns a volume setting into loudness.
Breakout's high score table and its rules stay in Breakout.

Decide first which library the menus belong to. They need input, text and pictures, and no game may have to use them. Write the decision and its reason in the design document. Design the public parts for someone who knows only the guide.

Change Breakout to use the moved parts, and delete its own. It must look and play exactly as before, and its recordings must end the same way. Pong stays as it is.

Then build in the marble game:
- The screens listed above.
- The best time for each course, kept for the player.
- What ReportState says about the screens.

Update docs/man/AI-Guide.md with a short, tested example of a menu, its list of what the engine does not have, the manual in docs/man/ and docs/KNOWN-ISSUES.md.

Done when csb can start the marble game, choose a course, change the volume, play, pause, win, lose, and still see a best time after restarting. Tests must cover the menus with each kind of input, and saving best times. The recorded marble game must still end the same way, or be recorded again if the menus change its input. In your report, list the new public types and what each is for, and how much code Breakout lost.
```

### Step 18: Add sounds and scenery

**Model:** `claude-opus-5-6` · **Effort:** medium · **Why:** the engine's mixer needs a careful change, and a mistake in it can only be heard.

```text
Do step 18 of the SHVLCHCK game engine: give the marble game its sounds, scenery and effects.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "Sound and text", "Rules for every step" and "The marble game". The marble game is in games/ and has three courses and menus, but no sounds and little to look at. Its settings already set both volumes of the mixer, and MenuResponse says when a sound for a menu is due.

Build in Shvlchck.Audio:
- Effects that go on until they are stopped, and whose volume, pitch and left-right position can change while they play, without clicks. For ideas, look at Duack. docs/dev/Reference-Catalog.md says where it is. Voice.cs can already fade out and change its volume, but a game cannot reach that, because SoundMixer.PlayEffect returns nothing.
- Tests with HeadlessGame and the "run" command already say which sounds started. Let them also say when such a sound stops.

Build in tools/Shvlchck.Cli:
- A "sounds" command that makes simple WAV files from a JSON description, such as the kind of tone, its pitch from start to end, its length, how it fades and how much noise it has. csb can then tune a sound without a program or code. The descriptions are in the game's src folder but outside data/, so that they are not exported. The same description always gives the same file. Problem 2 in docs/dev/Engine-Feedback.md is the reason: the sounds of Pong were made by a script that was never put in the repository. Keep it small. It is no music program.

Build in the game:
- A rolling sound that follows the marble's speed and is silent in the air and at rest.
- Sounds for hits that depend on their strength, which each Contact of a ball says together with what it touched, bumpers, falling, checkpoints, the last seconds, finishing, losing and the menus, and a short tune that repeats. Make them all yourself with the new command. If the tune needs more than the command can do, make it with code that you keep in the repository.
- 2D sprites for scenery and for small effects, such as dust or sparks. Courses already have a "scenery" list, and look.json describes its kinds. The trees and stars there are only test pictures. Make the art yourself, and keep any code that makes it in the repository. Scenery must never hide the marble or the way.

Texts, volumes, places, colors and timings are in data files. Update docs/man/AI-Guide.md for the new sounds and the command.

Done when the finished game runs on Windows, tests cover the new mixer features and the command, and tests show that the rolling sound starts, changes and stops when it should. The recorded game must still end the same way. You cannot hear the result, so tell csb exactly which sounds to listen for and which file to change when one is wrong.
```

### Step 18b: Smooth the edges

**Model:** `claude-opus-5-6` · **Effort:** medium · **Why:** it is a small change, but it touches every pipeline and render pass, and the pictures of all other games must stay the same.

```text
Do step 18b of the SHVLCHCK game engine: smooth the edges of 3D shapes, so that the walls of the marble game show no steps along their edges.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "Drawing 2D and 3D together", "Light and shadows" and "Rules for every step". csb saw slight jaggies on some walls of Marble Run and asked for this.

Build in Shvlchck.Graphics:
- 4x multisampling (MSAA), where the graphics card keeps four samples for each pixel and mixes them at the end. It is off unless a game turns it on, and then everything is drawn exactly as today. The saved pictures of all other games must not change.
- Today SceneRenderer draws straight into the target, which is the window's next picture or the picture that ImageRenderer saves. With smoothing it needs a color texture and a depth buffer with four samples, both as large as the target and made again when the window changes its size, and the result has to be resolved into the target. Everything drawn in the same pass needs pipelines with the same number of samples: those in ScenePipelines and the ones for lit meshes in LightRenderer. SdlGpuMultisampleState, ResolveTexture and the store operations Resolve and ResolveAndStore are in the bindings already. SDL_GPUTextureSupportsSampleCount is not.
- Layers: each new draw layer, and what is drawn on the screen, starts a new render pass on the same picture with an empty depth buffer. The samples must therefore be kept from pass to pass, and resolved only in the last one. Decide whether texts and menus are drawn before or after that, and say why. They must stay as sharp as today.
- Shadows: the shadow picture keeps one sample, because it is read as a texture. Look for wrong colors along the edges of lit meshes, because with four samples a shader can be asked about a point just outside a triangle.
- Standing sprites: they are tested against the depth of each sample, so the line where a wall covers a tree gets smooth. The cut-out edges inside their pictures do not, because those come from the picture. Neither they nor the edges of shadows are part of this step.
- Screenshots from "run" and HeadlessGame use the same code as the window, so they must show the smooth edges too.
- Graphics cards: ask whether the card can do four samples for both the color format and the depth format. The window and a saved picture can have different color formats. If it cannot, draw as today and write one warning with an error code, listed in docs/TROUBLESHOOTING.md. The game must never stop because of it.

Let a game turn it on with an optional value in game.json, such as "smoothEdges": true, so that both the window and screenshots know it before anything is drawn. Without the value it is off, so existing files stay valid. Turn it on in Marble Run only.

Tests: the edge of a slanted shape has mixed colors with smoothing and none without, a sprite and a mesh in different layers still cover each other correctly, texts on the screen are the same with and without smoothing, a changed picture size works, a card that cannot do it draws as before with one warning, and all saved pictures are unchanged. The layouts of any new SDL structures are tested as the others are.

Measure what it costs in the marble game at 1280 by 720 and 2560 by 1440, and in MixedScene with it off, in the same way as the table in "Light and shadows". Add the result there, and correct "Not there yet" in that document and the line about model edges in docs/KNOWN-ISSUES.md.

Done when the walls of Marble Run have smooth edges in the window and in screenshots, all tests pass, and no picture of another game has changed. In your report, show csb the same place of a course before and after, enlarged, with a wall, the edge of a shadow and a tree in it, so that csb can see how the last two look next to the smooth walls and decide whether they need a step of their own. Say what it costs in pictures a second.
```

### Step 19: Move the physics into the engine

**Model:** `claude-opus-5-6` · **Effort:** high · **Why:** the names and shape of this library will be hard to change once other games use it.

**Result:** done on 2026-12-24 for Windows. Any game can use the physics and the following camera, and Marble Run is a download with an icon. [Physics](#physics) lists the public types, and [What step 19 settled](#what-step-19-settled) has the names that changed and the proof that the game plays as before. The guide has tested examples of a ball on a floor with a slope, a moving platform and an area. The exported game started from an empty folder, used no library from outside Windows, and closed without an error. Nobody has compared the physics with a Mac or started the game on one yet.

```text
Do step 19 of the SHVLCHCK game engine: move the marble game's physics into the engine, and release the game.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, including "Rules for every step" and "The marble game". The finished marble game is in games/.

csb has agreed that later games will need this physics, so it moves now.

Do this:
- Make src/Shvlchck.Physics from the Physics folder of the game. It depends on Shvlchck.Core only, and a game that does not use it must not carry it.
- Review every public name for someone who knows only the AI guide. Fix confusing names now, while only one game depends on them.
- Move the camera that follows into the engine, if it still knows nothing about the game.
- Leave the course format and the code that builds courses in the game.
- Change the game to use the library. It must play exactly as before, and its recordings must end the same way.
- Add physics to docs/man/AI-Guide.md with short, tested examples: a ball on a floor, a slope, a moving platform and an area that notices a ball. Add it to the manual in docs/man/ as well.
- Create .github/agents/SHVLCHCK-Physics.agent.md with the rules for changing the physics, and list it in AGENTS.md.
- Give the game an icon, bring its docs/manual.md up to date, correct its entry in games/README.md, and export it for Windows into its release folder. Give its release folder the note about the Mac version, which csb builds by hand.

Done when the exported game runs on Windows from an empty folder, all tests pass, and Breakout and Pong are unchanged. In your report, list the public types of Shvlchck.Physics and what each is for, say what the physics cannot do yet, and tell csb what to check on a Mac after pushing.
```

### Step 20: Give music loop points

**Model:** `claude-opus-5-6` · **Effort:** medium · **Why:** it is a small change, but it is in the mixer that every game uses.

**Result:** done on 2026-12-25. Music and loops play what comes before their loop points once, and then repeat only the loop. [Sound and text](#sound-and-text) has the decisions. A song that csb had exported from the editor was played through the mixer for two more passes, and every sample was equal to the file. All 33 sounds of the games give the same samples as before. csb has not listened to it yet.

```text
Do step 20 of the SHVLCHCK game engine: let music have loop points, so that its intro plays only once.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "Sound and text", "The jukebox" and "Rules for every step".

Today SoundMixer.PlayMusic in Shvlchck.Audio repeats the whole file. A WAV file can say in its "smpl" chunk where the repeating part starts and ends. csb's Soundtrack Editor writes that into the full WAV of a song, which is the intro and then two passes of the loop. Its code is in D:\Repositories\Shovelchick\SHVLCHCK_SNDTRKEDTR (branch development), which is read-only for you: see src/SHVLCHCK.Soundtrack.Export/WavFile.cs and WavExporter.cs, and docs/man/04-projects-and-exports.md.

Build:
- Reading the loop points of a WAV file. Music then plays from the start of the file and repeats only the loop. A file without them plays as today.
- A clear error for loop points that are outside the file or end before they start.
- The same for a loop from PlayLoop, if that is simpler than making the two differ. PlayEffect plays the whole file once, as today.
- Mind that the "smpl" chunk counts its end as part of the loop. Check what the editor writes, and test the seam to the sample.
- What a game, a test and state.json need to tell that music has loop points, only if they need anything.
- docs/man/AI-Guide.md, docs/man/README.md and docs/KNOWN-ISSUES.md brought up to date.

Every game must sound and play exactly as before. Make test files in the tests. Do not add the editor's songs to the repository.

Done when a test shows that the intro is played once and the loop repeats without a sample too many or too few, and csb can hear it. In your report, give a command or a few steps that let csb hear a WAV from the editor repeat correctly.
```

### Step 21: Make a song's sound

**Model:** `claude-opus-5-6` · **Effort:** high · **Why:** the library is what the next three steps build on, and one small difference anywhere in the sound is enough to miss the goal.

**Result:** done on 2026-12-25 on Windows. A project of the editor becomes the same samples as in the editor, in all six styles, and the new `song` command writes them to a WAV file. [What step 21 settled](#what-step-21-settled) has the decisions. csb has not listened to it yet.

```text
Do step 21 of the SHVLCHCK game engine: make the engine turn a project of csb's Soundtrack Editor into exactly the same sound as the editor.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "Sound and text", "The jukebox" and "Rules for every step".

The editor is in D:\Repositories\Shovelchick\SHVLCHCK_SNDTRKEDTR (branch development). It is read-only for you. To build or run any of it, work on a copy outside both repositories. It is on .NET 11 and Apache 2.0, and the libraries Core, Audio and Runtime under src/ use no outside packages. Read docs/man/04-projects-and-exports.md and 05-game-integration.md. In SHVLCHCK.Soundtrack.Core read ProjectFile.cs, Song.cs, Music.cs, Mix.cs, Tone.cs, StateSettings.cs, Stingers.cs, Catalog.cs, Arranger.cs and CoreJson.cs. In SHVLCHCK.Soundtrack.Audio read SongRenderer.cs, CompiledSong.cs, Sound.cs, Band.cs, SynthInstrument.cs, Equalizer.cs, Dsp/ and Midi/.

The editor is csb's own work, and csb said that the engine may take over its playing code. That permission does not cover other people's code. Bring over what a saved project needs in order to sound, in the engine's style and with tests, and record it in docs/dev/Inspiration.md. Leave out SoundFonts, the Ogg reader, composing, history and locks. Replace the Midi types with something smaller if that changes no sample.

This includes Dsp/LowPassFilter.cs, which is csb's own code and is written from Robert Bristow-Johnson's public Audio EQ Cookbook. Name him where the engine uses it, as the editor does. If any code looks copied from someone, stop and tell csb.

csb wants a song to sound exactly as in the editor. "Sounding exactly like the editor" in the design document says how. So change nothing that changes a sample: keep the order of the calculations, their number types and the sizes of the blocks that are rendered.

Build a library src/Shvlchck.Music that depends on Core and Audio only, with:
- Reading a project file strictly, with .NET's source-generated reader, and with errors that name the file, the place and how to fix it. It reads format number 5. An older file is an error that says to open and save it in the editor, and a newer one says that the engine is too old. Where the editor's loader fills something in, do the same. The stingers and their versions come from the file.
- The arrangement as the editor chooses it: the saved snapshot when its fingerprint matches, and otherwise arranged anew, as Arranger.cs does. A fingerprint differs only for a file edited by hand, but then the song must still sound the same.
- Rendering the song to samples at 48 kHz: the intro, then A, B, A and C, at the project's tempo and octave, with its synth voices, drums, mixer, reverb, echo, chorus, equalizers, filter and the rounding of loud peaks. A project in a sampled style plays with its synth voices. Rendering makes no garbage.
- A way to write what was rendered to a WAV file, so that csb can listen.

Keep the public names few, for someone who knows only the AI guide. Ask csb to save two or three songs in the editor. Until they are there, make projects with the editor's libraries in your copy.

Leave out playing through the speakers, the jukebox, states, stingers and dragging files, which come in steps 22 to 24.

Done when tests show that for each synth style the samples are equal to those of the editor's own code, with its effects and equalizers, on Windows, and that the arrangement and the fingerprint are the same as the editor's. Make the references with your copy of the editor, and keep them small. In your report, give a WAV file that csb can compare with the editor's export of the same project, and say how long rendering takes.
```

### Step 22: Play it in the jukebox

**Model:** `claude-opus-5-6` · **Effort:** high · **Why:** it runs on the sound thread, where mistakes crackle, and changes the mixer that every game uses.

```text
Do step 22 of the SHVLCHCK game engine: play a project of csb's Soundtrack Editor live in a new game, the jukebox.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "Sound and text", "The jukebox" and "Rules for every step". Step 21 made src/Shvlchck.Music, which turns a project into the same samples as the editor, and "What step 21 settled" says how. The editor is in D:\Repositories\Shovelchick\SHVLCHCK_SNDTRKEDTR (branch development), read-only for you. SHVLCHCK.Soundtrack.MonoGame/SoundtrackOutput.cs shows how it plays: in blocks of 512 frames, which SoundtrackPlayer.cs in SHVLCHCK.Soundtrack.Runtime renders in two calls of 256.

Build:
- A way for SoundMixer to play music that a library makes while it plays, under the music volume. It makes no garbage. Music is rendered in calls of 256 frames, whatever the sound device asks for, because the length of a call changes the samples. At full volume and with nothing else playing, the samples pass the mixer unchanged, without its rounding of loud peaks. Decide what happens when effects play over it, so that nothing crackles.
- Without a window nothing reads the mixer. Let such a run move the music on by exactly the time of each step, so that tests and state.json give the same bar and beat every time.
- What a game needs to follow the music: the section, the bar, the beat and how loud each layer is, counted from the samples and not from the clock of the computer.
- A place for songs in a game's data. The names that the editor gives its files are not allowed there, and the check command refuses JSON files that name no schema. Decide on an ending for the names of songs, and let "check" read them with Shvlchck.Music, so that it finds their mistakes.
- A game games/Jukebox, made with the "new" command, with everything of the star-catching game removed. It plays one song that ships in its data, again and again, and shows a bar for each of the 7 layers, with the section, bar and beat. Its places, sizes, colors and texts are in data files. File names in data must be lowercase. Add it to games/README.md as not finished, and correct its docs/manual.md. Export it once and check that it sounds the same, because it is compiled to native code.

Done when csb can start the jukebox and hear the song, and a test shows that what the mixer gives the sound device is equal to what the editor's player renders. In your report, say how much of the sound thread's time it takes. csb has to judge the sound.
```

### Step 23: Add states and stingers

**Model:** `claude-opus-5-6` · **Effort:** high · **Why:** changes must land on the beat while the music plays, and these are the names that later games will use.

```text
Do step 23 of the SHVLCHCK game engine: change the music while it plays, with game states and stingers.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The jukebox" and "Rules for every step". Steps 21 and 22 made src/Shvlchck.Music, which sounds exactly like the editor, and games/Jukebox, which plays a song with it. "What step 22 settled" says how SongPlayer renders the same slices as the editor's player, passes the mixer unchanged and tells its position. Changes must keep that.

The editor is in D:\Repositories\Shovelchick\SHVLCHCK_SNDTRKEDTR (branch development), read-only for you. SoundtrackPlayer.cs, GameState.cs and StingerPicker.cs in src/SHVLCHCK.Soundtrack.Runtime and Stingers.cs in src/SHVLCHCK.Soundtrack.Core say how it behaves. They are csb's own, and csb said that the engine may take them over. A change while the music plays must sound exactly as in the editor, so read "Sounding exactly like the editor" in the design document.

Build in Shvlchck.Music:
- The states of the project: intensity, muted parts, filter, and the thresholds at which layers join and leave. A change waits for the next bar, and layers fade.
- Going to a section on request, the break and ending with the outro.
- The 15 stingers, on the next beat, in the key and chord that are sounding, with the music lowered under them. Each has three versions, and none plays twice in a row. A stinger that holds no other versions has only that one. A project holds all of them.
- What a game needs to follow the music: add the state, and what is waiting for the next beat or bar, to what SongPlayer gives since step 22. The editor times its events by the clock of the computer, and picks a stinger version with random numbers of its own. The engine times them by the samples, and takes the random numbers from the game, so that every run is the same.

Build in games/Jukebox:
- A button for each state, for each stinger, and for the break and the end, usable with mouse, keyboard and gamepad. The engine's menus have no columns, so decide whether to draw the buttons in the game. Keep places, sizes, colors and texts in data files.
- The bars follow the layers, and the screen says what is waiting for the next beat or bar.

Add tested examples to docs/man/AI-Guide.md, which has one for playing a song since step 22: changing its state and playing a stinger.

Done when csb can use every button on Windows, and tests show that each change lands on the right beat and gives the same samples as the editor's player with the same change at the same moment. tools/Shvlchck.SongReferences/PlayerReferences.cs already runs the editor's player, so it can write those references. In your report, list the public types of Shvlchck.Music and what each is for, and say what csb should listen for.
```

### Step 24: Open your own songs and release

**Model:** `claude-opus-5-6` · **Effort:** medium · **Why:** small and well defined, but it touches the SDL3 layer.

```text
Do step 24 of the SHVLCHCK game engine: let the jukebox open any project, and release it.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The jukebox", "Exporting a game" and "Rules for every step". The jukebox is in games/.

Build in the engine:
- A file that is dragged onto the window reaches the game in one step, with its path, and the game can read it. Game code still reads nothing else from outside its data and the player's files. Decide what a recording and a run without a window do with it, and write the decision in the design document.

Build in games/Jukebox:
- Dragging a project onto the window plays it, crossing over from the song that plays. The mixer fades the old song out within a hundredth of a second and starts the new one at once, so decide whether that is enough. A dragged file has the editor's ending, and only songs in a game's data must end in .song. The same file dragged again is read anew, so that a change saved in the editor is heard.
- A file that is not a project, or is damaged or too new, shows a message on the screen, and the music goes on.
- The songs that ship with it can still be chosen.
- The buttons for the states come from the song since step 23. Any project can have more than 8 states, and names with characters that the font does not have, which is an error when drawing. Both must work.
- Settings for the volume and full screen, the licenses and an icon.

Then finish it: bring docs/man/AI-Guide.md, the manual in docs/man/, docs/KNOWN-ISSUES.md, docs/ROADMAP.md, games/Jukebox/docs/manual.md and games/README.md up to date, export it for Windows into its release folder, and give that folder the note about the Mac version, which csb builds by hand.

Dragging needs the screen and the mouse, so tell csb before you try it. Done when the exported jukebox runs on Windows from an empty folder and plays a project dragged onto it, all tests pass and the other games are unchanged. In your report, say what csb should check on a Mac after pushing.
```

**Result:** done on 2026-12-25 for Windows. [The jukebox](../../games/Jukebox/docs/manual.md) plays any project that is dragged onto its window, explains files that it cannot play, and is a download of 4.1 MB. All tests pass, and the other games did not change. csb has yet to drag a file with the mouse, listen, and try it on a Mac. [What step 24 settled](#what-step-24-settled) has the decisions.

### Step 25: Run and jump

**Model:** `claude-opus-5-6` · **Effort:** xhigh · **Why:** everything else in the game stands on how moving feels, and its mistakes at corners and slopes are hard to see.

```text
Do step 25 of the SHVLCHCK game engine: make a character that runs and jumps well.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The platformer" and "Rules for every step".

The game, Spadework, is a small 2D platformer. A woman with a shovel runs, jumps and digs through three short levels. Tiles are 32 by 32 pixels, the view is 640 by 360, and she is two tiles tall and less than one wide. This step makes only moving, in one test room, with plain colored shapes. Create the game with the "new" command, under the name Spadework, and remove everything of the star-catching game.

For ideas, study Engine\Nez and Extension\Monogame-Extended in D:\Repositories\SHVLCHCK_DEV (read-only), and Maddy Thorson's "Celeste & TowerFall Physics" and Rodrigo Monteiro's "The guide to implementing 2D platformers". Write our own, and record what you use in docs/dev/Inspiration.md.

Build in the game, in folders that know nothing about this game, because they move into the engine in step 33:
- A level as one JSON file: rows of characters, with a legend that says what each character is. A person or an AI must be able to read and draw a level in a text editor. Tiles are solid ground, slopes (a gentle one and a steep one), ledges you can jump up through and drop down from, and empty. Leave room for soft earth and hazards. A mistake in a map is an error with file, line and column.
- A box that moves through the tiles: no passing through anything at any speed, no catching on seams or corners, walking up and down slopes without hopping or slowing oddly.
- The character: speeding up and slowing down, a jump whose height follows how long the button is held, a short grace time to jump after leaving a ledge, a jump pressed just before landing still counting, and a small nudge past a corner that the head only just hits.
- One data file with every value that changes how moving feels. Give jumps as height in tiles and time to the top, not as raw gravity, so that csb can tune them.
- A test room with every kind of tile. A development key that reads the data files again and restarts the room, so that tuning needs no restart. It is not in an exported game.
- Keyboard and gamepad.

Tests must show, without a window: walking over every join between tiles and slopes in both directions without a bump; no passing through walls, floors or ledges at the highest speed; the jump heights in the data; each of the helps above; thousands of random inputs never leave the character inside solid ground; and a recording always ends the same way.

Done when csb can run and jump around the test room on Windows. In your report, give the command, and the values csb should try first to change the feel. Ask csb to play it, with a gamepad if possible, before step 26 starts.
```

**Result:** done on 2026-12-25, except that csb has yet to play it. [Spadework](../../games/Spadework/docs/manual.md) has a test room with every kind of tile, in which a plain box runs, jumps, walks over slopes and drops through ledges. Its values are in one file that a key reads again. All tests pass. It ran only without a window, and nobody has tried it with a gamepad. [What step 25 settled](#what-step-25-settled) has the decisions.

### Step 26: Make her move

**Model:** `claude-opus-5-6` · **Effort:** xhigh · **Why:** drawing a person who moves fluidly, with code, is the hardest art in the game.

```text
Do step 26 of the SHVLCHCK game engine: draw the hero of the platformer and make her move very fluidly.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The platformer" and "Rules for every step". The platformer, games/Spadework, runs and jumps as a plain box. games/MarbleRun/art shows how a game's art is made by a program.

csb's picture of her is the reference, at docs/dev/platformer/hero-reference.png. She has dark hair in a loose ponytail, a grey-brown work shirt with rolled-up sleeves, grey-blue cargo trousers, a wide belt, heavy boots and a long shovel with a D-shaped grip, over her shoulder when she stands. csb asked for very fluid animation.

Build in the game's art/ program a puppet:
- Her parts (head, ponytail, body, upper and lower arms and legs, boots, shovel) as shapes and colors in text files, and key poses with times as animations.
- The program draws every frame, with all the frames in between, as clean pixel art at about 64 pixels tall, and writes ordinary PNG sprite sheets. Draw the parts at their final size instead of turning small pictures, so that edges stay clean. Draw her as pixel art of your own, not as a shrunken copy of the picture. Her frames may be larger than her box, so that the shovel fits.
- Standing and breathing, starting, running, stopping, turning, taking off, rising, falling, landing, digging in front and below, and being hit, facing both ways. The ponytail and the shovel swing a little behind.

Build in the game, keeping the animation code free of anything about this game, because it moves into the engine later:
- Animations as data: named sets of frames from a sheet, with times, repeating or not, frames that advance with the distance covered so that feet do not slide, and names for moments such as "foot down". A test can ask which frame shows at which step, and ReportState says it too.
- A development screen that plays each animation enlarged, at full and slow speed, and frame by frame.

No animation may delay the controls. The recordings of step 25 still end the same way. Look at SpriteAndAnimation\monogame-aseprite, Extension\Aether.Extras and Extension\three.js in the reference folder for ideas. The window does not need to scroll yet.

Done when csb can play the test room with her in it on Windows. In your report, show enlarged pictures of each animation's frames, say how to change a color and a pose, and say honestly where she looks stiff. Ask csb to judge how she moves before step 27 starts.
```

**Result:** done on 2026-12-25, except that csb has yet to judge how she moves. A program draws 22 movements from text files, and she stands, walks, runs, brakes, turns, jumps and lands in the test room. A development screen shows each movement enlarged, also slowly and frame by frame. The recorded tour still ends the same way, and all tests pass. [What step 26 settled](#what-step-26-settled) has the decisions, and says where she looks stiff.

### Step 27: Scroll a level

**Model:** `claude-opus-5-6` · **Effort:** high · **Why:** it changes the renderer that all games share.

```text
Do step 27 of the SHVLCHCK game engine: a level larger than the screen, with crisp pixel art.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The platformer", "Drawing 2D and 3D together" and "Rules for every step". The platformer, games/Spadework, has an animated hero in a test room.

Build in the engine: a way for a game to be drawn as pixel art. The world is drawn with tiles of 32 by 32 pixels, about 640 by 360 pixels in view, and shown enlarged by a whole number in a window of any size and shape, with no shimmering while the camera moves and no lines between tiles. Text and menus stay sharp at the window's own size. Choose how to do it and how windows of other shapes are filled, and write the decision in the design document. It is a setting that a game turns on, like smooth edges. Games that do not use it must draw exactly the same bytes as before. Camera.ScreenToWorld and WorldToScreen must still be right.

Build in the game:
- A camera that follows the character: it waits while the character moves within a middle area, looks a little ahead, does not bob with every jump, and never shows past the edges of the level. Keep it free of anything about this game, because it moves into the engine later. Its values are in a data file.
- Drawing only the tiles in view.
- Two background layers that scroll more slowly.
- A long test level, larger than the screen in both directions, with plain colored tiles.

Look at docs/dev/Reference-Catalog.md for camera ideas. Update docs/man/AI-Guide.md with a tested example of pixel art.

Done when csb can run through the long level on Windows, saved pictures cover the new drawing at several window sizes, and you have looked at them yourself. Report the frame rate, and whether drawing makes garbage.
```

**Result:** done on 2026-12-25, except that csb has yet to play it. Any game can turn on pixel art, and games without it draw the same bytes as before. Spadework has a long level with a camera that follows the hero, two layers of hills and only the visible tiles drawn. [Pixel art](#pixel-art) has the decision, its reasons and the frame rates, and [What step 27 settled](#what-step-27-settled) has the rest.

### Step 28: Draw her world

**Model:** `claude-opus-5-6` · **Effort:** medium · **Why:** the look is set by the hero, and the collisions do not change.

```text
Do step 28 of the SHVLCHCK game engine: draw the world of the platformer.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The platformer" and "Rules for every step". The platformer, games/Spadework, has an animated hero and a scrolling test level in plain colors. "What step 27 settled" says how the level and the hills are drawn now.

Draw, with the program in the game's art/ folder and in the same style as the hero: tiles of 32 by 32 pixels for ground, slopes, ledges and loose earth, with edges that fit their neighbors, decorations, and two background layers that repeat to the side without a visible seam. They replace the plain tiles of TilePictures and the hills of HillPicture. A large window shows more of the world than a small one, up to 1000 by 1000 pixels of the art and more, so the layers must look right there too. Loose earth must be easy to tell from hard ground. The hero must stand out against everything. Colors are in text files, and a test compares the pictures with the program.

The looks change, and moving must not: the recordings of earlier steps still end the same way.

Done when csb can play it on Windows with the art. In your report, show enlarged pictures of the tiles and one screen of the game, and say how to change a color. csb judges the art.
```

**Result:** done on 2026-12-25, except that csb has yet to judge the art. A program draws the ground, slopes, ledges, loose earth, 12 kinds of plants and stones, and two backgrounds from text files. Moving did not change, and all tests pass. [What step 28 settled](#what-step-28-settled) has the decisions.

### Step 29: Dig and dodge

**Model:** `claude-opus-5-6` · **Effort:** high · **Why:** digging and moving platforms change the collisions of step 25.

```text
Do step 29 of the SHVLCHCK game engine: give the platformer things to do.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The platformer" and "Rules for every step". The platformer is games/Spadework, with art and animations. "What step 28 settled" says how loose earth is marked and drawn, and what digging has to watch out for.

Build in the game:
- Digging loose earth in front of her, at her feet or chest, or below her. It takes a moment, shows in the animation and leaves the level changed until it restarts. Her animations dig-front, dig-below and hurt exist already, with a moment dig when the blade hits the earth. HeroAnimator does not choose them yet.
- Moving platforms that carry her, and never crush her into a wall or push her into the ground.
- Spikes and pits. A few hits or one fall return her to the last checkpoint. Getting hit gives a short time in which nothing else hurts.
- Two or three simple kinds of enemy, such as one that walks to and fro and one that hops, animated as fluidly as the hero and drawn by the art program. Jumping on one removes it and bounces her. Touching it otherwise hurts.
- Seeds to collect, one hidden golden egg in each level, checkpoints and an exit.
- A clear list of what happened in each step, so that sounds and effects can follow it.
- ReportState with everything an AI needs without seeing the picture.
Positions, counts, speeds and times are in data files. A level file says where everything is.

Keep the rules apart from drawing. Extend the long test level, data/levels/long-level.json, with every new piece. AutomaticPlayer in the tests must still reach its end.

Done when csb can try all of it on Windows, and tests cover each rule, among them: every soft block can be dug without her getting stuck in a block, and no platform ever leaves her inside solid ground.
```

**Result:** done on 2026-12-26, except that csb has yet to try it. She digs, rides two platforms, and meets spikes, a beetle, a frog and a bee on the way to the exit of the long test level, with seeds, a buried golden egg and three checkpoints. All tests pass. [What step 29 settled](#what-step-29-settled) has the decisions.

### Step 30: Build the levels

**Model:** `claude-sonnet-5-6` · **Effort:** high · **Why:** the pieces work by now, so this is level design and tests.

```text
Do step 30 of the SHVLCHCK game engine: build the platformer's three levels.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The platformer" and "Rules for every step". The platformer is games/Spadework and has every piece in a long test level. "What step 29 settled" and "Change a level" in the game's docs/manual.md say what the pieces do and how a level file places them.

Build three levels, each in its own JSON file, that a new player finishes in two to four minutes: one that teaches running, jumping and digging without words, one with platforms and enemies, and one that is hard. Teach each thing somewhere safe before it is dangerous. Use every kind of piece. Hide the golden egg somewhere that rewards looking. After a level comes the next one. Until now, she stops at the exit and R plays the level again. data/levels.json lists the levels. Players no longer get the two test levels, but F7 still reaches them during development. The hits left, the seeds and the golden egg are already on the screen. All loose earth must be reachable, and a hole that is too deep to leave should be hard to dig by accident.

Tests need an automatic player that follows a route through each level and reaches the exit (AutomaticPlayer already runs to the right, jumps and rides platforms, but does not dig), to prove that each can be won, and one that collects the egg. A level without a start is already an error. Make one without an exit an error too.

Done when csb can play all three on Windows and "check" passes. In your report, give the command, the times of the automatic player, and one small change in a level file that csb could try. Ask csb to play them.
```

**Result:** done on 2026-12-26, except that csb has yet to play it. Meadow, Millrace and Summit follow one another, the automatic player wins each and finds its golden egg, and "check" passes. [What step 30 settled](#what-step-30-settled) has the decisions.

### Step 31: Add menus and sounds

**Model:** `claude-sonnet-5-6` · **Effort:** high · **Why:** it follows the example of Marble Run.

```text
Do step 31 of the SHVLCHCK game engine: give the platformer menus, sounds and finishing touches.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "Menus", "Sound and text", "The platformer" and "Rules for every step". games/MarbleRun shows how a finished game does menus, saving, sounds and small effects. The platformer is games/Spadework.

Build in the game:
- Title, choice of level, pause, results, settings and licenses, with Shvlchck.Menus. The pause has "start again", which R and the start button do now. A level opens when the one before it is finished.
- Finished levels, most seeds and eggs found, kept for the player.
- Sounds for steps, jumping, landing, digging, seeds, the egg, hits, enemies, checkpoints and the exit, made with the "sounds" command. RoomEvents lists all of these but the steps, which are moments of her animations.
- Small effects such as dust and flying earth.
Texts, volumes, colors and timings are in data files.

Done when csb can start the game, choose a level, play, pause, finish and still see the progress after restarting. You cannot hear the result, so tell csb which sounds to listen for.
```

**Result:** done on 2026-12-26, except that csb has yet to hear and see it. Tests go from the title through the levels, pause, results and settings, and find the progress again in a second start of the game. [What step 31 settled](#what-step-31-settled) has the decisions.

### Step 32: Let the music follow the game

**Model:** `claude-opus-5-6` · **Effort:** medium · **Why:** the first real use of the music library, where its names may need correcting.

```text
Do step 32 of the SHVLCHCK game engine: make the platformer's music follow what happens.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The jukebox", "The platformer" and "Rules for every step". Step 23 gave Shvlchck.Music states and stingers. The platformer is games/Spadework.

csb's song for the game is a Soundtrack Editor project in D:\Repositories\SHVLCHCK_DEV\Other\Project or wherever csb says. Ask if you cannot tell which one, and ask before it goes into the public repository. It goes into data/songs as a .song file.

- A data file says which state of the song belongs to what: calm, an enemy near, nearly beaten, and a finished level. It also says which stinger plays for the egg, a checkpoint and a hit.
- The game asks for a state only when it changes, and waits a short time before going back to calm, so the music does not flap when an enemy is at the edge.
- The rules never depend on the music. A run without sound plays the same.
- Sound effects must stay easy to hear over the music. Choose the starting volumes and say where to change them.
- The settings menu has a line for the volume of the sounds only. Add one for the music, as in Marble Run.

Done when tests show which state and stingers a recorded game asks for, and csb can hear it on Windows. In your report, say what csb should listen for, and what was awkward in the public types of Shvlchck.Music.
```

**Result:** done on 2026-12-26, except that csb has yet to hear it in the game. Tests list the states and stingers that a played level asks for. [What step 32 settled](#what-step-32-settled) has the decisions, and what was awkward in `Shvlchck.Music`.

### Step 33: Move shared code into the engine and release

**Model:** `claude-opus-5-6` · **Effort:** high · **Why:** the names and shape of these parts will be hard to change once other games use them.

```text
Do step 33 of the SHVLCHCK game engine: move the platformer's reusable parts into the engine, and release the game.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The platformer", "Exporting a game" and "Rules for every step". The finished platformer is games/Spadework.

csb has agreed that later games, such as a metroidvania or an RPG, will use these, so they move now: animated sprites, the tile map with its data format, moving a box through it, and the 2D camera in src/Scrolling. Pixel art is already in the engine. Decide whether finding the tiles in view (TileRange) and backgrounds that scroll more slowly and repeat (BackgroundPainter) move too.

- Decide which libraries they go in, keep dependencies one way, and make sure a game that does not use them does not carry them. A top-down game must be able to use the maps and collisions without gravity.
- Review every public name for someone who knows only docs/man/AI-Guide.md. Errors say how to fix the problem.
- Leave the puppet art program, enemies, digging, collecting and level rules in the game. A game must still be able to change a tile while it plays.
- Change the game to use the engine. It plays exactly as before, and its recordings end the same way.
- Add short tested examples to the guide: a level, a character that walks on it, an animation and the camera. Bring the manual, docs/KNOWN-ISSUES.md, docs/ROADMAP.md, games/README.md and the game's docs/manual.md up to date, and write a specialist file if the collisions need rules of their own.
- Give the game an icon, export it for Windows into its release folder, and add the note about the Mac version.

Done when the exported game runs on Windows from an empty folder, all tests pass and the other games are unchanged. In your report, list the new public types and what each is for, say what they cannot do, and say what csb should check on a Mac after pushing.
```

**Result:** done on 2026-12-26. The game plays the same in every step that was compared, the other games are unchanged, and `Spadework.exe` runs from an empty folder. [What step 33 settled](#what-step-33-settled) has the decisions and what the new parts cannot do. Nothing was tried on a Mac.

### Step 34: Shrink the starter game

**Model:** `claude-sonnet-5-6` · **Effort:** high · **Why:** small and well-defined.

```text
Do step 34 of the SHVLCHCK game engine: make the game that the "new" command copies smaller.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "Menus", "AI first" and "Rules for every step".

games/Starter catches stars. csb agreed that it becomes only a skeleton: a title, a play screen with one thing that moves, a pause menu and a result screen, using Shvlchck.Menus, with its texts, colors and speeds in data files. Nothing about stars remains. Keep the "new" command and its tests working, and keep every example in docs/man/AI-Guide.md built and compared by the tests. Other games do not change.

Done when a freshly made game builds, passes its tests and "check", and runs on Windows. In your report, give the command to try.
```

**Result:** done on 2026-12-26. A freshly made game builds without warnings, passes its 18 tests and "check", and plays through every screen with the "run" command on Windows. The compiled build of the template was run without a window too. No window was opened. [What step 34 settled](#what-step-34-settled) has the decisions. Nothing was tried on a Mac.

### Step 35: Walk seen from above

**Model:** `claude-opus-5-6` · **Effort:** high · **Why:** everything else stands on moving and colliding.

```text
Do step 35 of the SHVLCHCK game engine: start the top-down RPG with walking.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The honey badger RPG" and "Rules for every step". games/Spadework is the platformer whose parts step 33 moved into the engine.

Create the game games/DeepSett with the "new" command. Make one test area with plain colored shapes, using the engine's tile maps (Shvlchck.TileMaps) and its LevelCamera: walls, water, soft ground and a few tall things such as trees that she can walk behind. The view is slanted: her box is at her feet, and things lower on the screen are drawn in front. She moves freely in every direction, with keyboard or stick, speeds up and stops briskly, and slides along walls and around corners without catching. The map is closed on all sides with TileMap.IsSolidAboveAndBelow, and "2D levels" in the guide shows how a TileBox walks without gravity. A TileBox is at most one tile wide today, but the boss is large: extend it for that, following .github/agents/SHVLCHCK-TileMaps.agent.md, without changing what Spadework does. Values are in data files, and a development key reads them again.

Tests show, without a window: no passing through or catching on anything, at any angle and speed, for small and large boxes; diagonal speed equals straight speed; the draw order; recordings end the same way; Spadework's tests are unchanged.

Done when csb can walk around on Windows. In your report, give the command and the values to try first.
```

**Result:** done on 2026-12-26, except that csb has yet to play it. [Deep Sett](../../games/DeepSett/docs/manual.md) has a test area with walls, water, soft ground, trees, stones and posts, and she walks around it in every direction. Tile boxes can now be wider than one tile. All tests pass, and Spadework plays the same in every digit. [What step 35 settled](#what-step-35-settled) has the decisions. It was run without a window only, and nothing was tried on a Mac or with a real gamepad.

### Step 36: Draw her from above

**Model:** `claude-opus-5-6` · **Effort:** xhigh · **Why:** the hardest art, seen from four sides.

```text
Do step 36 of the SHVLCHCK game engine: draw the hero of the RPG from above and make her move very fluidly.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The honey badger RPG", "The platformer" and "Rules for every step". games/Spadework/art has her puppet, which already places joints in depth. csb's picture of her is docs/dev/platformer/hero-reference.png.

In games/DeepSett/art, draw her facing down, up, left and right in the slanted view, about 64 pixels tall: standing and breathing, walking, running, starting, stopping, turning, swinging the shovel, rolling, digging, being hit and being beaten. She must look like the same woman as in Spadework. Share the puppet program between the two games only if Spadework's pictures stay byte for byte the same. Feet do not slide, and no animation delays the controls. The game plays the pictures with Shvlchck.Animation. Add a screen that shows every animation enlarged and frame by frame. Spadework has one in src/Drawing (AnimationViewer and AnimationScreenPainter): now that two games need it, move AnimationViewer into Shvlchck.Animation if that saves code, and leave Spadework as it is for the player.

Done when csb can walk her around the test area on Windows. In your report, show enlarged pictures of each direction, say how to change a color and a pose, and say honestly where she looks stiff or wrong. Ask csb to judge before step 37 starts.
```

**Result:** done on 2026-12-26, and csb said that everything looks great. She stands, walks, runs, starts, stops and turns in [Deep Sett](../../games/DeepSett/docs/manual.md), drawn from 16 sides, and her feet do not slide. The swing, the roll, digging, being hit and being beaten are drawn from four sides and wait for step 37 on a screen that F7 opens. All tests pass, and Spadework's pictures did not change by a single byte. [What step 36 settled](#what-step-36-settled) has the decisions and says where she is not perfect. It was run without a window only, and nothing was tried on a Mac or with a real gamepad.

### Step 37: Fight

**Model:** `claude-opus-5-6` · **Effort:** xhigh · **Why:** fighting that feels unfair spoils the whole game.

```text
Do step 37 of the SHVLCHCK game engine: real-time fighting in the RPG.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The honey badger RPG" and "Rules for every step". The game is games/DeepSett.

Build in the game: a shovel swing with a very short wind-up and a clear area that it hits; a dodge roll with a short time in which nothing hurts; hits, knock-back and blinking; being beaten and starting again; and three kinds of enemy that behave differently, each with a warning before it attacks. Enemies find their way around walls. Plain shapes are enough for enemies. All times, distances and counts are in data files. The rules are apart from drawing, report what happened in each step, and use the game's random numbers only, so that every run repeats. ReportState says everything an AI needs.

Tests cover each rule, among them: no hit lands twice, a roll really avoids, and no knock-back puts anyone in a wall.

Done when csb can fight in the test area on Windows. In your report, say which values change how fighting feels. Ask csb to play it.
```

**Result:** done on 2026-12-26, except that csb has yet to play it. In [Deep Sett](../../games/DeepSett/docs/manual.md#fighting) she swings the shovel, rolls, is hurt, blinks, is beaten and starts again. Rats, boars and toads of plain shapes warn, attack in their own ways and find their way around walls. All tests pass, and the recorded walk of step 35 is the same in every digit. [What step 37 settled](#what-step-37-settled) has the decisions. It was run without a window only, and nothing was tried on a Mac or with a real gamepad.

### Step 38: Draw the world

**Model:** `claude-opus-5-6` · **Effort:** medium · **Why:** the style is set by the hero.

```text
Do step 38 of the SHVLCHCK game engine: draw the world of the RPG.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The honey badger RPG" and "Rules for every step". The game is games/DeepSett.

Draw with the program in art/, in the style of the hero and the slanted view: ground, walls, water, paths and soft ground for village, forest and burrow, with edges that fit; houses, trees and other tall things; the three enemies and the honeyguide bird, animated fluidly; and a few villagers who are easy to tell apart. Soft ground must be easy to spot, and the hero and enemies must stand out everywhere. Colors are in text files, and a test compares the pictures with the program. Rules and recordings do not change.

Done when csb can see it on Windows. In your report, show enlarged pictures and one screen of each place. csb judges the art.
```

**Result:** done on 2026-12-26, and csb likes the art. [Deep Sett](../../games/DeepSett/docs/manual.md) has a village, a forest and a burrow with edges that fit, 23 kinds of things, animated rats, boars and toads, a honeyguide and five villagers. All tests pass, and the recorded walk and fight are the same in every digit. [What step 38 settled](#what-step-38-settled) has the decisions and says where it is not perfect. It was run without a window only, and nothing was tried on a Mac or with a real gamepad.

### Step 38b: Make games outside the engine's folder

**Model:** `claude-opus-5-6`, because it changes how every game is built, tested, checked and exported · **Effort:** high, because a mistake would break all games at once

```text
Do step 38b of the SHVLCHCK game engine: make games in any folder, without ever changing the engine.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, docs/man/AI-Guide.md, docs/man/Command-Line.md and docs/dev/Engine-Design.md, above all "Repository layout", "Exporting a game", "AI first" and "Rules for every step". csb wants other people and other AI models to use the engine for games of their own that live somewhere else.

Today this does not work. NewCommand in tools/Shvlchck.Cli copies games/Starter into games/ and tests/ of the repository and adds both to Shvlchck.slnx. The projects point to ../../../src, their settings come from games/Directory.Build.props and .targets and from build/, and the guide says that all commands run in the engine's folder.

Build:
- "new" takes an optional folder, anywhere on the computer. It makes a folder that stands on its own there: the game, its test project, a solution and what they need to build. Without the option it does what it does today.
- The game finds the engine through one value in one file, so that it can be moved, and so that another person can have the engine somewhere else. When the engine is not there, the build says so in plain words and names the file.
- The engine's folder stays as it is. Building, testing, running, checking, making sounds and exporting such a game must write nothing into it, neither source nor build output. Look at bin and obj of the engine's projects, artifacts/, and the native libraries of the "setup" command, and decide where these go. Say what you chose and why.
- run, check, export, sounds and the tests work for the game from its own folder, and mistakes name its files. Data schemas resolve in an editor. Look for every place that searches for the repository, in the tools and in the shared test code.
- The game's folder has an AGENTS.md that an AI model finds by itself. It says where the engine and docs/man/AI-Guide.md are, that the engine is read-only, and the rules for games. It does not repeat the guide.
- Games in games/ work exactly as before. Their tests, pictures and recordings do not change.

Write docs/man/New-Game-Prompt.md, a page with the prompt that a person can copy and give to any AI model, with blanks for the idea and the name. Start from this text and replace its setup, which today needs a copy of the engine for each game:

  Make a game with the SHVLCHCK game engine.
  THE GAME: <what the player does, how you win or lose, 2D or 3D, how it should look and feel, and the controls>. Name: <GameName> (starts with a capital letter, only letters and digits, does not end in "Game").
  SETUP: <how to get the engine, and the "new" command with a folder>. Read the game's AGENTS.md and all of docs/man/AI-Guide.md before writing code. Do not guess names from other engines. If the build says that SDL3 is missing, run the "setup" command.
  RULES: The engine is read-only. If it lacks something or has a bug, do not work around it by changing the engine. Say what is missing, and suggest a simpler way for the game. Do not add packages or other libraries, and do not copy code or art from other projects. Keep speeds, sizes, colors and texts in the game's data files. Do not commit or push.
  HOW TO WORK: Start with the smallest version that can be played, then add one thing at a time. After each change, use "run" with written input, and look at the screenshots and the state it prints. Write tests for the rules, and use "check" after changing data.
  WHEN YOU ARE DONE: Run the game's tests and "check". Then say how to play it, which values change how it feels, what you could not check, and what you missed in the engine.

Correct the guide, the command line page and the manual, so that both ways of making a game are clear.

Tests make a game in a folder outside the repository, with a space in its path, build it, run its tests, "check" and "run", and show that no file in the engine's folder was added or changed. They also cover a missing engine and a folder that is not empty.

Then try it: in an empty folder outside the repository, follow only the new page and make a very small game with one rule of its own, down to its export. Correct whatever was unclear. Delete the trial afterwards and say so.

Done when a game made this way builds, passes its tests and is exported while the engine's folder does not change, and all games in games/ work as before. In your report, give csb the prompt, the command, what a game's folder contains, and what an AI model without access to the internet or to the engine's folder cannot do.
```

**Result:** done on 2026-12-26. `new` makes a game in any folder, which is built, tested, checked, played and exported there. A test does all but the export with the real compiler and compares every file of the engine before and after. A trial game, Berry Picker, was made from the new page alone, down to its export, without any change in the engine's folder. It was deleted afterwards. The games in `games/`, their pictures and their recordings did not change, and all tests pass. [What step 38b settled](#what-step-38b-settled) has the decisions. The exported trial was not started, and nothing was tried on a Mac.

### Step 39: Travel and save

**Model:** `claude-opus-5-6`, because later games keep its save format, which is hard to change once players have saves · **Effort:** high, because saves are made at many different moments, and each one has to come back right

```text
Do step 39 of the SHVLCHCK game engine: several areas, and a game that can be continued.

The engine is in D:\Repositories\SHVLCHCK\SHVLCHCK_ENGN. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "What step 38 settled", "The honey badger RPG", "Data outside the engine" and "Rules for every step". The game is games/DeepSett. Its four areas are not connected yet.

Each area is one JSON file with its map and what is in it. Edges and doors lead to a named place in another area, with a short fade. A missing target is an error with file, line and column (JsonPlaceFinder in Shvlchck.Core finds them), and check or a test finds it. Save by itself on entering an area and on resting at a campfire, in three slots: where she is, her hits, what was dug, opened and beaten, and a list of remembered facts. Saves have a format number, and a damaged one never stops the game. Keep areas and saving free of anything about this game, because they move into the engine in step 46.

Done when csb can walk between two areas, quit and continue on Windows. Tests save and load at every kind of moment.
```

### Step 40: Talk

**Model:** `claude-opus-5-6`, because its format shapes how every later game writes conversations · **Effort:** high, because it brings new text drawing, a new format and its checks together

```text
Do step 40 of the SHVLCHCK game engine: conversations.

The engine is in D:\Repositories\SHVLCHCK\SHVLCHCK_ENGN. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The honey badger RPG", "Sound and text" and "Rules for every step". The game is games/DeepSett. For ideas only, look at how ink and Yarn Spinner write conversations.

A conversation is a small JSON file that a person can read: who speaks, what they say, up to three choices, which remembered facts it needs and which it sets. JSON only asks whether a fact is set and sets facts; anything cleverer is C#. A text box types the words out, a button shows them all, long text scrolls or pages, and it works with gamepad and keyboard. check or tests find a missing conversation, a choice that leads nowhere, a fact that is asked for and never set, and a letter the font cannot draw. Keep conversations and the scrolling text free of anything about this game.

Done when csb can talk to two villagers who say new things afterwards. In your report, show a short conversation file and how to change a line.
```

### Step 41: Carry items and quests

**Model:** `claude-sonnet-5-6`, because the prompt says exactly what to build, and saving and talking exist by then · **Effort:** high, because quest things can be found in any order, and none may get a quest stuck

```text
Do step 41 of the SHVLCHCK game engine: items and quests.

The engine is in D:\Repositories\SHVLCHCK\SHVLCHCK_ENGN. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The honey badger RPG" and "Rules for every step". The game is games/DeepSett.

Items (keys and quest things, honey cakes that heal, golden combs that add a hit) are described in data. She finds them by digging soft ground, opening chests and talking. An inventory screen has a scrolling list; a quest page says what to do next, for one main quest and one side quest. Doors can need a key. Everything is saved. Keep the scrolling list free of anything about this game.

Tests cover each rule, including a list longer than the screen and quest things found in any order.

Done when csb can finish a small test quest on Windows.
```

### Step 42: Fight the badger

**Model:** `claude-opus-5-6`, because the largest enemy needs new art, new rules and a new way of moving at the same time · **Effort:** high, because the whole game leads to this fight, and it must never become impossible to win

```text
Do step 42 of the SHVLCHCK game engine: the giant honey badger.

The engine is in D:\Repositories\SHVLCHCK\SHVLCHCK_ENGN. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The honey badger RPG" and "Rules for every step". The game is games/DeepSett.

Build the boss in its own area: much larger than the hero, drawn and animated by the art program. It digs under and bursts up behind a moving mound; it charges and gets stuck in a pit she dug or in soft earth; blows bounce off unless it is stuck; late in the fight it leaves stink clouds. Three stages, each a little faster, with every warning long enough to react to. It is beaten and driven off, not killed. All values are in data files.

Tests use an automatic player that wins, and show that the fight can never reach a state that cannot be won.

Done when csb can fight it on Windows from a development key. Ask csb whether it is fair and fun.
```

### Step 43: Build the adventure

**Model:** `claude-sonnet-5-6`, because every piece works by then, and it built the levels of Spadework well · **Effort:** high, because it is the longest step, and 20 minutes of play have to fit together

```text
Do step 43 of the SHVLCHCK game engine: build the whole adventure.

The engine is in D:\Repositories\SHVLCHCK\SHVLCHCK_ENGN. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The honey badger RPG" and "Rules for every step". The game is games/DeepSett and has every piece in test areas.

Build the village, two or three forest areas, the burrow and the badger's chamber, with the story, people, conversations, both quests and the honeyguide's hints, for about 20 minutes of play. Teach each thing somewhere safe first. Write plain, warm and short lines. An automatic player in the tests finishes the game from the start, with and without the side quest.

Done when csb can play from start to end on Windows and "check" passes. Put all conversations in your report's attached file so that csb can read them, and ask csb to play.
```

### Step 44: Add menus and sounds

**Model:** `claude-sonnet-5-6`, because three finished games show how menus and sounds are made · **Effort:** medium, because nothing in it is new, but three save slots need some care

```text
Do step 44 of the SHVLCHCK game engine: menus, sounds and finishing touches for the RPG.

The engine is in D:\Repositories\SHVLCHCK\SHVLCHCK_ENGN. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "Menus", "The honey badger RPG" and "Rules for every step". The game is games/DeepSett.

Build a title, continue and new game with three slots, pause, settings, licenses and an ending, with Shvlchck.Menus. Make sounds with the "sounds" command for steps, swings, hits, rolls, digging, items, talking and the badger, and add small effects such as dust. Texts, volumes, colors and timings are in data files.

Done when csb can start, play, quit, continue and finish. Tell csb which sounds to listen for.
```

### Step 45: Let the music follow

**Model:** `claude-opus-5-6`, because fading between two songs is new in the engine and runs on the sound thread, where mistakes crackle · **Effort:** medium, because the change is small, and Spadework already does the rest

```text
Do step 45 of the SHVLCHCK game engine: music for the RPG.

The engine is in D:\Repositories\SHVLCHCK\SHVLCHCK_ENGN. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The jukebox", "The honey badger RPG" and "Rules for every step". The game is games/DeepSett. Spadework already asks Shvlchck.Music for states and stingers.

csb's three songs (village, forest, burrow) are Soundtrack Editor projects. Ask which they are, and ask before they go into the public repository. Build in the engine a short fade from one song to the next. A data file says which song plays where, which state means calm, fight and badger, and which stinger plays for an item, a finished quest and a hit. Change state only when it changes, and wait a little before going back to calm. The rules never depend on the music.

Done when tests show which songs, states and stingers a recorded game asks for, and csb can hear it on Windows.
```

### Step 46: Move shared code into the engine and release

**Model:** `claude-opus-5-6`, because public names are hard to change, and somebody has to judge what other games need · **Effort:** high, because it touches the engine, the game and the guide at once

```text
Do step 46 of the SHVLCHCK game engine: move the RPG's reusable parts into the engine, and release the game.

The engine is in D:\Repositories\SHVLCHCK\SHVLCHCK_ENGN. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The honey badger RPG", "Exporting a game" and "Rules for every step". The finished game is games/DeepSett.

csb agreed that later games will use these, so they move now: top-down movement, moving between areas, saved games with slots, conversations, and scrolling lists and text (into Shvlchck.Menus). Inventory, quests, fighting and enemies stay in the game. Keep dependencies one way, so that a game carries only what it uses. Review every public name for someone who knows only docs/man/AI-Guide.md, and add short tested examples there. The game plays as before, and other games are unchanged. Bring the documents up to date, give the game an icon and export it for Windows.

Done when the exported game runs on Windows from an empty folder and all tests pass. In your report, list the new public types, what they cannot do, and what csb should check on a Mac.
```

Steps 47 to 53 are [the racing game](#the-racing-game). Their prompts are proposals until csb starts step 47.

### Step 47: Drive

**Model:** `claude-opus-5-6`, because a car is new physics in the engine, and there is no example to follow · **Effort:** high, because everything else in the game stands on how driving feels

```text
Do step 47 of the SHVLCHCK game engine: start the 3D racing game with driving.

The engine is in D:\Repositories\SHVLCHCK\SHVLCHCK_ENGN. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The racing game", "Physics", the sections on the marble game, and "Rules for every step". For ideas only, look at the vehicle code of joltphysics and box3d.

Create the game games/Roadworks with the "new" command. Make a test area in gray shapes with flat ground, hills, a banked curve, walls and rough ground. Build one car as "How the cars drive" describes: a body, four wheels that look down for the ground, springs, grip with a limit, steering that eases off at speed, throttle, brake, reverse and a key that puts the car back. It cannot roll over. A camera follows behind and turns with the car, smoothly. In Shvlchck.Physics, add what a game cannot do itself, a fast look along a line against a surface and a body that is pushed at several points, without changing what Marble Run does. Keep the car model in the game, free of anything about tracks or races. One unit is one meter. All values are in data files, and a development key reads them again. Try the gamepad triggers as pedals, and extend the input if they cannot give a strength.

Tests show, without a window: no passing through ground or walls at twice top speed and at any angle; no catching on seams; a resting car stays still on a gentle slope; recordings end the same way; Marble Run's recorded runs are unchanged. Measure the time of one physics step for 4 cars on a large surface.

Done when csb can drive on Windows with keyboard and gamepad. In your report, give the command, the five values that change the feel most, and what still feels wrong. Ask csb to drive before step 48.
```

### Step 48: Lay the tracks

**Model:** `claude-opus-5-6`, because races, drivers and drawing all build on the track format, and building a road from a line is difficult geometry · **Effort:** high, because a hole or a seam in a road only shows in rare places

```text
Do step 48 of the SHVLCHCK game engine: tracks, laps and the clock.

The engine is in D:\Repositories\SHVLCHCK\SHVLCHCK_ENGN. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The racing game" and "Rules for every step". The game is games/Roadworks.

Build the format of "One track format": a closed middle line with heights and widths, smoothed into curves, from which the road, its edges, walls, the ground beside it and the checkpoints are built. Buildings are outlines with a height. Make three tracks of our own, each about a minute a lap: an easy one, a hilly one, and one through a town with tight corners. Add laps, a lap clock, checkpoints that stop shortcuts, a wrong-way notice and best times. Keep building a road from a line free of anything about this game.

check or tests find a corner too tight for its width, a road that crosses itself and a hole in the ground. An automatic driver finishes a lap on each track in the tests. Measure drawing and physics on the largest track, and draw the world in parts if it needs it.

Done when csb can drive laps on all three tracks on Windows. In your report, show part of a track file and how to move a corner.
```

### Step 49: Race

**Model:** `claude-opus-5-6`, because drivers have to handle situations that nobody listed · **Effort:** high, because drivers that get stuck or cheat spoil a race, and only many test races show it

```text
Do step 49 of the SHVLCHCK game engine: computer drivers and the race.

The engine is in D:\Repositories\SHVLCHCK\SHVLCHCK_ENGN. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The racing game" and "Rules for every step". The game is games/Roadworks.

Add three computer drivers that use the same car and physics as the player, only through steering and pedals. They follow the road a little to one side, brake before corners, go around slower cars and get back after a mistake. A data file sets how good each is, and a mild catch-up that is off at first. Cars push each other when they touch, without flying off. Add a countdown, places during the race, the finish and a result list, and keep a time trial alone.

Tests run many races without a window: every driver finishes, none stays stuck, results repeat for the same seed, and no car passes through another.

Done when csb can race on Windows. Ask csb whether the drivers are too easy or too hard.
```

### Step 50: Draw the racing world

**Model:** `claude-opus-5-6`, because 3D art made by code is new, and the sky and haze change the shaders of the engine · **Effort:** high, because the pictures of all other games must stay the same

```text
Do step 50 of the SHVLCHCK game engine: give the racing game its look.

The engine is in D:\Repositories\SHVLCHCK\SHVLCHCK_ENGN. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The racing game", "Light and shadows", "The platformer" and "Rules for every step". The game is games/Roadworks. csb's picture of the hero is docs/dev/platformer/hero-reference.png.

The engine loads no model files, so build the shapes by code in games/Roadworks/art: an open buggy in four colors with turning and steering wheels, the hero at the wheel (ponytail, brown work shirt, shovel strapped on the back) who leans into corners, road markings, trees, barriers, signs, buildings from outlines, and dust. Add to the engine a sky and a haze in the distance, leaving every other game's pictures byte for byte the same. Nothing may hide the road ahead. Colors and sizes are in data files. Say what drawing costs, and check whether far edges flicker.

Done when all three tracks look finished on Windows. In your report, attach pictures, say how to change a color, and say honestly what looks poor. Ask csb to judge.
```

### Step 51: Add racing menus and sounds

**Model:** `claude-sonnet-5-6`, because it follows the examples of four earlier games · **Effort:** medium, because the sound of an engine that follows speed and gear needs some trying

```text
Do step 51 of the SHVLCHCK game engine: menus, sounds and finishing touches for the racing game.

The engine is in D:\Repositories\SHVLCHCK\SHVLCHCK_ENGN. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "Menus", "Sound and text", "The racing game" and "Rules for every step". The game is games/Roadworks.

Build a title, choice of race or time trial, of track and of car color, pause, settings, licenses and results, with Shvlchck.Menus. Add a small map of the track and a speed display. Make sounds with the "sounds" command for the engine (following speed and gear), sliding, hits, other cars, the countdown and the finish, using sounds that go on and change.

Done when csb can start, race, quit and race again. Tell csb which sounds to listen for.
```

### Step 52: Let the music follow the race

**Model:** `claude-sonnet-5-6`, because Spadework and Deep Sett already show how · **Effort:** low, because it is one song, one data file and code that exists. More effort would change nothing

```text
Do step 52 of the SHVLCHCK game engine: music for the racing game.

The engine is in D:\Repositories\SHVLCHCK\SHVLCHCK_ENGN. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The racing game" and "Rules for every step". The game is games/Roadworks.

Play csb's racing song with a state for menus, for the race and for the last lap, and stingers for a new best lap and the finish. A data file says which state is which. If the song does not exist, use a copy of one that the repository already has, and say so.

Done when the music changes with the race on Windows. Tell csb what to listen for.
```

### Step 53: Move the car into the engine and release

**Model:** `claude-opus-5-6`, because what moves here stays for every later game · **Effort:** high, because it touches the engine, the game and the guide at once

```text
Do step 53 of the SHVLCHCK game engine: move what other games can use into the engine, and release the racing game.

The engine is in D:\Repositories\SHVLCHCK\SHVLCHCK_ENGN. Before you start, read AGENTS.md, docs/man/AI-Guide.md and docs/dev/Engine-Design.md, above all "The racing game" and "Rules for every step". The game is games/Roadworks.

Move the car, the chase camera and building a road from a middle line into the engine, in libraries that only games which ask for them carry. Use names a reader of the guide would understand, add guide examples that the tests build, and show that Roadworks plays the same and every other game's pictures and recordings are unchanged. Then export the game for Windows into games/Roadworks/release, with its manual and the file about the Mac version, check that the licenses are in the export, and add it to games/README.md.

Done when the download starts on Windows. In your report, say what csb should try in it and on a Mac.
```

### Not in a step yet

| Work | When |
|---|---|
| Move to SDL 3.6 | On its own, after its first bug-fix release. The platformer does not wait for it. [SDL3](#sdl3) has the reasons, among them a search for gamepads that no window has to wait for |
| Rebuild the Soundtrack Editor with SHVLCHCK | When the engine has what such a program uses. [The roadmap](../ROADMAP.md#to-revisit) says what that is |


***

## Sources

Checked on 2026-12-23, and the SDL releases again on 2026-12-24:

- [.NET 11 and C# 15 release](https://infoq.com/news/2026/11/dotnet-11-release)
- [Native AOT: requirements and limits](https://learn.microsoft.com/dotnet/core/deploying/native-aot/)
- [Native AOT: building native libraries in](https://learn.microsoft.com/dotnet/core/deploying/native-aot/interop)
- [Native AOT: requirements for Windows and macOS](https://learn.microsoft.com/dotnet/core/deploying/native-aot/#prerequisites)
- [GitHub's build computers](https://github.com/actions/runner-images) and [their prices](https://docs.github.com/billing/reference/actions-runner-pricing)
- [Native AOT: building for another system](https://learn.microsoft.com/dotnet/core/deploying/native-aot/cross-compile)
- [SDL releases](https://github.com/libsdl-org/SDL/releases)
- SDL and gamepads: [starting its parts](https://wiki.libsdl.org/SDL3/SDL_InitSubSystem), [the source of 3.4.22](https://github.com/libsdl-org/SDL/tree/release-3.4.22/src/joystick) and [the report about slow DirectInput](https://github.com/libsdl-org/SDL/issues/15403)
- [SDL3 GPU interface: requirements, coordinates and drawing without a window](https://wiki.libsdl.org/SDL3/CategoryGPU)
- [SDL3 static library option](https://wiki.libsdl.org/SDL3/README-cmake)
- Source of .NET 11: [Vector3](https://github.com/dotnet/runtime/blob/v11.0.0/src/libraries/System.Private.CoreLib/src/System/Numerics/Vector3.cs) and [Quaternion](https://github.com/dotnet/runtime/blob/v11.0.0/src/libraries/System.Private.CoreLib/src/System/Numerics/Quaternion.cs), and its [compiler for each processor](https://github.com/dotnet/runtime/tree/v11.0.0/src/coreclr/jit)
- [Box3D](https://github.com/erincatto/box3d) and [Jolt Physics](https://github.com/jrouwe/JoltPhysics), read from the copies in the reference folder
- For the platformer: [Celeste & TowerFall Physics](https://maddymakesgames.com/articles/celeste_and_towerfall_physics), read on 2026-12-25, and [The guide to implementing 2D platformers](https://www.gamedev.net/tutorials/programming/general-and-gameplay-programming/the-guide-to-implementing-2d-platformers-r2936/), which could not be opened from here
- [SDL_shadercross](https://github.com/libsdl-org/SDL_shadercross)
- [FNA's advice on Native AOT](https://fna-xna.github.io/docs/appendix/Appendix-E:-NativeAOT-on-PC)
- [Choosing a Claude model](https://platform.claude.com/docs/en/about-claude/models/choosing-a-model) and [effort levels](https://platform.claude.com/docs/en/build-with-claude/effort)

***

❰ [Back to repository main page](../../README.md)
