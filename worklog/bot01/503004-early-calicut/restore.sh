#!/bin/sh
set -eu
cd "$(dirname "$0")"
cat header.json
sh ../503004-osaka-no-share/restore.sh | sed '1d;$d'
cat suffix-part*.gz | gzip -dc
