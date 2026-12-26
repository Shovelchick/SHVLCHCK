<div align="center">

  <img src="../img/Starter-Cartridge.png" alt="Starter" width="346">

</div>

A small game to start your own from. Steer a ball around a field until the time is up. At the end it says how often you ran into an edge. There is nothing to win yet.

## Controls

| | Keyboard | Mouse | Gamepad |
|---|---|---|---|
| Move the ball | Arrow keys, or W, A, S and D | | Left stick or direction buttons |
| Pause | Escape or P | | Start button |
| Choose a line of a menu | Up and down arrow keys, or W and S | Point at it | Left stick or direction buttons |
| Do what the line says | Enter or Space | Click | Bottom button |
| Change the volume | Left and right arrow keys, or A and D | Drag the bar | Left stick or direction buttons |
| Go on after a pause | Escape, Backspace or P | | Right face button or Start button |

The game also pauses when you switch to another window. The volume of the sounds and full screen can be changed on the title screen and in the pause menu, and the game remembers them. The line **Licenses** on the title screen shows the licenses of the software inside the game.

## Start the game

Unpack the zip in the `release` folder next to this one, and start the program inside. It is for 64-bit Windows 10 or newer, and nothing needs to be installed. The export command makes the zip.

Windows may warn you, because the program is not signed. [What players see on Windows](../../../docs/man/Exporting.md#what-players-see-on-windows) explains the warning.

To start it from the source instead, run this in the folder of the repository. [Build and run](../../../docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/Starter/src
```
