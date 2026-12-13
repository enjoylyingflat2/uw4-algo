#!/bin/sh
set -eu
tape=${1:?provide the restored D655+46 Portobelo tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 45bfb4844fba1e06f32094d6da9b80c7e4727f299c68ebfba4a10c07293d76a2 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
