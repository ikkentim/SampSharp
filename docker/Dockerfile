# Base image for SampSharp game modes: the open.mp x64 server and the SampSharp component.
#
# The image intentionally contains no .NET runtime, so it only has to be rebuilt for new SampSharp and open.mp releases.
# Game modes add the runtime they target on top, see README.md.
#
# Build from the repository root (the external/sdk submodule must be checked out):
#   docker build -f docker/Dockerfile -t sampsharp .

# The component is built on the same distribution it runs on, so their glibc and libstdc++ always match.
ARG DEBIAN_VERSION=trixie

FROM debian:${DEBIAN_VERSION}-slim AS component
RUN apt-get update \
    && apt-get install -y --no-install-recommends ca-certificates cmake g++ make \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /src
COPY external external
COPY src/sampsharp-component src/sampsharp-component
RUN cmake -S src/sampsharp-component -B /build -DCMAKE_BUILD_TYPE=RelWithDebInfo \
    && cmake --build /build --parallel "$(nproc)"

FROM debian:${DEBIAN_VERSION}-slim AS openmp
# Update both values together. Builds: https://github.com/SampSharp/openmultiplayer-x64-builds/releases
ARG OPENMP_VERSION=v1.6.7.3218
ARG OPENMP_SHA256=812b56138229dc1ee8a4617606554be1937de6a08e0c17dac197304a78266372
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
COPY --from=component /build/artifacts/SampSharp.so components/

EXPOSE 7777/udp
ENTRYPOINT ["./omp-server"]
