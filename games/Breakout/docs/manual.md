<div align="center">

  <img src="../img/Fixin-Cartridge.png" alt="Fixin'" width="346">

</div>

Break all the bricks with the ball, and do not lose it. There are three levels, and you have three balls for the whole game. Fixin' is the game formerly called Breakout.

## Start the game

1. Download [Breakout.zip](../release/Breakout.zip). It is for 64-bit Windows 10 or newer.
2. Unpack it, and start `Fixin'.exe`. Nothing needs to be installed.

Windows may warn you, because the game is not signed. [What players see on Windows](../../../docs/man/Exporting.md#what-players-see-on-windows) explains the warning.

To start it from the source instead, run this in the folder of the repository. [Build and run](../../../docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/Breakout/src
```

## Controls

| | Keyboard | Mouse | Gamepad |
|---|---|---|---|
| Move the paddle | Left and right arrow keys, or A and D | Move the mouse | Left stick or direction buttons |
| Start the ball, or go on after a level | Space or Enter | Left button | Bottom button |
| Pause | Escape or P | | Start button |
| Move in a menu | Arrow keys, or W, A, S and D | Move the mouse | Left stick or direction buttons |
| Choose in a menu | Enter or Space | Left button | Bottom button or Start button |
| Go back in a menu | Escape or Backspace | | Right button |

The game also pauses when you switch to another window, and stays paused until you go on.

## Bricks

| Brick | Color | Hits it takes | Points |
|---|---|---|---|
| Clay | Red | 1 | 10 |
| Sand | Yellow | 1 | 20 |
| Moss | Green | 1 | 30 |
| Slate | Blue | 2 | 50 |
| Iron | Gray | 3 | 100 |

The game keeps your five best scores. The settings have the volume of the music and the sounds, full screen, and the licenses.

## Files

- `src/` has everything needed to work on the game. The levels, rules, pictures and sounds are in `src/data/`.
- `release/` has the finished game.
