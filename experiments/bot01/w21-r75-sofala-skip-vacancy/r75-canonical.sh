#!/usr/bin/env bash
# No execution by default. --check-env-only is side-effect-free and does NOT load defaults.
set -euo pipefail
mode="${1:---preflight}"
pin=(R3WIND_START=loan R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 R5CAP=joint99 BOT02_MODE=x2 R5G=mix R6CASH=56000000)
check_env(){
  local kv name value
  for kv in "${pin[@]}"; do
    name="${kv%%=*}"; value="${kv#*=}"
    if [[ "$(printenv "$name")" != "$value" ]]; then printf 'DENY environment %s missing or wrong\n' "$name" >&2; return 78; fi
    printf 'PIN %s=%s\n' "$name" "$value"
  done
}
if [[ "$mode" == --check-env-only ]]; then check_env; exit 0; fi
case "$mode" in --preflight|--launch) ;; *) exit 64;; esac
base="$(cd -- "$(dirname -- "$0")" && pwd -P)"
root="$(cd -- "$base/../.." && pwd -P)"
game="$root/bot01-game-f65"; runtime="$root/dotnet-sdk/dotnet"
exe="$base/bin/Release/net10.0/Sprint.dll"
r66="$root/bot01-w11r4-33/w21-r66-london-native-hire"
r68="$root/bot01-w11r4-33/w21-r68-t52-westbound"
r71="$root/bot01-w11r4-33/w21-r71-t50-capital-buff"
result="$base/evidence-r75"
cd -- "$base"
test "$PWD" = "$base"
test ! -e "$result"
test ! -e "$base/run.tape.jsonl"
test "$(git hash-object canonical-env.txt)" = e91ee41388e7d3bc3ef92f129e255d00e926a974
cmp canonical-env.txt "$r68/canonical-env.txt"
mapfile -t config < canonical-env.txt
test "${#config[@]}" -eq 10
for i in "${!pin[@]}"; do test "${config[i]}" = "${pin[i]}"; export "${config[i]}"; done
check_env
test "$(git -C "$game" rev-parse HEAD)" = f65a9713691fa784f2ab7332ec59044dd190a08a
test -z "$(git -C "$game" status --porcelain)"
test "$(git hash-object "$r66/r66-canonical.patch")" = aeb8b01c869fa444a4ce43a80247b6aeba2fc102
test "$(git hash-object "$r68/r68-canonical.patch")" = 078bdbb0f68bedbdc1b239049046dcc9569bd6c3
test "$(sha256sum "$r68/full.log"|cut -d' ' -f1)" = 3fbeef3f1a3ff4481726d22106ee12c6c4e89bd6852b6c1b3b6d5cb334d49c60
test -x "$runtime"
test "$(sha256sum "$runtime"|cut -d' ' -f1)" = 99eb018192769d9964612afa04914e3c56187d87de1918426c0ade866db467a8
( cd "$r71"; sha256sum --check --strict r71-artifact-sha256.txt )
test "$(cat "$r71/evidence-r71/exit-code.txt")" = 0
test "$(sha256sum "$r71/evidence-r71/full.log"|cut -d' ' -f1)" = d12206f5ad9a78abdaeda01539258578394535ae745c650c5d3d847221fe03a4
test "$(sha256sum r75-adapter.patch|cut -d' ' -f1)" = 75c9c5631b44a3ec822c0bb0810dafbb9a01eb5970a5f50b537587d9ddc2309c
( cd "$r71"; sha256sum --check --strict "$base/r71-source-sha256.txt" )
sha256sum --check --strict r75-source-sha256.txt
sha256sum --check --strict r75-artifact-sha256.txt
patch --dry-run -R -p1 -i r75-adapter.patch
grep -Fx 'R75 C# PURE PASS 21' csharp-pure.log
python - "$game" "$r71" <<'EOS_R75_PY'
from pathlib import Path
from hashlib import sha256
import re,sys
g=Path(sys.argv[1]); h=sha256()
for p in sorted(q for q in (g/'data').iterdir() if q.is_file())+[g/'saves/newgame_3.json']:
 h.update(p.name.encode()+bytes([0]));h.update(p.read_bytes())
fp=h.hexdigest()[:24]
assert fp=='8f495a4803c97ec0fa1136b9'
base=Path(sys.argv[2]); here=Path('.')
changed=[p.name for p in sorted(base.glob('*.cs')) if p.read_bytes()!=(here/p.name).read_bytes()]
added=sorted(p.name for p in here.glob('*.cs') if not (base/p.name).exists())
assert changed==['CampaignAfricaIndia.cs'] and added==['R75Guard.cs','R75Sofala.cs'], (changed,added)
assert (base/'Sprint.csproj').read_bytes()==(here/'Sprint.csproj').read_bytes()
a=b'        if (EmptyPct(ts.World, 34) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 34, reserveGold: 80000);'
b=b'        int initialSofalaVacancy = EmptyPct(ts.World, 34);\n        bool r75SkipSofalaVacancy = R75Sofala.SkipVacancy(ts, initialSofalaVacancy);\n        if (initialSofalaVacancy > 0 && !r75SkipSofalaVacancy) CampaignMed.BuyAllEmptySharesCheapest(ts, 34, reserveGold: 80000);'
assert (b'        sail.SailToPort(34, mode, 45, "' in (base/changed[0]).read_bytes())
assert (base/changed[0]).read_bytes().replace(a,b)==(here/changed[0]).read_bytes()
assert not re.search(r'\.(Execute|Submit|Commit|Answer|StartAtTitle|NextRand)\s*\(', (here/'R75Sofala.cs').read_text())
print('PASS game/data='+fp+'; canonical R71 unchanged except single first-T34 purchase condition + pure gate/logger; R71/T50 remains byte-exact')
EOS_R75_PY
if { ps -C dotnet -o args= || true; } | grep -E 'Sprint\.dll|Uw4\.Replay\.dll'; then exit 71; fi
if ps -C Sprint,UW4,Godot -o args=; then exit 72; fi
printf 'PASS no other game; cwd=%s\nPIN command: dotnet bin/Release/net10.0/Sprint.dll r2 <pinned-game> %s --notape\n' "$base" "$base"
if [[ "$mode" == --preflight ]]; then exit 0; fi
export DOTNET_ROOT="$root/dotnet-sdk" DOTNET_CLI_HOME="$root/dotnet-home"
export PATH="$DOTNET_ROOT:$PATH" DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
mkdir -- "$result"
cp canonical-env.txt "$result/"
date -u --iso-8601=ns > "$result/started-at.txt"
start=$SECONDS
"$runtime" bin/Release/net10.0/Sprint.dll r2 "$game" "$base" --notape > "$result/full.log" 2>&1 &
pid=$!
printf 'R75 PID=%s\n' "$pid" | tee "$result/process.txt"
cat "$result/started-at.txt"
set +e
wait "$pid"; rc=$?
set -e
printf '%s\n' "$rc" > "$result/exit-code.txt"
date -u --iso-8601=ns > "$result/finished-at.txt"
printf 'elapsed wall seconds: %s\n' "$((SECONDS-start))" > "$result/times.txt"
printf 'exit=%s; ' "$rc"; cat "$result/times.txt"
python3 r75-result.py "$result" | tee "$result/verification.json"
tail -16 "$result/full.log" | cut -c1-500
exit "$rc"
