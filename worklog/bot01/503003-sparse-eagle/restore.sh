#!/bin/sh
set -eu
tape=${1:?provide the restored D46 Malacca full tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = d41c13b9bfb7bb7cd47bedda01aef8e31ab34d3f505309b84b075715495e0717 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
