#!/bin/sh
set -eu
input=$1
case "$input" in /*) ;; *) input="$PWD/$input";; esac
cd "$(dirname "$0")"
cat header.json
sh ../503004-funded-early-beirut-investment/restore.sh "$input" | sed '1d;$d'
cat suffix.gz.part* | gzip -dc
