# SampSharp.Sdk

SampSharp.Sdk is the recommended starting point for developing open.mp gamemodes with SampSharp. It is a metapackage that bundles all of the core SampSharp libraries, the entity-component system (ECS) framework and command system, analyzers, code fixes, and the source generator into a single convenient package reference.

## Getting started

The quickest way to start is the project template:

```
dotnet new install SampSharp.Templates
dotnet new sampsharp -n MyFirstGameMode
cd MyFirstGameMode
dotnet run
```

Follow the [quick start](https://sampsharp.net/docs/getting-started/quick-start.html) for a step-by-step guide to your first gamemode.

## Running your gamemode

The package brings the open.mp server with the SampSharp component along (`SampSharp.OpenMp.Runtime`). In a project with `<OutputType>Exe</OutputType>`, a build copies the server to `bin/openmp`, and `dotnet run` and F5 in Visual Studio and Rider start it with your gamemode. You do not write a `Main` method: the server loads your gamemode.

- Files in an `openmp` folder of your project (`config.json`, `components`, `scriptfiles`) are copied over the server.
- The server only listens on `127.0.0.1`. Set `OpenMpBind` to `0.0.0.0` to let others join, and `OpenMpPort` to change the port.
- Your gamemode runs in the `Development` environment. Set `OpenMpEnvironment` to use another one.
- Set `OpenMpServerDir` to use your own server instead.

See [The Development Server](https://sampsharp.net/docs/getting-started/development-server.html) for all options.

## About SampSharp

SampSharp is a toolkit that allows you to write gamemodes in C# for open.mp servers using the .NET runtime. SampSharp's aim is to provide all features of object-oriented programming and modern .NET development.

For general documentation and guides, see [https://sampsharp.net](https://sampsharp.net).
