#!/bin/sh
set -eu
cd "$(dirname "$0")"
cat header.json
sh ../503004-early10-alexandria/restore.sh | sed -n '2,3326p'
cat suffix-part*.gz | gzip -dc
