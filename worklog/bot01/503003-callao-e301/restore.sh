#!/bin/sh
set -eu
tape=${1:?provide the restored D746+42 Veracruz E127 tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 2e0804cce9c0e9802f044ad55d6dd707ee69390166e163578c44e2b70f5b7d67 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
