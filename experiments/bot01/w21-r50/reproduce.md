# BOT01 R50: first-crossing T34 guard, five ships

Fictional offline game research only. Pinned Core `f65a9713691fa784f2ab7332ec59044dd190a08a`, data fingerprint `8f495a4803c97ec0fa1136b9`, Title seed `503003`, ordinary title funding and normal Core actions. The runner stops immediately on first T29, before E140, not a campaign or TapeReplay result.

## Build and reproduce
Start from successful R49-shipyard commit `7fa6be113d3c1026b83e09869519cd879371a6f9`, `experiments/bot01/w21-r49-shipyard`, then apply `r50.patch` at the generated C# source root (`git apply --check` passed). R49's base is fresh R44/R41, not a save state. Use the same offline .NET 10 build and R49 env:
```sh
dotnet build Sprint.csproj -c Release -p:GameRoot="$game" -p:NuGetAudit=false -p:UseSharedCompilation=false -p:DisableTransitiveFrameworkReferenceDownloads=true --configfile "$nuget_config" --disable-build-servers
export R3WIND_START=loan R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 R5CAP=joint99 BOT02_MODE=x2 R5G=mix R6CASH=56000000
dotnet bin/Release/net10.0/Sprint.dll r2 "$game" "$PWD" --notape
```
Final build wall 5.548 s, zero errors, one intended unreachable-code warning from T29 stop. One game process: 2026-12-17 20:40:12.122509396 to 20:41:33.296548933 UTC+08, wall 81.172 s, exit 0.

## P14/T34 actual deployment
- Arrival t4148 D86+20 has 30% vacant, F12 70%, treasury 75,605 and two fleets totaling six ships. P14 Guard artillery/leadership 380/380. P24 and protected posts retained. The main two ships #9/#8 and 84/10 sailors remained intact during deployment.
- Ordinary 1% contract 1,250; two standard type 3 at 13,400 each; three type 4 at 68,600 each; two native q1467 refit quotes 80,000 each on 3-type slots 9/10/11/17, default c1/rig/hull kept; 100,000 deposit. All through ordinary menus with two purchase batches and T34 dock staging. Total treasury paid at deployment exactly 493,850, t4388/D91+20, +240 ticks. Proxy #63/P14 mode 4 target T34, order [#12 4-type flagship, #10/#11 3-type four guns each, #13/#14 4-type one gun each]. 
- Midnight t4416 recorded first expense 11,701: 585 sailors ×20 = 11,700 recruitment, 1 other. At t4464 D93 the proxy first sailed; no extra waiting orders or main battle. Pre-reset expense t5712 = 12,767, revenue 31,123. At t5760 the new month reset the ledger (117 expense/0 revenue after the rollover action); first T29 current month expense 1,989. Recorded lifetime expense across these two windows = 14,756, 3,056 beyond recruitment; gross revenue 31,123. **Raw endpoint diagnostic `postLaunchExpense=-9711` is not lifetime spending; it subtracts prior month's recruitment from the new month's reset balance.** This summary reconciles the two periods instead. Operational expense is separate from the deployment treasury gate.

## Observed parallel combat (native P14 dialogues, canonical slots)
| tick / game day | Native messages | Measured F12 consequence |
|---|---|---|
| 4618 / D96+10 | 2551 engage, 2620 captured, 2570 enemy fled | #27 loses #165; treasury 72,398 unchanged |
| 4753 / D99+1 | 2551 engage, 2570 enemy fled | No additional ship removed |
| 4897 / D102+1 | 2551 engage, 2620 captured, 2564 won | #27 loses #105; treasury 80,479→76,456, five F12 town shares −2 each, AF +20 |
| 5377 / D112+1 | 2551 engage, 2614 sunk, 2564 won | #27 loses #168 and leaves canonical active list, treasury 74,495 unchanged, five F12 town shares −2 each, AF +20 |

The generic pre-action sampler's first qualifying <96 was separately t4752, missing first contact's immediate pre-battle position; earlier t4618 is proven by the native engagement/result. No per-cannon hit claims. No friendly ship lost, all five ships and 585 crew present at full durability at T29. F12 #16/P47 did not engage P14 or lose its three IDs `[136,134,104]` in this window; no replacement or rebuild observed. The observed #27 losses and two outright wins are stronger than R49's two canonical removals plus only enemy-retreated outcomes, but not commander or force defeat.

## First T29 hard stop
T34 at 4148 → T35 at 4805 → V9 at 4991 → T32 at 5964 → T29 at t6542 **D136+14**, n12634158. +302 ticks vs R44 t6240 and +20 vs R49 t6522. Setup is 240 of the +302. F12 treasury 72,841, capital T34, overlord none, shares T34/35/36/37/75 = 66/46/44/23/25. AF 506 vs F12 1031. E49 event and #183 false. Hard gate is (`F12.CapitalTownId == 98` or `OverlordForceId == 3`) and actual AF leader, then the ordinary next valid T34 entry/facility; an afloat guard or one removed squad does not satisfy it. #16/P47 still at sea mode 4 target T34, (24263,12316) vs guard (23896,12744), Chebyshev distance 428, not yet a contact. Remaining baseline time to D151 / D161+41: 706 / 1,227 ticks, not played by R50.

## Evidence
- `full.log.gz` is the intact original stdout, deterministic gzip envelope. `gzip -cd full.log.gz | sha256sum` → `09dcd79c87febcdf27e4afe2d3a5ac1b375c30a6e13368132b7b1510212bb053` (235,301 bytes).
- `key-lines.log`: selected original lines for quick reading (including all native combat dialogues and canonical changes).
- `r50.patch` SHA256 `4799cc2fc117370f634d39adaea4e62516c52f8d11408d326025c6ac512f968c`. No Core/main/Windows changes.
