# Used by .github/workflows/docker.yml: the base image with a published game mode on top, the way a user builds theirs.
# The build context is a directory which contains the published game mode in `gamemode/`.
ARG BASE_IMAGE

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS dotnet

FROM ${BASE_IMAGE}
COPY --from=dotnet /usr/share/dotnet /usr/share/dotnet
COPY gamemode gamemode
