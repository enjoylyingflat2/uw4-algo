#!/bin/sh
set -eu
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
cat "$here"/tape.gz.a? | gzip -dc
