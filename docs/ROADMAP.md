❰ [Back to repository main page](../README.md)

<div align="center">

  <img src="../.github/logo/SHVLCHCK-Logo-Small.png" alt="SHVLCHCK">

  <h1>Roadmap</h1>

</div>

SHVLCHCK is built in steps, and each one ends with something to see. There are no dates. [The engine design](dev/Engine-Design.md) has the details of every step, and [known issues](KNOWN-ISSUES.md) lists what is missing or untested today.

## Done

| Step | What it gave |
|---|---|
| 1 | A window and the game loop |
| 2 | A program exported as a single file |
| 3 | Sprites and a 3D shape in one scene |
| 4 | Game data outside the code, with clear errors |
| 5 | Breakout, playable with keyboard, mouse and gamepad |
| 6 | Sound, text and menus |
| 7 | Running and testing a game without a window, and a guide for AI models |
| 8 | Breakout exported as a game that players can start |
| 9 | A second game, Paddle Duel, built from the guide alone |
| 10 | This front page, manual, roadmap and list of known issues |
| 11 | [What the first two games taught us](dev/Engine-Design.md#what-the-first-two-games-taught-us), and a corrected plan |
| 12 | A camera that keeps a whole field visible, tests that can check sounds, and less code in each game |
| 13 | [A marble](../games/MarbleRun/docs/manual.md) that rolls over a plain test course, the first part of the marble game below |
| 14 | A moving platform, a bumper and loose marbles on the same course |
| 15 | Light, shadows and standing sprites on the course |
| 16 | Three courses with a clock, checkpoints and a finish: the first [marble game](../games/MarbleRun/docs/manual.md) that can be won and lost |
| 17 | Menus, settings and best times in the [marble game](../games/MarbleRun/docs/manual.md), with menus that any game can use |
| 18 | Sounds, a tune, scenery and small effects in the [marble game](../games/MarbleRun/docs/manual.md), and a command that makes simple sounds from descriptions |

All of it was made and tried on Windows.

## Next

| Step | What you will see |
|---|---|
| 18b. Smooth the edges | The walls of the marble game without steps along their edges |

## Later: a marble game

The next game is a marble that you roll to the finish of a 3D course before time runs out. It is called Marble Run. It brought light to the engine, and physics will follow.

| Step | What you will see |
|---|---|
| 19. Move the physics into the engine | A download, and physics that any game can use |

## After that: a jukebox

The third game is a small jukebox. It opens the project files of the Soundtrack Editor and plays them live, with buttons for the game states and stingers, and bars for the layers. It comes after Marble Run, and after the editor's file format has been changed and checked. It is not a numbered step yet.

## To revisit

- **Comparing Windows and Mac.** GitHub built and tested on a Mac after each push, and compared the marble's physics with Windows. We stopped for now, because GitHub often had no free Mac. Find a long-term answer, so that nobody has to watch for differences between the two.
- **The Soundtrack Editor.** Rebuild it (repository `SHVLCHCK_SNDTRKEDTR`) with SHVLCHCK. Today it is based on MonoGame, and we want to go on with SHVLCHCK only. The engine first needs what such a program uses, such as typed text, scrolling, general buttons, tabs and file dialogs.

## Not planned for now

- An editor.
- Linux, phones, consoles and browsers.
- Networking.
- C# mods for exported games.

***

❰ [Back to repository main page](../README.md)
