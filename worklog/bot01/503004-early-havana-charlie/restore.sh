#!/bin/sh
set -eu
input=${1:?provide base tape used by 503004-early-athens-pot-sale/restore.sh}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
part=$(mktemp)
trap 'rm -f "$part"' EXIT HUP INT TERM
sh "$here/../503004-early-athens-pot-sale/restore.sh" "$input" > "$part"
[ "$(sha256sum "$part" | cut -d' ' -f1)" = 5b1ef3c607663c4c4048c7037cd34aaa9019e9028c202202afb8dddab9b15603 ]
cat "$here/header.json"
sed '1d;$d' "$part"
cat "$here"/suffix.gz.a? | gzip -dc
