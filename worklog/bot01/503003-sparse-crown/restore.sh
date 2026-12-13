#!/bin/sh
set -eu
tape=${1:?provide the restored D228 pot sale tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 70750543b3b7205c4ca76a8a9d2cc1bfc60df8b8b75b1262d29c1e8b724f61e4 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
