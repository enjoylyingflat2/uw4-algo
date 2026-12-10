#!/usr/bin/env bash
set -euo pipefail
core=$(cd "${1:?usage: replay-early-six.sh PATH_TO_UW4_GAME}" && pwd)
shift
cd "$(dirname "$0")"
dotnet=${DOTNET:-dotnet}
"$dotnet" build Smoke.csproj -c Release -p:Uw4GameRoot="$core" --disable-build-servers -m:1
"$dotnet" bin/Release/net10.0/Smoke.dll "$core" --cash-rich --neon-light --neon-east --defer-saeki --fund-sea --malacca-map --short-ruins --fund-2k --aceh-first-growth --aceh-second-cycle --spice-harbors --get-first-proof --continue-china --gyeongseong --hangzhou-finance --hangzhou-war-deck --live-saeki --arm-long --escort --half-battle --anchor --proof197 --west-bridge --combine-east-africa --west-saint-george --fund-africa --fund-africa-mask --fund-africa-proof --north-after-three --alex-after-four --med-proof-after-four --atlantic-after-five --fresh-stjohn --peace-new-world-five --carib-peace-escort --india-prep-before-E222 --east-return --direct-e187-veracruz --west-africa-after-lisbon --east-of-cape --cape-lean --cape-entertainer --cape-entertainer-offshore --safe-socotra-after-cape --india-proof-after-carib --basra-after-six --india-goa-direct-after-map --india-deep-south-after-map --india-calicut-escorts --hormuz-coast-rejoin --cayenne-early --cayenne-early-downstream --cayenne-fast-trim --india-basra-escorts --adaptive-hormuz-aziza "$@"
