#!/bin/sh
set -eu
tape=${1:?provide the restored D762 E106-start full tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = e52cebb2ff85c70c997fdfbd362ec9cccc5a6bfb68a01180118c01873ca9ada1 ]
cat "$here/header.json"
sed -n '2,35433p' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
