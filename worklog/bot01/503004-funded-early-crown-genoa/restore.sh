#!/bin/sh
set -eu
input=$1
case "$input" in /*) ;; *) input="$PWD/$input";; esac
cd "$(dirname "$0")"
tmp=$(mktemp -d)
trap 'rm -f "$tmp/base" "$tmp/tape"; rmdir "$tmp"' EXIT
if [ "${2:-}" = --from-e268 ]; then
  cp "$input" "$tmp/base"
else
  sh ../503004-funded-early-e268/restore.sh "$input" > "$tmp/base"
fi
[ "$(sha256sum "$tmp/base" | cut -d' ' -f1)" = bce945eafe5c4c8fe613db801c11724d45d223c81222496e8cdd902a072803bb ] || { echo 'E268 reference hash mismatch' >&2; exit 1; }
{
  cat header.json
  sed -n '2,33961p' "$tmp/base"
  cat suffix.gz.part00 suffix.gz.part01 | gzip -dc
} > "$tmp/tape"
[ "$(sha256sum "$tmp/tape" | cut -d' ' -f1)" = d1385004d912980386e3bffddd0c691965b97fc4c08e129f8b15742c1a4640cc ] || { echo 'D786 tape hash mismatch' >&2; exit 1; }
cat "$tmp/tape"
