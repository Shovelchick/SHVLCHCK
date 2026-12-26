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
| [Menus](#menus) |
| [Physics](#physics) |
| [Exported games](#exported-games) |
| [Missing altogether](#missing-altogether) |

***

## Platforms

- **macOS is not supported yet.** No exported game has been started on a real Mac. GitHub's Mac has built and signed the Window sample and run it for a few seconds. The shaders for Macs have never been seen to draw anything.
- Windows is tested on one computer with an NVIDIA graphics card. It has not been tried on a computer without developer tools.
- Linux, phones, consoles and browsers do not work.
- A game is not promised to give identical results on Windows and on a Mac.
- Nothing is built or tested on a Mac automatically, so a Mac problem shows only when someone builds there.

## Making and testing games

- **Nobody but a person can judge a sound.** `run` and tests list which sounds started, but not how they sound.
- **A script cannot react to the game.** To play like a person, a test has to play [one step at a time](man/AI-Guide.md#test).
- A game cannot add its own rules to `check`, such as a paddle that must fit the field or a map whose rows need the same length. Those mistakes are only found by the game's own tests, or when the game starts.
- A game made with `new` has much that belongs to the star-catching game, which you have to remove. It has no title screen or menu.
- The `sounds` command makes only simple sounds from tones and noise. There is no help with making pictures. Spadework has a program that draws a person, small creatures and a landscape from text files, but it belongs to that game.

## Drawing

- No model files can be loaded.
- There is one light, from one direction, and no lamps. Sprites and texts are not lit, and see-through models throw no shadow.
- Shadows reach only so far around the place that the camera looks at. Behind that, they fade out.
- The light and shadows have never been drawn on a Mac.
- Upright and camera-facing sprites that are very close to each other can be drawn in the wrong order.
- Two see-through things that pass through each other are drawn one after the other, so the overlap can look wrong.
- Text has no kerning, outlines or several colors in one text. Languages that join letters or are written from right to left do not work.
- Smaller copies of textures for faraway things are missing.
- Smooth edges are only for 3D shapes, and a game has to [turn them on](man/AI-Guide.md#smooth-edges). The outlines inside the pictures of sprites and the edges of shadows are not smoothed. They have been tried only on an NVIDIA card.
- [Pixel art](man/AI-Guide.md#pixel-art) is enlarged only by whole numbers, so windows of different sizes show different amounts of the world. Sprites that are turned, or enlarged by other numbers, do not have pixels of one size.
- Pictures can differ slightly between graphics cards.
- [The parts for 2D levels](man/AI-Guide.md#2d-levels) have been used in one finished game, which is seen from the side. Levels that are seen from above are only covered by tests.
- A box in a tile map is at most one tile wide, and boxes do not notice each other. A map has one layer, no walls between two tiles and no ceilings with a slope.
- All frames of an animation sheet have the same size and are in one picture. Backgrounds repeat only to the sides, and `LevelCamera` looks ahead only to the sides.

## Sound

- Only uncompressed WAV files work, not MP3 or OGG.
- A sound effect that does not repeat cannot be stopped early, and music cannot fade into other music.
- Music and loops follow only the first loop in a WAV file. A loop that is also played backward is an error.
- A change of a song waits for the next beat or bar, as in the Soundtrack Editor. A game cannot make it happen at once or wait for a phrase of four bars. The editor's own buttons for sections wait for such a phrase.
- A game stands still for a moment while it reads a song that was dragged onto the window. This was at most a few hundredths of a second for our songs, and longer for the first one. The music goes on.
- Songs in a sampled style play with synth sounds, because the engine has no SoundFonts.
- The bar and beat that a game gets are those of the sound that it has just handed to the computer. It is heard a moment later, and with wireless headphones much later.
- That a song sounds exactly as in the editor was checked only on Windows.
- The `sounds` command cannot write loop points, so its tunes repeat as a whole.
- The sounds of Marble Run were made from descriptions by an AI model that cannot hear. A person has to judge them.

## Input

- There is no mouse wheel, typing of text, vibration, hiding or holding the mouse pointer, or changing of keys inside a game.
- A file that is dragged onto the window can have at most 64 MB, and a game reads it as a whole. A folder cannot be opened, and there is no window for choosing a file.
- A game does not see where on the window a file was dropped, or that one is being dragged over it.
- A recording holds only the paths of dragged files. It cannot be played when they are gone, and plays differently when they changed.
- All gamepads control the same player.
- The engine only tells a game that its window lost focus, and the game has to pause itself. Breakout, Paddle Duel and Marble Run do. The Starter game has no pause, so it and games made from it play on until the window is minimized.
- On Windows, some old or uncommon gamepads are not found, because the engine leaves out DirectInput, a part of Windows that can hang. Xbox gamepads and those that act like one, PlayStation and Nintendo Switch gamepads and some others are looked for in other ways. [Troubleshooting](TROUBLESHOOTING.md#a-gamepad-does-not-work) says how a player can turn DirectInput on.

## Data and player files

- A game cannot list or delete the player's files, or read a very large file in parts.

## Menus

- A menu is one list of lines. There are no columns, pages, scrolling or text fields, so a long list does not fit.
- The only settings that a menu changes by itself are the two volumes and full screen.
- When a game is paused, moving things can tremble slightly on a fast screen. Breakout does this. Marble Run does not.

## Physics

- Only balls move freely. There are no boxes that fall over, people that walk, joints, vehicles or 2D physics.
- Platforms cannot turn, tilt or swing. They pass through the ground and through each other, and a ball never pushes them.
- Nothing can be removed from a world. A new level needs a new one.
- Areas are upright boxes that notice the center of a ball, not its edge.
- A game cannot ask what is at a place or along a line.
- A big heap of balls takes much time and never lies completely still.
- Nobody has compared the results of Windows and a Mac yet.

## Exported games

- Programs are not signed. Windows can warn players, and Smart App Control can block a game. [Exporting a game](man/Exporting.md#what-players-see-on-windows) explains it.
- The export does not notice a game that never lets the player read the licenses of the software inside it. Every game has to [offer that itself](man/Exporting.md#licenses).
- An exported program holds the paths of the folders it was built in.
- The Windows downloads made before 2026-12-26, which are all except Spadework, can go on in the background for up to about 20 seconds after their window has closed. They then end by themselves. It happens when a connected keyboard or mouse does not answer Windows. The engine no longer waits for it, so a new export cures a game. [Troubleshooting](TROUBLESHOOTING.md#a-closed-game-goes-on-in-the-background) says more.
- Each exported zip that is committed makes the repository larger for good.

## Missing altogether

Physics for anything but [balls](#physics), scenes and entities, particles, shaders made by a game, letters from TTF files and networking. A game writes its own small version or does without.

***

❰ [Back to repository main page](../README.md)
