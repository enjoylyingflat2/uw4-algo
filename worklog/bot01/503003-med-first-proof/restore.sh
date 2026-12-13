#!/bin/sh
set -eu
tape=${1:?provide the restored D333+11 E120/E121 full tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 4cb627651ac6cc72f9219b7f64c6d33bf39aa269f32181427cd93b7685fe311b ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
