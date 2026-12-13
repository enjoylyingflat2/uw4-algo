#!/bin/sh
set -eu
input=${1:?provide the same base tape as 503004-funded-early-crown-genoa/restore.sh}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
part=$(mktemp)
trap 'rm -f "$part"' EXIT HUP INT TERM
sh "$here/../503004-funded-early-crown-genoa/restore.sh" "$input" "${2:-}" > "$part"
[ "$(wc -l < "$part" | tr -d '[:space:]')" = 36855 ]
cat "$here/header.json"
sed '1d;$d' "$part"
gzip -dc "$here/suffix.gz"
