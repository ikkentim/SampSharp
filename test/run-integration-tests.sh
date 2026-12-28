#!/usr/bin/env bash
# Runs test/TestMode.Entities.ApiTests inside an open.mp server.
#
#   test/run-integration-tests.sh <server-dir> [<component-dir>]
#
# <server-dir> contains omp-server(.exe) and the components directory of an open.mp server of the same architecture as the component. It is copied and not
# modified. The SampSharp component must have been built with `build.sh component publish` (build.cmd on Windows).
# <component-dir> defaults to build/artifacts/sampsharp-component; use sampsharp-component-x86 for a 32-bit server.
# The results are written to build/test-results/ci/integration.trx.
set -euo pipefail

server_source="${1:?usage: $0 <server-dir> [<component-dir>]}"
root="$(cd "$(dirname "$0")/.." && pwd)"
work="$root/build/integration-tests"
results="$root/build/test-results/ci/integration.trx"
component_dir="$(cd "${2:-$root/build/artifacts/sampsharp-component}" && pwd)"

case "$(uname -s)" in
    MINGW* | MSYS*)
        component=SampSharp.dll
        server=omp-server.exe
        native() { cygpath -m "$1"; }
        ;;
    *)
        component=SampSharp.so
        server=omp-server
        native() { printf '%s' "$1"; }
        ;;
esac

rm -rf "$work" "$results"
mkdir -p "$(dirname "$results")"
mkdir -p "$work/server"
cp -r "$server_source/." "$work/server/"
cp "$component_dir/$component" "$work/server/components/"

dotnet publish "$root/test/TestMode.Entities.ApiTests" -o "$work/tests"

cat > "$work/server/config.json" <<JSON
{
    "announce": false,
    "enable_query": false,
    "max_bots": 10,
    "max_players": 50,
    "sampsharp": { "directory": "$(native "$work/tests")/", "assembly": "TestMode.Entities.ApiTests" }
}
JSON

# The tests stop the server when they are done. It keeps running if the game mode or the NPC fails to load, hence the
# timeout. The server reads console commands from stdin.
export SAMPSHARP_TEST_RESULTS
SAMPSHARP_TEST_RESULTS="$(native "$results")"

status=0
(cd "$work/server" && timeout 180 "./$server" < /dev/null 2>&1) | tee "$work/server.log" || status=$?

if ! grep -q "TEST EXECUTION SUMMARY" "$work/server.log"; then
    echo "The tests did not run (exit code $status)." >&2
    exit 1
fi

exit "$status"
