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

Build everything and run all the tests. They open no windows:

```sh
dotnet test
```

Windows is the only system this has been run on. The code for macOS on Apple Silicon has never been run.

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

After a push to `development` or `main`, GitHub builds, tests and exports the Window sample on Windows and on an Apple Silicon Mac. To get the exported programs, open the repository's **Actions** tab, choose the newest **Build and export** run and look under **Artifacts** at the bottom. The steps are in `.github/workflows/build.yml`.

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
