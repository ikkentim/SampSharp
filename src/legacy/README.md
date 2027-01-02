SampSharp for SA-MP (legacy)
============================

The original SampSharp (v0.x) lets you write game modes in C# for SA-MP servers. It only gets critical bug fixes and security patches. For new projects, use [SampSharp for open.mp](../../README.md).

- The plugin is available from the [GitHub releases](https://github.com/ikkentim/SampSharp/releases) marked `(legacy)` and the other 0.x releases.
- The libraries are available on NuGet: [SampSharp.Core](https://www.nuget.org/packages/SampSharp.Core), [SampSharp.GameMode](https://www.nuget.org/packages/SampSharp.GameMode) and [SampSharp.Entities](https://www.nuget.org/packages/SampSharp.Entities). They target .NET 6 and .NET 10.

Building
--------

You need the .NET SDK 10, CMake 3.19+ and either Visual Studio 2026 with the C++ workload (Windows) or gcc/g++ with 32-bit support (Linux: `gcc-multilib g++-multilib`). Running the tests also needs the .NET 6 runtime.

Run these from the root of the repository. On Windows, use `.\build.cmd` instead of `./build.sh`.

```
./build.sh legacy-plugin [publish]      # x86 plugin
./build.sh legacy-libraries [publish]   # C# libraries; publish creates the NuGet packages
```

Published output is placed in `build/artifacts/`. Pass `--version=<version>` to set the package version.
