#!/bin/sh
set -eu
input=$1
case "$input" in /*) ;; *) input="$PWD/$input";; esac
cd "$(dirname "$0")"
sha=$(sed -n '2,25661p' "$input" | sha256sum | cut -d' ' -f1)
test "$sha" = 562c92efc9f1fe860c7f601b47ae308af4ee8a7aea04ef928d7ed41bdb5482ff
cat header.json
sed -n '2,25661p' "$input"
gzip -dc suffix.gz
