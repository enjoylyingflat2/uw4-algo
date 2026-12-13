#!/bin/sh
set -eu
tape=${1:?provide the restored D148 Saint George full tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 1dbec4570facd13912cfe66a805506cf2e68ea19c37fa751be4a482c7237a5c5 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
