#!/bin/sh
set -eu
input=${1:?provide full restored D760 Green Cape tape 35814 ops}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$input" | cut -d' ' -f1)" = d150ae42ff5cfd836c0f742d5c4d3532827ca8fe4011c3912473b7875012469f ]
cat "$here/header.json"
sed '1d;$d' "$input"
cat "$here"/suffix.gz.a? | gzip -dc
