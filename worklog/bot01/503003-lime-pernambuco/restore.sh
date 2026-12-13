#!/bin/sh
set -eu
tape=${1:?provide the restored D494+6 London tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 7937cee3a38718845d76e734aacb1da63d19711a415951935b5ba4561de36a8a ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
