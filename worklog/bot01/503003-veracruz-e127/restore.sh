#!/bin/sh
set -eu
tape=${1:?provide the restored D728+5 Pernambuco comparison tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = e2ab7aa7b6e02136783eef2353c7ad4c2430edcfe257d69518c75d1330de1228 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
