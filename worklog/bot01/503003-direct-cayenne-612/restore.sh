#!/bin/sh
set -eu
tape=${1:?provide the D589+4 neutral lime tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 2eb316c4dc91cd784a7f407e8c23ff71691a021e2fdbca291a9c3f57e6e9617f ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
