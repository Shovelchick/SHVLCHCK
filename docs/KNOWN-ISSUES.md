❰ [Back to repository main page](../README.md)

<div align="center">

  <img src="../.github/logo/SHVLCHCK-Logo-Small.png" alt="SHVLCHCK">

  <h1>Known Issues</h1>

</div>

SHVLCHCK is at an early stage. This page lists what is untested, what is awkward and what is missing. [The roadmap](ROADMAP.md) says what comes next.

| CONTENTS |
|---|
| [Platforms](#platforms) |
| [Making and testing games](#making-and-testing-games) |
| [Drawing](#drawing) |
| [Sound](#sound) |
| [Input](#input) |
| [Data and player files](#data-and-player-files) |
| [Exported games](#exported-games) |
| [Missing altogether](#missing-altogether) |

***

## Platforms

- **macOS is not supported yet.** No exported game has been started on a real Mac. GitHub's Mac has built and signed the Window sample and run it for a few seconds. The shaders for Macs have never been seen to draw anything.
- Windows is tested on one computer with an NVIDIA graphics card. It has not been tried on a computer without developer tools.
- Linux, phones, consoles and browsers do not work.
- A game is not promised to give identical results on Windows and on a Mac.
- GitHub sometimes has no Mac free, and an automatic build then fails although nothing is wrong. **Re-run failed jobs** helps.

## Making and testing games

- **A run without a window cannot check sound.** Neither `run` nor a test can tell which sounds started.
- **A script cannot react to the game.** To play like a person, a test has to play [one step at a time](man/AI-Guide.md#test).
- A game cannot add its own rules to `check`, such as a paddle that must fit the field. Those mistakes are only found by the game's own tests.
- Saving changed schemas takes one test run for each changed file, because the test stops at the first difference.
- A game made with `new` has much that belongs to the star-catching game, which you have to remove. It has no title screen.
- Each game has to write its own code to keep a whole playing field visible in any window shape.
- There is no help with making sounds or pictures.
- In the tests that `new` copies, a comment about saved schemas sits above the license test instead of the schema test.
- One test of the engine, about gamepad sticks, has failed once in a full run and passed every time on its own. The cause is not known.

## Drawing

- There is no lighting, and no model files can be loaded.
- Two see-through things that pass through each other are drawn one after the other, so the overlap can look wrong.
- Textures and meshes cannot be freed before the game ends.
- Text has no kerning, outlines or several colors in one text. Languages that join letters or are written from right to left do not work.
- Smaller copies of textures for faraway things and smoothing of model edges are missing.
- Pictures can differ slightly between graphics cards.

## Sound

- Only uncompressed WAV files work, not MP3 or OGG.
- A sound effect cannot be stopped early, and music cannot fade into other music.

## Input

- There is no mouse wheel, typing of text, vibration, hiding or holding the mouse pointer, or changing of keys inside a game.
- All gamepads control the same player.

## Data and player files

- A game cannot list or delete the player's files, or read a very large file in parts.

## Exported games

- Programs are not signed. Windows can warn players, and Smart App Control can block a game. [Exporting a game](man/Exporting.md#what-players-see-on-windows) explains it.
- The export does not notice a game that never lets the player read the licenses of the software inside it. Every game has to [offer that itself](man/Exporting.md#licenses).
- An exported program holds the paths of the folders it was built in.
- Each exported zip that is committed makes the repository larger for good.

## Missing altogether

Collisions and physics, scenes and entities, menus and buttons, animations, particles, tile maps, shaders made by a game, letters from TTF files and networking. A game writes its own small version or does without.

***

❰ [Back to repository main page](../README.md)
