<div align="center">

  <img src="../../.github/logo/SHVLCHCK-Logo-Small.png" alt="SHVLCHCK">

  <h1>Engine feedback</h1>

</div>

What a model that knew only [the guide for AI models](../man/AI-Guide.md) ran into while building [Paddle Duel](../../games/Pong/docs/manual.md), a game of the Pong kind, in step 9. The worst problem comes first. Fixes to the guide are made. Changes to the engine, the `new` command and its template are left for later steps. Step 11 decided [which ones are fixed, when and why](Engine-Design.md#problems-found-while-building-paddle-duel). Step 12 fixed problems 1, 6, 8, 9 and 10, and the table says how.

## What worked

The game was built without reading the engine's source. `new`, `check`, `run` and the error messages worked as the guide says. The first build failed only on two mistakes in C# types, and the first test run failed only on the schemas that had not been saved yet. The screenshots showed what to fix.

## Problems

| # | What happened | Suggested fix |
|---|---|---|
| 1 | **Sound cannot be checked at all.** `run` and its state say nothing about sounds, and a test cannot reach the mixer of a game unless the game passes it on. A missing or wrong sound would go unnoticed until a person listens. | Let `run` report which sounds started in which step, and let `HeadlessGame` tell a test the same. **Fixed in step 12:** `sounds` in `state.json`, and `HeadlessGame.PlayedSounds`. |
| 2 | **There is no help with making sounds and pictures.** The new game brings two sounds and a star picture. Six sounds, a round ball and an icon needed a script written outside the repository. | Add a command that makes simple effects and shapes as WAV and PNG files, or ship a small free set with `new`. **Sounds fixed in step 18:** the `sounds` command. There is still no help with pictures. |
| 3 | **A run cannot react to the game.** A script is written before the run, so it cannot follow the ball. Finding out whether the computer can be beaten needed a temporary test that played one step at a time. Even that only shows what a perfect player does. | Let a script wait until a value of the state is reached, or let `run` take a small player written in C#. Until then the guide shows the test loop. |
| 4 | **The guide left out things the engine has**: ending the game, full screen, and enums in the state. A model that must not read the source finds them only in the XML comment files of the build output. | Fixed in the guide. A command that prints the comments of a type would help more than a longer guide. |
| 5 | **A game cannot add its own checks to `check`.** A paddle taller than the field, or a `{score}` missing from a text, passes. The guide does not say how a game should report such a mistake either. | Let a data record check itself, so that `check` lists those mistakes too. |
| 6 | **Saving schemas takes one test run for each file.** The test stops at the first schema that differs. Four new files took five runs and four copied commands. | Report all of them at once, or add a command that saves every schema of a game. **Fixed in step 12:** `SavedSchema.AssertAreCurrent` gives all commands at once. |
| 7 | **The new game is a whole other game.** Its best score, star, basket, sounds and comments about stars all have to be found and removed. It has no title screen, so every game writes its screens again. | Make the template smaller, with a title, a playing and a result screen and nothing about stars. **Fixed in step 34.** |
| 8 | **Showing a whole field in any window is left to each game.** Breakout and Paddle Duel both have the same lines for it. | Let the camera take a smallest width as well as a height. **Fixed in step 12:** `Camera.MinimumViewWidth`. |
| 9 | **A comment in the template's test is above the wrong test.** "When a record in DataFiles.cs changes" sits above the license test, and `new` copies it. | Move it in `games/Starter`'s test. **Fixed in step 12.** |
| 10 | **One engine test failed once.** `AStickHasAStrengthAndIgnoresSmallMovements` failed in a full run of 1,027 tests and passed in four runs on its own. The cause was not looked for. | Find out whether a real gamepad or other tests running at the same time can change its result. **Fixed in step 12:** a real gamepad can. One is connected to csb's PC, its stick was seen moving, and the engine uses the strongest value of all gamepads. The tests now see only their own pretend gamepads. Nobody saw the first failure happen, so this is the likely cause and not a proven one. |

## What the three slowest things were

1. Making the sounds, the picture and the icon (problem 2).
2. Finding out what the engine can do beyond the guide (problem 4).
3. Judging how hard the computer is to beat (problem 3).
