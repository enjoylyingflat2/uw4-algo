#!/bin/sh
set -eu
input=$1
mode=$2
case "$input" in /*) ;; *) input="$PWD/$input";; esac
case "$mode" in with|without) ;; *) exit 2;; esac
cd "$(dirname "$0")"
sha=$(sed -n '2,44334p' "$input" | sha256sum | cut -d' ' -f1)
test "$sha" = e2e694c0c5b654cc7486767a19396d30535a930328acd5404395df40d7967318
cat "$mode-head.json"
sed -n '2,44334p' "$input"
gzip -dc "$mode-suffix.gz"
