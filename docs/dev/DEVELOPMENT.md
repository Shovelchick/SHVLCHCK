❰ [Back to repository main page](../../README.md)

<div align="center">

  <h1>SHVLCHCK: Development</h1>

</div>

## Build and run

You need the .NET 11 SDK. Run these from the repository folder.

Download SDL3 and check it. This is needed once, and again when the engine moves to a new SDL3 version:

```sh
dotnet run --project tools/Shvlchck.Cli -- setup
```

Play Fixin', the game formerly called Breakout. The arrow keys, A and D, the mouse or a gamepad move the paddle. Space, Enter, the left mouse button or the bottom gamepad button starts the ball and goes on after a level. Escape, P or the gamepad's Start button pauses. The menus work with the same keys, the mouse and a gamepad:

```sh
dotnet run --project games/Breakout/src
```

Play Marble Run. [Its manual](../../games/MarbleRun/docs/manual.md) has the controls:

```sh
dotnet run --project games/MarbleRun/src
```

Make a new game that runs right away. It is a copy of `games/Starter`, a small game with a title screen, a pause menu and a result screen, and it gets a test project in `tests/`. Everything needed to work on the game is in `games/StarCatch/src`:

```sh
dotnet run --project tools/Shvlchck.Cli -- new StarCatch
```

With a folder after the name, such as `new StarCatch "C:/Games/Star Catch"`, the game is made there and not in this repository. [A game outside the repository](#a-game-outside-the-repository) says how that works.

[The guide for AI models](../man/AI-Guide.md) explains how to go on from there. It is the shortest introduction to the engine, for people too.

[The list of games](../../games/README.md) has everything made with the engine. Add each new game to it.

Open the Window sample. Its background slowly changes color, and closing the window ends it:

```sh
dotnet run --project games/Window/src
```

Open the MixedScene sample. It shows sprites behind, in front of and passing through a turning crate, and the space bar switches between the flat and perspective views:

```sh
dotnet run --project games/MixedScene/src
```

Save pictures of both views without opening a window:

```sh
dotnet run --project games/MixedScene/src -- --save artifacts/pictures
```

Measure how many sprites the computer can draw. The number at the end is how many to try:

```sh
dotnet run -c Release --project games/ManySprites/src -- 180000
```

Build everything and run all the tests. They open no windows, and the ones that draw are skipped on a computer without a suitable graphics card and on a Mac:

```sh
dotnet test
```

Everything here has been tried by a person only on Windows. For macOS on Apple Silicon, GitHub's Mac has built and signed the Window sample and run it for 5 seconds, but nobody has started a program on a real Mac yet.

## Game data

Everything a person might want to change in a game is in the `data/` folder next to its project, and starts with `game.json`. Read all of a program's data without starting it, and list every problem at once:

```sh
dotnet run --project tools/Shvlchck.Cli -- check games/MixedScene
```

Put the data into one file, which is `artifacts/pack/mixed-scene-sample.pack` here. The export command does this by itself, so it is only useful for looking at a pack:

```sh
dotnet run --project tools/Shvlchck.Cli -- pack games/MixedScene
```

The engine opens the data, which works the same for the folder and for a pack. `Program.cs` only starts the game:

```csharp
return GameRunner.Run(args, start => new MyGame(start));
```

The game gets its data as `start.Data`, together with `start.PlayerFiles` for settings and saves and `start.Random` for random numbers.

File names use only lowercase letters, digits, hyphens and dots, with `/` between folders.

### Add a kind of data file

`games/MixedScene/src/SceneArt.cs` is a complete example. A new kind of file needs four things:

1. A record with `required` properties. Each one has a `[DataValue]` attribute that says what it means and what is allowed. Make a property nullable, and leave out `required`, when a file may leave it out. The types can be `string`, `bool`, `int`, `float`, `double`, `Color`, other records, lists, dictionaries with `string` keys, and enums that have a `DataEnumConverter`.
2. A `JsonSerializerContext` class for the record, with camel case names. .NET fills it in during the build.
3. A `DataFormat`, which gives the kind of file a name and a version. `data.Read("levels/first.json", LevelFile.Format)` then reads and checks a file.
4. A saved schema, and a test that calls `SavedSchema.AssertAreCurrent` with all schemas of the game. The first run fails, and its message gives a command for each schema that has to be saved.

Each file starts with `$schema`, the path from the file to its schema, and `formatVersion`. Neither is a property of the record. Raise the version when older files stop working or mean something else.

Run the test again after changing a record. It fails until the new schemas are saved.

### Connect keys and buttons to actions

`data/input.json` names what a player can do and lists the keys, mouse buttons and gamepad controls for it. `games/Breakout/src/data/input.json` is a complete example, and `schemas/input.schema.json` lists every control. The game asks for the action by its name in `Update`:

```csharp
protected override void Update(StepTime time, InputState input)
{
    if (input.WasPressed("launch"))
    {
        LaunchBall();
    }
}
```

### Player files

`start.PlayerFiles` reads and writes settings and saves in the player's own folder, with the same kind of record and `DataFormat`. These files have no `$schema`. Recordings, runs without a window and tests get `PlayerFiles.InMemory()` instead, which starts empty and keeps nothing.

Fixin' keeps its settings and high scores in `%APPDATA%\Shovelchick\breakout` on Windows, and Marble Run its settings and best times in `marble-run` next to it. Delete a file there to start fresh.

## Sound and text

A game makes its sounds and fonts in `Load`. `Sound` and `SoundMixer` are in `Shvlchck.Audio`, and `Font` and `Text` are in `Shvlchck.Graphics`:

```csharp
protected override void Load(GameDevices devices)
{
    mixer = devices.Mixer;
    hit = Sound.Load(data, "sounds/hit.wav");
    font = Font.Load(data, "fonts/plain.json", devices.Graphics);
}
```

In `Update`, `mixer.PlayEffect(hit, volume: 0.8f, pan: -0.5f)` plays a sound a little to the left, and `mixer.PlayMusic` repeats a tune, or only the part between the loop points of its file. `mixer.PlayLoop` starts a sound that goes on, and gives a `SoundLoop` to change and stop it. `mixer.EffectsVolume` and `mixer.MusicVolume` are for the player's settings. A computer without sound needs no extra code. `SoundEntry` is the record for a sound file and its volume in a data file, and `PicturePart` in `Shvlchck.Graphics` is the one for a rectangle in a picture.

The `sounds` command makes simple WAV files from the descriptions in a game's `src/sounds` folder. The same description always gives the same file, so a changed WAV file always has a changed description beside it in Git. A test fails when those of Marble Run or Spadework do not match:

```sh
dotnet run --project tools/Shvlchck.Cli -- sounds games/MarbleRun
```

A project file of the Soundtrack Editor can also play live. Copy it into the game's data with a name such as `songs/castle.song`, and give `mixer.PlayMusic` a `SongPlayer` from `Shvlchck.Music`. [The guide](../man/AI-Guide.md#play-a-song-of-the-soundtrack-editor) has examples, also for changing the song while it plays. The jukebox plays one, or any project that you drag onto its window, with a button for every change:

```sh
dotnet run --project games/Jukebox/src
```

The `song` command plays a project file of the Soundtrack Editor into a WAV file in `artifacts/songs`, to listen to it. It holds the intro and then the loop twice, like the editor's own export in the state "boss":

```sh
dotnet run -c Release --project tools/Shvlchck.Cli -- song "<project file>"
```

The pictures of Marble Run, with its icon, are drawn by a program in `games/MarbleRun/art`, and a test compares them too:

```sh
dotnet run --project games/MarbleRun/art -- games/MarbleRun/src/data/art
```

The icon of the jukebox has a program too, which shares the drawing code of Marble Run:

```sh
dotnet run --project games/Jukebox/art -- games/Jukebox/src/data/art
```

The hero of Spadework is a puppet in text files, in `games/Spadework/art/hero`. The creatures and everything to touch are in `games/Spadework/art/pieces`, and the ground, plants and backgrounds in `games/Spadework/art/world`. One program draws all of it, and writes the files that name the animations and the pieces of the tiles. [The manual of Spadework](../../games/Spadework/docs/manual.md#change-how-she-looks-and-moves) says how to change a color or a pose:

```sh
dotnet run --project games/Spadework/art -- games/Spadework
```

The hero of Deep Sett is a puppet too, with round parts that can be seen from every side. Her text files are in `games/DeepSett/art/hero`, and [the manual of Deep Sett](../../games/DeepSett/docs/manual.md#how-she-is-drawn) explains them. The same program draws the animals and villagers in `games/DeepSett/art/figures`, and the ground and all things in `games/DeepSett/art/world`:

```sh
dotnet run --project games/DeepSett/art -- games/DeepSett
```

Both programs use `tools/Shvlchck.PixelArt`. After a change there, run both and look at `git status`: a picture that changed is listed, and so are the files with the animations.

In `Draw`, a text goes on the screen, in pixels from the top left, or in the world:

```csharp
Text score = new(font, "Score 100") { Position = new Vector3(20f, 10f, 0f), LineHeight = 40f };
frame.DrawOnScreen(score);
```

`score.Measure()` gives its size, `WrapWidth` starts new lines, and `Alignment` centers it. `frame.DrawOnScreen` also draws sprites. A font is a PNG with white characters and a JSON file that says where each one is. `games/Breakout/src/data/fonts/plain.json` is a complete example.

## Play a game without a window

The run command plays a game much faster than real time, with a recording or a script as its input. It prints what the game reports about itself and saves pictures of the steps you choose:

```sh
dotnet run --project tools/Shvlchck.Cli -- run games/Breakout --input tests/Shvlchck.Breakout.Tests/Recordings/menus-and-losing.json --screenshots 0,450,end
```

The result is in `artifacts/runs/Breakout/`. The same program, data, input and `--seed` give the same `state.json` every time on the same computer. [The command line tool](../man/Command-Line.md) lists the options and every other command, and [the guide for AI models](../man/AI-Guide.md#play-without-a-window) explains them and the scripts.

A game decides what it reports in `ReportState`. `games/Breakout/src/StateReport.cs` is a complete example. In a test, `HeadlessGame.Start(start => new MyGame(start))` plays the real game the same way.

The list `sounds` in `state.json` says which effects and music started, in which step, and how loud, and when a sound that goes on stopped. In a test, `PlayedSounds` of `HeadlessGame` has the same list. Nothing is collected while a person plays.

## Record a game and play it back

Every game can write down what the player does and play it back in the window. The recording ends when the window closes:

```sh
dotnet run --project games/Breakout/src -- --record artifacts/my-game.json
```

```sh
dotnet run --project games/Breakout/src -- --play artifacts/my-game.json
```

A recording that is already there is replaced only when the new one is complete, so it stays when the game cannot start.

A recording starts like a new player and does not change the settings or high scores that are kept. It also holds the number that the random numbers follow from. It gives the same game only with the same program and data files. `tests/Shvlchck.Breakout.Tests/Recordings/` therefore has its own copy of the data that its recordings were made with. Changing a level of the real game does not break that test, but changing the rules in the code does. `RecordedGameTests.cs` says how to replace the recording.

## Change the guide for AI models

Every C# and JSON example in `docs/man/AI-Guide.md` is copied from a file that the tests build. The comment above an example names that file. Change the file first, then copy the new lines into the guide. `GuideTests.cs` in `tests/Shvlchck.Samples.Tests/Guide/` fails when the two differ, plays the examples and tries every script. `GuideCommandTests.cs` looks for commands and options that do not exist.

## Change how songs sound

`src/Shvlchck.Music` must give the same samples as the Soundtrack Editor, so a change there may not alter the order of a calculation or its number types. [What step 21 settled](Engine-Design.md#what-step-21-settled) has the reasons. Its tests compare it with files that the editor's own code made:

```sh
dotnet test --project tests/Shvlchck.Music.Tests
```

When the editor's sound or file format changes on purpose, make those files again with a copy of its repository. `tools/Shvlchck.SongReferences/Program.cs` has the command.

## Change the tile maps and animations

`src/Shvlchck.TileMaps` and `src/Shvlchck.Animation` are carried only by games that name them in their project. The camera and the backgrounds for 2D levels are in `src/Shvlchck.Graphics`. [2D levels](../man/AI-Guide.md#2d-levels) in the guide shows how a game uses them, and [the rules for tile maps](../../.github/agents/SHVLCHCK-TileMaps.agent.md) say what a change must keep. Their own tests need no game:

```sh
dotnet test --project tests/Shvlchck.TileMaps.Tests
dotnet test --project tests/Shvlchck.Animation.Tests
```

The recorded run of Spadework shows whether a change alters how boxes move. Keep a copy of `artifacts/recorded-runs/Spadework.txt` before the change, run `dotnet test --project tests/Shvlchck.Spadework.Tests` after it, and compare. `DeepSett.txt`, `DeepSett-fight.txt` and `tests/Shvlchck.DeepSett.Tests` do the same for walking and fighting seen from above.

## Change the physics

`src/Shvlchck.Physics` moves balls, and only games that name it in their project carry it. [Physics](../man/AI-Guide.md#physics) in the guide shows how a game uses it, and [its rules](../../.github/agents/SHVLCHCK-Physics.agent.md) say what a change must keep. Its own tests need no game:

```sh
dotnet test --project tests/Shvlchck.Physics.Tests
```

The recorded runs of Marble Run show whether a change alters how balls roll. Keep a copy of the files in `artifacts/recorded-runs` before the change, run `dotnet test --project tests/Shvlchck.MarbleRun.Tests` after it, and compare. When every digit is the same, the games play the same.

## Change a shader

Shaders are small programs for the graphics card. They are the `.hlsl` files in `src/Shvlchck.Graphics/Shaders/`. The engine uses the converted files in `Converted/` next to them: `.dxil` for Direct3D 12 and `.msl` for Metal. After changing a shader, convert them all again and keep the new files:

```sh
dotnet run --project tools/Shvlchck.Cli -- shaders
```

This works on Windows only, and needs Visual Studio with **Desktop development with C++**. The first run downloads and builds the converter, which took about a minute. It is kept in `artifacts/native/shader-converter/` and is made from these parts:

| Part | Version |
|---|---|
| [SDL_shadercross](https://github.com/libsdl-org/SDL_shadercross) | Commit `45ffcfb83004651755c816c196666d0d7456ee63`. It has no releases |
| [SPIRV-Cross](https://github.com/KhronosGroup/SPIRV-Cross) | Commit `f11ba9f0b21ba8fc15153d50a2a1ae31ab1cf8f7` |
| [DirectXShaderCompiler](https://github.com/microsoft/DirectXShaderCompiler) | 1.9.2602 |
| [SDL3](https://github.com/libsdl-org/SDL) | 3.4.22 |

The download addresses and checksums are in `tools/Shvlchck.Cli/Shaders/ShaderConverterSource.cs`. `Converted/converted-from.txt` records which shaders and converter made the files, and a test fails when it is out of date.

## Change what MixedScene looks like

The tests compare MixedScene and an example of the guide with the pictures in `tests/Shvlchck.Samples.Tests/Pictures/`. When a picture should change, save new ones, look at them, and only then replace the old ones:

```sh
dotnet run --project games/MixedScene/src -- --save tests/Shvlchck.Samples.Tests/Pictures
```

The `Forest` pictures show light, shadows and standing sprites. They come from `Guide/ForestGame.cs`, an example in the guide. When they differ, the test saves the new ones as `actual-Forest-*.png` in its build folder, and its message says where. Look at them, and then copy them over the old ones without `actual-`.

The `PixelArt` pictures come from `Guide/PixelArtGame.cs` and work the same way. So do those of Spadework in `tests/Shvlchck.Spadework.Tests/Pictures/`, which show a level at five window sizes and one with every creature and thing. They have their own copies of the world's pictures, so a new color in the game does not change them. Both test projects share the code that compares pictures, in `tests/Shared/`.

## Export a program

Exporting makes a program that runs on its own, without .NET or any other file. Windows programs are exported on Windows, and Mac programs on a Mac. It also needs:

- **On Windows:** Visual Studio with **Desktop development with C++**.
- **On a Mac:** Apple's command line tools (`xcode-select --install`) and [CMake](https://cmake.org/download).

```sh
dotnet run --project tools/Shvlchck.Cli -- export games/Breakout
```

The data is checked first, and a problem stops the export. The first export downloads SDL3's source and builds it, which can take a few minutes. [Exporting a game](../man/Exporting.md) explains names, icons, licenses and what players see. The zip is named after the project, and the program inside after the `title` in `game.json`:

| System | Exported program |
|---|---|
| Windows | `games/Breakout/release/Breakout.zip` |
| macOS | `games/Breakout/release/Breakout-macOS.zip` |

The zips are committed, so that visitors can download the games. Git keeps every version, so commit a new one only when it is worth its size.

The files in `artifacts/publish/` are for finding the cause of a crash. Players do not need them.

## A game outside the repository

A game that `new` makes in another folder may never change a file of the engine, because other games use the same one. A `ProjectReference` to a library would write its `bin` and `obj` folders here, so such a game has none:

1. The game's `Directory.Build.props` reads the path in `engine-folder.txt` and imports `build/Shvlchck.OutsideGame.props`. A wrong path is the error `SHV1006`.
2. Before the game is compiled, `build/Shvlchck.OutsideGame.targets` builds `build/Shvlchck.AllLibraries.csproj`, with all libraries in `src/`. Their output goes to `artifacts/engine/` of the game.
3. The game uses the finished libraries from there. An export leaves out those that the game does not use.
4. The `engine` project in the game's folder does the same with `tools/Shvlchck.Cli` and starts it. The commands find out with `Setup/Workplace.cs` where the game is, and save everything there.

An editor knows the engine's types after the first build. The files that every such game gets are in `tools/Shvlchck.Cli/New/OutsideGame/`, and the rest is a copy of `games/Starter`. A new library needs no change here. `OutsideGameBuildTests` really makes, builds, tests and plays such a game, and compares every file of the engine before and after.

## Automatic builds

After a push to `development` or `main`, GitHub builds, tests and exports Fixin' on Windows. It also starts the exported game alone in another folder, but a failure there does not turn the run red, because GitHub's computers may have no usable graphics card. The step **See whether the exported game starts** has the answer. To get the exported program, open the repository's **Actions** tab, choose the newest **Build and export** run and look under **Artifacts** at the bottom. The steps are in `.github/workflows/build.yml`.

Nothing is built on a Mac automatically. Mac versions are built and tested by hand on a Mac, with `dotnet test` and then the [export command](../man/Exporting.md).

The tests save every digit of five recorded runs in `artifacts/recorded-runs`: `MarbleRun.txt` goes around fixed ground, and `MarbleRun-pieces.txt` uses the platform, the bumper and the loose marbles. `Spadework.txt` is a tour through the platformer's test room, `DeepSett.txt` a walk through the test area that is seen from above, and `DeepSett-fight.txt` a fight against rats, a boar and a toad. To see whether Windows and a Mac give the same results, run the tests on both and compare the files.

## Contributing

SHVLCHCK is an open source project, and contributions are welcome.

Please follow these steps:

1. **Search existing issues** before opening a new one to avoid duplicates.
2. **Open an issue** to discuss the change you want to make.
3. **Fork the repository** and create a feature branch from `main`.
4. **Make your changes** — keep commits focused and write clear commit messages.
5. **Run the test suite** and ensure all tests pass before submitting.
6. **Open a pull request** against `main` and fill in the pull request template.

* [Code of conduct](https://github.com/APrettyCoolProgram/.github/blob/main/.github/CODE_OF_CONDUCT.md)
* [Contributing guidelines](https://github.com/APrettyCoolProgram/.github/blob/main/.github/CONTRIBUTING.md)
* [Issue templates](https://github.com/APrettyCoolProgram/.github/blob/main/.github/ISSUE_TEMPLATE/)
* [Pull request template](https://github.com/APrettyCoolProgram/.github/blob/main/.github/PULL_REQUEST_TEMPLATE/)

***

❰ [Back to repository main page](../../README.md)
