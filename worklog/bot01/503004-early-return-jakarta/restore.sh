#!/bin/sh
set -eu
cd "$(dirname "$0")"
case ${1:-jakarta} in
  malacca)
    cat malacca-head.json
    sh ../503004-early-karachi/restore.sh | sed '1d;$d'
    cat malacca-part*.gz | gzip -dc ;;
  jakarta)
    cat jakarta-head.json
    sh ./restore.sh malacca | sed '1d;$d'
    cat jakarta-part*.gz | gzip -dc ;;
  *) exit 2 ;;
esac
