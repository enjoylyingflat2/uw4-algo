#!/bin/sh
set -eu
input=$1
case "$input" in /*) ;; *) input="$PWD/$input";; esac
cd "$(dirname "$0")"
printf '%s  %s\n' 527c60d7fc123693ac6bb93c1bf195b3cc20d6c8174283d6561d77829d0c1ec2 "$input" | sha256sum -c - >&2
cat header.json
sed -n '2,26531p' "$input"
gzip -dc suffix.gz
