#!/bin/sh
set -eu
tape=${1:?provide the restored D464+25 Hamburg arrow tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = b714ecd288ae1d52ed1a7c257b080d2d4ab5b6cf4566f5265c6ce4255ed22d85 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
