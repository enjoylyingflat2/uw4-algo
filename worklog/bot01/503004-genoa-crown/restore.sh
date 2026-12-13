#!/bin/sh
set -eu
input=${1:?provide the base tape expected by 503004-atlantic-havana-e63/restore.sh}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
part=$(mktemp)
trap 'rm -f "$part"' EXIT HUP INT TERM
sh "$here/../503004-atlantic-havana-e63/restore.sh" "$input" > "$part"
[ "$(wc -l < "$part" | tr -d '[:space:]')" = 39649 ]
cat "$here/header.json"
sed '1d;$d' "$part"
cat "$here"/suffix.gz.a? | gzip -dc
