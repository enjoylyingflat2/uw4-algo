#!/bin/sh
set -eu
tape=${1:?provide the restored D624+17 Jamaica tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 4bba7b77fd4558cdef26380e22ae486234d629c9b8b61e6c7f8824edf64ef1bf ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
