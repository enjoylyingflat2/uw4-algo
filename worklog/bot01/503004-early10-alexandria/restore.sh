#!/bin/sh
set -eu
cd "$(dirname "$0")"
cat header.json
cat ../503004-early10-lisbon/tape-part*.gz | gzip -dc | sed '1d;$d'
cat suffix-part*.gz | gzip -dc
