# R65 cross-stage decision record (BOT01)
Pinned game f65a9713691fa784f2ab7332ec59044dd190a08a, title 503003, data fingerprint 8f495a4803c97ec0fa1136b9. Research only; no official input tape. Source R65 full evidence at commit 72c494443898aad2a1b63aa69c3f99b4e65d09e5; R56 exact independent match at 0f0579a1d3ed43f9e544fc0621270269891490ae. T3 is native 布魯日; T2 is 阿姆斯特丹.

## What changed and what didn't
R65 filled only 49 real T3 vacancy points after second-London E261, leaving F1 51. Manual 16t outbound, 144t native payments (20+20+9), 10t back; 170t, share cash 51,690 + ordinary supplies 210. R64 had observed F4 #8 actually go to T3 in mode 2 and acquire 5 points at daily arrival, inferred precise midnight t30048 from one accepted AdvanceDialog (30023,30071]. In R65, all live #8 raw snapshots stayed mode 1 T0↔T1; t30537 berthed T0, t30585 force 26 / mode 9; never retargeted to T3, T5 or region 6 during the causal window. No off-region F4 revival. Same-prefix R58 comparison: F4 eliminated 2,985t earlier (33,570→30,585); actual Oslo #148 2,763t earlier (35,100→32,337); finish 1,685t earlier. Against R56, these numbers are different:

| Common anchor | R56 | R65 | R65-R56 |
|---|---:|---:|---:|
| #154 | 26925 | 25671 | -1254 |
| second London E261 | 28321 | 27320 | -1001 |
| F4 eliminated | 31520 | 30585 | -935 |
| London E124 | 31752 | 30823 | -929 |
| Oslo #148 | 32705 | 32337 | -368 |
| Malacca #151 in hand | 39485 | 39051 | -434 |
| F16 actually disbanded | 45527 | 45198 | -329 |
| Malacca E263 | 45594 | 45320 | -274 |
| Malacca E113 | 47941 | 47867 | -74 |
| #152 | 49420 | 49290 | -130 |
| #153 | 53102 | 53072 | -30 |
| First Title, #148–#154/E54/E56 true | 53454 | 53448 | -6 |

R65 single-run best D1113+24, n=14145597, signature 95bcafc12e715c6e. Still 5,449 ticks from strict <1000; exact independent R65 reproduction has not been done. R56 phase #154→#148 (5,780t) remains faster in elapsed time than R65 (6,666t); only the absolute campaign clock is earlier through #148.

- London: R56 packs military freight during existing W10 ceasefire t29329→29905. R65 does the same aggregate 576-tick work after E124 t30823→31399. Both result in same two Type 10s, four total ships, 14 cargo slots, 45 days, actual guns/cannons/armor 5/2/5 and at #148 crew 84/10/19/19, captains unchanged. Both sell the temporary boats 192t after T29 delivery. Procurement window is measured, not allocated to individual actions; the original standard-ship rule has no construction wait. On R65 the first London buyout ended t28354, the ceasefire first observed t28786, prep ended t28882, actual peaceful departure ~28930; this is not proven 576t of idle time. Do not count 576 as recoverable until sub-actions are identified.
- Tail: F16 cleared at T50 (R65) vs T51 (R56); route after disband to E263 +55t. E263→E113 +200t, with 14 vs 7 native shark attempts (not a per-attempt estimate). E113→#152 -56t; #152→#153 +100t; #153→Title +24t.
- Timed Mediterranean: no outbound-first shortcut through Ceuta. `data/event_all_triggers_3.json` raw required 268 on E92/E106 means **event E269**, zero-based via `EventLibrary.cs:55–56`, `EventEngine.Trigger.cs:80–82,203–205`; actual E269 is T22 Istanbul guild, not any-region tavern E268. R65 T25 E120/E121/#175 at 8930; T22 E269 9330; real T12 E92 9815; T22 E93 10641, 1311t; T22 E122/#156 true before sea search. No use of uninitialized timer or skipping Alexandria; R44 1250t likewise actual required round trip.
- First West Africa #51: not a story item. Native TreatRumor can reveal #51, and existing heard treasures get first priority at the guild (`TavernCargoRules.Rumors.cs:185ff`, `GuildRequestRules.Generate.cs:120–135`); leaving that heard item blocks #21 in this route. At T32 baseline influence before rounds of treating AF43; R65/R56 V9→T32→#51→T29 1551t, R44 1559t. A direct 3741px water path exists, but preserving #51 retains ~10,214px, almost the same as via T32, and loses needed water (V9 31 days vs >32 days via #51). Original T34 actual t4148 own0, F12 70, vacancy30, Econ2200/Mil2800; existing actual lawful contract1 cost1250. Filling neutral 30 gives only about 90 AF. Even almost wholly acquiring the port (requires taking F12 share; changes the established Sofala fleet policy) gives ~285–291; actual later R44 T35 0→99 only added 104 AF at 240t, total expenditure ~37,480. Together these still fall short of AF500 from 43. Early T29 neutral shares/price under this alternative are not observed. If three-port path cost is ≥528t, direct V9→T29 must be ≤303t to net 720t vs 1551, before any other expense; no true voyage or required #21 eligibility supports that. Close, no #21 RNG-only retry.
 
## Queue
North audit owns detailed native source of 576t; water audit owns an independent middle/late non-combat overlap. Across both no runtime is authorized. BOT02 latest public handoff already owns W31 first-Havana verified development threshold / spare post-K4 investments, and closes early F19 leader interception. Do not duplicate. Preserve best R65 without a six-tick rerun; any new game needs a different, measurable, originally accessible gate.
