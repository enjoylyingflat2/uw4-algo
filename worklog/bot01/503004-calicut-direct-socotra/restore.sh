#!/bin/sh
set -eu
input=${1:?provide the same base tape as 503004-early-bow-funding/restore.sh}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
part=$(mktemp)
trap 'rm -f "$part"' EXIT HUP INT TERM
sh "$here/../503004-early-bow-funding/restore.sh" "$input" > "$part"
[ "$(sha256sum "$part" | cut -d' ' -f1)" = 9e35c5711debfe015493d59a50075f820d037efd48063643592975d442ba2673 ]
[ "$(wc -l < "$part" | tr -d '[:space:]')" = 10130 ]
cat "$here/header.json"
sed '1d;$d' "$part"
gzip -dc "$here/suffix.gz"
