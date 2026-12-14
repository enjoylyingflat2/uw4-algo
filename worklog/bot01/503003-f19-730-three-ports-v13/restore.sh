#!/bin/sh
set -eu
tape=${1:?provide the restored D708+17 Portobelo attack comparison tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 71d78cc5c69087a1d857562d55bf1ba026df2f34294b2b4dd5e7efea63e1f8a7 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
