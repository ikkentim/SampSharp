#!/usr/bin/env bash
# Downloads and extracts the open.mp server of openmp-server.env.
#
#   .github/scripts/download-openmp-server.sh <out-dir> <win-x64|win-x86|linux-x64>...
#
# The server ends up in <out-dir>/<platform>. An archive which is already in <out-dir>/archives is not downloaded again.
set -euo pipefail

out="${1:?usage: $0 <out-dir> <win-x64|win-x86|linux-x64>...}"
shift
root="$(cd "$(dirname "$0")/../.." && pwd)"
. "$root/openmp-server.env"

mkdir -p "$out/archives"

for platform in "$@"; do
    # The 64-bit servers are built by SampSharp, the 32-bit server is the official release
    repository=SampSharp/openmultiplayer-x64-builds

    case "$platform" in
        win-x64)
            archive="open.mp-win-x64-$OPENMP_VERSION.zip"
            sha256="$OPENMP_SHA256_WINDOWS"
            ;;
        win-x86)
            repository=openmultiplayer/open.mp
            archive="open.mp-win-x86.zip"
            sha256="$OPENMP_SHA256_WINDOWS_X86"
            ;;
        linux-x64)
            archive="open.mp-linux-x86_64-dynssl-$OPENMP_VERSION.tar.xz"
            sha256="$OPENMP_SHA256"
            ;;
        *)
            echo "Unknown platform: $platform" >&2
            exit 1
            ;;
    esac

    # The name of the official archive does not contain the version
    file="$out/archives/$OPENMP_VERSION-$archive"
    if [ ! -f "$file" ]; then
        curl -fsSL -o "$file" "https://github.com/$repository/releases/download/$OPENMP_VERSION/$archive"
    fi
    echo "$sha256  $file" | sha256sum -c -

    # Both archives have a single folder which contains the server
    rm -rf "${out:?}/$platform"
    mkdir -p "$out/$platform"
    case "$archive:$(uname -s)" in
        *.zip:MINGW* | *.zip:MSYS*)
            # Git Bash has no unzip on the runners; the tar which is part of Windows reads zip files
            "$SYSTEMROOT/System32/tar.exe" -xf "$file" --strip-components=1 -C "$out/$platform"
            ;;
        *.zip:*)
            # The zip has backslashes as path separators, for which unzip warns with exit code 1
            unzip -q "$file" -d "$out/$platform.tmp" || [ $? -eq 1 ]
            mv "$out/$platform.tmp"/*/* "$out/$platform/"
            rm -rf "${out:?}/$platform.tmp"
            ;;
        *)
            tar -xJf "$file" --strip-components=1 -C "$out/$platform"
            ;;
    esac
done
