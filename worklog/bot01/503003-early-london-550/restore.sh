#!/bin/sh
set -eu
tape=${1:?provide the restored D546+9 London foothold tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 5559f75a06b32522bfec6bee263c75d4d19442e0534a422470584fe4f7fa341c ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
