#!/bin/sh
set -eu
input=${1:?provide the same base tape as 503004-mogadishu-madagascar/restore.sh}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
part=$(mktemp)
trap 'rm -f "$part"' EXIT HUP INT TERM
sh "$here/../503004-mogadishu-madagascar/restore.sh" "$input" > "$part"
[ "$(sha256sum "$part" | cut -d' ' -f1)" = 3276db11ae91d99adb7cdf7ced8a78b53260097d2d96edf3a099fd24da30e6ca ]
cat "$here/header.json"
sed '1d;$d' "$part"
cat "$here"/suffix.gz.a? | gzip -dc
