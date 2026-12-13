#!/bin/sh
set -eu
input=$1
case "$input" in /*) ;; *) input="$PWD/$input";; esac
test "$(sed -n '5171p' "$input" | grep -c '"rs":"d8ed65efba09814e"')" = 1
cd "$(dirname "$0")" 
cat header.json
sed -n '2,5171p' "$input"
cat suffix.gz.part* | gzip -dc
