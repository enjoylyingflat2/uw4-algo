#!/bin/sh
set -eu
tape=${1:?provide the restored D703+25 Veracruz tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 42d70c1a47d137c35c3c1c5f79e7145491c49a748a3387ab1c5f40fdbb9bbd7a ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
