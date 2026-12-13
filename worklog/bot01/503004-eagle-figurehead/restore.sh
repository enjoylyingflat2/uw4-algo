#!/bin/sh
set -eu
input=$1
case "$input" in /*) ;; *) input="$PWD/$input";; esac
cd "$(dirname "$0")"
printf '%s  %s\n' 070927b7254c24264e39e0302dc0df1e2000ce407eca4c72fa906f5c6bcbaca1 "$input" | sha256sum -c - >&2
cat header.json
sed -n '2,40988p' "$input"
cat suffix-part*.gz | gzip -dc
