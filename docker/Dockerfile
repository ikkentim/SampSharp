# Base image for SampSharp game modes: the open.mp x64 server and the SampSharp component.
#
# The image intentionally contains no .NET runtime, so it only has to be rebuilt for new SampSharp and open.mp releases.
# Game modes add the runtime they target on top, see README.md.
#
# The component is not compiled here: the build context is a directory which contains a Linux x64 SampSharp.so, so the
# image ships the same binary as the release. From the repository root, after `./build.sh component publish`:
#   docker build -f docker/Dockerfile $(sed -nE "s/^(OPENMP_(VERSION|SHA256)=)/--build-arg \1/p" openmp-server.env) -t sampsharp build/artifacts/sampsharp-component

# Its glibc and libstdc++ must not be older than those of the system the component is built on (ubuntu-latest in CI).
ARG DEBIAN_VERSION=trixie

FROM debian:${DEBIAN_VERSION}-slim AS openmp
# Version and checksum come from openmp-server.env in the repository root.
ARG OPENMP_VERSION
ARG OPENMP_SHA256
RUN apt-get update \
    && apt-get install -y --no-install-recommends ca-certificates curl xz-utils \
    && rm -rf /var/lib/apt/lists/*
RUN curl -fsSL -o /tmp/openmp.tar.xz \
        "https://github.com/SampSharp/openmultiplayer-x64-builds/releases/download/${OPENMP_VERSION}/open.mp-linux-x86_64-dynssl-${OPENMP_VERSION}.tar.xz" \
    && echo "${OPENMP_SHA256}  /tmp/openmp.tar.xz" | sha256sum -c - \
    && mkdir /openmp \
    && tar -xJf /tmp/openmp.tar.xz --strip-components=1 -C /openmp

FROM debian:${DEBIAN_VERSION}-slim

# Native dependencies of open.mp and of the .NET runtime. libicu carries the Debian release's ICU version in its name.
RUN apt-get update \
    && apt-get install -y --no-install-recommends ca-certificates libatomic1 libicu76 libssl3t64 libstdc++6 tzdata \
    && rm -rf /var/lib/apt/lists/*

# Where game mode images put the .NET runtime, the same location as in Microsoft's .NET images.
ENV DOTNET_ROOT=/usr/share/dotnet \
    DOTNET_RUNNING_IN_CONTAINER=true \
    APP_UID=1654

# Unprivileged user which can be opted into with `USER $APP_UID`, as in Microsoft's .NET images.
RUN groupadd --gid "$APP_UID" app \
    && useradd --uid "$APP_UID" --gid app --no-create-home app \
    && install -d -o app -g app /server /server/gamemode /server/scriptfiles

WORKDIR /server
COPY --from=openmp /openmp/ ./
COPY SampSharp.so components/

EXPOSE 7777/udp
ENTRYPOINT ["./omp-server"]
