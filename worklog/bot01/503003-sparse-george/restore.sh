#!/bin/sh
set -eu
tape=${1:?provide the restored D104+44 #5504 Eagle tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 6f632ea6dcb53a980a7d5195c25695aa7a3884c19b47b9bb5486e8c5455ca4ae ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
