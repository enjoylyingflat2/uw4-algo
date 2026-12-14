#!/bin/sh
set -eu
tape=${1:?provide the restored D955+33 Havana normal crew tape published by BOT01}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = a3d2cafdef861ddae2a07f304618e1085d399ca45df2c7a0e854a2b7de0eab8b ]
cat "$here/header.json"
sed -n '2,19016p' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc