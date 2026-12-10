# Wooding: Hannibal purchase, b9f3 Caribbean controls

All lanes use the same restored early Mediterranean/Cayenne route with Core `b9f3ae7`; each starts a new same-configuration world, not a pasted checkpoint. No future randomness inspected and no enemy battle action taken. Refer to [the literal Lisbon purchase/equipment audit](lisbon-hannibal-book-audit.md) for the public buy/equip and +24 staff evidence.

| Pre-Atlantic choice | Outbound Saint John | 80+80 crew, both stores full at Cayenne departure | Return outcome |
|--|--:|--:|--|
| No purchase / no equip (control) | t100307 | t105146 | t107144 true Saint John #63 dock; no battle selected; 148/63 stores |
| Purchase + equip, Charlie left as navigator | t100304 | t105141 | t106429 actual NavalBattleView before berth; no attack |
| Purchase only, #111 still in inventory | t100304 | t105141 | t106429 same NavalBattleView before berth; player (12679,7927), special fleet slot 62, commander 197 at (12728,7896); stopped without fighting |

Core reserves slot 62 and commander 197 for the sea monster/ghost event fleet (NavalBattleRules.Monster.cs and NavalBattleFlow.Victory.cs). It was **not** #18/#19 or an ordinary war fleet. We did not record the special hull slot (202–206), so the precise monster/ghost subtype is not assigned. Neither purchase branch reached the first Caribbean planning check; no staff ≥200 or bribe was observed there. Purchase alone was sufficient for this route’s different calendar/encounter; no conclusion about which specific game state field caused it. The bounded comparison is closed; no different angle or calendar reroll followed.

Log SHA-256, in table order:

- `16fae5205117d2ff4e5ac8437b55bd592a4418db7d7bc560cfa421d6f6e254af`
- `f652613e8f9b972bf231f61132733584e491fa673c1e984dc5d454f7c68f85cb`
- `0bcede9a5c08de4040bd2f5dd8b77d7ed099f01bcce54f58274900b38fdb1d9f`

Experiment runner only: the no-book probe stops immediately at the first #63 return or before fighting; the purchase-only probe leaves equipment unchanged until a genuine Caribbean planning port, and stops if intercepted on the first return. Do not combine those operational flags with canonical first-clear claims.

```text
--cash-rich --neon-light --neon-east --defer-saeki --fund-sea --malacca-map --short-ruins
--fund-2k --aceh-first-growth --aceh-second-cycle --spice-harbors --get-first-proof --continue-china --gyeongseong
--hangzhou-finance --hangzhou-war-deck --live-saeki --arm-long --escort --half-battle --anchor
--proof197 --west-bridge --combine-east-africa --west-saint-george --fund-africa --fund-africa-mask --fund-africa-proof
--north-after-three --alex-after-four --med-proof-after-four --atlantic-after-five --india-prep-before-E222 --fresh-stjohn --peace-new-world-five
--carib-peace-escort --five-e88 --direct-e187-veracruz --cayenne-early --cayenne-early-downstream --cayenne-fast-trim
--med-65-bypass --med-65-adaptive-cayenne --med-65-cayenne-sail-crew --med-early-santo-support --med-speed-only-havana --med-speed-only-havana41 --med-early-rumor18-extinction --med-fast-after18 --med-fast19-merida --med-fast19-porto-foothold --med-fast19-porto-clear --med-fast19-porto-west --med-fast19-porto-west-deep --med-fast19-speed-only38 --med-fast19-gap70 --med-fast19-maracaibo --med-fast19-maracaibo-north --med-fast19-maracaibo-clear --med-fast19-island-reclear --med-fast19-island-west-throat --med-fast19-ceasefire --med-fast19-small-rumors --med-fast19-east-neutral --med-fast19-cease-from-jamaica --med-cease-jamaica-east-north --santo-cover-one --cayenne-early-sj-stage --e88-early-peace-market --e88-early-declare-18 --e88-early-santo --e88-early-santo-port --e88-early-santo-retreat
--med-hannibal-control
--cash-rich --neon-light --neon-east --defer-saeki --fund-sea --malacca-map --short-ruins
--fund-2k --aceh-first-growth --aceh-second-cycle --spice-harbors --get-first-proof --continue-china --gyeongseong
--hangzhou-finance --hangzhou-war-deck --live-saeki --arm-long --escort --half-battle --anchor
--proof197 --west-bridge --combine-east-africa --west-saint-george --fund-africa --fund-africa-mask --fund-africa-proof
--north-after-three --alex-after-four --med-proof-after-four --atlantic-after-five --india-prep-before-E222 --fresh-stjohn --peace-new-world-five
--carib-peace-escort --five-e88 --direct-e187-veracruz --cayenne-early --cayenne-early-downstream --cayenne-fast-trim
--med-65-bypass --med-65-adaptive-cayenne --med-65-cayenne-sail-crew --med-early-santo-support --med-speed-only-havana --med-speed-only-havana41 --med-early-rumor18-extinction --med-fast-after18 --med-fast19-merida --med-fast19-porto-foothold --med-fast19-porto-clear --med-fast19-porto-west --med-fast19-porto-west-deep --med-fast19-speed-only38 --med-fast19-gap70 --med-fast19-maracaibo --med-fast19-maracaibo-north --med-fast19-maracaibo-clear --med-fast19-island-reclear --med-fast19-island-west-throat --med-fast19-ceasefire --med-fast19-small-rumors --med-fast19-east-neutral --med-fast19-cease-from-jamaica --med-cease-jamaica-east-north --santo-cover-one --cayenne-early-sj-stage --e88-early-peace-market --e88-early-declare-18 --e88-early-santo --e88-early-santo-port --e88-early-santo-retreat
--lisbon-hannibal-carry --med-hannibal-one-bribe
--lisbon-hannibal-purchase-only
```
