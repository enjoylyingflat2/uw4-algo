# BOT01 R52: five-ship T34 guard, unchanged full continuation

**Full research finish D1153+44, t55388, n14170338, gold 8,454,040, final rule signature `4497a0a604197394`, true #148–#154 / E54 / E56 / first return Title.** R44 still better: t53568 D1116+0, +1820 ticks (37d44) regression, neither meets <1000d. This is not a formal TapeReplay.

## Reproduce
Fresh source from R51 `54640dbd01a3db8500e88f1e360fec8636da6af6`; apply `r52.patch` in the R51 generated source root (local `git apply --check` passed). Same normal Title503003, funding input, pinned f65 `f65a9713691fa784f2ab7332ec59044dd190a08a` / data_fp `8f495a4803c97ec0fa1136b9`, offline .NET command and environment as [R50](../w21-r50/reproduce.md), single `r2 "$game" "$PWD" --notape`. No save restore, extra wait, tactical change, early P14 return, diplomacy change, or Core/main/Windows edit. After the two R51 battle checkpoints, continue R44 gameplay code; additional probes read only. Build 5.801 s wall, zero warnings/errors. One run 20:50:43.534076918 → 20:52:32.109961213 UTC+08 on 2026-12-17, wall 108.573 s, exit 0. The canonical end signature appears in `[FINISH]` and the last milestone; `RESULT_JSON.rs` is empty because the runner was deliberately `--notape`.

## Early F12 result (now actual, not R51 predicted)
- Initial R50/51 prefix exact: t4388 payable 493,850, five ships with P14; T29 t6542/n12634158 `be8bd3c77a2a37fe`, #27 gone; first P47 t6661 loses #134, second t6865/n12635048 `59e46167aa68da4b`, both retreats, #16 stays [136,104] at 72,636. This duel track was not a stop in R52.
- Roster t7633 D159+1 **[136,104] → [136,101,101]**, treasury snapshots 72,636→9,736. The 62,900 difference matches the true leader-rebuild base #136 (60,300) + two #101 supplements (1,300 each) in f65; #136 is a static template code and can be assigned again, not proof the same hull survived. The raw data pairs canonical roster and treasury snapshots; not a per-ship hit log or separate native sinking voice for the replacement tick. t7681 D160+1 roster **[136]**.
- **t8305 D173+1** F12 capital switches to 98, no F12 shares or canonical active fleet, treasury 9,736 and no #27 donor. No main action against F12 there, guard still at T34. R44's corresponding real dissolution was t38089, 29,784 ticks later. R52's regular Africa script also logs its generic “F12 formally dissolved” at t38840 after confirming it is already dead; this is not the true dissolution tick.
- All four Africa items were still absent at true dissolution. #176 t37111 (D773+7); actual #183 t38600 (D804+8, possession recorded first and E49 completion later); #157/E119 t38840 (D809+8; #176/#183 consumed); true #150 t39326 (D819+14). AF leader engine excludes defeated F12's residual influence. R44 #176/#157/#150: 33386/38089/38558. #176→#157 shortened from 4703→1729 (−2974 ticks, 61d46), but #150 still ended +768 ticks later.

## Mainline gates and net regression
- P14 remained commander of #63 and outside main crew through Title. Ghost 4-ship formation at t20762 held real captain slots [P3,P24,P23,P26] for hulls [9,15,16,17]; R44 used P14 as the last escort instead. E34 triggered naturally on attempt 10, E29 ghost result t21815; after normal post-combat split t22058 main returned to ships [9,8], guard still in Sofala. No re-recruitment or manual substitute.
- First actual T61 F19 observation (before natural tavern/declaration) t15339: leader P54 迪歐歌‧埃斯康特, capital T65, treasury 171,902, fleets 23/38/40/47 with 4/4/4/3 hulls. Observation only.
- At first T29 the unchanged request policy yielded no near-lime offer (3 visits / 6 cancellations, zero time). The route naturally used the original London fallback. Cayenne t14732 vs 13174 (+1558); #148 t35473 vs 31627 (+3846); Africa #150 +768; final +1820. Earlier dissolution is a proven parallel mechanism and a late local savings, not a faster overall run. F12 treasury step/rebuild inferences do not count as extra independent runs.

## Evidence
- `full.log.gz`: exact original stdout 169,476 bytes; decompressed SHA256 `7a48a430ee398d18f79c34318f2f0765f64794f6a84cb10b56a4bc6685da0359`.
- `key-lines.log`: unchanged selected opening, fleet, Africa, Havana, and complete ending lines.
- `r52.patch` SHA256 `49bc9304beeddfddcecbacd27c23ccdbf2bb3365b69c39816abd218ad7db43bf`.
