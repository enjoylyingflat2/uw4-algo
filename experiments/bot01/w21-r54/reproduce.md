# BOT01 R54: one ordinary T29 retailer, early lime plus early F12, complete

**New normally funded research best: D1115+27, t53547, n14179114, gold 7,610,134, final rule signature `1a6a2ccbca476954`. Held #148–#154, E54/E56 true, first return Title.** 21 ticks ahead of R44 t53568, 1,841 ticks ahead of R52 t55388. Still above <1000d; not formal TapeReplay.

## Exact reproducibility
Source base: sealed R53 `16212901568f52c27dc25c05dc93189e095edcf4`; apply `r54.patch` at the generated source root (`git apply --check` passed). Same pinned game `f65a9713691fa784f2ab7332ec59044dd190a08a`, data_fp `8f495a4803c97ec0fa1136b9`, ordinary Title503003 funding/inputs, and same offline build plus `r2 "$game" "$PWD" --notape` env as [R50](../w21-r50/reproduce.md). No world/RNG writes, extra purchase or diplomacy, manual P14 rejoin, extra game run, or Core/main/Windows edits. Build 4.986s wall, 0 warnings/errors. Sole process 2026-12-17 21:04:05.807464117 → 21:05:50.305798106 UTC+08, wall 104.496s, exit0. The finish and final snapshot signatures agree; `RESULT_JSON.rs` is empty by design without a tape.

## Real early lime, with actual ordinary exit draw
- Same R50 deployment t4388/493,850, same first T29 t6542/D136+14 n12634158, sig `be8bd3c77a2a37fe`. Normal first two quest lists and six cancellations. Third preflight t6542/n12634227 AF506, total711, 69 free quest slots, #191 dormant, first candidate list exactly [9,21]; initial 3077430065 forecast 9:9.
- At t6542, ordinary plaza enter actual 2577994032; **one** enabled retailer click at visible 珍品店 index0/commodity19 (native 730, no gift) actual 3478432042; ordinary plaza exit via non-firing E65 street scan roll 709 actual 177589061. All three checkpoints independently verified clock, treasury, item state, played events, regional influence, and real screen remained as expected. No forced walker, promotion, sample gift, or test entry.
- True guild third list `9:21,4:209,7:165` and visible quest panel “尋找萊姆的滴汁” plus q2865. Ordinary accept granted real rumor and map, normal q2854 cancellation cost 40,200, rumor remained; actual #21 owned at sea **t6633/n12634507**. No London detour to hunt it.
- First London **t12550/D261+22, n13156372** held-before true→held-after false, E257 true, E258 false, loan clock Var[0]=261, #21 flags=2. Later actual E261 returned the medicine/first share at t28321. Compared with R52, Cayenne reached 1323 ticks earlier, though still 235 ticks later than R44.

## Early F12 and Africa in a full run
- #16 canonical t6661 [136,134,104]→[136,104], treasury 72,689. Rebuild-shaped t6769 [136,104]→[136,101,103], treasury 4,335; same static #136 ID does not track instance survival. True faction disappearance **t7057/D147+1**, capital 98, no active F12 fleet/ports, treasury still 4,335. Compared to R52 t8305 / R44 t38089, 1,248 / 31,032 ticks earlier. Later generic “F12 formally dissolved” at t36313 is the original script reading the already-ended faction, not the actual disappearance.
- #176 true t34446; #183 true t36073 before E49 settled; E49/E119 and #157 true t36313 (components consumed), #150 held t36827 (1,731 ticks before R44). #176→#157 1867 vs R44 4703 (−2836 ticks). P14 stayed with five-ship #63 through Title; native Havana ghost captain slots [P3, P24, P23, P26] t19343, ghost result t20243, restored light main fleet t20470. F19 first T61 t14034 P54, treasury 188,223, four fleets/15 hulls.

## Why early gains mostly disappeared
R54 vs R44 advantage in ticks: #151/Malacca 1747 → F16 dissolved 853 → E263 717 → E113 301 → #152 197 → E108/E109 30 → #153 33 → Title 21. The same route policy had different real Southeast Asian share churn; #151 to F16 took 5910 vs 5016 (894 slower). E263 to actual shark trigger was 1243 vs 1250 (7 faster), but trigger to E113 took 1162 vs 739 (+423). In R54 the shark still had 17 HP at step840 versus R44 12 HP at step420. Those are measured outcomes, not a diagnosis that absence of any one captain caused the difference.

## Evidence
- `full.log.gz`: exact original 157,040-byte stdout; decompressed SHA256 `3f43e6f81b500a73e1ea4ac0add479d13af9dba960acc4cf6d9ab3c728da1c5a`.
- `key-lines.log`: selected verbatim checkpoints, store and guild details, real loan, fleet changes, Africa, and title.
- `r54.patch` SHA256 `9405e528a4232f771f31a4d09eb68ea4c1350809ddf8fdc2f94ad28ccc87a13c`.
