❰ [Back to repository main page](../README.md)

<div align="center">

  <img src="../.github/logo/SHVLCHCK-Logo-Small.png" alt="SHVLCHCK">

  <h1>Troubleshooting</h1>

</div>

Errors from the engine start with a code. Find the code here to see what to do. The commands below are for games in the engine's folder. In a game with [a folder of its own](man/README.md#where-a-game-can-be), write `dotnet run --project engine -- export .` instead, and the other commands in the same way. An exported game shows the same error in a message, below a text for the player.

| Code | Meaning | What to do |
|---|---|---|
| `SHV1001` | SDL3 has not been downloaded, or its library is not next to the program | Run `dotnet run --project tools/Shvlchck.Cli -- setup` from the repository folder, then build again. For a game with a folder of its own, the message has the right command |
| `SHV1002` | The SDL3 library is a version the engine was not made for | Run the same setup command, then build again |
| `SHV1003` | SDL3 could not start or could not open a window | Read the reason at the end of the message. It comes from SDL3 |
| `SHV1004` | A program was compiled for export, but the SDL3 library that gets built into it is missing | Use the export command, which builds the library first: `dotnet run --project tools/Shvlchck.Cli -- export games/Window` |
| `SHV1005` | A program was compiled for export without its data | Use the export command, which packs the data first: `dotnet run --project tools/Shvlchck.Cli -- export games/Window` |
| `SHV1006` | The engine is not where a game with a folder of its own looks for it. It was moved, has another place on this computer, or is too old for the game | Write the path of the engine's folder, the one with `Shvlchck.slnx`, in the file `engine-folder.txt` of the game. Nothing else has to change |
| `SHV1007` | A game with a folder of its own has a `ProjectReference` to a project of the engine. Building that would write into the engine's folder | Take the line out of the `.csproj` file that the message names. The game already has all of the engine's libraries |
| `SHV2001` | No suitable graphics card was found | The engine needs Direct3D 12 on Windows or Metal on macOS. Update the graphics driver |
| `SHV2002` | Drawing failed while the game was running | Read the reason at the end of the message. A graphics driver that crashed or was updated can cause this |
| `SHV2003` | A picture could not be read, because it is damaged or is not really a PNG file | The message names the picture and the problem. Open it in a paint program and save it as a PNG again. Changing only the file's name does not turn it into a PNG |
| `SHV2004` | A text has a character that its font does not have | The message names the character and the font. Use another character, or add it to the font's picture and JSON file |
| `SHV2005` | A font's JSON file has a mistake that the check command cannot find | The message names the character. Either it is outside the font's picture, or an entry has more than one character. Correct it in the JSON file |
| `SHV2006` | A warning: the game wants smooth edges, but the graphics card cannot keep four samples for each pixel | Nothing has to be done. The game goes on, and its 3D shapes have small steps along their edges. Updating the graphics driver may help |
| `SHV3001` | A data file has mistakes | The message lists each one with its file, its line and how to fix it. The check command does the same for all files at once: `dotnet run --project tools/Shvlchck.Cli -- check games/Window` |
| `SHV3002` | A data file does not exist, or its name has other upper and lower case letters | Rename the file, or correct the name where it is used. The names must match exactly on every system |
| `SHV3003` | A name cannot be used for a data file | Use only lowercase letters, digits, hyphens and dots, with `/` between folders, such as `art/red-ball.png` |
| `SHV3004` | A pack is damaged, or was made for another version of the engine | Players should download the game again. If you made the pack, export the game again |
| `SHV3005` | The data folder or the pack does not exist | Put a `data` folder with a `game.json` next to the game's project, then build again |
| `SHV3006` | A player's settings or save could not be read or written | The message names the file and the reason. A damaged file is never deleted. When a new one is written, the old one is kept with `.unreadable` after its name |
| `SHV4001` | The game's code asked for an action that its `data/input.json` does not have | The message lists the actions that exist. Add the action to the file, or correct its name in the code |
| `SHV4002` | A recording of a game could not be read, written or played | The message names the file and the reason. A recording works only with the simulation speed it was made at |
| `SHV4003` | A script with written input has a mistake | The message names the line and what is allowed there. [The guide for AI models](man/AI-Guide.md#play-without-a-window) shows every instruction |
| `SHV4004` | A file that was dragged onto the window could not be read. It is gone, a folder or larger than 64 MB, or another program locks it | The message names the file and the reason. A game should catch this error and tell the player |
| `SHV5001` | A sound could not be read, because it is damaged, is not an uncompressed WAV file or has impossible loop points | The message names the sound and the problem. Open it in a sound program, then save it as WAV with 16 bits, or correct or remove its loop points |
| `SHV5002` | The computer has no sound device that works | This is only a warning, and the game goes on in silence. Connect speakers or headphones, then start the game again |
| `SHV6001` | A menu has a mistake, such as no lines, or a line with both an `action` and a `setting` | The message names the menu by its heading and says what to do. Correct it in the data file with the menus |
| `SHV7001` | A song of the Soundtrack Editor could not be read | The message lists each mistake with its line. If the file was saved by an older version of the editor, open it in the current one and save it again. If it is newer than the engine knows, update the engine |
| `SHV7002` | A game loads a song whose file name does not end in `.song` | Rename the file, for example to `songs/castle.song`, and correct the name where the game uses it. The `check` command finds mistakes in songs only by this ending |
| `SHV7003` | A game asks for a state that the song does not have | The message lists the states of the song. Correct the name in the game, or add the state in the Soundtrack Editor and copy the project file again |
| `SHV7004` | A file that was dragged onto the window is not a project of the Soundtrack Editor | Use the project file that the editor saves. Its name ends in `.SHVLCHCK_SNDTRK_project` |
| `SHV7005` | A project that was dragged onto the window is from an older version of the Soundtrack Editor | Open it in the current editor and save it again |
| `SHV7006` | A project that was dragged onto the window is from a newer version of the Soundtrack Editor than the engine knows | Get a newer version of the game. If you make the game, update the engine and export the game again |
| `SHV8001` | A tile map in a data file has a mistake, such as a row that is too short or a character that the legend does not explain | The message lists each mistake with its line and column, and says how to correct it |
| `SHV9001` | A file with animations does not fit its picture, has impossible values, or lacks an animation that the game needs | The message names the file and the animation. Correct the file, or make the picture again if a program draws it |
| `BREAKOUT1` | A data file of Fixin' has a mistake that the check command cannot find, such as a row of bricks with the wrong length | The message names the file and says how to correct it. The error comes from the game and not from the engine |
| `MARBLERUN1` | A data file of Marble Run has a mistake that the check command cannot find, such as a course whose finish is in a pit | The message names the file and says how to correct it. The error comes from the game and not from the engine |
| `JUKEBOX1` | A data file of the jukebox has a mistake that the check command cannot find, such as a `music.json` without songs | The message names the file and says how to correct it. The error comes from the game and not from the engine |
| `SPADEWORK1` | A data file of Spadework has a mistake that the check command cannot find, such as a level without an exit or spikes in the air | The message names the file and says how to correct it. For a map, it also has the line and the column. The error comes from the game and not from the engine |
| `SPADEWORK2` | A text file of the hero, the creatures or the world has a mistake that no schema can find, such as key poses in the wrong order or a material without colors. It comes from the program in `games/Spadework/art` | The message names the file and says how to correct it |
| `DEEPSETT1` | A data file of Deep Sett has a mistake that the check command cannot find, such as an area without a start, or a house whose tiles do not fit its picture | The message names the file and says how to correct it. The error comes from the game and not from the engine |
| `DEEPSETT2` | A text file of the hero, the animals, the villagers or the world of Deep Sett has a mistake that no schema can find, such as key poses in the wrong order or a movement that copies a pose from one that does not exist. It comes from the program in `games/DeepSett/art` | The message names the file and says how to correct it |

## A gamepad does not work

On Windows, a game does not look for gamepads with DirectInput. This old part of Windows can hang for 40 seconds, and the game would have to wait for it. A few old or uncommon gamepads can be found only that way.

1. If the gamepad has a switch or a button combination for its mode, choose the one for Xbox, which is often called X or XInput.
2. If it has none, turn DirectInput on for one start of the game. Open PowerShell in the folder of the game and enter these two lines, with the name of your game:

```powershell
$env:SDL_JOYSTICK_DIRECTINPUT = "1"
& ".\Fixin'.exe"
```

If the window then takes very long to react, DirectInput hangs on that computer. Restarting the computer has helped before. The cause is usually the driver of a connected device, and it does not have to be a gamepad. Unplug USB devices one at a time to find it.

## A closed game goes on in the background

On Windows, a game that was exported before 2026-12-26 can stay in the Task Manager for up to about 20 seconds after its window has closed, and then ends by itself. The game asks every connected keyboard and mouse for its name, and waits when one does not answer.

The downloads in this repository were made again and do not have this problem. Get the new one, or export your own game again. If you keep an old copy, you can just wait. Unplugging the keyboard or mouse that does not answer and plugging it in again may help too, but nobody has tried it.

## Exit codes

The run command, and every game that is started without a window, end with one of these numbers:

| Number | Meaning |
|---|---|
| 0 | All went well |
| 1 | A problem that is not in the game's code, such as a mistake in a data file or script, or no suitable graphics card for a screenshot |
| 2 | Wrong options |
| 3 | The game's code threw an error, or one step took longer than 30 seconds |
| 4 | The game does not build |

***

❰ [Back to repository main page](../README.md)
