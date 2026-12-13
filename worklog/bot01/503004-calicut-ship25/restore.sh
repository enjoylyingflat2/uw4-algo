#!/bin/sh
set -eu
cd "$(dirname "$0")"
cat header.json
sh ../503004-direct-mogadishu/restore.sh | sed -n '2,11849p'
cat suffix-part*.gz | gzip -dc
