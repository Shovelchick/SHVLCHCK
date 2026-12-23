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
