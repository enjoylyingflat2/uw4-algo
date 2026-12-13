#!/bin/sh
set -eu
input=${1:?provide base tape used by 503004-e210-before-pot-proof/restore.sh}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
part=$(mktemp)
trap 'rm -f "$part"' EXIT HUP INT TERM
sh "$here/../503004-e210-before-pot-proof/restore.sh" "$input" > "$part"
[ "$(sha256sum "$part" | cut -d' ' -f1)" = ce07b076b664cce4b79cccb42eb5b7897c6c3684d360c310d198e476499e79b2 ]
cat "$here/header.json"
sed '1d;$d' "$part"
cat "$here"/suffix.gz.a? | gzip -dc
