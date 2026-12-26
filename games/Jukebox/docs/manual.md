<div align="center">

  <img src="../img/Jukebox-Cartridge.png" alt="Jukebox" width="346">

</div>

Listen to songs that were made with the [Soundtrack Editor](https://github.com/SHVLCHCK/SHVLCHCK_SNDTRKEDTR). The jukebox makes its sound from the notes while it plays, and it sounds exactly as in the editor. Buttons change the music while it plays, as a game would.

To play it, [download it for Windows](../release/Jukebox.zip), unpack the zip and start the program inside. Windows may warn you, because the program is not signed. [What players see on Windows](../../../docs/man/Exporting.md#what-players-see-on-windows) explains the warning.

## Play your own songs

Drag a project file of the Soundtrack Editor from its folder onto the window. Its name ends in `.SHVLCHCK_SNDTRK_project`. It plays at once, in the state "Exploration", and its name is the title.

- After you save a change in the editor, drag the file onto the window again to hear it.
- A file that cannot be played shows a message, and the song goes on. A project from an older editor has to be opened and saved in the current one first.
- Drag one file at a time. Of several, only the first one plays.
- The jukebox never changes your files, and does not remember them for the next start.
- The song that comes with the jukebox is in the menu, under "Songs".
- Projects in the Realistic style play with synth sounds, because the jukebox has no SoundFonts.

## What you see

- The line below the name says which part of the song plays, with the bar in it and the beat in that bar.
- The line below that says what waits for the next beat or bar, or why a file cannot be played.
- Each of the seven bars is a layer of the song, such as the drums or the melody. The louder a layer is, the higher is its bar. A layer that is silent has an empty one.
- A green button is heard now, and an orange one still waits. The white frame is around the button that the keyboard and the gamepad press.

## The buttons

| Buttons | What they do | When |
|---|---|---|
| State | Choose how the song sounds in a moment of a game, such as a fight. Layers come and go, and some states muffle the sound | With the next bar |
| Stinger | Play a short tune over the song, which gets quieter for it. Each has three versions, and none is heard twice in a row | With the next beat |
| Break | A few quiet bars. Then the song goes on with part A | With the next bar |
| End | The ending of the song. Then it is silent | With the next bar |
| Start again | The song from its beginning | With the next bar, or at once after the end |
| Menu | Opens the menu. The music goes on | At once |

The song starts in the state "Exploration", as in the editor. Only the state "Boss" has all seven layers.

A project can have states of its own. When there are more than 8, the button "More" shows the next ones. It is green or orange when a state that you cannot see is heard or waits. Letters that the jukebox cannot draw lose their accent or become a question mark.

## The menu

| Line | What it does |
|---|---|
| Back to the music | Closes the menu |
| Songs | Plays a song that comes with the jukebox |
| Volume | From 0 to 100. At 100 a song is as loud as in the editor |
| Full screen | On or off |
| Licenses | Shows the licenses of the software in the jukebox |
| Quit | Ends the program |

The volume and full screen are kept for the next start.

While the window is minimized, the song pauses.

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Choose a button | Arrow keys, or W, A, S and D | Left stick or directional pad |
| Press it | Enter or Space | Bottom button, such as A |
| Open or close the menu | Escape | Start button |
| Change a setting in the menu | Left and right | Left and right |
| Read the licenses | F1 | Back button |

With the mouse, click a button. Close the window to end the program.

## Start it from the source

To start it from the source, run this in the folder of the repository. [Build and run](../../../docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/Jukebox/src
```

## Change it

The songs that come with the jukebox, their names and the first state are in [`music.json`](../src/data/music.json). To add one, copy its project file into `src/data/songs/`, and give it a name in lowercase that ends in `.song`, such as `castle.song`. Then add it to `songs` in `music.json`. The menu has room for about six. The volume at the first start is in [`settings.json`](../src/data/settings.json), and the menus are in [`menus.json`](../src/data/menus.json). The other places, sizes, colors and words are in [`look.json`](../src/data/look.json), and those of the buttons are in [`buttons.json`](../src/data/buttons.json). The buttons for the states come from the song. After a change, run this to find mistakes, also in the song:

```sh
dotnet run --project tools/Shvlchck.Cli -- check games/Jukebox
```

The icon is drawn by a program in [`art`](../art). After changing it, run this:

```sh
dotnet run --project games/Jukebox/art -- games/Jukebox/src/data/art
```
