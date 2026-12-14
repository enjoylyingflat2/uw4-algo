#!/bin/sh
set -eu
tape=${1:?provide the restored D650+1 neutral Veracruz tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 400d1b4b2d631df9e8e9cdfc723fe50b696fe8c52d34e89c70064b2ee71a2374 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
