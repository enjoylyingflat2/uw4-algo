#!/bin/sh
set -eu
input=${1:?provide the same base tape as 503004-calicut-direct-socotra/restore.sh}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
part=$(mktemp)
trap 'rm -f "$part"' EXIT HUP INT TERM
sh "$here/../503004-calicut-direct-socotra/restore.sh" "$input" > "$part"
[ "$(sha256sum "$part" | cut -d' ' -f1)" = 278d55ee8c4557196bdc3c20511d573e9b1c9e37bed22c773eccdfa8b66fe53f ]
cat "$here/header.json"
sed '1d;$d' "$part"
cat "$here"/suffix.gz.a? | gzip -dc
