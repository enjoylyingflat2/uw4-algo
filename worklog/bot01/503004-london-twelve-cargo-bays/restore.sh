#!/bin/sh
set -eu
input=${1:?provide full restored D835 Oslo tape 39338 ops}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$input" | cut -d' ' -f1)" = cd46b606efc4ab3ab96942216215dd79e8dfa1e7095e4b8422f9c18135c96855 ]
cat "$here/header.json"
sed '1d;$d' "$input"
cat "$here"/suffix.gz.a? | gzip -dc
