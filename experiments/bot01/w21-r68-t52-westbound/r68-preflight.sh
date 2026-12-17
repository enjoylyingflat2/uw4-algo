#!/usr/bin/env bash
# Machine and binary check only, deliberately no launch mode.
set -euo pipefail
cd -- "$(dirname -- "$0")"
game="$(realpath ../../bot01-game-f65)"
runtime="$(realpath ../../dotnet-sdk/dotnet)"
test -x "$runtime"
pin=(R3WIND_START=loan R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 R5CAP=joint99 BOT02_MODE=x2 R5G=mix R6CASH=56000000)
for kv in "${pin[@]}"; do export "$kv"; done
for kv in "${pin[@]}"; do key="${kv%%=*}"; test "$(printenv "$key")" = "${kv#*=}"; printf 'PIN %s=%s\n' "$key" "$(printenv "$key")"; done
test "$(git -C "$game" rev-parse HEAD)" = f65a9713691fa784f2ab7332ec59044dd190a08a
test -z "$(git -C "$game" status --porcelain --untracked-files=no)"
test "$(git -C "$game" rev-parse HEAD:src/Uw4.Core/Flow/PierFlow.cs)" = "$(git hash-object "$game/src/Uw4.Core/Flow/PierFlow.cs")"
test "$(git hash-object ../w21-r66-london-native-hire/r66-canonical.patch)" = aeb8b01c869fa444a4ce43a80247b6aeba2fc102
# Fingerprint's actual calculation is checked by Program before making a game session.
git apply --reverse --check r68-canonical.patch
sha256sum r68-canonical.patch bin/Release/net10.0/Sprint.dll
printf 'PIN game=%s expected-data-fingerprint=8f495a4803c97ec0fa1136b9 baseline=53296/14165225/ddfbfcb979f3deec\n' "$(git -C "$game" rev-parse HEAD)"
if ps -eo comm,args | grep -E '^dotnet.*(Sprint\.dll|Uw4\.Replay\.dll)|^(Sprint|UW4|Godot)\b'; then exit 71; fi
printf 'PASS source/environment/compiled artifact/no competing game; did not launch\n'
