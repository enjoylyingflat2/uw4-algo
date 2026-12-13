#!/bin/sh
set -eu
input=${1:?provide base tape used by 503004-north-goods-copenhagen/restore.sh}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
part=$(mktemp)
trap 'rm -f "$part"' EXIT HUP INT TERM
sh "$here/../503004-north-goods-copenhagen/restore.sh" "$input" > "$part"
[ "$(sha256sum "$part" | cut -d' ' -f1)" = b9ef5b04c24a22ce2945e57762848fbca372176cd8945ffd3bdf0ee79ec41fd9 ]
cat "$here/header.json"
sed '1d;$d' "$part"
cat "$here"/suffix.gz.a? | gzip -dc
