#!/bin/sh
set -eu
input=${1:?provide base tape used by 503004-early-st-george-e140/restore.sh}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
part=$(mktemp)
trap 'rm -f "$part"' EXIT HUP INT TERM
sh "$here/../503004-early-st-george-e140/restore.sh" "$input" > "$part"
[ "$(sha256sum "$part" | cut -d' ' -f1)" = 40697ea067ca152395a3c952c88bcb9d32043df26ed2b6d3a6f5711e628b9ec9 ]
cat "$here/header.json"
sed '1d;$d' "$part"
cat "$here"/suffix.gz.a? | gzip -dc
