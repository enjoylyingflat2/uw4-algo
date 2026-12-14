#!/bin/sh
set -eu
tape=${1:?provide the restored D550+9 London clue tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = a42e921cb7cf354fbcca2753c728a59af8f26d781bd48d87e88130f2dfdede50 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
gzip -dc "$here/suffix.gz.aa"
