#!/bin/sh
set -eu
tape=${1:?provide the restored BOT01 D424+27 Ragusa tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 2b79941d75cc6aab8175ea7a405ae1ab7cb03477e1f2ed2cb0ed1e14b9d23f42 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
