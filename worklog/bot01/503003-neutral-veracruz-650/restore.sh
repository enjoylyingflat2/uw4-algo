#!/bin/sh
set -eu
tape=${1:?provide the restored D612+43 direct Cayenne tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = afdb3b4c0aa3e8b9c812df834fa8f6f6fff045517ea3242508ebf6e59994a67c ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
