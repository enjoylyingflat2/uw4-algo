#!/usr/bin/env bash
set -euo pipefail
mode="${1:---preflight}"
pin=(R3WIND_START=loan R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 R5CAP=joint99 BOT02_MODE=x2 R5G=mix R6CASH=56000000)
guard(){ for kv in "${pin[@]}"; do
  name="${kv%%=*}"; expected="${kv#*=}"
  [[ "$(printenv "$name")" == "$expected" ]] || { echo "DENY env $name";return 78; }
  printf 'PIN %s=%s\n' "$name" "$expected"
done; }
if [[ "$mode" == --check-env-only ]]; then guard;exit;fi
case "$mode" in --preflight|--launch) ;; *) exit 64 ;; esac
cd -- "$(dirname -- "$0")"
base="$PWD"; old="$base/../w21-r71-t50-capital-buff"
root="$(realpath ../..)";game="$root/bot01-game-f65";runtime="$root/dotnet-sdk/dotnet"
test "$(cat "$old/evidence-r71/exit-code.txt")" = 0
test "$(sha256sum "$old/evidence-r71/full.log"|cut -d' ' -f1)" = d12206f5ad9a78abdaeda01539258578394535ae745c650c5d3d847221fe03a4
test "$(git -C "$game" rev-parse HEAD)" = f65a9713691fa784f2ab7332ec59044dd190a08a
test -z "$(git -C "$game" status --porcelain)"
test "$(sha256sum "$runtime"|cut -d' ' -f1)" = 99eb018192769d9964612afa04914e3c56187d87de1918426c0ade866db467a8
test "$(git hash-object r71-source-locked.patch)" = 9eb9c5af1b9eb0747efe47b914d6d627fff34e5e
( cd "$old"; sha256sum --quiet --check r71-artifact-sha256.txt; git apply --reverse --check "$base/r71-source-locked.patch" )
test ! -e evidence-r72
test ! -e run.tape.jsonl
test "$(git hash-object canonical-env.txt)" = e91ee41388e7d3bc3ef92f129e255d00e926a974
mapfile -t config < canonical-env.txt
test "${#config[@]}" -eq 10
for i in "${!pin[@]}"; do test "${config[i]}" = "${pin[i]}"; export "${config[i]}"; done
guard
git apply --reverse --check r72-observer.patch
sha256sum --strict --check r72-artifact-sha256.txt
python3 - "$old" "$game" <<'EOPY'
from pathlib import Path
from hashlib import sha256
import re,sys
old,game=map(Path,sys.argv[1:])
h=sha256()
for p in [*sorted(q for q in (game/'data').iterdir() if q.is_file()),game/'saves/newgame_3.json']:
 h.update(p.name.encode()+bytes([0]));h.update(p.read_bytes())
assert h.hexdigest()[:24]=='8f495a4803c97ec0fa1136b9'
new=Path('.')
assert sorted(p.name for p in new.glob('*.cs') if not (old/p.name).exists())==['R72F19.cs']
assert sorted(p.name for p in old.glob('*.cs') if p.read_bytes()!=(new/p.name).read_bytes())==['CampaignCaribbean.cs','TapeSession.cs']
assert (old/'Sprint.csproj').read_bytes()==(new/'Sprint.csproj').read_bytes()
assert [sum('R72F19.' in line for line in (new/f).read_text().splitlines()) for f in ['CampaignCaribbean.cs','TapeSession.cs']]==[4,2]
for f in ['CampaignCaribbean.cs','TapeSession.cs']:
 assert (old/f).read_text()==''.join(x for x in (new/f).read_text().splitlines(keepends=True) if 'R72F19.' not in x)
rule=(new/'R72F19.cs').read_text()
assert not re.search(r'\.(Execute|Submit|Commit|Answer|StartAtTitle|StepBattleTick|ResolveShellImpact|NextRand|AdvanceDays|RestAtInn)\s*\(',rule)
print('PASS exact verified R71 source + only six passive hook calls, same original input dispatch and project; data=8f495a4803c97ec0fa1136b9')
EOPY
if { ps -C dotnet -o args= || true; } | grep -E 'Sprint\.dll|Uw4\.Replay\.dll'; then exit 71; fi
if ps -C Sprint,UW4,Godot -o args=; then exit 72; fi
echo "PASS no active game"
test "$mode" = --launch || exit 0
export DOTNET_ROOT="$root/dotnet-sdk" DOTNET_CLI_HOME="$root/dotnet-home" DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
mkdir -- evidence-r72
cp canonical-env.txt evidence-r72/
date -u --iso-8601=ns > evidence-r72/started-at.txt
start=$SECONDS
"$runtime" bin/Release/net10.0/Sprint.dll r2 "$game" "$base" --notape > evidence-r72/full.log 2>&1 &
pid=$!
printf 'R72 PID=%s\n' "$pid" | tee evidence-r72/process.txt
cat evidence-r72/started-at.txt
set +e
wait "$pid"; rc=$?
set -e
printf '%s\n' "$rc" > evidence-r72/exit-code.txt
date -u --iso-8601=ns > evidence-r72/finished-at.txt
printf 'elapsed wall seconds: %s\n' "$((SECONDS-start))" > evidence-r72/times.txt
printf 'exit=%s; ' "$rc"; cat evidence-r72/times.txt
tail -16 evidence-r72/full.log | cut -c1-450
exit "$rc"
