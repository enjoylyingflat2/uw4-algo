# BOT01 R53: ordinary T29 lime attempt stopped before third guild

**Unfinished, not a time result.** Pinned f65 `f65a9713691fa784f2ab7332ec59044dd190a08a`, data_fp `8f495a4803c97ec0fa1136b9`, Title503003 and ordinary funding/inputs. Source base [sealed R52](../w21-r52/reproduce.md) commit `2ec243bb91b4905280dd1aed8d8406bb89ed2808`; apply `r53.patch` in the generated source root (`git apply --check` passed). Same offline build and `r2 "$game" "$PWD" --notape` command/env as R50. No RNG state writes, game state writes, forced shop/walker actions, other tactical changes, Core/main/Windows edits or rerun. Build 6.952 s wall, 0 warnings/errors. Single run 2026-12-17 20:59:26.995410135 → 21:00:59.597331627 UTC+08, wall 92.600 s, exit 2.

## Actual observation
- R50 exact first T29 t6542/D136+14, n12634158, signature `be8bd3c77a2a37fe`. Normal E140 and same first two guild visits, six cancellations. Before third entry t6542/n12634227: AF 506, total 711, no active request, no T29 rows, 69 free slots, #191 dormant flags 8, #21 unheard flags 0. Only eligible item IDs #9 (6,700) and #21 (10,000).
- Local read-only f65 sequence from 3077430065 would offer #9 initially (dice [9,5,4,0], choice index 0). Native T29 plaza source offers one retailer, 珍品店 index 0 commodity19, no trend match. Ordinary actual Plaza entry passed all guards including exactly one draw to 2577994032, where the next guild preview **inside Plaza** was #21. No shop was clicked (0 clicks). 
- Ordinary exit at t6542/n12634229 returned TownScene, treasury 53,766,822, AF 506, but failed the strict combined return assertion before third guild: the code wrongly required no exit dice. Stopped with `R53 T29 lime: 離廣場後實景非同刻 #21 可預簽`, rulesig `89bb03a3efb46ae4`. No actual third guild list, no wrong map accepted, no #21 received, no London or F12 optimization beyond this point. The stop's raw line did not separately print the post-exit numeric RNG state.

## Source diagnosis / exact unrun candidate
- `PlazaRules.ShopTalk` is native via actual Shop row + `ChooseMenuItem`; same trend category consumes one roll, other commodity consumes two **only when** the first roll modulo 10000 is nonzero (no gift). Actual entry called `GuildRequestRules.OnPlazaEnter` once even without any active request.
- `FlowContext.LeaveFacilityAsync` always scans `EnterTown` after the shop. f65 hero 3 E65 uses group 5, any town 255, no precondition/lock fields and first pool term class 0 word 100; it consumes an ordinary `rand(1000)` **before** rejecting a failed chance roll. On this branch exit roll = 300, no E65 scene; modeled exit state 1330391859, where the next guild's fourth roll 3 cannot emit any kind 9. This is a pinned-source inference, not a printed raw exit RNG value.
- Pure source preview with one legitimate 珍品店 click: current 2577994032 gives no gift (first mod10000 = 300); two shop rolls leave 3478432042, then exit E65 roll 709 fails without event and advances to 177589061; next guild first four [2,14,1,0], index1=>#21. This one-click path was **not played** in R53; no outcome promised. A future separately approved run must use the exit-aware forecast and verify the actual exit and genuine 9:21 menu before accepting.
- For a future true early #21, first London likely logs E257 consuming the held #21 (flags=2, loan date written in E257) rather than the supplemental E258. R53 had no London witness.

## Evidence
- `full.log.gz`: exact original stdout, 79,073 bytes decompressed; SHA256 `d5ddfc12267ede9ab160b39adb50700985dcee413d60dc05501e086e613cd457`.
- `key-lines.log`: verbatim opening/T29/negative stop evidence.
- `r53.patch` SHA256 `1cac7a988950acec9f8b6b3fcd20955fff58e7f58279042400d0ac6d41db103d`.
