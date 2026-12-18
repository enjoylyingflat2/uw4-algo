# External BOT02 full attempt: 114 crew, 3/7, do not adopt

[Original BOT02 result](https://github.com/enjoylyingflat2/uw4-algo/blob/13192d3c3e4104af4ebb0ce7cdca8f0a146d2a2a/worklog/bot02/reset/hangzhou-114-full/RESULT.md), f65/503003. Compared against *their* E113 full 53,612t baseline (not BOT01 R94). We did not run or import it.

- First T47 t1059, −397 (not the short pilot's −424), actual normal E132/#105. Actual Lime held t5965, −362: early opening did reach native Lime in BOT02's own continuation. E298 t17575, −514.
- E34 fight entry t19883 on 23rd vs original 5th ordinary gate opportunity; the E298→E34 block took 2,308 vs 1,032, +1,276. It took 121 additional ticks in combat, so #180 came +883; #154 +1,543. The fact that one event eventually fired does not establish which earlier native exits reached/evaluated the random clause, or why this trajectory diverged.
- After T35 the attempt had 52 battles/52 retreat loops, never reached T34, stopped t38976 with CrewGoneMenu and 3/7. The screen means at least one ship's crew reached zero, not the whole fleet died. Logged enemy identity and per-step roster are insufficient for root cause. The F12 problem is distinct, not proved to be caused by E34.
- If any independently justified, newly designed route reaches this neighborhood, natural break-even test for that run: at E298 record true time and cumulative lead against its own baseline. Compare native E34-entry delay to prior valid delay plus the earned lead; do not spend more than that merely rolling ordinary exits. BOT02 here had at most 1,032 +514 = 1,546 ticks from E298, absolute t19121. Its 2,308-tick block used 762 ticks beyond that point. Record real E34 entry, actual original predicate conditions and accepted inputs. A cut-off rejects a losing branch; it does not produce a faster route or authorize rolling around preserved rules.

Best independently reproduced BOT01 remains R94 t51632 / 1,075 days 32 ticks. No newly verified whole-game speedup.
