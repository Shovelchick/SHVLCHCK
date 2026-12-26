<div align="center">

  <img src="../img/ManySprites-Cartridge.png" alt="Many Sprites" width="346">

</div>

This is a test program and not a game. It moves 20,000 see-through dots around, to find out how many sprites the engine can draw smoothly.

## Start the program

1. Download [ManySprites.zip](../release/ManySprites.zip). It is for 64-bit Windows 10 or newer.
2. Unpack it, and start `SHVLCHCK ManySprites sample.exe`. Nothing needs to be installed.

Windows may warn you, because the program is not signed. [What players see on Windows](../../../docs/man/Exporting.md#what-players-see-on-windows) explains the warning.

To start it from the source instead, run this in the folder of the repository. [Build and run](../../../docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/ManySprites/src
```

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Read the licenses | F1 | Back button |

Close the window to end the program.

## Measure the speed

Started from the source, it prints once a second how many pictures it draws. The number at the end is how many dots to try:

```sh
dotnet run -c Release --project games/ManySprites/src -- 180000
```
