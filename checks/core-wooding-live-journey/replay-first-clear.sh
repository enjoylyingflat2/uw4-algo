#!/usr/bin/env bash
set -euo pipefail
core=$(cd "${1:?usage: replay-first-clear.sh PATH_TO_UW4_GAME}" && pwd)
shift
cd "$(dirname "$0")"
dotnet=${DOTNET:-dotnet}
"$dotnet" build Smoke.csproj -c Release -p:Uw4GameRoot="$core" --disable-build-servers -m:1
"$dotnet" bin/Release/net10.0/Smoke.dll "$core" \
  --cash-rich --neon-light --neon-east --defer-saeki --fund-sea --malacca-map --short-ruins \
  --fund-2k --aceh-first-growth --aceh-second-cycle --spice-harbors --get-first-proof --continue-china --gyeongseong \
  --hangzhou-finance --hangzhou-war-deck --live-saeki --arm-long --escort --half-battle --anchor \
  --proof197 --west-bridge --combine-east-africa --west-saint-george --fund-africa --fund-africa-mask --fund-africa-proof \
  --north-after-three --alex-after-four --med-proof-after-four --atlantic-after-five --india-prep-before-E222 --fresh-stjohn --peace-new-world-five \
  --carib-peace-escort --five-e88 --direct-e187-veracruz --cayenne-early --cayenne-early-downstream --cayenne-fast-trim --cayenne-early-sj-stage \
  --e88-early-peace-market --e88-early-declare-18 --e88-early-santo --e88-early-santo-port --e88-early-santo-retreat --santo-cover-one --santo-cover-overlap \
  --santo-cover-win --santo-supported-next --santo-supported-jamaica --santo-jamaica-clearance --santo-jamaica-havana --santo-supported22 --santo-supported22-approach \
  --santo62-after-depart --santo62-high-berth --santo-july-observe --santo-july41-entry --santo-july41-fight --santo-sequential19 --santo-sequential19-declare-santo \
  --santo-sequential19-observe-santo --santo-sequential19-santo-north70 --santo-sequential19-santo-north70-resume --santo-sequential19-santo-north70-clear --santo-sequential19-direct70to66 --santo-sequential19-direct70to66-win --santo-sequential19-direct66to64 \
  --santo-sequential19-isolated23-preview --santo-sequential19-isolated23-battle --santo-sequential19-first-vacancy65 --santo-sequential19-first-vacancy65-north --santo-sequential19-capital65-second23 --santo-sequential19-capital65-service --cap65-docked23-window \
  --cap65-docked23-fight --cap65-third-win-first-discovery-market --cap65-third-win-post67-jamaica64 --cap65-third-win-jamaica64-accept-regain --cap65-third-win-jamaica64-observe-crossing --cap65-jamaica-isolated38-single-fight --cap65-jamaica-after38-result3 \
  --cap65-jamaica-result3-wet-egress --cap65-jamaica-final43-contract --cap65-jamaica-continue-normal-docked-market --cap65-jamaica-public-resupply-yard --cap65-jamaica-ordinary-next-month-harbor --cap65-jamaica-east-santo-repair --cap65-jamaica-hazard-exit-santo-repair \
  --cap65-maracaibo68-normal-market --cap65-maracaibo-to-owned-merida --merida66-open67 --merida66-duel38 --merida66-duel-exit --porto67-service-return66 --porto67-return66-fight \
  --merida66-final65 --final65-fight23 --final65-emergency-egress --cap65-staff-early --cap65-staff-submit --cap65-staff-campaign --cap65-staff-neutral \
  --terminal-newworld-proof --return-with-true-198 --terminal-direct-havana-refill --west-africa-after-lisbon --east-of-cape --cape-lean --cape-entertainer \
  --cape-entertainer-offshore --safe-socotra-after-cape --india-proof-after-carib --india-goa-direct-after-map --india-calicut-escorts --hormuz-coast-rejoin --india-basra-escorts \
  --adaptive-hormuz-aziza --true198-cape-wind-trim --india-all-east-via-karachi --india-skip-calicut-after-map "$@"
