#!/bin/sh
set -eu
tape=${1:?provide the restored D611+22 Havana tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = ce7e1ac52021e9b95ddfbe09ab201d79ba5f3f923065c346f70c4a6da6214fce ]
cat "$here/jamaica-header.json"
sed '1d;$d' "$tape"
gzip -dc "$here/jamaica-suffix.gz"
