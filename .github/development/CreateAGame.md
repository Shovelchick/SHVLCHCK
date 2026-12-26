# Make a game with the SHVLCHCK game engine

## THE GAME

<Describe it: what the player does, how you win or lose, 2D or 3D, how it should look and feel, and the controls.>

Name: <GameName> (starts with a capital letter, only letters and digits, does not end in "Game")

## SETUP

1. Clone the "development" branch of https://github.com/Shovelchick/SHVLCHCK into a new folder: `<folder for this game>/`. **Work only in that copy.**
2. Read `AGENTS.md` and all of `docs/man/AI-Guide.md` before writing code. **Do not guess names from other engines.**
3. Run all commands from the top folder of the copy. If the build says SDL3 is missing, run: `dotnet run --project tools/Shvlchck.Cli -- setup`
4. Make the game: `dotnet run --project tools/Shvlchck.Cli -- new <GameName>`

## RULES

- The engine is read-only. Change files only in `games/<GameName>/` and `tests/Shvlchck.<GameName>.Tests/`. The only exceptions are what the "new" command changes itself and one line in games/README.md.
- Do not record the work in `docs/dev/makingof/`. That is for the engine.
- If the engine lacks something or has a bug, do not work around it by changing the engine. Tell me what is missing, and suggest a simpler way for the game.
- Do not add packages or other libraries, and do not copy code or art from other projects.
- Keep speeds, sizes, colors and texts in the game's data files.
- Do not commit or push.

## HOW TO WORK

- Start with the smallest version that can be played, then add one thing at a time.
- After each change, use the "run" command with written input, and look at the screenshots and the state it prints.
- Write tests for the rules, and use "check" after changing data.

## WHEN YOU ARE DONE

Run the game's tests and "check". Then tell me how to play it, which values change how it feels, what you could not check, and what you missed in the engine.

---

# Make a game with the SHVLCHCK game engine.

## THE GAME

A platformer starring "Jim the Banana", a anamorphic banana that's part of the Crips gang. The game is a 2D platformer (e.g., Mario Bros, Gex, etc.). Jim traverses the city of Los Angeles, fighting members of the Bloods gang (who are various anamorphic vegetables) shooting banana chunks from his fingers (long range), or kicks and punches (close range).

Name: The Banana Gang 2

SETUP
1. Clone the "development" branch of https://github.com/Shovelchick/SHVLCHCK into a new folder: `/Users/csb/Downloads/TheBananaGang2/`. **Work only in that copy.**
2. Read `AGENTS.md` and all of `docs/man/AI-Guide.md` before writing code. **Do not guess names from other engines.**
3. Run all commands from the top folder of the copy. If the build says SDL3 is missing, run: `dotnet run --project tools/Shvlchck.Cli -- setup`
4. Make the game: `dotnet run --project tools/Shvlchck.Cli -- new TheBananaGang2`

## RULES

- The engine is read-only. Change files only in `games/TheBananaGang2/` and `tests/Shvlchck.TheBananaGang2.Tests/`. The only exceptions are what the "new" command changes itself and one line in games/README.md.
- Do not record the work in `docs/dev/makingof/`. That is for the engine.
- If the engine lacks something or has a bug, do not work around it by changing the engine. Tell me what is missing, and suggest a simpler way for the game.
- Do not add packages or other libraries, and do not copy code or art from other projects.
- Keep speeds, sizes, colors and texts in the game's data files.
- Do not commit or push.

## HOW TO WORK

- Start with the smallest version that can be played, then add one thing at a time.
- After each change, use the "run" command with written input, and look at the screenshots and the state it prints.
- Write tests for the rules, and use "check" after changing data.

## WHEN YOU ARE DONE

Run the game's tests and "check". Then tell me how to play it, which values change how it feels, what you could not check, and what you missed in the engine.
