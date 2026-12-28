#!/usr/bin/env bash
# Checks that a new project from the template runs: packs the libraries with the open.mp server, creates a project with
# `dotnet new` and starts it with `dotnet run`.
#
#   test/run-template-test.sh <server-dir> [x86]
#
# <server-dir> contains an open.mp server for the current platform, see .github/scripts/download-openmp-server.sh.
# The SampSharp component must have been built with `build.sh component publish` (build.cmd on Windows).
# With "x86" the server is a 32-bit one, the component is built with --x86 and the project sets OpenMpPlatform.
set -euo pipefail

server_source="$(cd "${1:?usage: $0 <server-dir> [x86]}" && pwd)"
root="$(cd "$(dirname "$0")/.." && pwd)"
arch="${2:-x64}"
version="0.0.0-templatetest"

case "$(uname -s)" in
    MINGW* | MSYS*)
        native() { cygpath -m "$1"; }
        if [ "$arch" = x86 ]; then
            export OpenMpPackageSourceX86="$(native "$server_source")"
        else
            export OpenMpPackageSource="$(native "$server_source")"
        fi
        ;;
    *)
        native() { printf '%s' "$1"; }
        export OpenMpPackageSourceLinux="$server_source"
        ;;
esac

# Outside the repository, so that the project does not pick up its Directory.Build.props and package versions
work="$(mktemp -d)"
trap 'rm -rf "$work" || true' EXIT

dotnet pack "$(native "$root/SampSharp.slnx")" -c Release "-p:CiVersion=$version" "-p:PackageOutputPath=$(native "$work/feed")"

hive="$(native "$work/hive")"
dotnet new install "$(native "$work/feed/SampSharp.Templates.$version.nupkg")" --debug:custom-hive "$hive"
dotnet new sampsharp -n TemplateTest -o "$(native "$work/project")" --debug:custom-hive "$hive"

cd "$work/project"

# The range in the template does not include prereleases
sed -i "s/\[0\.0\.0,)/$version/" TemplateTest.csproj

if [ "$arch" = x86 ]; then
    # What a user does to select the 32-bit server
    sed -i "s#</PropertyGroup>#  <OpenMpPlatform>win-x86</OpenMpPlatform>\n  </PropertyGroup>#" TemplateTest.csproj
fi

cat > nuget.config <<XML
<configuration>
  <packageSources>
    <clear />
    <add key="template-test" value="$(native "$work/feed")" />
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
  </packageSources>
</configuration>
XML

cat > TemplateTestSystem.cs <<'CS'
namespace TemplateTest;

public class TemplateTestSystem : ISystem
{
    [Timer(1000)]
    public void Stop(IServerService server)
    {
        Console.WriteLine("TEMPLATE TEST: the gamemode is running");
        server.SendRconCommand("exit");
    }
}
CS

# An empty package folder, so that no earlier build of this version is used
export NUGET_PACKAGES="$(native "$work/packages")"
dotnet build

status=0
timeout 180 dotnet run --no-build < /dev/null 2>&1 | tee "$work/server.log" || status=$?

if ! grep -q "TEMPLATE TEST: the gamemode is running" "$work/server.log"; then
    echo "The gamemode of the new project did not run (exit code $status)." >&2
    exit 1
fi

echo "The new project runs."
