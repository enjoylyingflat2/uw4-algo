#!/bin/sh
set -eu
input=${1:?provide base tape used by 503004-early-havana-charlie/restore.sh}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
part=$(mktemp)
trap 'rm -f "$part"' EXIT HUP INT TERM
sh "$here/../503004-early-havana-charlie/restore.sh" "$input" > "$part"
[ "$(sha256sum "$part" | cut -d' ' -f1)" = 7478f176b689539943021527cac78506ae323b08a2392d080825894644aa0f24 ]
cat "$here/header.json"
sed '1d;$d' "$part"
cat "$here"/suffix.gz.a? | gzip -dc
