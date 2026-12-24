# Starter

Catch the falling stars with a basket. They fall faster and faster, and the game ends when you have missed three. The game keeps your best score.

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Move the basket | Left and right arrow keys, or A and D | Left stick or direction buttons |
| Play again after the end | Space or Enter | Bottom button |
| Read the licenses | F1 | Back button |

## Start the game

Unpack the zip in the `release` folder next to this one, and start the program inside. It is for 64-bit Windows 10 or newer, and nothing needs to be installed. The export command makes the zip.

Windows may warn you, because the program is not signed. [What players see on Windows](../../../docs/man/Exporting.md#what-players-see-on-windows) explains the warning.

To start it from the source instead, run this in the folder of the repository. [Build and run](../../../docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/Starter/src
```
