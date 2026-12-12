#!/bin/sh
set -eu
cd "$(dirname "$0")"
cat header.json
sh ../503004-early-e108/restore.sh | sed -n '2,5171p'
cat suffix-part*.gz | gzip -dc
