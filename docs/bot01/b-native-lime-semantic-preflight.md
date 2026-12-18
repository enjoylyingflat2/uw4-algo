# Native Lime planner: behavioral admission, not historical identity

**Status:** source and archived-log/dice-arithmetic preflight only. No change to existing runner or Core and no new game. Not a claim another seed has passed.

Two separate blockers to portability:
1. CampaignMed calls R54Probe.VerifyFirstT29AndContinue **before** normal pier recruitment E140 and any guild work. It hard-locks t6542/n12634158, F12's only surviving fleet F16/P47 at (24263,12316) heading to T34 in mode4 with [136,134,104], no F27, 72841 treasury, proxy63/P14 [12,10,11,13,14], exact signature be8bd3c77a2a37fe. Keep this gate for parity run. A new seed later needs separately proved native guard (normal T29 scene; no unauthorized mutation; actual supported proxy engaged/active; compare observable F12 death+Africa-first by the required later milestone without presupposing the same fleet integer trace). No blind sweep while this is unresolved.
2. R54Lime.BeforeThird hard-locks t6542/n12634227/six cancellations, pre-RNG 3077430065 and [9,21]. It can be replaced by a semantic port/quest admission, **not** by making arbitrary quest state writable.

### Minimal v1 scope

- Use live screens and player actions only. At the first read-only parity preflight, hold t/crew/proxy/history checks unchanged elsewhere and keep both prior guild visits/cancellations. At the natural T29 Street before visit three, snapshot tick, gold, faction, event set/items/request rows and observed RNG; retain AF 500–999, world total <5000, no eligible undiscovered village, inactive request, zero rows at T29, free pool slot, dormant #191/unowned and no premature #21 rumor. That exactly removes conditional extra generator draws for letter/village/pirate (see GuildRequestRules.Generate). Compute live eligible treasure candidate order using the original flag priority and ItemPrice/20; do not assume item #21 is index1.
- Pure B preview from the current RNG, locally next draws mod 10,15,8,7 then candidate count only if treasure hit. If native direct guild admission predicts #21, use normal EnterFacility(5) and verify actual display. Otherwise only preview a bounded known plaza path. First prove same exact known ordinary plaza entry (one RNG step), enabled index0 talk on sole nontrend #19 shop (two, first nonzero modulo10000 means no giveaway), then exit street (one observed step, no E65 event). Before treating it as portable, verify the relevant E65 scan guard for the new starting state: do not assume every new street scan draws one call safely. At each actual normal operation require screen, expected advanced local RNG, zero phase time, no surprise items/gold/event/quest changes. Any disagreement halts. Do not plant rumors, inject rolls, manufacture a request or accept non-Lime treasure.
- Enter **real** GuildMenu with request option enabled, inspect offered `9:21`, use actual index of enabled row (not fixed index 0), verify RequestInfoView/pool id/item and the normal 2865 Yes dialog. Replay the original acceptance flow. Verify active id 21 and #191 owned/#21 rumor. Ordinary guild cancel path and normal 2854 Yes must charge the shown penalty and leave inactive quest with #21 rumor. Verify no clock advance using dynamic entry tick, do not drop the E140 companion, record actual #21 sea pickup, E257 native handover and original 30-day E261 proof. No “success” on prediction alone.
- Preserve existing funding/AF/cancellation cap. Do not generalize R54Probe or other historical observers in this change.

### Recomputed R86 preflight

Pure LCG `s ← (214013s + 2531011) mod 2^32`; observed and calculated states:

| Operation | Result state | Reading |
|---|---:|---|
| Before natural third T29 guild entrance | 3077430065 | direct guild forecast chooses #9; don't enter |
| Enter real PlazaMenu | 2577994032 | roll 569 |
| Click same normal shop | 1330391859, then 3478432042 | gift roll 300 (no gift), chatter 0 |
| Leave plaza and resolve native street scan | 177589061 | roll 709; archive no event |
| Predict the offered guild row | 204640500, 4243307495, 3674326798, 1026228633, 3118284280 | 2,14,1,0,next index1 ⇒ #21 |

Zero clicks with plaza enter/exit alone predicts no #21. Exactly one click is the first successful forecast and matches action n12634230. Actual GuildMenu displayed `9:21,4:209,7:165` at n12634233; n12634238 native acceptance, #191 flags12/#21 rumor1; n12634240 cancellation retained rumor1, gold decreased 40,200. All at t6542. Full invariant R86 run exists on the old logic.

**Next implementation assignment:** implement this as an opt-in R86 parity path only, leave R54Probe admission untouched, and build a pure archived-state fixture with this trace plus adversarial direct #9, gift roll0, occupied quest rows and unusable shop/scan cases. Only after those fixtures and official normal-UI parity at actual T29 on 503003 should a second worker design and validate a distinct dynamic F12/proxy admission. No second-seed campaign until both gates are justified.
