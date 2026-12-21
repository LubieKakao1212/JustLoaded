# JustLoaded

[![Tests](https://github.com/LubieKakao1212/JustLoaded/actions/workflows/dotnet-test.yaml/badge.svg)](https://github.com/LubieKakao1212/JustLoaded/actions/workflows/dotnet-test.yaml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
![.NET](https://img.shields.io/badge/.NET-netstandard2.1%20%7C%20net10.0-512BD4)

**A modular mod loader for .NET games.**

JustLoaded gives your game modding support out of the box: mod discovery, dependency
resolution and ordering, a configurable loading pipeline and content databases that mods
can register into. It is aimed at game developers who want to ship moddable games, but it
also works for modders adding mod support to existing .NET games.

> **Status:** pre-1.0. The API is still evolving and breaking changes can happen between
> minor versions.

## Features

- **Mod discovery**: find mods in loaded assemblies or load them from a directory on disk.
- **Dependencies and ordering**: declare required or optional dependencies and load order
  between mods.
- **Loading phases**: mods can add their own phases to the loading pipeline, ordered
  relative to each other.
- **Content databases**: typed registries for game content (items, blocks, ...) that mods
  can create and fill.
- **Virtual filesystem**: physical, relative, virtual and unified filesystems for mod assets.
- **Logging**: a small, pluggable logger with console and stream outputs.

## Supported engines and platforms

Any engine with .NET scripting should work, including **Unity**, **Godot** and frameworks
such as **MonoGame**. The libraries target `netstandard2.1` and `net10.0`. A `net8.0` target
is planned for full Godot support.

Platforms that require Native AOT have limited functionality, because AOT does not support
loading assemblies at runtime.

## Packages

| Package | Description |
| --- | --- |
| `JustLoaded.Core` | Mod loader system, mod metadata, dependency resolution, loading phases |
| `JustLoaded.Discovery.Reflect` | **Deprecated.** Attribute-based mod discovery from assemblies |
| `JustLoaded.Loading` | **Deprecated.** Built-in loading phases (entrypoints, database and content registration) |
| `JustLoaded.Content` | Content databases and content keys |
| `JustLoaded.Filesystem` | Physical, relative, virtual and unified filesystems |
| `JustLoaded.Logger` | Logging abstractions and implementations |
| `JustLoaded.Util` | Shared utilities (topological sort, attachments, validation) |

Packages are currently published to GitHub Packages only. Publishing to nuget.org is
planned.

## Quick start

The API is changing before 1.0, so there is no quick start yet. See [`Examples`](Examples)
for working code against the current version.

## Building from source

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```sh
git clone https://github.com/LubieKakao1212/JustLoaded.git
cd JustLoaded
dotnet build
dotnet test
```

## Contributing

Contributions are welcome. Read [CONTRIBUTING.md](CONTRIBUTING.md) for how to set up the
project, our commit conventions and how to open a pull request. Issues labelled
`good first issue` are a good place to start.

## License

JustLoaded is licensed under the [MIT License](LICENSE).
