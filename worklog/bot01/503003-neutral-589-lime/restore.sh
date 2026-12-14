#!/bin/sh
set -eu
tape=${1:?provide the restored D535+14 London neutral E257 tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = bcb66d15a66e280d4a9397838f7d2366ea978e0f864bdda07fa4ca36753ffcbb ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
