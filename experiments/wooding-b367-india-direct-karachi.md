# Wooding B367: direct Hormuz → Karachi after E258

A one-leg opt-in on the published rich-opening first clear; the canonical runner and its default flags are unchanged. Pinned Core: `a2668fef546966acc3d43c77a8dc8ed9cfd2bdf7` (B367). No future RNG reads, stitching, or skipped story events.

| Milestone | Published control | Direct variant |
|---|---:|---:|
| E258, map #158 | 174591 | 174591 |
| Actual Karachi berth | 175604 | 175583 |
| Actual FoundItem #195 | 177664 | 177355 |
| E113 | 177710 | 177404 |
| E114, Basra | 180561 | **180166** |

Full clear in **3,753 days 22 ticks**, 395 ticks faster, still above 3,650 days. The original runner's assertions require actual Basra #38 berth, all seven true proofs held, real E113 and E114, `TitleView`, and `ClearRecord.EndingsSeenMask & (1 << 5)` nonzero before it prints the final verification line. The direct leg did not load an Aziza encounter; sampled minimum Chebyshev separation 1014 and her visible order pointed to Calicut. The control also avoids a fight on this leg, so this proves an alternate passage, not universal immunity to intercepts.

## Replay on a disposable checkout

Use .NET 10 and the exact B367 Core directory:

```sh
git apply experiments/wooding-b367-india-direct-karachi.patch
runner=checks/core-wooding-live-journey/replay-first-clear.sh
sed -E '$s/$/ --india-hormuz-direct-karachi/' "$runner" > "${runner%.sh}-direct-karachi.sh"
bash "${runner%.sh}-direct-karachi.sh" /path/to/B367-core
```

The sole flag delta from the full published launcher is `--india-hormuz-direct-karachi`. Reference base Program.cs blob `8119c694d1e5e42e7d33c6347f1db6aa8e6f9afa`; launcher blob `64e1e9df5f61125383f32d8e49e841e561afd8b9`. The baseline script itself is not modified.

## Selected original run output

```text
Pinned B367 a2668fef546966acc3d43c77a8dc8ed9cfd2bdf7. Published full replay flags plus --india-hormuz-direct-karachi only.
Baseline t180561; variant t180166 (-395 ticks). Sampled location gap is not a guarantee.
EAST RETURN INDIA E258 map #158 t174591 25370/6713 dock 38 99/88/511/510|25/44/79/80|23/40/80/83
INDIA DIRECT Karachi t175236 #77 share 14:69|26:0|26:0 ships 8:88/438/439|9:44/45/45|13:40/51/51
INDIA DIRECT t175236 leg 0 pos 26260/7006, Aziza 26572/8619/mode8->42/nav10/d1613, W/F 750/750
INDIA DIRECT t175284 leg 1 pos 26362/7185, Aziza 26715/8637/mode8->42/nav10/d1452, W/F 735/734
INDIA DIRECT t175332 leg 1 pos 26615/7241, Aziza 26858/8655/mode8->42/nav10/d1414, W/F 719/721
INDIA DIRECT t175380 leg 2 pos 26877/7330, Aziza 27001/8673/mode8->42/nav10/d1343, W/F 703/707
INDIA DIRECT t175428 leg 2 pos 27130/7442, Aziza 27145/8691/mode8->42/nav10/d1249, W/F 686/689
INDIA DIRECT t175476 leg 2 pos 27378/7552, Aziza 27289/8710/mode8->42/nav10/d1158, W/F 670/673
INDIA DIRECT t175524 leg 2 pos 27627/7660, Aziza 27433/8728/mode8->42/nav10/d1068, W/F 653/657
INDIA DIRECT t175572 leg 3 pos 27848/7732, Aziza 27578/8746/mode8->42/nav10/d1014, W/F 638/639
EAST RETURN TRUE PROOF #195 FoundItem=195 at 29243/8070 t177355 29243/8070 dock 79 99/88/543/541|25/44/96/95|23/40/96/96
WOODING E113 VERIFIED t177404, first non-Basra berth #79
EAST RETURN BASRA with seven true proofs t180166 25369/6713 dock 38 95/88/501/500|25/44/75/75|23/40/79/77
WOODING E114 VERIFIED t180166, seven proofs, port #38, screen TitleView
```
