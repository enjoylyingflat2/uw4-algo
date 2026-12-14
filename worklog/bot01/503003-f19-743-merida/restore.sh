#!/bin/sh
set -eu
tape=${1:?provide the official D730 tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 3031a99cd9fd056654fe3160df4ef9ca8e68f0141e4987466f70bccb8462bbdb ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
