#!/bin/sh
set -eu
tape=${1:?provide the restored D730 E268 full tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = f7916c63743935e64641276694928ebaee25e93c1cf4b44600eee7b8d5948d30 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
gzip -dc "$here/suffix.gz"
