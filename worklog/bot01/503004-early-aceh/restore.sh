#!/bin/sh
set -eu
cd "$(dirname "$0")"
cat header.json
sh ../503004-early-malacca/restore.sh | sed '1d;$d'
gzip -dc suffix.gz
