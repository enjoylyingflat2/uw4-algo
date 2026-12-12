#!/bin/sh
set -eu
cd "$(dirname "$0")"
cat header.json
sh ../503004-early-e108-funding/restore.sh | sed '1d;$d'
cat suffix-part*.gz | gzip -dc
