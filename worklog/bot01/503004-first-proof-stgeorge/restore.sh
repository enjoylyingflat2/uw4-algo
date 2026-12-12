#!/bin/sh
set -eu
cd "$(dirname "$0")"
cat header.json
sh ../503004-first-proof-madagascar/restore.sh | sed '1d;$d'
cat suffix-part*.gz | gzip -dc
