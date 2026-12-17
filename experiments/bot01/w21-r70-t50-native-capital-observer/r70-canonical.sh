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
result="$base/evidence-r70"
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
test "$(sha256sum "$exe"|cut -d' ' -f1)" = dc3f2460435bc45eaed96046156d61ce7f7b97edad2b6b1e462679b9255ff304
test "$(sha256sum R70Observer.cs|cut -d' ' -f1)" = 4813b3b4ea953993cae5b72584ea01343b7d7346874b0a36bed3c1d26205aee1
test "$(sha256sum R70Gate.cs|cut -d' ' -f1)" = 32255da882188b99d02cc3b7ea66f7a47be2b333b31f002bb8bc90c0e38f0b78
test "$(sha256sum gate-pure.log|cut -d' ' -f1)" = 5d99c185b2cb22fd8689561414ccd5a75d220a316802e19a80157d7b98bab551
test "$(sha256sum TapeSession.cs|cut -d' ' -f1)" = 69531a27e0486c5d50c57b60a5ce387d7b427eace3490d089dd7eb0a6672860a
python - "$game" "$r68" <<'EOS_R70_PY'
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
assert changed==['TapeSession.cs'] and added==['R70Gate.cs','R70Observer.cs']
s=(here/'TapeSession.cs').read_bytes()
for line in [b'        var r70 = R70Observer.Before(this,op);\n',b'        R70Observer.After(this,op,r,r70);\n']:
 assert s.count(line)==1;s=s.replace(line,b'')
assert s==(base/'TapeSession.cs').read_bytes()
o=(here/'R70Observer.cs').read_text()
assert 'BattleStepObserver' not in o
assert not re.search(r'\.(Execute|Submit|Commit|Answer|StartAtTitle|StepBattleTick|ResolveShellImpact|NextRand)\s*\(',o)
print('PASS data fingerprint='+fp+'; only two Exec hooks, an observer and its pure gate differ')
EOS_R70_PY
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
printf 'R70 PID=%s\n' "$pid" | tee "$result/process.txt"
cat "$result/started-at.txt"
set +e
wait "$pid"; rc=$?
set -e
printf '%s\n' "$rc" > "$result/exit-code.txt"
date -u --iso-8601=ns > "$result/finished-at.txt"
printf 'elapsed wall seconds: %s\n' "$((SECONDS-start))" > "$result/times.txt"
printf 'exit=%s; ' "$rc"; cat "$result/times.txt"
grep -E '^\[R70\].*"tag":"(prefix|anchor|bounded-end|missed-anchor)"|^\[R54-STOP\]' "$result/full.log" | cut -c1-560 || true
exit "$rc"
