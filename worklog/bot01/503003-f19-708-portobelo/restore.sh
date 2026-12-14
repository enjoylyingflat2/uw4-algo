#!/bin/sh
set -eu
tape=${1:?provide the restored D685+27 Trujillo tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 031dc67af3b5c7af733bad2dbb4382d12cae05d0c344fd8784b98229bdbc0662 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
