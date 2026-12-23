❰ [Back to repository main page](../README.md)

<div align="center">

  <img src="../.github/logo/SHVLCHCK-Logo-614x154.jpeg" alt="SHVLCHCK">

  <h1>Troubleshooting</h1>

</div>

Errors from the engine start with a code. Find the code here to see what to do.

| Code | Meaning | What to do |
|---|---|---|
| `SHV1001` | SDL3 has not been downloaded, or its library is not next to the program | Run `dotnet run --project tools/Shvlchck.Cli -- setup` from the repository folder, then build again |
| `SHV1002` | The SDL3 library is a version the engine was not made for | Run the same setup command, then build again |
| `SHV1003` | SDL3 could not start or could not open a window | Read the reason at the end of the message. It comes from SDL3 |
| `SHV1004` | A program was compiled for export, but the SDL3 library that gets built into it is missing | Use the export command, which builds the library first: `dotnet run --project tools/Shvlchck.Cli -- export samples/Window` |
| `SHV2001` | No suitable graphics card was found | The engine needs Direct3D 12 on Windows or Metal on macOS. Update the graphics driver |
| `SHV2002` | Drawing failed while the game was running | Read the reason at the end of the message. A graphics driver that crashed or was updated can cause this |
| `SHV2003` | A picture could not be read, because it is damaged or is not really a PNG file | The message names the picture and the problem. Open it in a paint program and save it as a PNG again. Changing only the file's name does not turn it into a PNG |

***

❰ [Back to repository main page](../README.md)
