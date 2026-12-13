#!/bin/sh
set -eu
input=$1
case "$input" in /*) ;; *) input="$PWD/$input";; esac
cd "$(dirname "$0")"
test "$(sed -n '2,23504p' "$input" | sha256sum | cut -d' ' -f1)" = 65ca26e54405fde8df9dee1e3cdb7c25dc872b436fa7890e4a6623c625ec5ced
cat header.json
sed -n '2,23504p' "$input"
cat suffix-part*.gz | gzip -dc
