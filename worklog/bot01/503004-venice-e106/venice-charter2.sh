#!/bin/sh
set -eu
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
base=${1:?provide 503004 BOT01 D730 E268 #34037 tape}
out=${2:-venice-charter2.jsonl}
set -C
[ "$(sed -n '2,34007p' "$base" | sha256sum | cut -d' ' -f1)" = 75daab8132b0ddfe3f059f08504b905221efa685e6d210ce94fa88cb706efe53 ]
{ cat "$here/venice-charter2.header.json"; sed -n '2,34007p' "$base"; gzip -dc "$here/venice-charter2.suffix.gz"; } > "$out"
printf '%s  %s\n' 023e579467c5523b0c471b6283f067b42f9f6f85d06b4982904837f54647e771 "$out" | sha256sum -c -
