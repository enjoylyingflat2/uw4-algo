#!/bin/sh
set -eu
input=$1
case "$input" in /*) ;; *) input="$PWD/$input";; esac
cd "$(dirname "$0")"
cat header.json
sh ../503004-funded-early-alexandria-pot/restore.sh "$input" | sed '1d;$d'
gzip -dc suffix.gz
