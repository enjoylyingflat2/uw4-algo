#!/bin/sh
set -eu
tape=${1:?provide the restored D569+10 Cayenne tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = f027b5c842bc4fd6876594ecffcf5ec8a267d21a1878bf5a0f84c7bc4d277887 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
