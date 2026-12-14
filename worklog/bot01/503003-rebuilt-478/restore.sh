#!/bin/sh
set -eu
tape=${1:?provide the restored D444+33 Seville rebuilt tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 287915b7d9416f94f6a1bd39f254cfc4014db4a03e97f4ac41a3a6e823c0b983 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
