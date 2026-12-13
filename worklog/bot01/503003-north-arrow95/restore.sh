#!/bin/sh
set -eu
tape=${1:?provide the restored D394+35 first Mediterranean certificate tape}
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
[ "$(sha256sum "$tape" | cut -d' ' -f1)" = 574e3faa702eae33a5de04d7aefb2548c278734487839f9bf85b8890bb10212f ]
cat "$here/header.json"
sed '1d;$d' "$tape"
cat "$here"/suffix.gz.a? | gzip -dc
