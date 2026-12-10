# Wooding B367: direct Goa → Hormuz after E113 (slower control)

Same rich-opening B367 Core (`a2668fef546966acc3d43c77a8dc8ed9cfd2bdf7`) and exact [direct Karachi outbound control](./wooding-b367-india-direct-karachi.md). Only the home leg changes: Goa sails to Hormuz without calling at Muscat, after all seven proofs and real E113.

| Milestone | Through Muscat | Direct home |
|---|---:|---:|
| Find actual #195 | 177355 | 177355 |
| Natural E113 at #79 | 177404 | 177404 |
| Goa berth | 178885 | 178885 |
| Hormuz berth | 179890 | 180232 |
| E114 at Basra, actual clear | **180166** | 180510 |

**Direct was 344 ticks slower (7 days 8 ticks).** Reduced sailing progress on the first and last headings, consistent with the directional wind/trim cost, outweighed skipping the port for this replay. This does not rule out a direct option in another weather state. The current best remains t180166. Direct run left Goa with 750/750 after ordinary pier replenishment, reached Hormuz at 287/293, and never encountered Aziza on this leg. Minimum sampled Chebyshev separation was 1013; the per-tick 138 guard was not triggered.

## Reproduce in a disposable checkout

```sh
git apply experiments/wooding-b367-india-direct-karachi.patch
git apply experiments/wooding-b367-india-direct-home.patch
runner=checks/core-wooding-live-journey/replay-first-clear.sh
sed -E '$s/$/ --india-hormuz-direct-karachi --india-goa-direct-hormuz-after-e113/' "$runner" > "${runner%.sh}-direct-home.sh"
bash "${runner%.sh}-direct-home.sh" /path/to/B367-core
```

The last flag is the only delta versus the current best. The original ending assertions check all seven proofs, named Basra #38 and E113/E114, `TitleView`, and Wooding's clear-record bit before emitting verification.

```text
EAST RETURN TRUE PROOF #195 FoundItem=195 at 29243/8070 t177355 29243/8070 dock 79 99/88/543/541|25/44/96/95|23/40/96/96
WOODING E113 VERIFIED t177404, first non-Basra berth #79
INDIA HOME DIRECT Goa t178885 stores 8:88/383/378|9:44/11/15|13:40/22/21
INDIA HOME DIRECT t178885 leg 0 pos 28243/8429, Aziza 29726/7689/mode8->79/nav10/d1483, W/F 750/750
INDIA HOME DIRECT t179077 leg 0 pos 28161/8318, Aziza 29174/8126/mode8->45/nav10/d1013, W/F 682/685
INDIA HOME DIRECT t179125 leg 0 pos 28141/8289, Aziza 29313/8039/mode8->45/nav10/d1172, W/F 665/670
INDIA HOME DIRECT t180229 leg 3 pos 26268/7008, Aziza 30326/8138/mode8->46/nav10/d4058, W/F 287/293
荷姆: t180232, 72735733 gold, crew 172, water/food 287/293, fatigue 12
WOODING E114 VERIFIED t180510, seven proofs, port #38, screen TitleView
```
