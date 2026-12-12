#!/bin/sh
set -eu
cd "$(dirname "$0")"
{
  cat header.json
  cat ../503004-basra/tape-part*.gz | gzip -dc | sed -n '2,41300p'
  cat ../503004-capeverde-return/suffix-part*.gz | gzip -dc | sed -n '1,18254p'
  for checkpoint in lisbon genoa athens-funded; do
    cat ../503004-"$checkpoint"/suffix-part*.gz | gzip -dc | sed '$d'
  done
  cat suffix-part*.gz | gzip -dc
}
