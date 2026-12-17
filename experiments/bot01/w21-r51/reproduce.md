# BOT01 R51: track the F12 leader for two real bouts

Fictional offline game research only. Pinned f65 `f65a9713691fa784f2ab7332ec59044dd190a08a`, data_fp `8f495a4803c97ec0fa1136b9`, Title seed 503003, normal funding, all inputs standard. Isolated clean source copy from R50 `238de53cdabfbe69556e4a49c6b0785430c1fa8a`; apply `r51.patch` from the generated source root (`git apply --check` passed). Same offline command and variables as [R50](../w21-r50/reproduce.md). No save resume, extra in-game waiting, main combat, Core/main/Windows edits, or formal TapeReplay. Single run 20:46:02.275308872 → 20:47:27.201617142 UTC+08 on 2026-12-17; build 5.407 s wall, 0 errors; run wall 84.924 s, exit 0.

## Prefix verified before continuation
- P14 five-ship R50 deployment matched t4388 with 493,850 treasury paid and +240 ticks. Four earlier engagements with P59 matched: captured #165 and #105, sank #168, and #27 was no longer an active F12 fleet.
- First T29 t6542 / D136+14, n12634158, rule signature `be8bd3c77a2a37fe`; #16 still P47, mode 4 T34, route 53/wpt1, at (24263,12316), actual `[136,134,104]`, F12 72,841, no #27 donor. 
- Then unchanged normal T29 E140/P26/#165 all true. Ordinary West shortcut evaluation found no local lime (three visits, six cancellations, t unchanged); used the original direct Cape Verde/London fallback rather than forcing a route or wait. The main ship was actually at sea in the endpoint flow signature, not docked in T29; the runner's T29 field was the last town.

## P47, two native engagements against the five-ship P14 guard
| Tick / day | Evidence | Before → after |
|---|---|---|
| t6661 / D138+37 | #16 followed route 53 from 428 to 95 axes, started the fight. P14 native 2620 capture and 2570 naming P47 retreat; no 2551 opener for this scan direction. | #16 `[136,134,104]→[136,104]`; #134 captured; treasury 72,690→72,690 in the action. |
| t6689 / D139+17 | #16 arrived T34, mode 3, not yet a second engagement. | `[136,104]`; 72,636. |
| t6865 / D143+1 | P14 native 2551 and 2570 naming P47 retreat, with both fleets at T34 coordinates (23896,12744). | #16 `[136,104]→[136,104]`, mode 6; treasury 72,636→72,636. Stop after native outcome, before another normal input. |

Endpoint n12635048, rule signature `59e46167aa68da4b`, 383 ticks before D151. P14 retained all five hulls at full durability and 585 crew. F12 capital T34, no overlord; town shares T34/35/36/37/75 stayed 66/46/44/23/25, Africa influence 506 vs 1031, E49 false, #183 not owned. The leader flagship #136 survived both encounters; no actual rebuild debit and no donor fleet. In this window, parallel guard can reduce the leader's escorts, **not clear F12 or substitute for the Africa certificate gate**.

## Rebuild and monthly ledger (observation vs forecast)
- Static f65 `NpcFleetRules.Wipe.cs:58–126` requires each scenario hull's half-value + 1,000 **strictly below** current F12 gold, then may make supplemental purchases if any hull/donor qualifies; otherwise dissolution. Exact base values `#136 60,300 / #134 36,400 / #104 34,300`. At the endpoint treasury 72,636, if the whole fleet were wiped and there were no other effects, #136 alone is affordable from the original list, leaving 12,336 (before any supplemental purchase). Even the conditional 1/10 fleet-leader flagship capture loot leaves 65,373, which can still purchase #136. These are source-derived quotes, not observed debits or a prediction of exact supplemental hulls. Blocking #136 alone would not preclude rebuilding with a cheaper original hull: absent donors, to block all three requires remaining treasury ≤35,300 at the actual rebuild gate.
- D120 moved 12,767 expense and 31,123 revenue to Prev columns. At endpoint Current expense 2,227 and revenue 15,900; lifetime total 14,994 expense and 47,023 revenue, including 11,700 initial crew and 3,294 other expense. D150 rollover was not reached.

## Evidence
- `full.log.gz`, exact original stdout (89,237 bytes uncompressed, deterministic gzip); `gzip -cd full.log.gz | sha256sum` → `c83e4a0ec9ffa8a64165c62467620fed7bbdc15fb60e1de6528d7335c5067235`.
- `key-lines.log`: selected verbatim checkpoint, route, battle, and stop lines.
- `r51.patch` SHA256 `9ab2370f52a86913148a177edc8f28ffaab184d75126becbff30c0762d0c8dc1`.
