❰ [Back to repository main page](../README.md)

<div align="center">

  <h1>%RepositoryName%: Development</h1>

</div>

A blurb about development goes here.

## Build and run

You need the .NET 11 SDK. Run these from the repository folder.

Download SDL3 and check it. This is needed once, and again when the engine moves to a new SDL3 version:

```sh
dotnet run --project tools/Shvlchck.Cli -- setup
```

Open the Window sample. Its background slowly changes color, and closing the window ends it:

```sh
dotnet run --project samples/Window
```

Open the MixedScene sample. It shows sprites behind, in front of and passing through a turning crate, and the space bar switches between the flat and perspective views:

```sh
dotnet run --project samples/MixedScene
```

Save pictures of both views without opening a window:

```sh
dotnet run --project samples/MixedScene -- --save artifacts/pictures
```

Measure how many sprites the computer can draw. The number at the end is how many to try:

```sh
dotnet run -c Release --project samples/ManySprites -- 180000
```

Build everything and run all the tests. They open no windows, and the ones that draw are skipped on a computer without a suitable graphics card and on a Mac:

```sh
dotnet test
```

Windows is the only system this has been run on. The code for macOS on Apple Silicon has never been run.

## Change a shader

Shaders are small programs for the graphics card. They are the `.hlsl` files in `src/Shvlchck.Graphics/Shaders/`. The engine uses the converted files in `Converted/` next to them: `.dxil` for Direct3D 12 and `.msl` for Metal. After changing a shader, convert them all again and keep the new files:

```sh
dotnet run --project tools/Shvlchck.Cli -- shaders
```

This works on Windows only, and needs Visual Studio with **Desktop development with C++**. The first run downloads and builds the converter, which took about a minute. It is kept in `artifacts/native/shader-converter/` and is made from these parts:

| Part | Version |
|---|---|
| [SDL_shadercross](https://github.com/libsdl-org/SDL_shadercross) | Commit `45ffcfb83004651755c816c196666d0d7456ee63`. It has no releases |
| [SPIRV-Cross](https://github.com/KhronosGroup/SPIRV-Cross) | Commit `f11ba9f0b21ba8fc15153d50a2a1ae31ab1cf8f7` |
| [DirectXShaderCompiler](https://github.com/microsoft/DirectXShaderCompiler) | 1.9.2602 |
| [SDL3](https://github.com/libsdl-org/SDL) | 3.4.22 |

The download addresses and checksums are in `tools/Shvlchck.Cli/Shaders/ShaderConverterSource.cs`. `Converted/converted-from.txt` records which shaders and converter made the files, and a test fails when it is out of date.

## Change what MixedScene looks like

The tests compare MixedScene with the pictures in `tests/Shvlchck.Samples.Tests/Pictures/`. When a picture should change, save new ones, look at them, and only then replace the old ones:

```sh
dotnet run --project samples/MixedScene -- --save tests/Shvlchck.Samples.Tests/Pictures
```

## Export a program

Exporting makes a program that runs on its own, without .NET or any other file. Windows programs are exported on Windows, and Mac programs on a Mac. It also needs:

- **On Windows:** Visual Studio with **Desktop development with C++**.
- **On a Mac:** Apple's command line tools (`xcode-select --install`) and [CMake](https://cmake.org/download).

```sh
dotnet run --project tools/Shvlchck.Cli -- export samples/Window
```

The first export downloads SDL3's source and builds it, which can take a few minutes. The results are:

| System | Exported program |
|---|---|
| Windows | `artifacts/export/win-x64/Window/Window.exe` |
| macOS | `artifacts/export/osx-arm64/Window/Window.app` |

The files in `artifacts/publish/` are for finding the cause of a crash. Players do not need them.

## Automatic builds

After a push to `development` or `main`, GitHub builds, tests and exports the Window sample on Windows and on an Apple Silicon Mac. The Mac build also tries to draw the MixedScene sample, because its graphics code has never run. To get the exported programs and the pictures, open the repository's **Actions** tab, choose the newest **Build and export** run and look under **Artifacts** at the bottom. The steps are in `.github/workflows/build.yml`.

## Contributing

If you are interested in contributing to this project, please see the:

* [Code of conduct](https://github.com/APrettyCoolProgram/.github/blob/main/.github/CODE_OF_CONDUCT.md)
* [Contributing guidelines](https://github.com/APrettyCoolProgram/.github/blob/main/.github/CONTRIBUTING.md)
* [Issue templates](https://github.com/APrettyCoolProgram/.github/blob/main/.github/ISSUE_TEMPLATE/)
* [Pull request template](https://github.com/APrettyCoolProgram/.github/blob/main/.github/PULL_REQUEST_TEMPLATE/)

## Contributing

%ProjectName% is an open source project, and contributions are welcome.

Please follow these steps:

1. **Search existing issues** before opening a new one to avoid duplicates.
2. **Open an issue** to discuss the change you want to make.
3. **Fork the repository** and create a feature branch from `main`.
4. **Make your changes** — keep commits focused and write clear commit messages.
5. **Run the test suite** and ensure all tests pass before submitting.
6. **Open a pull request** against `main` and fill in the pull request template.

* [Code of conduct](https://github.com/APrettyCoolProgram/.github/blob/main/.github/CODE_OF_CONDUCT.md)
* [Contributing guidelines](https://github.com/APrettyCoolProgram/.github/blob/main/.github/CONTRIBUTING.md)
* [Issue templates](https://github.com/APrettyCoolProgram/.github/blob/main/.github/ISSUE_TEMPLATE/)
* [Pull request template](https://github.com/APrettyCoolProgram/.github/blob/main/.github/PULL_REQUEST_TEMPLATE/)

***

❰ [Back to repository main page](../README.md)
