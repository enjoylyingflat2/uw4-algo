#!/bin/sh
set -eu
tape=${1:?provide the restored D532 Amsterdam neutral tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 3b77154fc5dd28a98936073c407cadd9dbaf579f30c64602f355ef40ce4e3743 ]
cat "$here/header.json"
sed -n '2,25755p' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
