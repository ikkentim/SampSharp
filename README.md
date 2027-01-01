SampSharp
=========

[![GitHub Releases](https://img.shields.io/github/release/ikkentim/sampsharp.svg)](https://github.com/ikkentim/sampsharp/releases)
[![GitHub Issues](https://img.shields.io/github/issues/ikkentim/sampsharp.svg)](https://github.com/ikkentim/sampsharp/issues)

[![Join us on Discord](https://discordapp.com/api/guilds/758751593725558794/widget.png?style=banner2)](https://discord.gg/gwcHpqp)

SampSharp is a plugin and library that allows you to write gamemodes in C# for open.mp and SA-MP servers using the .NET runtime. SampSharp's aim is to provide all features of object-oriented programming and modern .NET development.

SampSharp for open.mp (v1.x) is the actively developed version and is recommended for new projects. The original SampSharp (v0.x), created in 2014 for SA-MP, remains available with limited support for critical bug fixes and security patches. If you're currently running SA-MP, you can continue using the legacy version, but migration to open.mp is recommended to benefit from ongoing development and improvements.

To start a new open.mp gamemode, follow the [quick start](https://sampsharp.net/docs/getting-started/quick-start.html). To run one on a server or in Docker, see [deployment](https://sampsharp.net/docs/host-configuration/deployment.html). If you have any questions, feel free to join our Discord chat or file an issue.

Documentation
----------
The SampSharp .NET packages provided are available on [NuGet.org](https://www.nuget.org/packages/SampSharp.Core/) and contain all API documentation.

For general documentation and guides, see [https://sampsharp.net](https://sampsharp.net)

Docker
------
The `ghcr.io/ikkentim/sampsharp` image contains an open.mp server with SampSharp, to which you add the .NET runtime and your game mode. See [docker/README.md](docker/README.md).

Examples
--------
Example gamemodes and sample projects are available at [https://github.com/sampsharp/samples](https://github.com/sampsharp/samples)

Projects
--------
Real projects built with SampSharp:

- [Capture the Flag](https://github.com/DevD4v3/Capture-The-Flag)
- [Open Roleplay](https://github.com/OpenRoleplay/OpenRP.Framework)

Building for Developers
-----------------------

### Getting started

To work on SampSharp itself, clone the repository including its submodules:

```
git clone --recurse-submodules https://github.com/ikkentim/SampSharp.git
```

Then download the open.mp server, build the component and run one of the test game modes.

**On Windows:**
```
.\build.cmd server
.\build.cmd component publish
dotnet run --project test/TestMode.OpenMp.Entities
```

**On Linux:**
```
./build.sh server
./build.sh component publish
dotnet run --project test/TestMode.OpenMp.Entities
```

In Visual Studio, set a `TestMode.OpenMp.*` project as startup project and press F5 instead of using `dotnet run`.

`server` downloads the open.mp version which SampSharp is tested against (see `openmp-server.env`) into `build/openmp-server`. Run it again after that version changes, or after `clean`. On Windows, `server --x86` downloads the 32-bit server into `build/openmp-server-x86`. To use another server package, set the `OpenMpTestServer` property or environment variable to its directory.

### Building SampSharp

Use the build scripts in the root to build components:

**On Windows:**
```
.\build.cmd server                     # Download the open.mp server
.\build.cmd server --x86               # Download the 32-bit open.mp server
.\build.cmd component                  # Build open.mp component
.\build.cmd component publish          # Build and publish open.mp component
.\build.cmd component publish --x86    # Build and publish the 32-bit component
.\build.cmd libraries                  # Build C# libraries
.\build.cmd libraries test             # Test C# libraries
.\build.cmd libraries publish          # Build and pack C# libraries
.\build.cmd clean                      # Clean build directory
```

**On Linux:**
```
./build.sh server                      # Download the open.mp server
./build.sh component                   # Build open.mp component
./build.sh component publish           # Build and publish open.mp component
./build.sh libraries                   # Build C# libraries
./build.sh libraries test              # Test C# libraries
./build.sh libraries publish           # Build and pack C# libraries
./build.sh clean                       # Clean build directory
```

Artifacts are placed in `build/artifacts/`. Test result files are written to `build/test-results/`. Pass `--no-build` to skip rebuilding during tests and `--version=<version>` to set the CI package version.

**Requirements:**
- **.NET SDK 10** (for building C# libraries)
- **CMake 3.19+** (for building the open.mp component)
- **Visual Studio 2026 with C++ workload** (Windows)
- **gcc/g++ and cmake** (Linux: `gcc g++ cmake`)

### Building Legacy SampSharp

The legacy SampSharp code (v0.x) is located in the `src/legacy/` directory. Use the build scripts in the root to build components:

**On Windows:**
```
.\build.cmd legacy-plugin           # Build x86 plugin
.\build.cmd legacy-plugin publish   # Build and publish plugin
.\build.cmd legacy-libraries        # Build C# libraries
.\build.cmd legacy-libraries publish # Build and pack NuGet packages
.\build.cmd clean                   # Clean build directory
```

**On Linux:**
```
./build.sh legacy-plugin            # Build x86 plugin
./build.sh legacy-plugin publish    # Build and publish plugin
./build.sh legacy-libraries         # Build C# libraries
./build.sh legacy-libraries publish # Build and pack NuGet packages
./build.sh clean                    # Clean build directory
```

Artifacts are placed in `build/artifacts/`. Pass `--version=<version>` to set the CI package version when packing release builds.

**Requirements:**
- **.NET SDK 10** (for building C# libraries, which target .NET 6 and .NET 10)
- **CMake 3.19+** (for building the x86 plugin)
- **Visual Studio 2026 with C++ workload** (Windows)
- **gcc/g++ with 32-bit support** (Linux: `gcc-multilib g++-multilib cmake`)

## Support

If SampSharp is useful to you, you can support its development through [GitHub Sponsors](https://github.com/sponsors/ikkentim) or [Ko-fi](https://ko-fi.com/ikkentim).

## License

SampSharp is licensed under the [Apache License 2.0](LICENSE). Third-party code, such as that in `external/`, keeps its own license.

Some NuGet packages erroneously declare the MIT license in their metadata: versions 0.10.0-alpha1 through 0.12.0 of the SA-MP packages, and versions 1.0.0-prerelease1 through 1.0.0-prerelease3 of the open.mp packages.
