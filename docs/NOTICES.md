❰ [Back to repository main page](../README.md)

<div align="center">

  <img src="../.github/logo/SHVLCHCK-Logo-Small.png" alt="SHVLCHCK">

  <h1>Notices</h1>

</div>

SHVLCHCK uses the software below. Each part keeps its own license.

An exported game contains all of it, so the export command puts the full license texts in the game, together with the license of the engine. [Exporting a game](man/Exporting.md#licenses) says how players read them.

## SDL3

[SDL](https://www.libsdl.org/) (Simple DirectMedia Layer) 3.4.22 opens windows and gives the engine access to input, sound and graphics. Development builds use it as a separate library, and exported programs have it built in. It is not changed.

```text
Copyright (C) 1997-2026 Sam Lantinga <slouken@libsdl.org>

This software is provided 'as-is', without any express or implied
warranty.  In no event will the authors be held liable for any damages
arising from the use of this software.

Permission is granted to anyone to use this software for any purpose,
including commercial applications, and to alter it and redistribute it
freely, subject to the following restrictions:

1. The origin of this software must not be misrepresented; you must not
   claim that you wrote the original software. If you use this software
   in a product, an acknowledgment in the product documentation would be
   appreciated but is not required.
2. Altered source versions must be plainly marked as such, and must not be
   misrepresented as being the original software.
3. This notice may not be removed or altered from any source distribution.
```

## .NET

[.NET](https://dotnet.microsoft.com/) 11 runs the engine and its games. Exported games have the parts they need built in. It has the MIT license, and includes other software with licenses of its own.

The full texts are in `LICENSE.TXT` and `THIRD-PARTY-NOTICES.TXT` of the .NET version that a game is exported with. The export command takes them from there, so they always belong to the right version. The current ones are in [the .NET repository](https://github.com/dotnet/dotnet).

***

❰ [Back to repository main page](../README.md)
