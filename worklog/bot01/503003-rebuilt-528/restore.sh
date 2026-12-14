#!/bin/sh
set -eu
tape=${1:?provide the restored D478+31 London rebuilt tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = a083ab83fc7a55948a2b746890ca9c8056e45d102885839bd3fbb91698b13563 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
