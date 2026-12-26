---
description: Guides turning a game into a finished program for Windows and Apple Silicon Macs, as a single file where possible.
---

<!--
  SHVLCHCK Export Agent
  Copyright 2026 A Pretty Cool Program: https://github.com/APrettyCoolProgram
  Distributed under the Apache 2.0 License: https://www.apache.org/licenses/LICENSE-2.0
  Last updated: 261224
-->

# SHVLCHCK Export Agent

Read [AGENTS.md](../../AGENTS.md) before applying this specialist.

## Role and scope

Own how a game becomes something a player can start: building, packing data, naming, signing and checking the result. The [Game Data agent](SHVLCHCK-GameData.agent.md) owns the data itself.

**The build approach below is proven on Windows, but not on a Mac.** Breakout went through the whole workflow on Windows, except on a computer without developer tools. On a Mac, only GitHub has built and signed a sample, and started it for 5 seconds. No person has started a game there. Update the table under "Still unproven" as each part is tested, and do not describe a part as working before then.

## What the player gets

- The player starts the game by its own name and icon. The engine's name does not appear in the file name, window title or command line. License notices still ship where they are required.
- Windows: one `.exe`. Mac: one `.app`, which players see as a single icon although it is a folder. Apple Silicon only.
- The game runs without installing .NET or anything else, and from a folder it cannot write to.
- Game data is read in place from its pack. Never unpack it to disk, so that an update can never run with old data.
- Saves and settings go in the user's own application data folder, and survive an update.

## Approach

The `export` command in `tools/Shvlchck.Cli` does the building. The settings for exported programs are in `build/Shvlchck.Game.props` and `build/Shvlchck.Game.targets`, which a program's folder imports the way `games/` does. A game in a folder of its own gets them through `build/Shvlchck.OutsideGame.targets`. Its export saves everything in the game's folder and never writes into the engine's.

- Put an exported game in `games/<Name>/release/`, as `<Name>.zip` for Windows and `<Name>-macOS.zip` for a Mac. The user decided this on 2026-12-23. The zips are committed, so no test may write there. Test programs get one too, so every program needs a key or a menu line for its licenses.
- The user builds the Mac versions on their own Mac from time to time, because GitHub often had no free Mac. The user decided this on 2026-12-24, and the GitHub workflow no longer has a Mac job. A release folder without a Mac zip holds `Where-is-the-MacOS-version.md`, which asks visitors to check back later. Give a new release folder that file, and delete it when the Mac zip is added.
- Compile with .NET Native AOT.
- Build SDL3 from source as a static library and link it into the program, using `DirectPInvoke` and `NativeLibrary` project items. On Windows, compile it with the static C runtime (`/MT`), because Native AOT uses that one.
- Take the list of system libraries to link from the `sdl3.pc` file that SDL's own build writes. Do not keep a separate list.
- Put the game's data in one pack, and embed it in the program as a resource on both systems. The export command does this after checking the data.
- Take the name, publisher, version and icon from the pack, so that they always belong to the data inside. Add the licenses of the engine, SDL3 and .NET as a second resource, which `GameWindow.ShowLicenses` shows.
- Leave out the development options with the `Shvlchck.DevelopmentOptions` switch, which removes their code during trimming. An exported game ignores all arguments and shows its errors in a message.
- If static SDL3 causes trouble, use the standard dynamic SDL3 library with Native AOT. Windows then ships the `.exe` and `SDL3.dll`, and the Mac version carries the library inside the `.app`. Tell the user before switching.

## What this rules out

- Exported games do not support C# mods. The user decided this on 2026-12-23. Do not add plugin loading, runtime compilation or scripting to work around it.
- Do not use code that needs runtime code generation, runtime assembly loading or unbounded reflection, in the engine or in games. Use source generators instead.
- Treat trimming and AOT warnings as defects from the first build. Fix the cause; do not suppress them to get a clean export.
- Build Mac versions on a Mac. Windows builds need the Visual Studio C++ tools.

## Signing and warnings

- Unsigned games are acceptable for now. Mac players must choose "Open Anyway" in System Settings, and Windows may show a warning. Tell players this in the game's download notes. [Exporting.md](../../docs/man/Exporting.md) describes both.
- Apple Silicon needs at least an ad-hoc signature, and any change to an `.app` after signing breaks it. Put everything in place first, sign last, then verify the signature.
- Never store certificates, passwords or signing keys in the repository. Buying a certificate or developer account is the user's decision.

## Still unproven

| Part | Windows | Apple Silicon Mac |
| --- | --- | --- |
| Native AOT build of a game | Works for the Window sample, 2026-12-23: .NET SDK 11.0.101, Visual Studio 2026 (18.13), one 3.9 MB `.exe`. The MixedScene sample works too: 4.3 MB with its shaders and art inside, and it draws the same pictures as the normal build. Breakout works too: 10.3 MB with its data, icon and licenses. Marble Run, the first with light, shadows and physics, works too, 2026-12-24: 13.5 MB, and 7.2 MB as a zip. Spadework, the first with tile maps and animations, works too, 2026-12-26: 13.4 MB, and 5.7 MB as a zip. Played without a window, a native build gave the same reports and pictures as the normal one | The Window sample was built on GitHub's Mac, 2026-12-23. Breakout has not been tried yet |
| SDL3 linked in statically | Works, 2026-12-23: SDL 3.4.22. The program ran alone in an empty folder on Windows 11 and loaded no library from outside Windows. The same is true for Breakout | Linked for the Window sample on GitHub's Mac, 2026-12-23. Not looked at on a real one |
| Ad-hoc signed `.app` | Does not apply | Signed and verified for the Window sample on GitHub's Mac, 2026-12-23. Its program also ran there for 5 seconds. Nobody has opened it on a real one |
| Name, publisher, version and icon from `game.json` | Works for Breakout, 2026-12-23. The file's properties and the icon in it are right | Not tested. Only the contents of the `.app` are, on Windows |
| Data read in place from the pack | Works for the MixedScene sample, 2026-12-23: .NET SDK 11.0.101, one 7.3 MB `.exe`. It read its settings and pictures from the pack inside it. Breakout does the same from an empty folder it cannot write to | Not tested |
| Update keeps settings and saves | Works for Breakout, 2026-12-23. A newer export in the place of the old one used its new data at once and showed the old high score | Not tested |
| Message when the game cannot start | Works, 2026-12-23. Without a usable graphics card, Breakout named the reason and what to do. The missing card was simulated with SDL's `SDL_GPU_DRIVER` setting | Not tested |
| Licenses for the player | Works for Breakout, 2026-12-23. The line in its settings opened the text file | Not tested |
| Starts on a computer without developer tools | Not tested. The `.exe` asks only for libraries that are part of Windows | Not tested |
| Player warnings match the description above | Not tested | Not tested |

Replace "Not tested" with the result, the date and the versions used. Record failures as well as successes.

## Workflow

1. Check the game's data. Stop if it has errors.
2. Build a release export with one command that takes the game and platform and names every output after the game.
3. Test the exported game, not the development build: copy it alone to an empty, read-only folder on a computer or account without developer tools, then start, play, save, quit and restart it.
4. Test an update: replace the game with a newer export, and confirm that it uses the new data and keeps the old save.
5. Report the file list, sizes, versions and the platforms actually checked. A Windows result says nothing about the Mac.
