# R74: early London loan + three state-gated ports of established policies

**Rejected whole-game comparator.** This is not a single-factor measurement and is **not** an official tape. One normal play from Title, pinned game `f65a9713691fa784f2ab7332ec59044dd190a08a`, data `8f495a4803c97ec0fa1136b9`, seed 503003, approved native actions and ordinary funding. No Core, main, Windows, saved state or test entry. Canonical R71 remains D1101+4 / t52852 / n14164033 / 059b3fe65db87269.

| Result | R71 | R74 | R74 − R71 |
|---|---:|---:|---:|
| First actual London E257 | 12550 | 12106 | -444 |
| Cayenne after original tavern operations | 13409 | 12985 | -424 |
| F19 native collapse/E127 | 18079 | 18116 | +37 |
| #154 actually held | 25671 | 25988 | +317 |
| Second London, E261 | 27320 | 27333 | +13 |
| #148 actually held | 31914 | 34023 | +2109 |
| #150 actually held | 36006 | 37932 | +1926 |
| #151 actually held | 38063 | 39955 | +1892 |
| T47 with five proofs | 38656 | 40560 | +1904 |
| First T50 capital decision | 40572 | 42155 | +1583 |
| E263 | 44672 | 49392 | +4720 |
| E113 | 46853 | 51932 | +5079 |
| #152 actually held | 48309 | 53281 | +4972 |
| First return to Title | 52852 | 57342 | **+4490 (93d26)** |

R74 **D1194+30 / t57342 / n14239936 / a5daf333766d490e / $4,928,623**, seven certificates, E54, E56 and first Title all true; exit 0. The end signature is the actual FINISH line, not the empty legacy JSON rs field. No submitted/replayed tape.

## What the guards actually decided
- **R73 carry-through:** independent source from [R73](../w21-r73-seville-direct-amsterdam). R74 and R73 match through raw line 396 except wall text; R71 vs R74 first differs on line 384. Original T13→T2 bypasses T4. E257 transferred #21 and set the loan date at t12106/n13221489 (line 396), with 31 days of supplies. Original T71 crossing took 879 ticks to a genuine native berth; no retreat/post-E257 detour was added.
- **R58 not activated (434–440):** actual T65/T66/T70 F19 stocks 4/0/3, only the two K8s to T65 were live; neither payable by end of proposed 192t works, no coverage of T70. Zero experimental order there; unchanged fallback naturally cleared F19.
- **R65 did activate (562–575):** actual peacetime E261, observed original town and vacancy; three native T3 vacancy tickets, $52,640 paid for shares; F1 retained 50%; returned normally after 170 ticks, no forced or added stop to fill another port. T4 was fully vacant only during E261/T3 treatment. Later #46/P74 was mode 2 bound for T4 at t29231 and berthed by t29519; one original t29615→29616 SailStep crossed midnight, first F4 stock at T4 rose 0→5 and #46 returned to mode 1. This matches the f65 native 5%-cap local investment mechanism. T4 is Region0, not cross-region. Whole F4 monitor observed eventual cap98/rel4/zero ports at t32786 (699–700), without any cross-region revival. R66 exact London anchor did not activate, so old recruitment remained.
- **R71 not activated (776–777):** true T50 was F3 16/F16 84, capital50 and original 20-bag proposal, but no two live T50 K8s. No substituted purchase or letter; original fallback. Later F16 portfolios and this world’s E263 both substantively diverged. From T50 decision to E263 elapsed 7237 vs 4100 (+3137 ticks); neither this gap nor total net regression identifies one causal factor.
- Keep R71. A faster initial #21 loan is not a faster completed campaign.

## Reproducibility and scope
Base [R71](https://github.com/enjoylyingflat2/uw4-algo/tree/5e760150ad633be788d35331327f2718a0d1b5b2/experiments/bot01/w21-r71-t50-capital-buff) + [R73](https://github.com/enjoylyingflat2/uw4-algo/tree/247aced62957113d9a6ddeb01e905c7ad0db73de/experiments/bot01/w21-r73-seville-direct-amsterdam), then apply `r74-adapter.patch` to its own clean isolated copy. The actual launcher refuses nonempty output, non-pristine pinned game, a missing/wrong one of ten exact flags, changed source/build/evidence hash, and another process. C# guard tests 23/23, independently pinned R71 JS tests 21/21; all ten missing-setting checks rejected. See accompanying scripts, checksums, and native lines selected in `r74-evidence.jsonl`. The latter preserves original line text and 1-based positions, not a full log or action tape. Full original separately retained in the working evidence directory: 639,770 bytes, 925 lines, SHA-256 `08a96010ce2a2f957adb5cb7a5e0053d9d90a48509576f02a630f54aad9bea59`.

Actual command inside isolated launcher: `dotnet bin/Release/net10.0/Sprint.dll r2 "$game" "$PWD" --notape`. Sole PID 82, UTC 2026-12-17 17:35:35.965132994 to 17:37:27.009048089 = 111.043915095 s elapsed (runner 110.41 s); offline build 5.253 s. Final source-manifest SHA-256 `7c362aa786a080348dbe9986f795ffc0c83f41cfea6ef1fcfec5de3e1248576b`. No follow-up replay.
