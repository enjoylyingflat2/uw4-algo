#!/bin/sh
set -eu
cd "$(dirname "$0")"
cat tape-part*.gz | gzip -dc
