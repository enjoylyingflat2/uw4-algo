#!/bin/sh
set -eu
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
out=${1:-huamei-15.jsonl}
base=${2:-worklog/bot01/503004-early10}
{ cat "$here/header.json"
  cat "$base"/tape-part*.gz | gzip -dc | sed -n '2,3820p'
  gzip -dc "$here/suffix.gz"
} > "$out"
printf '%s  %s\n' '9feb289c2f9c57e0a997dcdbe45ef49fb6a75d2dc9054e6d218619d5e7e6d463' "$out" | sha256sum -c -
