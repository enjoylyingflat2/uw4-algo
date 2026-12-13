#!/bin/sh
set -eu
input=$1
case "$input" in /*) ;; *) input="$PWD/$input";; esac
cd "$(dirname "$0")"
printf '%s  %s\n' 02d2b74fb387702a3153e62d502a93ec271435e4aa061cc8eb55cd72a5d184a4 "$input" | sha256sum -c - >&2
cat header.json
sed -n '2,29029p' "$input"
gzip -dc suffix.gz
