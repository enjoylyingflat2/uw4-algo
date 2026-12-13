#!/bin/sh
set -eu
file=${1:?provide the restored 503004-early-atlantic-charlie D465 tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$file" | cut -d' ' -f1)" = fef4939f209f6f2aa6f227f5a99fa20af9dc0086314877674606a83c6234ccfe ]
cat "$here/header.json"
sed -n '2,8837p' "$file"
gzip -dc "$here/suffix.gz"
