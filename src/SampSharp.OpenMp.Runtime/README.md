# SampSharp.OpenMp.Runtime

The open.mp server (win-x64, win-x86 and linux-x64) with the SampSharp component, so a gamemode can be run with `dotnet run` or F5.

This package is a dependency of `SampSharp.Sdk`; you do not have to reference it yourself. A build copies the server to `bin/openmp`.

## Your own files and components

Files in an `openmp` folder of your project are copied over the server on every build. Components from elsewhere can be added with `OpenMpComponent` items:

```xml
<ItemGroup>
  <OpenMpComponent Include="..\libs\MyComponent.dll" />
</ItemGroup>
```

To use a server you installed yourself, set the `OpenMpServerDir` property. See [The Development Server](https://sampsharp.net/docs/getting-started/development-server.html).

## 32-bit server on Windows

The 64-bit server is used by default. To use the 32-bit server, install the x86 .NET runtime and set the platform in your project file:

```xml
<PropertyGroup>
  <OpenMpPlatform>win-x86</OpenMpPlatform>
</PropertyGroup>
```

The C# debugger of Visual Studio Code cannot debug 32-bit processes. Use `F5` in Visual Studio, or `dotnet run`.

## License

SampSharp is licensed under the MIT license. The open.mp server in this package is licensed under the Mozilla Public License 2.0, see `OPENMP-LICENSE.md`. The 64-bit servers are included unmodified, as built by [SampSharp/openmultiplayer-x64-builds](https://github.com/SampSharp/openmultiplayer-x64-builds) from the source of [open.mp](https://github.com/openmultiplayer/open.mp). The 32-bit server is the [official release](https://github.com/openmultiplayer/open.mp/releases), without the Pawn compiler and editor.
