#!/bin/sh
set -eu
in=${1:?provide restored D826+12 Callao research tape}
out=${2:?provide output path for reconstructed D955 tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$in" | cut -d' ' -f1)" = 25268669fa0eb954c679ad0c56daaec1a29bd51fb5840bca7fae9ebbb932c580 ]
tmp=$(mktemp -d)
trap 'rm -rf -- "$tmp"' EXIT
python3 "$here/base.py" < "$in" > "$tmp/compression-dictionary"
cat "$here"/patch.zst.a? > "$tmp/raw.zst"
zstd -qd --patch-from="$tmp/compression-dictionary" "$tmp/raw.zst" -o "$tmp/exact.jsonl"
[ "$(sha256sum "$tmp/exact.jsonl" | cut -d' ' -f1)" = a3d2cafdef861ddae2a07f304618e1085d399ca45df2c7a0e854a2b7de0eab8b ]
cat "$tmp/exact.jsonl" > "$out"
