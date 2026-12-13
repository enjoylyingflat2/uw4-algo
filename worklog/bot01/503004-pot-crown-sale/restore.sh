#!/bin/sh
set -eu
tape=${1:?provide the restored 503004-e210-before-pot-proof .jsonl}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = ce07b076b664cce4b79cccb42eb5b7897c6c3684d360c310d198e476499e79b2 ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
