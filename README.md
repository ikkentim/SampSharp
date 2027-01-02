SampSharp
=========

[![NuGet](https://img.shields.io/nuget/v/SampSharp.Sdk.svg)](https://www.nuget.org/packages/SampSharp.Sdk)
[![GitHub Releases](https://img.shields.io/github/release/ikkentim/sampsharp.svg)](https://github.com/ikkentim/sampsharp/releases)
[![GitHub Issues](https://img.shields.io/github/issues/ikkentim/sampsharp.svg)](https://github.com/ikkentim/sampsharp/issues)

[![Join us on Discord](https://discordapp.com/api/guilds/758751593725558794/widget.png?style=banner2)](https://discord.gg/gwcHpqp)

SampSharp lets you write game modes in C# for [open.mp](https://open.mp) servers, using modern .NET.

SampSharp for open.mp (v1.x) is actively developed. The original SampSharp for SA-MP (v0.x, since 2014) only gets critical bug fixes and security patches (see [src/legacy](src/legacy/README.md)); migrating to open.mp is recommended.

Getting started
---------------

- [Quick start](https://sampsharp.net/docs/getting-started/quick-start.html): create your first game mode
- [Samples](https://github.com/SampSharp/samples): complete game modes to learn from
- [Documentation](https://sampsharp.net): guides and API reference
- [Deployment](https://sampsharp.net/docs/host-configuration/deployment.html): run your game mode on a server
- [Docker](docker/README.md): the `ghcr.io/ikkentim/sampsharp` image contains an open.mp server with SampSharp, to which you add the .NET runtime and your game mode
- [NuGet](https://www.nuget.org/packages/SampSharp.Sdk): game modes reference the `SampSharp.Sdk` package

Questions? Join the [Discord](https://discord.gg/gwcHpqp) or file an [issue](https://github.com/ikkentim/sampsharp/issues).

Related repositories
--------------------

| Repository | Contents |
|---|---|
| [docs](https://github.com/SampSharp/docs) | Source of the documentation on [sampsharp.net](https://sampsharp.net) |
| [samples](https://github.com/SampSharp/samples) | Sample game modes |
| [streaming](https://github.com/SampSharp/streaming) | Extension: dynamic objects, actors, areas, pickups, 3D text labels, checkpoints and map icons |
| [inspector](https://github.com/SampSharp/inspector) | Extension: web page to view entities, components, systems and events of a running game mode |
| [ui](https://github.com/SampSharp/ui) | Extension: data-bound textdraw user interfaces with an in-game editor (proof of concept) |

Projects
--------

Real projects built with SampSharp:

- [Capture the Flag](https://github.com/DevD4v3/Capture-The-Flag)
- [Open Roleplay](https://github.com/OpenRoleplay/OpenRP.Framework)

Building SampSharp
------------------

Only needed to work on SampSharp itself. You need the .NET SDK 10, CMake 3.19+ and either Visual Studio 2026 with the C++ workload (Windows) or gcc/g++ (Linux).

```
git clone --recurse-submodules https://github.com/ikkentim/SampSharp.git
cd SampSharp
./build.sh server
./build.sh component publish
dotnet run --project test/TestMode.OpenMp.Entities
```

On Windows, use `.\build.cmd` instead of `./build.sh`. Other targets are `libraries [test|publish]` and `clean`. Output is written to `build/`. To build the SA-MP version, see [src/legacy](src/legacy/README.md).

Support
-------

If SampSharp is useful to you, you can support its development through [GitHub Sponsors](https://github.com/sponsors/ikkentim) or [Ko-fi](https://ko-fi.com/ikkentim).

License
-------

SampSharp is licensed under the [Apache License 2.0](LICENSE). Third-party code, such as that in `external/`, keeps its own license.

Some NuGet packages erroneously declare the MIT license in their metadata: versions 0.10.0-alpha1 through 0.12.0 of the SA-MP packages, and versions 1.0.0-prerelease1 through 1.0.0-prerelease3 of the open.mp packages.
