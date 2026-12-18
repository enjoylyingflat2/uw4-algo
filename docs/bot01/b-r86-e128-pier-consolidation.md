# B R86: fold E128 and Atlantic resupply into one port

Read-only audit of both archived R86 logs; no new game or replay. Same seed 503003/f65/data 8f495a4803c97ec0fa1136b9. This starts **after** the required V17 Callao #187 and after V4→V7→V2. It is not the earlier rejected skip-V7 proposal; V7 stays.

| Actual R86 | Tick | Game elapsed |
|---|---:|---:|
| V2 departure (15128,12589), 31d supplies | 24070 | — |
| T69 Pernambuco E128 with #180/#187 → #161 | 24343 | 273 |
| #154 searched (target 10949,8996; actual 10958,8981) | 25632 | 1289 |
| T68 Maracaibo after dock, refill and departure (12055,8756) | 25799 | 167 |
| V13 Azores (16868,5684), 31d after refill | 26436 | 637 |

Baseline 2366 ticks V2→V13. At #154, two ships: 84+10 crew, water 25+23, food 23+23. Pier formula floor(46×10/94)=4d; not enough to directly reach V13. The 26-day heuristic in the driver is not a gameplay gate and should not force an extra stop in a candidate comparison.

Static map comparison: 16px eight-neighbour water shortest paths, no diagonal corner crossing, nearest water endpoint; does not model wind, currents, storms or ticks. #154→V13 7285px; T68 departure→V13 about 6072px. Map targets are not a route tape.

| E128 pier | V2→pier px | pier→#154 px | pier→#154→V13 px | whole V2→pier→#154→V13 px |
|---|---:|---:|---:|---:|
| T69 Pernambuco | 2249 | 6431 | 13716 | 15965 |
| T71 Cayenne | 5044 | 3636 | 10921 | 15965 |
| T68 Maracaibo | 7388 | 1466 | 8751 | 16139 |
| T67 Portobelo | 8507 | 173 | 7458 | 15965 |
| T64 Jamaica | 8232 | 1179 | 8464 | 16696 |

T67 is the only first test worth queuing: nearest qualifying commercial pier to pickup, already discovered and reachable in the R86 Caribbean phase (93% owned after F19 dissolves), and same map length as current T69 before allowing for the T68 dogleg (baseline map path including T68 16678px, T67 15965px). T68 is a backup, with a longer post-refill path. E128 uses a New World commercial pier and both halves #180/#187; V2/V7/V4/V17 are flag villages, not substitute commercial piers. Validate original scripted event and normal refill at T67; do not infer the result from geometry. Even with no new refit, analog R86 V13 rate 6072/637=9.53px/tick implies ~783 ticks after T67 refill versus 31-day (1488-tick nominal, not guaranteed) supply. The hard segment break-even is therefore roughly 1583 ticks to E128/T67; to save at least 150 ticks use ≤1433. At the measured T69→#154 westbound average of 4.99px/tick, T67 actually loses unless its sector averages materially higher. T69 direct is not a drop-in: its 13716px split across both sailing directions with old stores already exhausted near #154; and T71 spends half the path before refill.

Next experiment, after existing run status is cleared by the coordinator: use normal inputs only, one T67 substitution, unchanged route through V2. Record arrival tick, E128/#161, max/full supplies, #154 and dry/crew status, V13 arrival tick and stores. Reject if no native E128, cannot reach T67 on the V2 supplies, or forecasts ≥2366 (target ≤2216). Compare to the identical V13 endpoint first; only promote with a complete faster Title result. No evidence this covers the full 4468-tick gap.
