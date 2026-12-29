SampSharp Docker base image
===========================

`ghcr.io/ikkentim/sampsharp` contains the [open.mp x64 server](https://github.com/SampSharp/openmultiplayer-x64-builds) with its components and the SampSharp component. It contains **no .NET runtime**: your image adds the version your game mode targets, so you can update .NET whenever you like without waiting for a new SampSharp image. The platform is `linux/amd64`.

Usage
-----

Put this `Dockerfile` next to your game mode project:

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish MyGameMode.csproj -c Release -o /publish

FROM --platform=linux/amd64 mcr.microsoft.com/dotnet/runtime:10.0 AS dotnet

FROM --platform=linux/amd64 ghcr.io/ikkentim/sampsharp:<version>
COPY --from=dotnet /usr/share/dotnet /usr/share/dotnet
COPY --from=build /publish gamemode
COPY config.json .
```

And a `config.json` which names your assembly (the default is `GameMode`):

```json
{
  "name": "My server",
  "sampsharp": {
    "assembly": "MyGameMode"
  }
}
```

Add a `.dockerignore` with `bin/` and `obj/` in it, then build and run:

```
docker build -t my-server .
docker run -it -p 7777:7777/udp my-server
```

The port must be the same inside and outside the container: clients derive the encryption of their packets from the port which they connect to. With `-p 7778:7777/udp` the server still answers queries, but players can not connect. To use another port, change the port of the server too:

```
docker run -it -p 7778:7778/udp my-server --config network.port=7778
```

### Layout

The server runs in `/server`:

| Path | Contents |
|---|---|
| `/server/gamemode/` | Your published game mode |
| `/server/config.json` | open.mp configuration |
| `/server/components/` | open.mp components and `SampSharp.so` |
| `/server/scriptfiles/` | Data written by your game mode; mount a volume here to keep it |

The entry point is `./omp-server`, so arguments of `docker run` are passed to the server.

The image runs as root by default. To run as the unprivileged `app` user, add `USER $APP_UID` as the last step of your `Dockerfile`, and use `COPY --chown=$APP_UID:$APP_UID` for files the server has to write to.

Tags
----

| Tag | Contents |
|---|---|
| `<version>` | A SampSharp release, with the newest open.mp it was built with |
| `<version>-openmp<openmp version>` | A SampSharp release with a specific open.mp version |
| `<major>.<minor>`, `latest` | The newest stable release (not published for prereleases) |

Use the image of the same version as your `SampSharp.Sdk` package, as the component and the libraries have to be compatible.

Maintaining
-----------

The workflow [`docker.yml`](../.github/workflows/docker.yml) publishes the image as part of the release of a `1.*` tag. The image contains the same `SampSharp.so` as the release download.

When open.mp releases a new version:

1. Update `OPENMP_VERSION`, `OPENMP_SHA256`, `OPENMP_SHA256_WINDOWS` and `OPENMP_SHA256_WINDOWS_X86` in [`openmp-server.env`](../openmp-server.env).
2. Run the workflow by hand on `main` with the latest SampSharp version, to rebuild that release with the new server. The release must be published: a draft can not be downloaded.

Running it by hand is also the way to pick up Debian security updates.

To build the image locally, first build the component on Linux (or WSL, or the devcontainer) and pass the directory which contains it as build context. Run this in the repository root:

```
./build.sh component publish
docker build -f docker/Dockerfile $(sed -nE "s/^(OPENMP_(VERSION|SHA256)=)/--build-arg \1/p" openmp-server.env) -t sampsharp build/artifacts/sampsharp-component
```
