#!/bin/sh
set -eu
tape=${1:?provide the restored D290+44 T17 tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 70f9f6b3709028c3e1d642d1e888b0cfcaf5659f596e8ede4179069614506c65 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
