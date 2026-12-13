#!/bin/sh
set -eu
input=${1:?provide base tape used by 503004-early-lisbon-e175-sale/restore.sh}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
part=$(mktemp)
trap 'rm -f "$part"' EXIT HUP INT TERM
sh "$here/../503004-early-lisbon-e175-sale/restore.sh" "$input" > "$part"
[ "$(sha256sum "$part" | cut -d' ' -f1)" = 5f61017ee7504395662fb48146c5ddfcf3cea4437f9c23e92ff58fc0b6264ce7 ]
cat "$here/header.json"
sed '1d;$d' "$part"
cat "$here"/suffix.gz.a? | gzip -dc
