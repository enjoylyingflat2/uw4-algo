#!/bin/sh
set -eu
tape=${1:?provide the D512+6 neutral Copenhagen tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 2284df62e88eaf7307014d82960f0289521aec5e9efd60c21f329cc9bb23e2c9 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
