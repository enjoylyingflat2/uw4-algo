# R73: Seville direct to Amsterdam, short native E257 proof

**Pass: first London E257 at t12106 (D252+10), n13221489**, versus R71 t12550: **444 ticks / 9 days 12 ticks earlier**; 144 ticks inside the t12250 ceiling. This is a positive shortcut result, **not a full campaign or official tape**. The full-campaign score remains separately measured; do not add this local delta to it.

## Compared native route

| Checkpoint | Canonical R71 | R73 |
| --- | ---: | ---: |
| #149 real ownership / same source | 10887 | 10887 |
| Seville T13: #111 actually equipped on P3, staff cabin slot12 configured | 11401 | 11401 |
| Original Nantes T4 first berth | 11771 | skipped |
| 100% T4, five purchases/240 ticks | 12011 | skipped; T4 remains 0% |
| Amsterdam T2 (purchase #162 and #128, true NS700) | 12445 | 12003 |
| London T0: E256 then first E257 | 12550 | 12106 |

The original T13→T4 and T4→T2 legs took 370+434 ticks, plus 240 in Nantes. Direct T13→T2 takes **602 ticks** (202 sailing ticks saved). T2 berth: n13046277, 41,592,571 gold, no battle/extra port, 18 sailing days, same type29/type27 #9/#8, crew84/10, full hulls80/30, #114 on escort, flagship water/food141/143 and escort37/37. The original two guild acquisitions at T2 are genuinely held at t12003/n13046299. Original zero-day TreatTavern Reach raises 0→700 there in **174,691 native operations, 5,851,244 gold**, vs R71 raises260→700 for3,641,584; +2,209,660 expenses attributable to Reach. This is above 5.85M and within the predeclared guarded 6.5M/205,000-operation bound. T4's 100% stake is foregone. **F5 leader is still met**: TalkMark is0 at Seville and on arrival at T2, rises naturally to1 during the already-required original Amsterdam tavern work, and remains1 at E257; this does not restore T4's lost shares or show downstream diplomacy equivalence.

T2→T0 takes 103 ticks rather than105 (another2). Actual London before E257: t12106/n13221478, rule **52ba5b00ec79dfb9**, E256 already complete, #21 held, #128 not held after original Mary visit. After the unchanged original guild visit: t12106/n13221489, rule **2bfd6093f1cc1863**, RNG remains 3272105943 across the borrow command, #21 held→not held (flags6→2), **E256/E257 true, E258 false, native loan day252** equals current game day. Gold35,739,044 and 31 sailing days, vs R71 37,847,623 at first loan (−2,108,579 gold). The #111 generic item flag not held is normal for the genuine P3 equipment proven by the branch's original equip log and guarded equipment slot. No subsequent voyage, ending, resource assumption, or tape claim.

## Exact bounded evidence

Original branch preflight: [76a87c58](https://github.com/enjoylyingflat2/uw4-algo/commit/76a87c58fd54349a45ef82898a8a2cd854105dcb). This skips the first North Sea Nantes action block, not BOT02 Y2/Havana or W12–15's interoceanic reordering, or R2's duplicate London stop (already removed in R71). From clean R65 reapply canonical R66, R68 and R71, with R71 patch blob `9eb9c5af1b9eb0747efe47b914d6d627fff34e5e`, commit `5e760150ad633be788d35331327f2718a0d1b5b2`. Apply the [short diagnostic patch](r73-short.patch) on top; checked against canonical R71. Only existing NorthLime route plus bounded Exec guard/snapshot and the two new local files differ. Existing native fees, NPCs, gifts, goods, crew, RNG, route after the diagnostic, and original Core/data are not modified. This short patch intentionally exits on the first verified loan, not a full-run patch.

Seed503003 from Title, f65a9713691fa784f2ab7332ec59044dd190a08a, data fingerprint8f495a4803c97ec0fa1136b9, [canonical ten flags](canonical-env.txt). Verified **383/383 original stdout lines through the completed T13 anchor** match R71, removing only numerical elapsed time fields. [Game-free tests](r73-pure-tests.md) and strict [no-game/default preflight launcher](r73-canonical.sh) validated exclusive process, exact [artifact hashes](r73-artifact-sha256.txt) and all ten pins individually. Final offline build 3.87s / zero errors. Live PID64 started 17:12:52.116116357 UTC and terminated 17:14:26.401166181 UTC with expected bounded **exit2**, 94s, no other game, no rerun. Raw retained locally: 102,225 bytes, 399 rows, SHA-256 `afc16d6e444e00f2b8b2d454c5911491b685326d914649abb4cddd50d47ac998`. [Compact native proof and comparisons](r73-compact.jsonl). This attached receipt does not imply a full run after loan.
