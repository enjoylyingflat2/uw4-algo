#!/bin/sh
set -eu
tape=${1:?provide the restored D650+36 alternate Veracruz tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 5ac57d1f1e8d840194a51b29754ab938530f8393fa7ac13ce2da9db763d92e5f ]
cat "$here/header.json"
sed -n '2,26215p' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
