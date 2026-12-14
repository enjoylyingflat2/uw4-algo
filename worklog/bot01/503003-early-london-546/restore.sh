#!/bin/sh
set -eu
tape=${1:?provide the restored D528+45 Amsterdam rebuilt neutral tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 9d2452f02e910a6e1044f092d39a61d762ff1cc3d1b5c1ca0addfb5d1a620294 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
