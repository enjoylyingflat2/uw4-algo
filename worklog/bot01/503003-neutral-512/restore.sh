#!/bin/sh
set -eu
tape=${1:?provide the restored BOT01 D528+45 Amsterdam comparison tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 9d2452f02e910a6e1044f092d39a61d762ff1cc3d1b5c1ca0addfb5d1a620294 ]
cat "$here/header.json"
sed -n '2,24654p' "$tape"
gzip -dc "$here/suffix.gz.aa"
